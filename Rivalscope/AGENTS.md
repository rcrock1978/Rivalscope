# Rivalscope

This is a **Spec Kit** (speckit v0.11.6) project scaffolding. No application source code exists yet.

## Workflow

Core sequence (with review gates between steps):
`speckit.specify` → `speckit.plan` → `speckit.tasks` → `speckit.implement`

Supporting commands:
`speckit.constitution` · `speckit.clarify` · `speckit.analyze` · `speckit.checklist` · `speckit.converge` · `speckit.taskstoissues`

## Project layout

- `specs/<NNN>-<feature-name>/` — feature artifacts (spec.md, plan.md, tasks.md, checklists/, contracts/, data-model.md, research.md, quickstart.md)
- `.specify/templates/` — template files for spec, plan, tasks, checklist, constitution
- `.specify/scripts/bash/` — setup/check scripts called by the speckit commands
- `.specify/memory/constitution.md` — project constitution (template, not yet filled)
- `.opencode/commands/` — speckit command definitions

## Managed section

Content between `<!-- SPECKIT START -->` and `<!-- SPECKIT END -->` is auto-managed by the `agent-context` extension — it is updated automatically during `speckit.specify` and `speckit.plan`. Edit only outside those markers.

## Constitution

`.specify/memory/constitution.md` — project constitution (v1.0.0, ratified 2026-06-29).
<!-- SPECKIT START -->
For additional context about technologies to be used, project structure,
shell commands, and other important information, read the current plan
at `specs/001-rivalscope-foundation/plan.md`.
<!-- SPECKIT END -->
