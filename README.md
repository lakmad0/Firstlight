# Firstlight

**An AI assistant that helps on-call engineers find the cause of an incident, with evidence.**

> Status: in development. The features below describe the first version. Today the
> project can import runbooks and incidents into the database.

At 2 a.m. an alert says "Payments API is slow". The answer often exists already,
in a runbook or an old incident, but finding it takes time while customers wait.
An ordinary chatbot can invent a cause that sounds right and make things worse.

Firstlight searches the team's runbooks and past incidents, suggests a likely
cause and a next step, and links the sources behind them.

## Principles

1. **Safe.** The model never runs an action. The server checks the rights, and a
   second person approves.
2. **Honest.** Factual answers link to their sources. Without evidence, the
   answer is "I don't know".
3. **Measured.** Search changes are kept or removed based on test results.

## Features

- Chat with follow-up questions, streamed answers and sources
- Hybrid search: vector and keyword search, combined and reranked
- Team isolation: each team can search only its own documents
- Alerts from a demo system with faults that can be triggered on purpose
- One action, restarting a demo service, with approval by a second person
- Published results for search quality, answer quality, response time and cost

## Technology

.NET 10 · PostgreSQL with pgvector · Claude API · local embedding model ·
React and TypeScript · OpenTelemetry · GitHub Actions

## Architecture

A modular monolith with clean architecture inside each module. See the
[architecture document](docs/architecture.md) for diagrams and decisions.

## Run it

You need Docker. Copy `.env.example` to `.env`, choose a password, then:

```
docker compose up --build
```

This creates the database, imports the [sample documents](samples/README.md) and
starts the API. Open http://localhost:8085/health/ready to check it.

To run the tests, you also need the .NET 10 SDK:

```
dotnet test
```

## Data

This is a portfolio project. All companies, people, incidents and documents
are made up. An AI model drafted the sample documents.

## License

[MIT](LICENSE)
