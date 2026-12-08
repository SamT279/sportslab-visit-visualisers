# SportsLab @ CCCU — Interactive School Visit Visualiser Suite

A complete, repeatable, **privacy-by-design** school outreach package for **Canterbury Christ Church University (SportsLab @ CCCU)** — covering **GCSE PE, BTEC Sport, and A-Level PE** lab and field testing visits.

Designed so any Sport Science Specialist Technician or academic colleague can pick up and deliver engaging, curriculum-aligned visits immediately — complete with **permanently co-branded** 100% offline live visualisations, all **12 official SportsLab @ CCCU normative data sheets**, UK GDPR/DPIA safeguards, 1-page printable School Takeaway Reports, and anonymous impact evaluation.

---

## Project Contents

| File | Purpose |
|---|---|
| `index.html` | **Suite Launcher (GitHub Pages & Tablet Home)** — Permanently co-branded landing page linking to all three offline visit visualisers plus the Live 1000 Hz Kistler CMJ hardware engine. |
| `biomechanics-lab-companion.html` | **Biomechanics Lab Visit Visualiser** — 5-station permanently branded offline companion (Kistler CMJ with `.txt`/`.csv` curve parser, Biodex Balance, Hawkin Dynamics IMTP, 5 kg Dumbbell Torque & Levers, Biodex Isokinetic 30-rep showdown) + 1-page School Takeaway Report. |
| `physiology-lab-companion.html` | **Exercise Physiology Lab Visit Visualiser** — 5-station permanently branded offline companion (Everyone: Spirometry FVC/FEV₁ & Height scatter plot with Hankinson 1999 predicted norm curves & reference table, Blood Pressure waveform & zone map, Treadmill VO₂ Max stage graph & benchmarks, BodPod & 4-Site Skinfold Calipers body-composition demos, Wattbike 30 s Wingate or 6 s Peak Power & W/kg showdown) + 1-page School Takeaway Report. |
| `field-testing-companion.html` | **Field Testing Circuit & Normative Leaderboard Visualiser** — 12-station permanently branded sports hall / pitch companion (Broad Jump `m`, Vertical Jump, Speed Bounce, Grip Strength, Back & Leg Strength, Ruler Drop with `ms` conversion, Y-Balance, Balance Stork, Wall Toss, Sit & Reach, 30 s Sit-Ups, 30 s Press-Ups) with **all 12 official SportsLab @ CCCU normative tables & protocols built in**, **mixed-gender per-Bib normative accuracy**, big-screen Auto-Cycle Podiums, All-Round Normalised Standings, 8-axis Fitness Radar, and 1-page School Takeaway Report. |
| `kistler-live-cmj.html` & `kistler-live-cmj/` | **Live Kistler CMJ (1000 Hz Hardware Engine)** — Portable 330 KB Windows 64-bit `.exe` (`SportsLab_Kistler_Live_CMJ.exe`) + open C#/HTML source & interactive VH.0.03 Pit A–H guide. Streams live 1000 Hz $F_z$ directly from Lab 1's Kistler force plates (`FP1`, `FP2`, `FP3`) via Kistler `DataServer` COM with **BioWare closed**, auto-detecting CMJs, calculating full MARS-style variables, and projecting a dual-screen scoreboard (`Shield Mass: ON`), plus a built-in 1000 Hz simulator for off-plate demos. |
| `Instructor_SOP_and_Worksheet.md` | Standardised Instructor / Technician SOPs and printable Student Worksheets for all three visit formats (Biomechanics Lab, Exercise Physiology Lab, and 12-Station Field Testing Circuit). |
| `DPIA_Privacy_Note.md` | Technical UK GDPR & DPIA privacy-by-design compliance note covering all three visualisers (`Content-Security-Policy: connect-src 'none'`, zero PII, RAM-only state, Shield Mass, BodPod reference-only demos, and anonymous Bib codes). |
| `Outreach_Evaluation_Questions.md` | Ready-to-use anonymous 60-second post-visit feedback questions (Teacher + Student) and impact tally template covering Biomechanics, Physiology, and Field Testing visits. |

---

## Hosting & Sharing via GitHub Pages

To share the live suite with colleagues or open it straight on a tablet/projector via URL:
1. Push this repository to GitHub.
2. Open **Settings → Pages** in your GitHub repository.
3. Under **Build and deployment → Source**, choose **Deploy from a branch** → select **`main`** and **`/ (root)`** → click **Save**.
4. Within ~1 minute, `index.html` will be live at `https://<your-username>.github.io/<repo-name>/` — and every visualiser still enforces strict `connect-src 'none'` privacy-by-design with zero data leaving the device!

---

## Pre-Visit Technician Quick-Start (5 Minutes)

1. **Ready-to-Run Branded Files**: All three `.html` visualisers come permanently co-branded with the official **CCCU** and **SportsLab @ CCCU** logos embedded offline (no setup or logo upload required).
2. **Transfer to Tablet / Lab PC**: Copy the `.html` file(s) directly to your tablet's `Downloads` folder (e.g., Galaxy Tab S3 on LineageOS 21 — open with Chrome or Firefox) or lab PC desktop.
3. **Dry-Run Check**:
   - Confirm the **Offline • Zero PII** badge is active (and **Shield Mass: ON** on Biomechanics/Physiology).
   - Click **Load Demo Data** / **Load Demo Circuit** to preview every tab, normative overlay, and **Print / Save School PDF** on the Wrap-Up tab.
   - Click **Reset Session** / **Reset** before visiting pupils arrive.
4. **Post-Visit Wrap-Up**:
   - On the **Wrap-Up** tab, export the 1-page **School Takeaway Report** (PDF or standalone `.html`) for the visiting teacher, download **Raw Stats (.txt)** for departmental outreach records, collect 60-second anonymous feedback (`Outreach_Evaluation_Questions.md`), and click **Wipe Session Memory**.
