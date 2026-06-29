import json
import logging
import logging.handlers
import os
from datetime import datetime
from pathlib import Path

from pythonjsonlogger import jsonlogger

LOG_DIR = Path(os.getenv("LOG_DIR", "/var/log/rivalscope"))
LOG_DIR.mkdir(parents=True, exist_ok=True)

DATE = datetime.utcnow().strftime("%Y-%m-%d")


class OperationFileHandler(logging.Handler):
    """Writes JSON log records to per-operation-type daily files."""

    def __init__(self, operation: str, level=logging.DEBUG):
        super().__init__(level)
        self.operation = operation
        self._file = None
        self._date = None

    def _get_file(self) -> Path:
        today = datetime.utcnow().strftime("%Y-%m-%d")
        if today != self._date or self._file is None:
            self._date = today
            path = LOG_DIR / f"{self.operation}-{today}.jsonl"
            self._file = path
        return self._file

    def emit(self, record: logging.LogRecord):
        try:
            path = self._get_file()
            formatted = self.format(record)
            with open(path, "a") as f:
                f.write(formatted + "\n")
        except Exception:
            self.handleError(record)


def setup_logging():
    """Configure per-day per-operation JSON log files plus console output."""

    base_formatter = jsonlogger.JsonFormatter(
        fmt="%(asctime)s %(name)s %(levelname)s %(message)s %(operation)s %(entity)s %(correlation_id)s %(duration_ms)s %(status_code)s %(request_path)s",
        timestamp=True,
    )

    loggers = {
        "ai-service": logging.getLogger("rivalscope"),
        "create": logging.getLogger("rivalscope.create"),
        "read": logging.getLogger("rivalscope.read"),
        "update": logging.getLogger("rivalscope.update"),
        "delete": logging.getLogger("rivalscope.delete"),
    }

    for name, logger in loggers.items():
        logger.setLevel(logging.DEBUG)
        logger.handlers.clear()
        logger.propagate = False

        handler = OperationFileHandler(name)
        handler.setFormatter(base_formatter)
        handler.setLevel(logging.DEBUG)
        logger.addHandler(handler)

    root = logging.getLogger("rivalscope")
    console = logging.StreamHandler()
    console.setFormatter(base_formatter)
    console.setLevel(logging.INFO)
    root.addHandler(console)

    return root


def get_logger(operation: str, entity: str, correlation_id: str = ""):
    """Get a structured logger pre-tagged with operation and entity metadata."""

    logger = logging.getLogger(f"rivalscope.{operation}")
    logger = logging.LoggerAdapter(logger, {
        "operation": operation,
        "entity": entity,
        "correlation_id": correlation_id or "",
        "duration_ms": "",
        "status_code": "",
        "request_path": "",
    })
    return logger
