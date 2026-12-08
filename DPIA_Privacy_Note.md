# IT, UK GDPR & DPIA Privacy-by-Design Note
**Suite:** SportsLab @ CCCU — Interactive School Visit Visualiser Suite  
**Tools Covered:**
- `biomechanics-lab-companion.html` — Biomechanics Lab Visit Visualiser (5 stations)
- `physiology-lab-companion.html` — Exercise Physiology Lab Visit Visualiser (5 stations)
- `field-testing-companion.html` — Field Testing Circuit & Normative Leaderboard Visualiser (12 stations)
- `kistler-live-cmj.html` & `kistler-live-cmj/SportsLab_Kistler_Live_CMJ.exe` — Live 1000 Hz Kistler CMJ Hardware Engine (VH.0.03 Lab 1)

**Purpose:** 100% offline, big-screen and tablet teaching companions for GCSE, BTEC, and A-Level school outreach visits at Canterbury Christ Church University (SportsLab @ CCCU).

---

## 1. Summary of Data Protection Posture
All four tools have been engineered **privacy-by-design** so that **no personal data** (as defined under UK GDPR / Data Protection Act 2018) is collected, stored persistently, or transmitted over any network during a lab or field testing visit.

| Control Area | Implementation Across All Four Suite Tools |
|---|---|
| **Personal Data (PII)** | **None.** No names, dates of birth, ages, school IDs, contact details, or photos are requested or recorded. All entries use generic anonymous labels (`Jumper #1`, `Student #1`, `Bib 01`, `Volunteer A/B`). |
| **Sensitive / Safeguarding Controls** | • **Biomechanics & Live Kistler CMJ:** *Shield Mass: ON* by default — raw body mass (`kg`) is never displayed on the projected screen, tables, or exports; only relative force (`× BW`), Power-to-Weight (`W/kg`), and Newtons (`N`) appear.<br>• **Exercise Physiology:** *BodPod* and *4-Site Skinfold Calipers* demos use reference athlete simulations only (zero pupil body mass, skinfolds, or body fat % entered or projected); optional per-student M/F selection on Spirometry stays in RAM solely to plot Hankinson (1999) predicted FVC/FEV₁ norms; *Wattbike Wingate* records Peak Power (`W`) and Power-to-Weight (`W/kg`) directly without raw body mass; *Blood Pressure* carries an explicit educational-only notice.<br>• **Field Testing Circuit:** Optional per-Bib Male/Female norm selection is held strictly in volatile RAM solely to apply the correct published SportsLab @ CCCU normative table in mixed-gender groups — never linked to names/DOBs and never exported individually. |
| **Network & Third-Party Transfers** | **Zero.** Each HTML visualiser runs as a single self-contained local file (`file://` or static page) enforcing a strict browser Content Security Policy (`default-src 'none'; style-src 'unsafe-inline'; script-src 'unsafe-inline'; img-src data:; connect-src 'none'`). The portable `SportsLab_Kistler_Live_CMJ.exe` hardware engine binds strictly to local loopback (`127.0.0.1:8765`, zero LAN/internet exposure), reads `C:\Kistler\BioWare\XML\Configuration.xml` read-only, and never modifies BioWare files. Official CCCU and SportsLab @ CCCU logos are embedded locally as offline `data:image/png;base64` URIs. |
| **Storage & Retention** | **RAM-only (ephemeral).** Uses zero cookies, `localStorage`, `sessionStorage`, `IndexedDB`, or backend databases. Local Kistler `.txt`/`.csv` force–time imports (Biomechanics) are parsed exclusively client-side in browser RAM via `FileReader` and never uploaded or saved. All session scores are permanently wiped when the browser tab is closed, refreshed, or when **Reset Session** / **Wipe Session Memory** is clicked. |
| **Exported Data** | Optional exports (printable A4 PDF, standalone offline `.html` School Takeaway Report, or `.txt` stats summary) contain **anonymous aggregate group statistics and curriculum summaries only** (participant counts, group/subgroup means, anonymous top records, and normative ratings) with zero individual names, raw pupil body masses, or identifiable records. |
| **IT Installation / Security** | Zero software installation, zero admin privileges, zero server processes, and zero third-party dependencies or ongoing licensing costs. |

---

## 2. Operational Checklist for Outreach Sessions
1. Open the relevant pre-branded visualiser (`biomechanics-lab-companion.html`, `physiology-lab-companion.html`, or `field-testing-companion.html`) in Chrome, Edge, or Firefox on the lab PC or tablet.
2. Confirm the green **Offline • Zero PII** badge is active in the top bar (and **Shield Mass: ON** on Biomechanics/Physiology).
3. If previewing with **Load Demo Data** / **Load Demo Circuit** beforehand, click **Reset Session** before visiting pupils arrive.
4. Remind technicians, student ambassadors, and helpers never to type pupil names into any anonymous ID or Bib field.
5. At the end of the session, export the 1-page **School Takeaway Report** (PDF or `.html`) for the visiting teacher and optionally save **Raw Stats (.txt)** for departmental outreach metrics, then click **Wipe Session Memory** / close the browser tab.
