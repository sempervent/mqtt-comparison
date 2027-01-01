---
title: MQTT multi-language benchmarks
description: Compare MQTT publish/subscribe latency across languages and encodings — historical reports and methodology.
---

# MQTT multi-language benchmarks

This project measures **MQTT messaging performance** across languages and payload encodings (JSON, MessagePack, CBOR, Protobuf where implemented).

## Start here

| Task | Page |
| --- | --- |
| Understand the benchmark | [Overview](overview.md) |
| Read measured results | [Benchmark reports](reports/index.md) |
| Compare implementations | [Implementation matrix](IMPLEMENTATION_MATRIX.md) |
| Compare latency fairly | [Benchmarks methodology](BENCHMARKS.md) |

## Site routes

- **This page** — project root (`/mqtt-comparison/` when published).
- **Overview** — same introduction with implementation status tables.
- **Reports** — static HTML generated from checked-in result assets (`tools/render_reports.py`), not a live broker dashboard.

!!! warning "Report freshness"
    The executive summary in [reports](reports/index.md) reflects **benchmark runs captured in the repository** (sample labels dated **January 2024** in the published summary). There is no always-on live benchmark cluster behind this Pages site. Treat rankings as **historical, fixture-scoped measurements** unless a new run is documented with timestamp, hardware, and workload.

## Parent site

- [sempervent.github.io](https://sempervent.github.io/) · [Projects](https://sempervent.github.io/projects/) · [Source](https://github.com/sempervent/mqtt-comparison)