```mermaid
flowchart TD
  A[Client Request] --> B{Controller}
  B --> C1[Start DB call (async) / Start DB call (blocking)]
  B --> C2[Start External HTTP call (async) / Start External HTTP call (blocking)]
  C1 --> D[Await DB / Block thread while waiting]
  C2 --> D2[Await HTTP / Block thread while waiting]
  D --> E[Thread freed (async) or Thread blocked (blocking)]
  D2 --> E
  E --> F[Responses ready]
  F --> G[Controller returns combined response]
```
