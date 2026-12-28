# ADR-0001: Modular monolith with clean architecture

- **Status:** Accepted
- **Date:** 2026-12-28

## Context

Firstlight has five areas: teams, knowledge, assistant, alerts and actions. One person builds and runs it, and anyone should be able to start it from a clone.

## Decision

- One application with one module per area. Each module has its own schema, `DbContext` and migrations.
- Modules call each other only through `Contracts` projects.
- Each module is one project with `Domain`, `Application` and `Infrastructure` folders. A test checks the direction of the dependencies.
- A module is added when a feature needs it. Empty modules are not created in advance.

## Consequences

- One process to start, debug and deploy, and calls between modules do not cross a network.
- A module can move to its own service later, because it already talks only through contracts.
- All modules scale and fail together. This is acceptable for a demo with few users.
- Layer mistakes inside a module are found by a test, not by the compiler.

## Alternatives

- **Microservices:** more deployments and network failures, with no team or scaling need to justify them.
- **One project per layer in each module:** the compiler would check the layers, but five modules would need about fifteen projects.
