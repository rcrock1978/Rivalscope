import json
import os
import textwrap
import time
import uuid
from typing import Optional

from fastapi import FastAPI, HTTPException, Request
from openai import OpenAI
from qdrant_client import QdrantClient

from .logging_config import setup_logging, get_logger

logger = setup_logging()

app = FastAPI(title="Rivalscope AI Service")

openai_client: Optional[OpenAI] = None
qdrant_client: Optional[QdrantClient] = None


@app.on_event("startup")
async def startup():
    global openai_client, qdrant_client

    api_key = os.getenv("OPENAI_API_KEY")
    if api_key:
        openai_client = OpenAI(api_key=api_key)
        logger.info("OpenAI client initialized", extra={
            "operation": "startup", "entity": "ai-service", "correlation_id": ""})
    else:
        logger.warning("No OPENAI_API_KEY set — falling back to heuristic scoring", extra={
            "operation": "startup", "entity": "ai-service", "correlation_id": ""})

    qdrant_host = os.getenv("QDRANT_HOST", "localhost")
    qdrant_port = int(os.getenv("QDRANT_PORT", "6333"))
    qdrant_client = QdrantClient(host=qdrant_host, port=qdrant_port)
    logger.info("Qdrant client initialized", extra={
        "operation": "startup", "entity": "vector-store", "correlation_id": "",
        "extra": {"host": qdrant_host, "port": qdrant_port}})


@app.get("/health")
async def health():
    return {
        "status": "healthy",
        "llm_configured": openai_client is not None,
        "vector_store": qdrant_client is not None,
    }


@app.post("/api/summarize")
async def summarize(payload: dict, request: Request):
    correlation_id = str(uuid.uuid4())[:8]
    log = get_logger("create", "briefing", correlation_id)
    changes = payload.get("changes", "")
    start = time.time()

    log.info("Summarize request received", extra={
        "request_path": str(request.url), "changes_length": len(changes)})

    if not changes:
        log.debug("No changes to summarize — returning empty")
        return {"summary": "No changes to summarize."}

    if openai_client is None:
        lines = changes.strip().split("\n")
        summary = textwrap.shorten(
            f"Analysis of {len(lines)} change(s). First change: {lines[0] if lines else 'N/A'}",
            width=200,
        )
        elapsed = (time.time() - start) * 1000
        log.info("Heuristic summary generated", extra={
            "duration_ms": f"{elapsed:.1f}", "line_count": len(lines)})
        return {"summary": summary}

    try:
        log.debug("Calling OpenAI summarization", extra={"change_count": len(changes.split(changes[:100]) if len(changes) > 100 else changes)})
        resp = openai_client.chat.completions.create(
            model="gpt-4o-mini",
            messages=[
                {
                    "role": "system",
                    "content": "You are a competitive intelligence analyst. "
                    "Summarize the following competitor changes concisely.",
                },
                {"role": "user", "content": changes},
            ],
            max_tokens=300,
            temperature=0.3,
        )
        summary = resp.choices[0].message.content or "Summary unavailable."
        elapsed = (time.time() - start) * 1000
        usage = resp.usage
        log.info("LLM summary generated", extra={
            "duration_ms": f"{elapsed:.1f}",
            "prompt_tokens": usage.prompt_tokens if usage else 0,
            "completion_tokens": usage.completion_tokens if usage else 0})
        return {"summary": summary}
    except Exception as e:
        elapsed = (time.time() - start) * 1000
        log.error("LLM summarization failed", extra={
            "error": str(e), "duration_ms": f"{elapsed:.1f}"})
        raise HTTPException(status_code=502, detail=f"LLM call failed: {e}")


@app.post("/api/score")
async def score(payload: dict, request: Request):
    correlation_id = str(uuid.uuid4())[:8]
    log = get_logger("update", "change-event", correlation_id)
    previous = payload.get("previous", "")
    current = payload.get("current", "")
    start = time.time()

    log.info("Score request received", extra={
        "request_path": str(request.url),
        "prev_length": len(previous), "curr_length": len(current)})

    if not previous and not current:
        return {"score": 0.0, "summary": "No content to compare."}

    diff_length = abs(len(current) - len(previous))
    word_change = abs(len(current.split()) - len(previous.split()))

    if openai_client is None:
        significance = min(1.0, (diff_length / 500 + word_change / 50) / 2)
        elapsed = (time.time() - start) * 1000
        log.info("Heuristic score computed", extra={
            "score": f"{significance:.4f}", "duration_ms": f"{elapsed:.1f}",
            "diff_length": diff_length, "word_change": word_change})
        return {"score": round(significance, 4), "summary": f"Length delta: {diff_length} chars, {word_change} words"}

    try:
        log.debug("Calling OpenAI scoring", extra={
            "prev_sample": previous[:100], "curr_sample": current[:100]})
        resp = openai_client.chat.completions.create(
            model="gpt-4o-mini",
            messages=[
                {
                    "role": "system",
                    "content": "Rate the significance of the following "
                    "content change on a scale of 0.0 to 1.0. "
                    "Return ONLY a JSON object with 'score' (float) and 'reason' (string).",
                },
                {
                    "role": "user",
                    "content": f"Previous:\n{previous[:2000]}\n\nCurrent:\n{current[:2000]}",
                },
            ],
            max_tokens=200,
            temperature=0.1,
            response_format={"type": "json_object"},
        )
        result = resp.choices[0].message.content or '{"score": 0.0, "reason": "no response"}'
        parsed = json.loads(result)
        score_value = parsed.get("score", 0.0)
        elapsed = (time.time() - start) * 1000
        usage = resp.usage
        log.info("LLM score computed", extra={
            "score": f"{score_value:.4f}", "duration_ms": f"{elapsed:.1f}",
            "prompt_tokens": usage.prompt_tokens if usage else 0,
            "completion_tokens": usage.completion_tokens if usage else 0})
        return {"score": score_value, "summary": parsed.get("reason", "")}
    except Exception as e:
        elapsed = (time.time() - start) * 1000
        log.error("LLM scoring failed", extra={
            "error": str(e), "duration_ms": f"{elapsed:.1f}"})
        raise HTTPException(status_code=502, detail=f"LLM scoring failed: {e}")

