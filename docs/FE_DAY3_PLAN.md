# Fitloom — Day 3 Frontend Implementation Plan
Date: 17 October 2026
Stack: existing React + TypeScript frontend
Reference: user-provided Figma screenshot and Fitloom design link.

## Objective
Preserve the working save-design integration and build the pictured mobile-first UI. Do not replace the current app architecture or invent a different design.

## Screen inventory from the screenshot
1. Splash animation: Fitloom script wordmark gradually contracts to an F monogram.
2. Home: Fitloom header, menu, favourites, Custom Fit and Standard Fit shopping cards, bottom navigation.
3. Open navigation drawer: Custom Fit (Lehenga, Saree, Sharara, Kurta, Anarkali), Standard Fit (Curvy, Sleepwear, Western, Ethnic, Co-ord sets), Handbags, Footwear, Accessories.
4. Lehenga catalogue / visual gallery: featured lehenga and thumbnails.
5. Lehenga detail: selected image, camera measurement CTA, book tailor, manual measurement options.
6. Camera permission choice: allow / decline, book tailor / manually add measurements.
7. Camera guide: position user in frame, full body visible, capture button.
8. Measurement review: example results displayed; editable and marked unverified until a real measurement engine is integrated.
9. Book a tailor modal and terms checkbox.
10. Manual measurements: blank form and filled example, with editable values.

## Implementation order
- [x] FE-01 Inspect existing `src` structure, routes, styles, assets, and `src/services/designs.ts`; keep working save functionality.
- [ ] FE-02 Import or recreate approved logo/garment assets from Figma. Confirm fonts and colour tokens against the original file. (Blocked: no approved Figma exports/assets are present in the workspace; current illustrations are original CSS/SVG previews.)
- [x] FE-03 Build reusable app shell, header, bottom navigation, side menu, and product card. A generic modal was not needed for the draft-only tailor screen.
- [x] FE-04 Build splash animation and route to Home; provide reduced-motion fallback.
- [x] FE-05 Build Home with two primary paths: Custom Fit FIRST and Standard Fit SECOND.
- [x] FE-06 Build category drawer and garment gallery/detail, with clickable image selection.
- [x] FE-07 Wire camera permissions with browser `getUserMedia` over localhost/HTTPS. Handle denied, unavailable, and unsupported camera states. Stop camera tracks on exit, including a late permission result.
- [x] FE-08 Build camera guide overlay and capture preview. **Do not claim camera photos alone produce accurate measurements.** The frame is in-memory only.
- [x] FE-09 Build manual measurement form for chest, waist, hips, arm, shoulder, and leg, with numeric validation and unit selection.
- [x] FE-10 Build editable measurement review and session-only save confirmation. Values remain unverified.
- [x] FE-11 Build tailor-request draft and terms checkbox; no booking is made.
- [x] FE-12 Preserve design description save, add list/retrieval UI and loading/empty/error states.
- [x] FE-13 Add Standard Fit sample catalogue and bag-count UI shell; no commerce API is connected.
- [x] FE-14 Check responsive layout, keyboard accessibility, no broken buttons, and `npm run build`. (Lint/build pass; browser smoke checks cover home, camera-to-manual, Standard Fit filtering/bag count, 375px content width with no horizontal overflow, keyboard focus, and Escape-to-close menu. This is not a full assistive-technology audit; Figma comparison remains blocked on source assets.)

## Functional acceptance criteria
- Home and bottom navigation work without dead links.
- Side menu opens/closes and routes correctly.
- Gallery image changes when a thumbnail is selected.
- Camera asks permission only after user action; denial shows a manual-measurement fallback.
- Manual measurement values validate and remain available through the flow.
- No fake AI/body scan accuracy claims.
- Existing design idea POST still works; saved designs GET/list works when BE endpoint is added.
- Screen proportions and styling are verified against the supplied Figma screenshot.

## Suggested frontend structure (adapt, don't overwrite)
`src/components/{AppShell,Header,BottomNav,SideMenu,Modal}`
`src/pages/{Splash,Home,Category,LehengaDetail,CameraScan,Measurements,TailorBooking}`
`src/services/{designs,measurements,products}.ts`
`src/types/{design,measurement,product}.ts`

## Notes
The screenshot is a reference, not an exported design specification. Exact spacing, font files, images and transitions should be checked in Figma or provided as assets. A production-ready body scan and real tailor bookings are separate integrations.
