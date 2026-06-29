#!/usr/bin/env python3
"""Generate Rivalscope PowerPoint presentation."""

from pptx import Presentation
from pptx.util import Inches, Pt, Emu
from pptx.dml.color import RGBColor
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR
from pptx.enum.shapes import MSO_SHAPE
import copy

# ── Colours ─────────────────────────────────────────────────────────
NAVY       = RGBColor(0x0B, 0x1D, 0x3A)   # slide backgrounds
LIGHT_NAVY = RGBColor(0x11, 0x2B, 0x54)
ACCENT     = RGBColor(0x3B, 0x82, 0xF6)   # blue accent
TEAL       = RGBColor(0x06, 0xD6, 0xA0)   # accent green
WHITE      = RGBColor(0xFF, 0xFF, 0xFF)
LIGHT_GRAY = RGBColor(0xCC, 0xD1, 0xDA)
DARK_TEXT   = RGBColor(0x1E, 0x29, 0x3B)
CARD_BG    = RGBColor(0x16, 0x2A, 0x4A)
MED_BLUE   = RGBColor(0x4A, 0x8F, 0xF7)
ORANGE     = RGBColor(0xF5, 0xA6, 0x23)

SLIDE_W = Inches(13.333)
SLIDE_H = Inches(7.5)

prs = Presentation()
prs.slide_width = SLIDE_W
prs.slide_height = SLIDE_H

# blank layout
blank_layout = prs.slide_layouts[6]  # blank


# ── Helpers ──────────────────────────────────────────────────────────

def add_bg(slide, color=NAVY):
    bg = slide.background
    fill = bg.fill
    fill.solid()
    fill.fore_color.rgb = color


def add_rect(slide, left, top, width, height, fill_color=CARD_BG, line_color=None):
    shape = slide.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, left, top, width, height)
    shape.fill.solid()
    shape.fill.fore_color.rgb = fill_color
    if line_color:
        shape.line.color.rgb = line_color
        shape.line.width = Pt(1)
    else:
        shape.line.fill.background()
    return shape


def add_textbox(slide, left, top, width, height, text="", font_size=14,
                color=WHITE, bold=False, alignment=PP_ALIGN.LEFT,
                font_name="Calibri", line_spacing=1.15):
    txBox = slide.shapes.add_textbox(left, top, width, height)
    tf = txBox.text_frame
    tf.word_wrap = True
    p = tf.paragraphs[0]
    p.text = text
    p.font.size = Pt(font_size)
    p.font.color.rgb = color
    p.font.bold = bold
    p.font.name = font_name
    p.alignment = alignment
    p.space_after = Pt(0)
    p.space_before = Pt(0)
    if line_spacing != 1.0:
        p.line_spacing = Pt(font_size * line_spacing)
    return txBox


def add_multiline_textbox(slide, left, top, width, height, lines,
                          font_size=14, color=WHITE, bold=False,
                          alignment=PP_ALIGN.LEFT, font_name="Calibri",
                          line_spacing=1.3, bullet=False):
    txBox = slide.shapes.add_textbox(left, top, width, height)
    tf = txBox.text_frame
    tf.word_wrap = True
    for i, (line, line_bold, fsize, clr) in enumerate(lines):
        if i == 0:
            p = tf.paragraphs[0]
        else:
            p = tf.add_paragraph()
        p.text = line
        p.font.size = Pt(fsize)
        p.font.color.rgb = clr
        p.font.bold = line_bold
        p.font.name = font_name
        p.alignment = alignment
        p.space_after = Pt(4)
        p.space_before = Pt(0)
        if line_spacing:
            p.line_spacing = Pt(fsize * line_spacing)
    return txBox


def add_slide_title(slide, title_text, subtitle_text=None):
    add_rect(slide, Inches(0), Inches(0), SLIDE_W, Inches(1.2), fill_color=LIGHT_NAVY)
    add_textbox(slide, Inches(0.7), Inches(0.2), Inches(11), Inches(0.7),
                text=title_text, font_size=30, color=WHITE, bold=True)
    if subtitle_text:
        add_textbox(slide, Inches(0.7), Inches(0.75), Inches(11), Inches(0.4),
                    text=subtitle_text, font_size=14, color=ACCENT, bold=False)


def add_accent_line(slide, left, top, width):
    line = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, left, top, width, Pt(3))
    line.fill.solid()
    line.fill.fore_color.rgb = ACCENT
    line.line.fill.background()
    return line


def make_content_slide(slide, title, subtitle=None):
    add_bg(slide, NAVY)
    # top bar
    add_rect(slide, Inches(0), Inches(0), SLIDE_W, Inches(1.15), fill_color=LIGHT_NAVY)
    add_textbox(slide, Inches(0.7), Inches(0.15), Inches(11), Inches(0.65),
                text=title, font_size=28, color=WHITE, bold=True)
    if subtitle:
        add_textbox(slide, Inches(0.7), Inches(0.7), Inches(11), Inches(0.4),
                    text=subtitle, font_size=13, color=MED_BLUE, bold=False)
    add_accent_line(slide, Inches(0.7), Inches(1.1), Inches(3))


# ═══════════════════════════════════════════════════════════════════
# SLIDE 1 — TITLE
# ═══════════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(blank_layout)
add_bg(slide, NAVY)

# decorative shapes
for i in range(6):
    r = slide.shapes.add_shape(MSO_SHAPE.OVAL,
                               Inches(11 + i * 0.5), Inches(0.5 + i * 1.1),
                               Inches(3), Inches(3))
    r.fill.solid()
    r.fill.fore_color.rgb = RGBColor(0x0D, 0x23, 0x48)
    r.line.fill.background()

add_textbox(slide, Inches(1), Inches(1.6), Inches(10), Inches(1.2),
            text="Rivalscope", font_size=54, color=WHITE, bold=True)

add_textbox(slide, Inches(1), Inches(2.8), Inches(10), Inches(0.6),
            text="Competitive Intelligence \u00b7 Automated",
            font_size=22, color=ACCENT, bold=False)

# tagline
add_textbox(slide, Inches(1), Inches(3.8), Inches(9), Inches(0.8),
            text="Monitor competitors automatically. Detect meaningful changes.\nScore with AI. Get alerted instantly.",
            font_size=16, color=LIGHT_GRAY, bold=False, line_spacing=1.4)

# divider line
add_accent_line(slide, Inches(1), Inches(5.0), Inches(4))

# bottom
add_textbox(slide, Inches(1), Inches(5.3), Inches(10), Inches(0.5),
            text="Built with .NET 10 \u00b7 Blazor \u00b7 PostgreSQL \u00b7 OpenAI \u00b7 Docker",
            font_size=14, color=LIGHT_GRAY, bold=False)

# ═══════════════════════════════════════════════════════════════════
# SLIDE 2 — THE PROBLEM
# ═══════════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(blank_layout)
make_content_slide(slide, "Competitive Intelligence Is Broken")

problems = [
    ("Manual Checking", "Teams manually visit competitor websites hoping to spot changes \u2014 inconsistent, easy to miss"),
    ("Stale Data", "Spreadsheets go out of date within days. Pricing changes go unnoticed, deals are lost"),
    ("No Signal, All Noise", "Generic tools drown you in CSS-tweak alerts while missing real strategic moves"),
    ("5\u201310 Hours Per Week", "Wasted on manual tracking instead of strategy"),
]

for i, (title, desc) in enumerate(problems):
    col = i % 2
    row = i // 2
    left = Inches(0.7 + col * 6.2)
    top = Inches(1.6 + row * 2.6)
    w = Inches(5.8)
    h = Inches(2.2)
    shape = add_rect(slide, left, top, w, h, fill_color=CARD_BG)
    add_textbox(slide, left + Inches(0.35), top + Inches(0.25), w - Inches(0.7), Inches(0.5),
                text=title, font_size=20, color=TEAL, bold=True)
    add_textbox(slide, left + Inches(0.35), top + Inches(0.85), w - Inches(0.7), Inches(1.0),
                text=desc, font_size=13, color=LIGHT_GRAY, bold=False, line_spacing=1.35)

# ═══════════════════════════════════════════════════════════════════
# SLIDE 3 — THE SOLUTION
# ═══════════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(blank_layout)
make_content_slide(slide, "What Rivalscope Does",
                   "Monitor \u2192 Detect \u2192 Score \u2192 Alert \u2192 Brief \u2192 Battlecard")

flow_items = ["Monitor", "Detect", "Score", "Alert", "Brief", "Battlecard"]
flow_colors = [ACCENT, MED_BLUE, TEAL, ORANGE, MED_BLUE, ACCENT]
start_x = Inches(0.5)
box_w = Inches(1.85)
box_h = Inches(0.8)
gap = Inches(0.25)
y_flow = Inches(1.7)

for idx, (label, clr) in enumerate(zip(flow_items, flow_colors)):
    left = start_x + idx * (box_w + gap)
    shape = add_rect(slide, left, y_flow, box_w, box_h, fill_color=clr)
    shape.text_frame.paragraphs[0].text = label
    shape.text_frame.paragraphs[0].font.size = Pt(15)
    shape.text_frame.paragraphs[0].font.color.rgb = WHITE
    shape.text_frame.paragraphs[0].font.bold = True
    shape.text_frame.paragraphs[0].font.name = "Calibri"
    shape.text_frame.paragraphs[0].alignment = PP_ALIGN.CENTER
    shape.text_frame.word_wrap = False
    # vertical centre
    shape.text_frame.paragraphs[0].space_before = Pt(0)
    shape.text_frame.paragraphs[0].space_after = Pt(0)
    # arrow between boxes
    if idx < len(flow_items) - 1:
        arr = slide.shapes.add_shape(MSO_SHAPE.RIGHT_ARROW,
                                     left + box_w + Pt(2), y_flow + Inches(0.25),
                                     gap - Pt(4), Inches(0.3))
        arr.fill.solid()
        arr.fill.fore_color.rgb = ACCENT
        arr.line.fill.background()

# stat boxes
stats = [
    ("15min", "Detection Cycle"),
    ("5min", "Alert SLA"),
    ("0.0\u20131.0", "Scoring"),
    ("3", "User Roles"),
]
for i, (val, label) in enumerate(stats):
    left = Inches(0.7 + i * 3.2)
    top = Inches(3.2)
    w = Inches(2.8)
    h = Inches(1.8)
    shape = add_rect(slide, left, top, w, h, fill_color=CARD_BG, line_color=ACCENT)
    add_textbox(slide, left, top + Inches(0.25), w, Inches(0.7),
                text=val, font_size=36, color=TEAL, bold=True, alignment=PP_ALIGN.CENTER)
    add_textbox(slide, left, top + Inches(1.0), w, Inches(0.5),
                text=label, font_size=13, color=LIGHT_GRAY, alignment=PP_ALIGN.CENTER)

# ═══════════════════════════════════════════════════════════════════
# SLIDE 4 — USER STORIES
# ═══════════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(blank_layout)
make_content_slide(slide, "Five User Stories \u2014 One Platform")

stories = [
    ("1. Register & Manage Sources (P1)",
     "Add competitors with web pages, RSS, social profiles. Update, pause, resume, archive."),
    ("2. Detect & Score Changes (P1)",
     "Background fetch every 15min. SHA-256 hash. AI significance scoring."),
    ("3. Briefings & Alerts (P2)",
     "AI-generated summaries. Slack/email alerts. Per-user quiet hours."),
    ("4. Pricing & Feature History (P2)",
     "Chronological timeline. Before/after comparison. Filter by date."),
    ("5. Auto-Update Battlecards (P3)",
     "Living documents. Versioned. One-click revert."),
]

# vertical timeline
line = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE,
                               Inches(1.0), Inches(1.4), Pt(3), Inches(5.5))
line.fill.solid()
line.fill.fore_color.rgb = ACCENT
line.line.fill.background()

for i, (title, desc) in enumerate(stories):
    y = Inches(1.45 + i * 1.15)
    # dot
    dot = slide.shapes.add_shape(MSO_SHAPE.OVAL, Inches(0.82), y + Inches(0.05),
                                  Inches(0.4), Inches(0.4))
    dot.fill.solid()
    dot.fill.fore_color.rgb = TEAL
    dot.line.fill.background()
    # title
    add_textbox(slide, Inches(1.7), y - Inches(0.05), Inches(10), Inches(0.4),
                text=title, font_size=17, color=WHITE, bold=True)
    # desc
    add_textbox(slide, Inches(1.7), y + Inches(0.35), Inches(10), Inches(0.6),
                text=desc, font_size=12, color=LIGHT_GRAY, line_spacing=1.3)

# ═══════════════════════════════════════════════════════════════════
# SLIDE 5 — ARCHITECTURE
# ═══════════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(blank_layout)
make_content_slide(slide, "Clean Architecture \u00b7 CQRS \u00b7 Event-Driven")

layers = [
    ("Domain", "Entities, value objects, Result<T>, zero external dependencies", ACCENT),
    ("Application", "CQRS via MediatR, commands/queries, pipeline behaviors", MED_BLUE),
    ("Infrastructure", "EF Core + Npgsql, MassTransit, Serilog, Redis, workers", TEAL),
    ("WebApi / UI", "ASP.NET Minimal APIs, Blazor WASM, JWT auth, rate limiting", ORANGE),
]

y_start = Inches(1.5)
for i, (layer_name, desc, clr) in enumerate(layers):
    y = y_start + i * Inches(1.25)
    shape = add_rect(slide, Inches(0.7), y, Inches(11.8), Inches(1.05), fill_color=CARD_BG, line_color=clr)
    # colour bar on left
    bar = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0.7), y, Inches(0.08), Inches(1.05))
    bar.fill.solid()
    bar.fill.fore_color.rgb = clr
    bar.line.fill.background()
    add_textbox(slide, Inches(1.1), y + Inches(0.08), Inches(3), Inches(0.5),
                text=layer_name, font_size=18, color=clr, bold=True)
    add_textbox(slide, Inches(1.1), y + Inches(0.5), Inches(10), Inches(0.5),
                text=desc, font_size=12, color=LIGHT_GRAY, line_spacing=1.25)

add_textbox(slide, Inches(0.7), Inches(6.5), Inches(11), Inches(0.4),
            text="PostgreSQL \u2190 Redis \u2190 Azure Service Bus \u2190 Python AI Service (FastAPI + OpenAI)",
            font_size=12, color=ACCENT, alignment=PP_ALIGN.CENTER)

# ═══════════════════════════════════════════════════════════════════
# SLIDE 6 — DATA FLOW
# ═══════════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(blank_layout)
make_content_slide(slide, "From Monitoring to Alert \u2014 In 3 Steps")

steps = [
    ("Step 1: Source Monitoring",
     "MonitoringWorker fetches URLs, hashes content, compares with last hash, sends ScoreChangeCommand"),
    ("Step 2: Alert Delivery",
     "ChangeDetectedConsumer looks up configs, filters by threshold, sends Slack/Email"),
    ("Step 3: Briefing Generation",
     "User requests briefing, handler queries changes, calls AI service for summary"),
]

for i, (title, desc) in enumerate(steps):
    left = Inches(0.5 + i * 4.2)
    top = Inches(1.6)
    w = Inches(3.8)
    h = Inches(2.4)
    shape = add_rect(slide, left, top, w, h, fill_color=CARD_BG, line_color=ACCENT)
    add_textbox(slide, left + Inches(0.25), top + Inches(0.2), w - Inches(0.5), Inches(0.5),
                text=title, font_size=18, color=TEAL, bold=True)
    add_textbox(slide, left + Inches(0.25), top + Inches(0.8), w - Inches(0.5), Inches(1.3),
                text=desc, font_size=13, color=LIGHT_GRAY, line_spacing=1.35)
    if i < len(steps) - 1:
        arr = slide.shapes.add_shape(MSO_SHAPE.RIGHT_ARROW,
                                     left + w + Inches(0.05), top + Inches(0.9),
                                     Inches(0.3), Inches(0.4))
        arr.fill.solid()
        arr.fill.fore_color.rgb = ACCENT
        arr.line.fill.background()

# ═══════════════════════════════════════════════════════════════════
# SLIDE 7 — TECH STACK
# ═══════════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(blank_layout)
make_content_slide(slide, "Modern Stack, Production-Ready")

categories = [
    ("Backend", ".NET 10, ASP.NET Minimal APIs, MediatR, EF Core", ACCENT),
    ("Frontend", "Blazor WebAssembly, PWA, Scalar API docs", MED_BLUE),
    ("AI", "Python 3.12, FastAPI, OpenAI GPT-4o-mini, Qdrant", TEAL),
    ("Storage", "PostgreSQL 16, Redis 7, EF Core migrations", ORANGE),
    ("DevOps", "Docker, docker-compose, GitHub Actions, multi-stage builds", ACCENT),
    ("Security", "JWT + OIDC, 3-role RBAC, multi-tenant isolation, audit trail", MED_BLUE),
]

for i, (title, desc, clr) in enumerate(categories):
    col = i % 3
    row = i // 3
    left = Inches(0.5 + col * 4.2)
    top = Inches(1.5 + row * 2.7)
    w = Inches(3.8)
    h = Inches(2.3)
    shape = add_rect(slide, left, top, w, h, fill_color=CARD_BG, line_color=clr)
    add_textbox(slide, left + Inches(0.3), top + Inches(0.2), w - Inches(0.6), Inches(0.5),
                text=title, font_size=20, color=clr, bold=True)
    add_textbox(slide, left + Inches(0.3), top + Inches(0.8), w - Inches(0.6), Inches(1.2),
                text=desc, font_size=12, color=LIGHT_GRAY, line_spacing=1.4)

# ═══════════════════════════════════════════════════════════════════
# SLIDE 8 — API REFERENCE
# ═══════════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(blank_layout)
make_content_slide(slide, "RESTful API \u00b7 JSON Everywhere")

# left column
add_rect(slide, Inches(0.5), Inches(1.4), Inches(5.8), Inches(5.0), fill_color=CARD_BG, line_color=ACCENT)
add_textbox(slide, Inches(0.8), Inches(1.55), Inches(5.2), Inches(0.5),
            text="Source Registry", font_size=20, color=TEAL, bold=True)
left_endpoints = [
    "POST   /api/competitors          Register competitor",
    "GET    /api/competitors          List all competitors",
    "PUT    /api/competitors/{id}     Update competitor",
    "DELETE /api/competitors/{id}     Remove competitor",
    "POST   /api/sources              Add source (web/RSS/social)",
    "POST   /api/sources/{id}/pause   Pause monitoring",
    "POST   /api/sources/{id}/resume  Resume monitoring",
    "GET    /api/sources              List sources",
]
lines = [(ep, False, 11, LIGHT_GRAY) for ep in left_endpoints]
add_multiline_textbox(slide, Inches(0.8), Inches(2.2), Inches(5.2), Inches(4.0),
                      lines=lines, font_size=11, color=LIGHT_GRAY, line_spacing=1.4)

# right column
add_rect(slide, Inches(6.8), Inches(1.4), Inches(6.0), Inches(5.0), fill_color=CARD_BG, line_color=ACCENT)
add_textbox(slide, Inches(7.1), Inches(1.55), Inches(5.4), Inches(0.5),
            text="Intelligence", font_size=20, color=TEAL, bold=True)
right_endpoints = [
    "GET    /api/changes               List detected changes",
    "GET    /api/changes/{id}          Get change detail",
    "POST   /api/changes/{id}/feedback Submit feedback",
    "GET    /api/pricing-history       Competitor pricing history",
    "GET    /api/feature-history       Feature timeline",
    "POST   /api/briefings             Generate AI briefing",
    "POST   /api/battlecards           Generate/update battlecard",
    "GET    /api/alerts                Alert history",
]
lines2 = [(ep, False, 11, LIGHT_GRAY) for ep in right_endpoints]
add_multiline_textbox(slide, Inches(7.1), Inches(2.2), Inches(5.4), Inches(4.0),
                      lines=lines2, font_size=11, color=LIGHT_GRAY, line_spacing=1.4)

# bottom note
add_textbox(slide, Inches(0.5), Inches(6.6), Inches(12), Inches(0.4),
            text="23 endpoints \u2014 Full reference at /scalar when running",
            font_size=13, color=ACCENT, alignment=PP_ALIGN.CENTER)

# ═══════════════════════════════════════════════════════════════════
# SLIDE 9 — SECURITY & COMPLIANCE
# ═══════════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(blank_layout)
make_content_slide(slide, "Enterprise-Ready from Day One")

sec_items = [
    ("Multi-Tenant Isolation",
     "EF Core query interceptor auto-filters by TeamId", ACCENT),
    ("Role-Based Access",
     "Admin/Editor/Viewer enforced at API layer, 403 for violations", MED_BLUE),
    ("Audit Trail",
     "Every state change logged automatically with before/after values", TEAL),
    ("AI Guardrails",
     "Prompt-injection detection, PII redaction, rate limiting", ORANGE),
]

for i, (title, desc, clr) in enumerate(sec_items):
    left = Inches(0.5 + i * 3.2)
    top = Inches(1.6)
    w = Inches(2.9)
    h = Inches(2.8)
    shape = add_rect(slide, left, top, w, h, fill_color=CARD_BG, line_color=clr)
    # icon-ish bar
    add_textbox(slide, left + Inches(0.25), top + Inches(0.2), w - Inches(0.5), Inches(0.5),
                text=title, font_size=16, color=clr, bold=True)
    add_textbox(slide, left + Inches(0.25), top + Inches(0.9), w - Inches(0.5), Inches(1.5),
                text=desc, font_size=12, color=LIGHT_GRAY, line_spacing=1.35)

# ═══════════════════════════════════════════════════════════════════
# SLIDE 10 — OBSERVABILITY
# ═══════════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(blank_layout)
make_content_slide(slide, "Comprehensive JSON Logging")

# left box
add_rect(slide, Inches(0.5), Inches(1.4), Inches(5.8), Inches(4.0), fill_color=CARD_BG, line_color=ACCENT)
add_textbox(slide, Inches(0.8), Inches(1.55), Inches(5.2), Inches(0.5),
            text="Per-Function Log Files", font_size=20, color=TEAL, bold=True)
log_files = [
    "create-.json     \u2014 All CREATE operations",
    "read-.json       \u2014 All READ queries (opt-in)",
    "update-.json     \u2014 All UPDATE operations",
    "delete-.json     \u2014 All DELETE operations",
    "audit-.json      \u2014 Before/after audit trail",
    "",
    "Rotated daily \u00b7 90-day retention",
]
lines_lf = [(lf, False, 12, LIGHT_GRAY) for lf in log_files]
add_multiline_textbox(slide, Inches(0.8), Inches(2.2), Inches(5.2), Inches(3.0),
                      lines=lines_lf, font_size=12, color=LIGHT_GRAY, line_spacing=1.3)

# right box — JSON sample
add_rect(slide, Inches(6.8), Inches(1.4), Inches(6.0), Inches(4.0), fill_color=RGBColor(0x0E, 0x1E, 0x3A), line_color=TEAL)
add_textbox(slide, Inches(7.1), Inches(1.55), Inches(5.4), Inches(0.5),
            text="Structured JSON", font_size=20, color=TEAL, bold=True)

json_sample = (
    '{\n'
    '  "@t": "2026-06-29T14:30:00Z",\n'
    '  "@mt": "Change scored {ChangeType}",\n'
    '  "OperationType": "ScoreChange",\n'
    '  "EntityType": "CompetitorSource",\n'
    '  "EntityId": "src_abc123",\n'
    '  "CorrelationId": "corr_xyz789",\n'
    '  "ChangeType": "pricing_update",\n'
    '  "SignificanceScore": 0.87,\n'
    '  "UserId": "usr_42",\n'
    '  "TeamId": "team_7"\n'
    '}'
)
add_textbox(slide, Inches(7.1), Inches(2.2), Inches(5.4), Inches(3.0),
            text=json_sample, font_size=10, color=TEAL, bold=False,
            line_spacing=1.3)

# ═══════════════════════════════════════════════════════════════════
# SLIDE 11 — QUICK START
# ═══════════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(blank_layout)
make_content_slide(slide, "Up and Running in 5 Minutes")

# left — code block
add_rect(slide, Inches(0.5), Inches(1.4), Inches(6.0), Inches(4.8), fill_color=RGBColor(0x0A, 0x18, 0x30), line_color=ACCENT)
add_textbox(slide, Inches(0.8), Inches(1.55), Inches(5.4), Inches(0.4),
            text="Infrastructure", font_size=14, color=ACCENT, bold=True)

code_lines = [
    ("docker compose up -d postgres redis qdrant", False, 12, TEAL),
    ("cd scripts && bash migrate.sh", False, 12, TEAL),
    ("", False, 8, WHITE),
    ("cd src/Rivalscope.WebApi && dotnet run", False, 12, TEAL),
]
add_multiline_textbox(slide, Inches(0.8), Inches(2.1), Inches(5.4), Inches(2.0),
                      lines=code_lines, font_size=12, color=TEAL, line_spacing=1.4)

add_textbox(slide, Inches(0.8), Inches(3.8), Inches(5.4), Inches(0.4),
            text="Full Stack (one command):", font_size=14, color=ACCENT, bold=True)
add_textbox(slide, Inches(0.8), Inches(4.2), Inches(5.4), Inches(0.5),
            text="OPENAI_API_KEY=$KEY docker compose up",
            font_size=12, color=TEAL)

# right panel
add_rect(slide, Inches(6.8), Inches(1.4), Inches(6.0), Inches(4.8), fill_color=CARD_BG, line_color=ACCENT)
add_textbox(slide, Inches(7.1), Inches(1.55), Inches(5.4), Inches(0.4),
            text="Access URLs & Prerequisites", font_size=16, color=TEAL, bold=True)

right_info = [
    ("URLs:", True, 14, WHITE),
    ("API      http://localhost:5000", False, 12, LIGHT_GRAY),
    ("API Docs http://localhost:5000/scalar", False, 12, LIGHT_GRAY),
    ("UI       http://localhost:5080", False, 12, LIGHT_GRAY),
    ("AI       http://localhost:8000", False, 12, LIGHT_GRAY),
    ("", False, 8, WHITE),
    ("Prerequisites:", True, 14, WHITE),
    ("\u2022 .NET 10 SDK", False, 12, LIGHT_GRAY),
    ("\u2022 Python 3.12", False, 12, LIGHT_GRAY),
    ("\u2022 Docker / OrbStack", False, 12, LIGHT_GRAY),
]
add_multiline_textbox(slide, Inches(7.1), Inches(2.1), Inches(5.4), Inches(3.8),
                      lines=right_info, font_size=12, color=LIGHT_GRAY, line_spacing=1.25)

# ═══════════════════════════════════════════════════════════════════
# SLIDE 12 — CLOSING
# ═══════════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(blank_layout)
add_bg(slide, NAVY)

for i in range(4):
    r = slide.shapes.add_shape(MSO_SHAPE.OVAL,
                                Inches(0 - i * 1.5), Inches(5 + i * 0.8),
                                Inches(4), Inches(4))
    r.fill.solid()
    r.fill.fore_color.rgb = RGBColor(0x0D, 0x23, 0x48)
    r.line.fill.background()

add_textbox(slide, Inches(1), Inches(1.5), Inches(11), Inches(1.0),
            text="Never Miss a Competitive Move Again",
            font_size=38, color=WHITE, bold=True, alignment=PP_ALIGN.CENTER)

add_textbox(slide, Inches(1.5), Inches(2.7), Inches(10), Inches(1.2),
            text="Rivalscope turns competitive tracking from a manual chore into an automated intelligence pipeline \u2014 so your team can focus on strategy, not surveillance.",
            font_size=16, color=LIGHT_GRAY, alignment=PP_ALIGN.CENTER, line_spacing=1.4)

add_accent_line(slide, Inches(5.5), Inches(4.2), Inches(2.3))

# stats row
stats = [("~65%", "MVP Complete"), ("23", "API Endpoints"), ("5", "User Stories")]
for i, (val, label) in enumerate(stats):
    left = Inches(1.5 + i * 3.6)
    top = Inches(4.6)
    w = Inches(3.0)
    h = Inches(1.5)
    shape = add_rect(slide, left, top, w, h, fill_color=CARD_BG, line_color=ACCENT)
    add_textbox(slide, left, top + Inches(0.15), w, Inches(0.7),
                text=val, font_size=36, color=TEAL, bold=True, alignment=PP_ALIGN.CENTER)
    add_textbox(slide, left, top + Inches(0.85), w, Inches(0.5),
                text=label, font_size=14, color=LIGHT_GRAY, alignment=PP_ALIGN.CENTER)

add_textbox(slide, Inches(1), Inches(6.5), Inches(11), Inches(0.4),
            text="Open Source \u00b7 Questions? Contributions welcome.",
            font_size=14, color=ACCENT, alignment=PP_ALIGN.CENTER)

# ── Save ────────────────────────────────────────────────────────────
output_path = "/Users/rcrock1978/Documents/PROJECTS/Porfolio_009/Rivalscope/docs/Rivalscope_Presentation.pptx"
prs.save(output_path)
print(f"Presentation saved to:\n{output_path}")
