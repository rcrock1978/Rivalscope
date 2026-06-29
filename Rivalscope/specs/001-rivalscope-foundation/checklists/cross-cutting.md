# Cross-Cutting Requirements Quality Checklist: Rivalscope

**Purpose**: Validate completeness, clarity, consistency, and testability of requirements across all domains
**Created**: 2026-06-29
**Feature**: `specs/001-rivalscope-foundation/spec.md`

## Requirement Completeness

- [x] CHK001 Is "meaningful change" defined with specific criteria that the significance score evaluates? [Clarity, Gap, Spec §FR-004]
- [x] CHK002 Is the significance scoring scale specified (0–1 range, discrete levels, or other)? [Completeness, Gap, Spec §FR-004]
- [x] CHK003 Is the process for what happens when briefing AI summarization fails specified? [Coverage, Gap, Spec §US3]
- [x] CHK004 Is the maximum permitted briefing generation time specified? [Completeness, Gap, Spec §US3]
- [x] CHK005 Are requirements for battlecard section structure and content format specified? [Completeness, Gap, Spec §US5]
- [x] CHK006 Are the exact permissions that differentiate Admin, Editor, and Viewer specified for each operation? [Clarity, Spec §FR-ROLE-001]
- [x] CHK007 Is the source health monitoring failure threshold (how many consecutive failures triggers "Failed") specified? [Completeness, Gap, Spec §Edge Cases]
- [x] CHK008 Is content diff retention (how long before/after content is stored for each ChangeEvent) specified? [Completeness, Gap, Spec §ChangeEvent entity]
- [x] CHK009 Are requirements for concurrent team member access to the same battlecard specified? [Coverage, Gap, Spec §US5]

## Requirement Clarity

- [x] CHK010 Is "configurable intervals" in FR-003 quantified with a minimum and maximum range? [Clarity, Spec §FR-003]
- [x] CHK011 Is "digest vs real-time" in FR-007 quantified with digest frequency options? [Clarity, Spec §FR-007]
- [x] CHK012 Is the "reasonable timeframe" in US5 independent test quantified? [Clarity, Spec §US5]
- [x] CHK013 Is "concise summary" in US3 acceptance scenario 1 quantified (max length, format)? [Clarity, Spec §US3]
- [x] CHK014 Is "within 2 seconds" in US1 acceptance scenario 1 consistent with the p95 architectural budget? [Consistency, Spec §US1]
- [x] CHK015 Is the quiet hours timezone handling specified? [Clarity, Gap, Spec §FR-007]

## Requirement Consistency

- [x] CHK016 Is the mapping between the personas "product marketer or competitive analyst" and the roles Admin/Editor/Viewer specified? [Consistency, Spec §FR-ROLE-001]
- [x] CHK017 Does the "within 2 seconds" confirmation target in US1 acceptance scenario 1 align with the p95 < 200 ms read budget in the constitution? [Consistency, Spec §US1-AS1, Constitution]
- [x] CHK018 Do all user stories consistently refer to the same lifecycle state names (Draft, Active, Paused, Archived)? [Consistency, Spec §US1–US5]
- [x] CHK019 Is the "significance" threshold consistent between FR-004 (filter low-significance) and FR-008 (alert on meaningful)? [Consistency, Spec §FR-004, FR-008]

## Acceptance Criteria Quality

- [x] CHK020 Can "clear success/failure feedback" in US1 independent test be objectively verified? [Measurability, Spec §US1]
- [x] CHK021 Is "90% of alerts rated as relevant" in SC-003 measurable without ambiguity about the measurement period or method? [Measurability, Spec §SC-003]
- [x] CHK022 Is "business hours" in SC-007 defined with specific hours and timezone? [Clarity, Spec §SC-007]
- [x] CHK023 Can the US3 acceptance scenario 2 (alert sent within 5 minutes) be objectively tested without knowing the internal monitoring schedule? [Measurability, Spec §US3-AS2]

## Scenario Coverage

- [x] CHK024 Is the scenario where the AI service is unavailable (briefing generation fails or times out) addressed in requirements? [Coverage, Gap, Spec §US3]
- [x] CHK025 Are requirements specified for what happens when a user is deactivated or removed from the team? [Coverage, Gap, Spec §Edge Cases]
- [x] CHK026 Is the scenario where a Slack webhook URL is invalid or revoked addressed? [Coverage, Gap, Spec §FR-007]
- [x] CHK027 Are requirements defined for how existing alerts are handled when a competitor is paused vs archived? [Coverage, Gap, Spec §Edge Cases]

## Edge Case Coverage

- [x] CHK028 Is the maximum number of sources per competitor enforced in requirements? [Edge Case, Spec §Assumptions]
- [x] CHK029 Is the scenario where a source URL changes and the old content cannot be diffed addressed? [Edge Case, Gap, Spec §Edge Cases]
- [x] CHK030 Is handling of binary content sources (PDF, images — non-text) specified? [Edge Case, Gap, Spec §Assumptions]
- [x] CHK031 Is the scenario where two admins simultaneously attempt to revert a battlecard to different versions addressed? [Edge Case, Gap, Spec §US5]
- [x] CHK032 Are requirements specified for source types that exceed maximum content size? [Edge Case, Gap, Spec §Assumptions]

## Non-Functional Requirements

- [x] CHK033 Is the minimum and maximum monitoring interval (FR-003 "configurable") specified with concrete values? [NFR, Spec §FR-003]
- [x] CHK034 Is the significance scoring latency budget specified (acceptable time from detection to score)? [NFR, Gap, Spec §FR-004]
- [x] CHK035 Are per-tenant API rate limits specified? [NFR, Gap, Spec §FR-012]
- [x] CHK036 Is the disaster recovery / data backup requirement specified? [NFR, Gap, Spec §SC-007]

## Dependencies & Assumptions

- [x] CHK037 Is the assumed availability of the SSO/OIDC identity provider factored into the SC-007 uptime target? [Assumption, Spec §SC-007]
- [x] CHK038 Is the 12-month data retention assumption validated against actual regulatory or business requirements? [Assumption, Spec §Assumptions]
- [x] CHK039 Are the failure modes for "Social API access depends on platform availability" documented? [Dependency, Gap, Spec §Assumptions]

## Notes

- Items marked [Gap] identify missing requirements that should be addressed before implementation
- Cross-reference with the data model in data-model.md and contracts/ for entity and API consistency
