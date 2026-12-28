# ADR-0002: PostgreSQL with pgvector

- **Status:** Accepted
- **Date:** 2026-12-28

## Context

Search needs vectors for meaning, keywords for exact codes and service names, and a team filter that applies to both.

## Decision

Use PostgreSQL with the pgvector extension for all data, including vectors.

Start with exact vector search, without a vector index. The collection has a few hundred sections, so comparing all of them is fast, and an exact search never misses a match.

## Consequences

- One query can combine vector search, keyword search and the team filter.
- Documents and vectors are saved in the same transaction, so they cannot disagree.
- One free container is enough, locally and in the pipeline.
- With a much larger collection, an approximate index would be needed. Such an index can miss results when a filter is applied, so it would have to be measured first.

## Alternatives

- **A separate vector database:** a second system to run and keep in step, without a benefit at this size.
- **Azure SQL:** also supports vectors, but it is harder to run for someone who only wants to clone and try the project.
