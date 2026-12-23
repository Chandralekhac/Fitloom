# Fitloom Database Plan — Day 3

## Target schema
The companion SQL creates a separate `fitloom` PostgreSQL schema containing 23 tables:
- Identity: users, customer_profiles, addresses
- Measurements: measurement_profiles, measurements, measurement_history
- Custom design: designs, design_revisions, design_images, tailoring_requests
- Catalogue: categories, products, product_variants, product_images
- Commerce: carts, cart_items, orders, order_items, payments, shipments
- Tailors: boutiques, boutique_members, tailoring_jobs, job_status_history

## Important integration warning
Your current app already saves designs in PostgreSQL. The SQL script is a **target database design**, not a migration for your current EF Core app. It uses the isolated schema `fitloom` to avoid colliding with current tables in `public`. It does NOT automatically move existing data or connect the backend to new tables.

**Do not run it against the existing working database without reviewing DbContext, existing tables and migrations.** Use a disposable development database to test the proposed schema first. Then implement compatible EF Core migrations. Do not run SQL and EF Core migrations as competing owners of the same tables.

## Data rules
UUID IDs, UTC timestamps, foreign keys, positive measurement values, numeric money, constrained statuses, indexes, and historical snapshots. Body measurements are sensitive: secure access and retention/deletion policies are needed before real users. Do not store raw payment card details or image binaries.

## Rollout
1. Inspect current DbContext/migrations and current design table.
2. Preserve or migrate existing designs without data loss.
3. Add measurement profiles and catalogue only as endpoints are implemented.
4. Add cart/orders and tailor workflows in subsequent development sessions.
5. Add auth, privacy safeguards, provider integrations, and real body-scan processing before production.
