<!--
SYNC IMPACT REPORT
Version change: NEW → v1.0.0
Added sections: Complete constitution initialization
Modified principles: All principles established for first time
Templates requiring updates:
✅ plan-template.md - Constitution Check section aligns with principles, version reference updated
✅ spec-template.md - Requirements align with testability principle
✅ tasks-template.md - TDD workflow matches test-first principle
✅ Command prompts - No agent-specific references found that need removal
Follow-up TODOs: None - all placeholders filled and templates verified
-->

# Joke Machine Constitution

## Core Principles

### I. Specification-First Development
Every feature MUST begin with a clear, testable specification that defines WHAT the feature does and WHY it's needed, without specifying HOW it will be implemented. Specifications must be business-stakeholder readable and mark all ambiguities with [NEEDS CLARIFICATION]. No implementation may begin without an approved specification.

**Rationale**: Clear requirements prevent scope creep, ensure stakeholder alignment, and enable proper testing validation.

### II. Test-Driven Development (NON-NEGOTIABLE)
TDD is mandatory for all code: Tests written → User approved → Tests fail → Then implement. The Red-Green-Refactor cycle must be strictly enforced. All contracts require contract tests before implementation. No feature is complete without passing tests.

**Rationale**: TDD ensures code quality, prevents regression, validates requirements, and creates living documentation.

### III. Template-Driven Workflow
All development phases (specify, plan, tasks, implement) MUST follow their respective template structures. Templates define execution flows, required sections, and validation gates. Deviation from templates requires constitutional amendment.

**Rationale**: Consistent workflow ensures quality, enables automation, and maintains project predictability.

### IV. Constitution Compliance Gates
All plans must pass Constitution Check validation before proceeding to implementation. Any constitutional violations must be documented with justification or the approach must be simplified. Constitution supersedes all other practices.

**Rationale**: Maintains architectural integrity and ensures consistent quality standards across all features.

### V. Technology Agnostic Design
The workflow system must support any programming language, framework, or technology stack. Templates and processes must not assume specific technologies beyond general patterns (library-first, CLI interfaces, testing frameworks).

**Rationale**: Ensures the system remains useful across diverse projects and technology evolution.

## Development Workflow Requirements

The development process MUST follow this sequence:
1. `/specify` command creates feature specification from user description
2. `/plan` command creates implementation plan with Constitution Check
3. `/tasks` command generates executable task list from plan
4. Implementation follows TDD principles with task execution

Each phase has defined inputs, outputs, and validation criteria. No phase may be skipped or reordered without constitutional amendment.

## Quality Standards

### Documentation Requirements
- All specifications must be readable by non-technical stakeholders
- All plans must include technical context and Constitution Check validation
- All tasks must specify exact file paths and parallel execution capabilities
- All agent files must be auto-generated from current project state

### Error Handling Standards
- Commands must provide clear error messages with actionable guidance
- Missing prerequisites must halt execution with specific requirements
- Ambiguous specifications must be flagged before planning begins
- Constitutional violations must be documented and justified

## Governance

This constitution supersedes all other development practices. All feature development must verify compliance with these principles. Changes to workflow templates must maintain alignment with constitutional principles.

### Amendment Process
1. Proposed changes must include impact analysis on all templates
2. Version increments follow semantic versioning (MAJOR.MINOR.PATCH)
3. All dependent templates must be updated for consistency
4. Amendment rationale must be documented in constitution

### Version Control
- MAJOR: Backward incompatible governance or principle changes
- MINOR: New principles or materially expanded guidance
- PATCH: Clarifications, wording improvements, or non-semantic fixes

**Version**: v1.0.0 | **Ratified**: 2025-09-21 | **Last Amended**: 2025-09-21