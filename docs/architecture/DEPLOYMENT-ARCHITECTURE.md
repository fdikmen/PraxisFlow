# Deployment architecture

The repository defines a native macOS development topology, not a production cloud deployment:

```mermaid
flowchart LR
  Browser --> Vite[Vue Vite dev server :5173]
  Vite --> API[ASP.NET Core API :5080]
  API --> PG[(Native PostgreSQL :5432)]
  API -. optional HTTPS .-> LLM[OpenAI-compatible endpoint]
```

The API applies EF migrations during startup through `SeedData.InitializeAsync`. Docker is not part of the current development runtime. A production deployment would need TLS termination, secret management/KMS, managed PostgreSQL, a real identity provider, observability and scaling strategy; none of those are implemented in this repository.

![Deployment diagram](../assets/diagrams/deployment.svg)
