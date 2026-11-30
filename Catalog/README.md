# Catalog

This directory contains derived store projections only.

- `catalog.generated.json` and `health.generated.json` are produced by `scan --write`.
- Never edit generated catalog/health state by hand.
- Missing generated files are valid; authoritative state lives in Assets, Styles, Profiles, Collections, and Store.
- Catalog entries project gameplay-neutral classification, physical interfaces, static/pose-authored presentation, pose coverage when applicable, quantitative Collection coverage, and compact compatibility summaries.
- `health.generated.json` intentionally does not duplicate detailed compatibility samples for every pair. Pair evidence remains separately addressable under model Proof while health reports aggregate applicable/passing/failing counts.
- Static general models legitimately project no pose profile, animation inventory, or fabricated attachment context.
