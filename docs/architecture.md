# Architecture

Firstlight is a **modular monolith**: one application to run and deploy, split inside into modules with strict boundaries. Each module uses **clean architecture**.

This document describes the target design. The [status table](#modules) shows what exists today.

## 1. System context

Who uses the system, and what it talks to.

```mermaid
flowchart LR
    Engineer([Engineer on call])
    Approver([Approver])
    Lead([Team lead])
    subgraph Firstlight
        Web[Web app<br/>React]
        Api[API<br/>.NET 10]
        Db[(PostgreSQL<br/>pgvector)]
        Model[Embedding model<br/>runs locally]
    end
    Demo[Demo system<br/>with planned faults]
    Claude[Claude API]

    Engineer --> Web
    Approver --> Web
    Lead --> Web
    Web --> Api
    Api --> Db
    Api --> Model
    Api -->|question and selected text| Claude
    Demo -->|alerts| Api
    Api -->|approved restart| Demo
```

The Claude API is the only external service. It receives the question, the chat history and the few text sections chosen for that question, never the whole document collection.

## 2. Modules

```mermaid
flowchart TB
    Host[Firstlight.Api<br/>host: starts and connects the modules]
    subgraph Modules
        Teams[Teams<br/>users, teams, roles]
        Knowledge[Knowledge<br/>documents and search]
        Assistant[Assistant<br/>chat, answers, sources]
        Alerts[Alerts<br/>incoming alerts]
        Actions[Actions<br/>requests and approvals]
    end
    Host --> Modules
    Assistant -->|search| Knowledge
    Assistant -->|reads alert| Alerts
    Assistant -->|prepares request| Actions
    Knowledge -->|who may see this?| Teams
    Actions -->|who may approve?| Teams
```

| Module | Owns | Schema | Status |
|---|---|---|---|
| Knowledge | Runbooks, past incidents, search | `knowledge` | Import and reading work, search is planned |
| Teams | Users, teams, roles | `teams` | Login and membership work |
| Assistant | Conversations, answers, sources | `assistant` | Planned |
| Alerts | Alerts from the demo system | `alerts` | Planned |
| Actions | Action requests and approvals | `actions` | Planned |

Rules between modules:

- A module may reference only another module's small `Contracts` project, so a forbidden call does not compile.
- A module never reads another module's tables. No foreign key or join crosses a schema.
- A `Contracts` project is created when the first other module needs it, not before. `Teams.Contracts` is the first one: Knowledge uses it to ask for the team of the current user.

## 3. Inside a module

Dependencies point inward. The domain knows nothing about the database or the web.

```mermaid
flowchart LR
    Entry[Module entry point<br/>dependency injection] --> Infrastructure
    Entry --> Api[Api<br/>endpoints and access rules]
    Api --> Application
    Infrastructure[Infrastructure<br/>EF Core, files, Claude] -->|implements ports| Application
    Application[Application<br/>use cases and ports] --> Domain[Domain<br/>rules]
```

| Layer | Example in Knowledge |
|---|---|
| Domain | `Document`: a document can never move to another team |
| Application | `DocumentImporter`, and the ports `IDocumentSource` and `IDocumentRepository` |
| Infrastructure | `MarkdownDocumentSource`, `EfDocumentRepository` |
| Api | `KnowledgeEndpoints` |

`LayerDependencyTests` fails when an inner layer uses an outer one.

## 4. Importing documents

This part works today.

```mermaid
sequenceDiagram
    actor Dev as Developer
    participant Host as Firstlight.Api
    participant Importer as DocumentImporter
    participant Source as MarkdownDocumentSource
    participant Db as PostgreSQL

    Dev->>Host: import-documents samples
    Host->>Importer: Import the folder
    Importer->>Source: Read all files
    Source-->>Importer: Documents, or an error naming the file
    Importer->>Db: Load stored documents
    Importer->>Importer: Compare: added, updated, removed, unchanged
    Importer->>Db: Save everything in one transaction
    Importer-->>Dev: Counts
```

Unchanged documents are left alone. This will matter once every changed document needs new vectors.

## 5. Login and team isolation

This part works today. The team is checked in three places: membership, the query, and the database itself.

```mermaid
sequenceDiagram
    actor E as Engineer
    participant H as Firstlight.Api
    participant T as Teams
    participant K as Knowledge
    participant Db as PostgreSQL

    E->>H: GET /documents with a token
    H->>H: Check signature, issuer, audience and expiry
    H->>T: Is this user a member of this team?
    T->>Db: Read membership and role
    alt Not a member
        H-->>E: 403
    else Member
        H->>K: List the documents
        K->>Db: Set the team on the connection
        K->>Db: Query with the team filter
        Db->>Db: Row-Level Security hides other teams
        Db-->>K: Documents of this team
        K-->>E: Documents
    end
```

See [ADR-0003](adr/0003-login-and-team-isolation.md) for the reasons and the limits.

## 6. Answering a question

Planned for phases 2 and 3.

```mermaid
sequenceDiagram
    actor E as Engineer
    participant A as Assistant
    participant K as Knowledge
    participant Db as PostgreSQL
    participant C as Claude API

    E->>A: What fixed it last time?
    A->>C: Rewrite as a full question
    C-->>A: What fixed the last Payments API slowdown?
    A->>K: Search for this team
    K->>Db: Vector and keyword search, filtered by team
    Db-->>K: Matching sections
    K->>K: Combine and rerank
    K-->>A: Best sections
    alt No section is good enough
        A-->>E: I don't know
    else Sections found
        A->>C: Answer from these sections only, with quotes
        C-->>A: Answer and quotes
        A->>A: Check that each quote exists in its source
        A-->>E: Answer with sources, or I don't know
    end
```

The quote check proves that a source exists and contains the quoted text. It cannot prove that the source supports the conclusion. That is measured separately with test questions.

## 7. Running an action

Planned for phase 4. The model can only prepare a request.

```mermaid
stateDiagram-v2
    [*] --> Requested: engineer confirms the request
    Requested --> Approved: a different person approves
    Requested --> Rejected: approver says no
    Requested --> Expired: nobody answers in time
    Approved --> Running: server checks the rights again
    Running --> Succeeded
    Running --> Failed
    Rejected --> [*]
    Expired --> [*]
    Succeeded --> [*]
    Failed --> [*]
```

## 8. Data model

Sections and vectors arrive with search. The other tables exist today. `DOCUMENT.team` has no foreign key, because it would cross a module boundary.

```mermaid
erDiagram
    USER ||--o{ MEMBERSHIP : has
    TEAM ||--o{ MEMBERSHIP : has
    USER {
        bigint id PK
        varchar subject UK "name in the token"
        varchar display_name
    }
    TEAM {
        varchar name PK "for example payments"
    }
    MEMBERSHIP {
        bigint user_id PK, FK
        varchar team PK, FK
        varchar role "Engineer or Approver"
    }
    DOCUMENT ||--|{ SECTION : "is split into (planned)"
    DOCUMENT {
        bigint id PK
        varchar code UK "for example RB-PAY-001"
        varchar kind "Runbook or Incident"
        varchar team "who may see it"
        varchar service
        varchar title
        date document_date
        text body
    }
    SECTION {
        bigint id PK
        bigint document_id FK
        varchar heading
        text content
        vector embedding
        tsvector keywords
    }
```

## 9. Pipeline

```mermaid
flowchart LR
    Push[Pull request or push to main] --> Unit[Build and unit tests]
    Push --> Integration[Integration tests<br/>real PostgreSQL]
    Push --> Image[Container start test<br/>and team isolation]
    Push --> Scan[CodeQL security scan]
```

The jobs run in parallel, so one slow job does not delay the others.

## Decisions

- [ADR-0001: Modular monolith with clean architecture](adr/0001-modular-monolith.md)
- [ADR-0002: PostgreSQL with pgvector](adr/0002-postgresql.md)
- [ADR-0003: Login and team isolation](adr/0003-login-and-team-isolation.md)
