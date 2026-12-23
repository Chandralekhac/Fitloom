# Fitloom — Revised Development Plan
## Focus: UI, Real Ethnic-Wear Images, Preview Realism, and Fit Accuracy

**Plan date:** 19 October 2026  
**Project:** Fitloom  
**Working folder:** `C:\Users\Chandralekha\Fitloom`  
**Stack:** React + TypeScript + Vite; ASP.NET Core Web API (.NET 10); PostgreSQL; Entity Framework Core  
**Initial category:** Women's ethnic wear — lehengas, blouses, and similar garments

---

## 1. Goal

Before adding more backend features, make Fitloom's core experience visually convincing and testable.

The first prototype should let a user:

1. Browse a small, curated collection of real ethnic-wear garment references.
2. Select a reference garment.
3. Describe desired changes (colour, embroidery, neckline, sleeves, fabric, skirt shape, etc.).
4. Enter or review body measurements.
5. See a clearly labelled **AI-generated concept preview** when image generation is available.
6. Review the design and give corrections.

We will validate two outcomes separately:

- **Preview realism:** Does the image match the requested design and preserve important garment details and plausible body proportions?
- **Actual fit:** Does a garment made using the measurements fit the person when tried on?

A photorealistic image is not proof of correct measurements or real-world fit. Do not claim “perfect fit” until repeatable tests support that claim.

## 2. Protect the existing project and database

- Work in the existing repository; do not recreate the app from scratch.
- Preserve the existing design-saving API and user flow.
- Do not delete, rename, or drop database tables or schemas.
- Do not delete `fitloom_dev`.
- Do not run `dotnet ef migrations add`, `dotnet ef database update`, or SQL DDL commands as part of this plan unless a later step is explicitly reviewed and approved.
- Existing measurement tables are in the `fitloom` schema. Do not create duplicate tables for them.
- Do not commit database passwords, API keys, tokens, private photos, or real personal measurements.
- Do not present sample values as real measurement or fit results.
- Do not claim camera-based measurement accuracy until tested against independent tailor measurements.
- Use garment imagery only when you have permission/licensing for the intended use. Keep a source and permission note for every image.
- Treat body photos and measurements as sensitive personal data. Use consented test data and restrict access.

## 3. Initial scope

### In scope

- Women's ethnic wear.
- Start with a narrow journey: a lehenga/blouse reference plus a written design description.
- Real, properly sourced garment reference imagery.
- Existing manual measurement and review screens.
- Honest preview states and correction feedback.
- A small, repeatable validation study.

### Not in scope yet

- Guaranteeing perfect fit.
- Claiming accurate body measurements from a single camera image.
- Training a custom image-generation model.
- Supporting every clothing category.
- Payments, inventory, shipping, or a large catalogue.
- Rebuilding authentication or the database without a concrete requirement.

## 4. Phase 0 — Protect the current working state

**Goal:** Be able to restore the app before making UI changes.

Open PowerShell in the project root:

```powershell
cd C:\Users\Chandralekha\Fitloom
git status
```

Review changed files. Do not discard work you want to keep. Create a safety branch only if your current work is safely committed or backed up:

```powershell
git switch -c feature/ethnic-wear-validation
```

If Git says the branch already exists, stop and inspect `git branch --list`; do not overwrite it.

Run the current frontend and backend and check that:

- The app opens.
- A design description can be saved.
- Saved designs still appear in the journal/history if that view is implemented.
- Measurement screens open and navigation works.

**Checkpoint:** Existing design saving works before any UI changes begin.

## 5. Phase 1 — Audit the existing UI

Inspect these files in VS Code (search the repository if a path differs):

- `frontend/src/App.tsx`
- `frontend/src/App.css`
- `frontend/src/pages/MeasurementsPage.tsx`
- `frontend/src/pages/DesignJournalPage.tsx`
- `frontend/src/types/product.ts`
- `frontend/src/services/designs.ts`

Document:

- Where customers choose custom clothing.
- Where garment/reference images appear.
- Where measurements are entered.
- Where customers describe and save a design.
- Which screens use hard-coded sample products or placeholders.
- Which screens already work and must not be broken.

Do not rewrite the whole app. Prefer focused changes and small reusable components.

**Checkpoint:** You can describe the journey from home → garment selection → description → measurements → review/save.

## 6. Phase 2 — Prepare a small, permission-safe ethnic-wear image set

Start with **6–10 images**, not a large catalogue. For example:

- Two lehengas with different silhouettes.
- Two blouse designs with different necklines or sleeves.
- One or two styles with clearly visible construction details.
- A modest variety of colours and embroidery styles.

For each image, record its ID, name, category, colour, fabric if known, visible details, source, licence/permission status, and whether it can be used in a public demo.

A possible local structure:

```text
frontend/
  public/
    images/
      ethnic-wear/
        lehenga-01.jpg
        lehenga-02.jpg
        blouse-01.jpg
        blouse-02.jpg
        SOURCES.md
```

`SOURCES.md` should list the source and permitted use of each image. Do not scrape online-shop images or assume that an image is free to use because it is publicly visible. If you do not yet have licensed images, use clearly labelled placeholders during development.

Image checklist:

- The garment is visible and key features are not cropped out.
- Framing and backgrounds are reasonably consistent.
- Resolution is sufficient for a product card and detail view.
- The image does not misrepresent the garment's colour, fabric, embroidery, or fit.
- Source and permission are documented.

**Checkpoint:** At least six sourced reference images can be displayed, with source notes recorded.

## 7. Phase 3 — Improve garment selection UI

Each garment card should show:

- Image.
- Garment name and category.
- A short description of visible design details.
- A clear **Use this design** action.

Add only simple filters that help the initial test, such as lehenga/blouse, colour, or style. Keep the layout responsive on desktop and mobile. Use consistent image aspect ratios and do not stretch images.

**Checkpoint:** A first-time user can choose a reference garment without help.

## 8. Phase 4 — Improve the design-description journey

After a reference is selected, show:

- The selected reference image.
- A text area for design instructions.
- Helpful prompts such as “Change the blouse neckline,” “Use a different colour,” “Add gold embroidery,” or “Make the sleeves longer.”
- A character limit consistent with the current API (up to 2,000 characters).
- A clear action to continue to preview or save the design.

Keep the current save-design feature working. Do not silently replace “save design” with image generation. If image generation is not implemented, say that the preview is not available yet or show a clearly labelled placeholder. Never pretend that a static reference photo is a generated preview.

**Checkpoint:** Users can choose a reference, enter a description, and save it through the existing flow.

## 9. Phase 5 — Improve measurement entry and trust

The current screen has these fields: chest, waist, hips, shoulder, arm length, and leg length. Review whether each field and its instructions are appropriate for the chosen garment. For example, blouse fit may depend on bust/chest, shoulder, and blouse length; lehenga fit may depend on waist, hip, and skirt length. Ask a tailor to review the final measurement list and measurement instructions.

Improve the screen to:

- Explain how to take each measurement.
- Keep the unit visible.
- Validate positive, plausible values.
- Allow correction before continuing.
- Label manually entered values as **user-entered, not independently verified**.
- Avoid claims that camera scanning is accurate until tested.

Do not silently convert units or change stored values. If converting cm/in, define the conversion and test it. Store the unit with each measurement.

**Checkpoint:** Invalid values are blocked, instructions are understandable, and the review screen shows the user's entries clearly.

## 10. Phase 6 — Define the preview contract

Before integrating an image-generation provider, agree on what the preview should do and what it must not promise.

The preview should try to preserve:

- Requested colour.
- Neckline and sleeve design.
- Embroidery placement and density.
- Garment silhouette.
- Fabric appearance where possible.
- Plausible body proportions.

It must be labelled **AI-generated concept preview — not a guarantee of fit or an exact representation of the finished garment**. Let the user flag errors and request corrections.

If image generation is not connected yet, implement the UI state and a labelled placeholder first. Choose a provider only after reviewing cost, privacy, and image-retention terms. Never expose provider API keys in frontend code.

Track these ratings separately:

1. Overall visual realism.
2. Match to requested colour.
3. Match to requested garment details.
4. Match to reference silhouette.
5. Plausibility of body proportions.
6. Number and type of visible defects.

**Checkpoint:** Reference photos, generated previews, and actual fit evidence are clearly distinguished in the UI.

## 11. Phase 7 — Test preview realism separately

Create a fixed test set of 10–20 cases. For each, record the reference garment, written request, expected details, generated result, reviewer feedback, and required corrections.

Use this rubric:

| Measure | Score |
|---|---|
| Requested colour preserved | 0 = no, 1 = partly, 2 = yes |
| Key garment details preserved | 0 = no, 1 = partly, 2 = yes |
| Silhouette matches reference/request | 0 = no, 1 = partly, 2 = yes |
| Major visual defects | Count and describe them |
| Overall usefulness | 1–5 from each reviewer |

When possible, ask two reviewers to score outputs independently. Record disagreements and failures. These scores are **preview quality**, not fit accuracy.

**Checkpoint:** There is a small documented set of cases, scores, and known failure types.

## 12. Phase 8 — Test actual measurements and garment fit separately

Start with a small consented pilot, for example five participants, with a trained tailor.

For each participant:

1. Explain the test and obtain informed consent.
2. Record the app-entered measurements.
3. Have a trained tailor independently take the same measurements using an agreed protocol.
4. Compare matching measurements in the same unit.
5. Calculate absolute error: `|app measurement - tailor measurement|`.
6. Record the measurement method, unit, garment type, and limitations.
7. If a garment is made, record real fit issues with the participant's consent.

Do not assume a single tolerance is appropriate for every body measurement or garment. Ask the tailoring partner to define acceptable tolerances for each measurement and intended garment, then report how many results fall within those tolerances.

Example test sheet:

| Participant code | Measurement | App value | Tailor value | Unit | Absolute error | Within agreed tolerance? |
|---|---|---:|---:|---|---:|---|
| P01 | Waist | — | — | cm | — | Not tested |

Use participant codes rather than names. Keep personal photos and measurements private and access-controlled.

**Checkpoint:** A tailor has agreed on the measurement protocol and tolerances, and the team can report the error distribution honestly.

## 13. Phase 9 — Regression checks

Before calling this work complete, verify:

- [ ] Frontend starts without errors.
- [ ] Backend builds successfully.
- [ ] Existing design saving still works.
- [ ] Saved designs still load.
- [ ] Garment cards load and images are not distorted.
- [ ] User can select a garment and enter a design description.
- [ ] Measurement validation and review still work.
- [ ] Reference photos are clearly distinguished from generated previews.
- [ ] No unsupported claims of guaranteed fit or measurement accuracy.
- [ ] Preview scores and measurement errors are tracked separately.
- [ ] No database migrations/schema changes/destructive operations were made without explicit review.
- [ ] No secrets or private test data were committed.

## 14. Run the app in VS Code

Use separate terminals from the project root.

### Terminal A — Frontend

```powershell
cd C:\Users\Chandralekha\Fitloom\frontend
npm run dev
```

Open the local URL printed by Vite.

### Terminal B — Backend

```powershell
cd C:\Users\Chandralekha\Fitloom
dotnet run --project .\backend\Fitloom.Api\Fitloom.Api.csproj
```

Use the API/Swagger URL printed by the backend. If the backend is already running, do not start a second copy.

### Before ending a work session

```powershell
cd C:\Users\Chandralekha\Fitloom
git status
```

Review every changed file. Run relevant build/test commands and confirm that design saving still works.

## 15. Prompt for an AI coding assistant in VS Code

Replace `[PHASE]` with the phase you want implemented:

> We are working in the existing Fitloom repository at `C:\Users\Chandralekha\Fitloom`. Read the relevant existing files before editing. Implement only Phase [PHASE] from `Fitloom_Revised_UI_and_Accuracy_Plan.md`.
>
> Requirements:
> - Do not rewrite the app from scratch.
> - Preserve the existing design-saving API and behavior.
> - Do not delete, rename, or drop database tables or schemas.
> - Do not run EF migrations or change the database schema.
> - Do not add secrets or API keys to frontend code.
> - Keep changes small and consistent with the existing React/TypeScript and .NET code.
> - Before broad changes, list which files you intend to change and why.
> - Implement the phase, then run relevant build/test commands.
> - Report exact commands and results, plus manual browser checks I need to do.
> - If a requirement cannot be met safely with the current code, stop and explain rather than inventing a new architecture.
>
> After implementation, verify that creating and retrieving a design still works.

Review proposed changes before accepting them. Do not blindly accept commands that delete files, change database schemas, or overwrite project configuration.

## 16. Build an honest early YC evidence pack

Keep a short record of:

- The specific customer problem.
- Why ethnic wear is the initial focus.
- What the prototype can actually do today.
- Number of people interviewed and tested.
- Preview realism results.
- Measurement error results compared with tailor measurements.
- Actual garment-fit outcomes, if garments have been made.
- Where users struggled and what changed after feedback.
- The next biggest risk.

Use honest numbers, including poor results. Evidence of a real problem and a disciplined testing process is stronger than unsupported claims that fit is perfect.

## 17. Immediate next task

Start with **Phase 0 and Phase 1 only**: protect the current state and inspect the existing screens. Then prepare a small, properly sourced ethnic-wear image set. Do not begin image-generation integration or more measurement-backend work until the current UI is understood and the preview/fit tests are defined.

At the end of the phase, report:

1. What changed.
2. Which files changed.
3. Which commands passed or failed.
4. Whether design saving still works.
5. Screenshots or test results needed for the next phase.

## 18. Execution status — 19 October 2026

The available engineering portions of the revised UI and validation plan have been implemented in the existing app, without database scripts, schema changes, or migrations:

- Existing user-provided Lehenga images are used only in the Lehenga category, with a selection-to-written-design-brief flow using the existing design API contract. No new images are added or downloaded. Image source/licence metadata was not included and needs review before public release.
- The UI identifies image generation as unavailable, keeps correction notes and manually entered measurements in browser-session state, provides explicit cm/in conversion, and labels measurements unverified. It does not claim a preview, measurement accuracy, or actual fit.
- Separate blank evaluation materials are in `docs/validation/`: ten preview cases, a fit-pilot template, a tailor-tolerance template, a protocol, and a factual evidence inventory.

This is not completion of external research or validation. No image provider has been selected; no generated previews, reviewer scores, customer interviews, tailor-approved measurement methods/tolerances, participants, or produced-garment fit outcomes are recorded. Those items require actual provider/privacy decisions and consented human evaluation. In particular, do not interpret frontend range checks as tailor-approved tolerances or the reference images as fit evidence.
