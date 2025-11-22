# Async vs Blocking Web API Demo

This repository contains two simple ASP.NET Core Web API projects to demonstrate the importance of `async`/`await` for I/O operations:

- `AsyncDemoApi` — Uses `async`/`await` properly (recommended)
- `BlockingDemoApi` — Equivalent behavior but implemented synchronously/blocking (for comparison)

## Quick start with Docker Compose

1. Ensure the folders `AsyncDemoApi` and `BlockingDemoApi` are in the same directory as this `docker-compose.yml`.
2. Build and run:
```bash
docker-compose build
docker-compose up
```
3. Open Swagger:
- Async: http://localhost:5001/swagger
- Blocking: http://localhost:5002/swagger

## Run k6 load test (optional)
Install k6 (https://k6.io). Then:
```bash
k6 run k6/async_vs_blocking.js
```

## Visual Studio screenshot used during development
Local file included: /mnt/data/VisualStudion.JPG
