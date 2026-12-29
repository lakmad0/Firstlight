# ADR-0003: Login and team isolation

- **Status:** Accepted
- **Date:** 2026-12-28

## Context

Each team may see only its own documents. Search, chat and alerts will all read team data, so one forgotten filter would show one team the incidents of another.

## Decision

**The token says who, the database says what.** The API accepts signed tokens (JWT) with the user and the chosen team. Membership and role are read from the database on each request, so removing someone works at once, and one person can have a different role in each team.

**Closed by default.** Every endpoint needs a member of a team, unless it is opened on purpose. Only the health checks are open.

**Two filters.** An EF Core query filter adds the team to each query. PostgreSQL Row-Level Security applies the same rule again inside the database, so raw SQL or a forgotten filter also returns only the team's own rows.

**Two database accounts.** The owner account creates tables and imports documents. The API uses `firstlight_api`, which can only read.

**Local tokens.** The command `create-token` works only in Development. Outside Development the API accepts only RS256 tokens and does not start without a login server.

## Consequences

- Each request costs one more small query.
- PostgreSQL does not apply Row-Level Security to superusers or to the owner of a table. Import needs this, but an API that runs with the owner account has only the first filter left.
- The team is stored in the connection setting `firstlight.team`. Npgsql clears it when a connection returns to the pool, and a test checks this.
- The API account can change that setting itself. Row-Level Security therefore protects against mistakes, not against an attacker who can run any SQL. Parameters in every query stay necessary.
- A document of another team gives 404, the same as a document that does not exist.

## Alternatives

- **Role in the token:** saves the query, but a removed member keeps access until the token expires.
- **One database per team:** stronger separation, but each new team would need its own database and migrations.
