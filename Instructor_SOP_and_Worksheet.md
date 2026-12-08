# SportsLab @ CCCU — School Visit SOPs & Printable Student Worksheets

**Audience:** GCSE PE, BTEC Sport & A-Level PE School / College Visits  
**Location:** SportsLab @ CCCU (Canterbury Christ Church University) & External Sports Halls / Pitches  
**Companion Suite:** `biomechanics-lab-companion.html` • `physiology-lab-companion.html` • `field-testing-companion.html` • `kistler-live-cmj.html` (`SportsLab_Kistler_Live_CMJ.exe`) *(All 100% Offline • Zero PII • Permanently Co-Branded)*

---

# VISIT 1: Biomechanics Laboratory (85–90 Minutes)
**Visualiser:** `biomechanics-lab-companion.html` *(Offline • Zero PII • Shield Mass: ON)*

## Part 1A: Biomechanics Instructor / Technician SOP

### Pre-Session Setup (15 mins before arrival)
- Power on and zero/calibrate: **Kistler Force Platform**, **Biodex Balance System**, **Hawkin Dynamics Force Plates & IMTP Rig**, **5 kg Dumbbell**, and **Biodex Isokinetic Dynamometer**.
- Open `biomechanics-lab-companion.html` (Tab 0: Briefing) on the lab projector / tablet, verify **Shield Mass: ON**, and confirm session memory is wiped clean.
- Set out Student Worksheets, clipboards/pens, informed consent forms, and health screening questionnaires.

### 0:00 – 0:15 | Preparation & Briefing *(Visualiser: Tab 0)*
- **Action:** Welcome visiting group, distribute worksheets, collect informed consent, complete health screening, and run lab safety orientation.
- **Talking Point:** *"Biomechanics is the physics of human movement. Today, we are going to look at the forces your body creates and the forces it has to resist using the same clinical and elite sports technology used by professional teams."*

### 0:15 – 0:35 | Station 1 — The "Everyone" Test: Countermovement Jump (CMJ) *(Visualiser: Tab 1)*
- **Equipment:** Kistler Force Platform
- **Action:** Queue students safely beside the platform. Zero the plate before each student. Have each student stand completely still for ~1–2 s (quiet standing baseline), then perform a maximal vertical jump.
  - **Live Lab 1 Option (VH.0.03):** For hands-free 1000 Hz live streaming with **BioWare closed**, run `kistler-live-cmj\SportsLab_Kistler_Live_CMJ.exe` (via `kistler-live-cmj.html`), select the active Plate (`FP1`/`FP2`/`FP3`) and Pit (`A`–`H`), drag the Projector Window onto the second screen, and let pupils step on for automatic weighing, green cue + beep, MARS-style metrics, and live class leaderboard (press **Spacebar** when empty to zero).
  - **Safeguarding / Privacy Note:** Give each student their individual Mass quietly for their own paper worksheet rather than announcing or projecting raw `kg` on the big screen. Enter anonymous `Jumper #1, #2…` via **Drop Kistler Curve (`.txt`/`.csv`)**, **Curve Cursors (`t₁` & `t₂`)**, or **Flight Time (`Δt`)** so Jump Height (`cm`) calculates automatically ($h = \frac{g t^2}{8}$ and/or Impulse–Momentum) and updates the live class chart.
- **Talking Point — Gravity & Inertia:** *"Standing still, gravity pulls you down ($F = m \times 9.81$). To overcome inertia and leave the ground, your muscles must create an upward force greater than your resting body weight."*

### 0:35 – 0:45 | Station 2 — Postural Sway *(Visualiser: Tab 2)*
- **Equipment:** Biodex Balance System
- **Action:** Ask for one volunteer. Project the live Biodex bullseye trace. Run static **two-foot stance (eyes open)**, then **one-leg stance (eyes open)** to safely show the stability drop without the fall risk of closing the eyes. Enter both Stability Index readings into Tab 2 to show the sway multiplier.
- **Talking Point:** *"Balance is keeping your Centre of Mass over your Base of Support. Moving from two feet to one leg halves your Base of Support, forcing ankle and hip stabilisers to work far harder — dramatically increasing sway."*

### 0:45 – 1:00 | Station 3 — Isometric Mid-Thigh Pull (IMTP) *(Visualiser: Tab 3)*
- **Equipment:** Hawkin Dynamics Force Plates & IMTP Rig
- **Action:** Position one volunteer on the IMTP rig (~125–145° knee angle, upright torso). Cue a 3–5 s maximal pull against the fixed bar. Enter Peak Force (`N`) into Tab 3 to show equivalent weight lifted ($F \div 9.81$) against real-world comparisons.
- **Talking Point:** *"Fixed feet + fixed bar = Closed Kinetic Chain. Multi-joint axial loading stimulates bone remodelling and increases bone mineral density."*

### 1:00 – 1:10 | Station 4 — The Physics of Lifting *(Visualiser: Tab 4)*
- **Equipment:** 5 kg Dumbbell
- **Action:** Have a volunteer hold the 5 kg dumbbell with a locked straight arm in front for 10 s, then bent close to the chest. Slide the lever-arm control on Tab 4 between **10 cm** and **65 cm** to show shoulder torque jump `6.5×` live.
- **Talking Point:** *"Mass never changed (5 kg = 49.1 N), yet it felt much heavier with a straight arm because $\tau = F \times d$. Extending the lever arm multiplies rotational torque. Because the hand moves freely in space, this is an Open Kinetic Chain."*

### 1:10 – 1:25 | Station 5 — The Finale: Isokinetic Dynamometer *(Visualiser: Tab 5)*
- **Equipment:** Biodex Isokinetic Dynamometer
- **Action:** Safely strap Volunteer A into the Biodex (align knee joint axis, set ROM stops). Run a 30-rep max effort knee extension/flexion test at 180°/sec. Repeat for Volunteer B. Enter Peak Torque (`Nm`) and Work Fatigue (`%`) into Tab 5 for the head-to-head scoreboard and 30-rep fatigue curves.

### 1:25 – 1:30 | Wrap-Up & School Takeaway Report *(Visualiser: Tab 6)*
- **Action:** Display Tab 6 (**Class Wrap-Up**), export the 1-page **School Takeaway Report** (PDF or `.html`) for the visiting teacher, download **Raw Stats (.txt)**, collect anonymous 60-second feedback, and click **Wipe Session Memory**.

---

## Part 1B: Printable Biomechanics Student Worksheet

### SportsLab @ CCCU — Biomechanics Lab Worksheet
**Name:** \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ &nbsp;&nbsp;&nbsp;&nbsp; **Date:** \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

1. **Station 1 — Countermovement Jump (Kistler Force Platform):**  
   - My Mass: \_\_\_\_\_\_ kg *(Gravity Force = Mass × 9.81 = \_\_\_\_\_\_ N)*  
   - My Peak Force: \_\_\_\_\_\_ N &nbsp;|&nbsp; My Flight Time: \_\_\_\_\_\_ s → My Jump Height: \_\_\_\_\_\_ cm
2. **Station 2 — Postural Sway (Biodex Balance System):**  
   What happened to the volunteer's stability when they moved from **two feet** to **standing on one leg**, and why?  
   \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_
3. **Station 3 — Kinetic Chains (Hawkin Dynamics IMTP):**  
   - Feet fixed on plates + fixed bar = **( Open / Closed )** kinetic chain.  
   - Why is heavy **weight-bearing** loading important for athletes and lifelong bone health?  
     \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_
4. **Station 4 — Torque & Levers (5 kg Dumbbell):**  
   Did the 5 kg weight feel heavier with a **bent** or **straight** arm? Explain using the term *lever arm* ($\tau = F \times d$):  
   \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_
5. **Station 5 — Isokinetic Finale (Biodex 30 Reps @ 180°/s):**  
   - Volunteer A Peak Torque: \_\_\_\_\_\_ Nm (Fatigue: \_\_\_\_\_\_ %) &nbsp;|&nbsp; Volunteer B Peak Torque: \_\_\_\_\_\_ Nm (Fatigue: \_\_\_\_\_\_ %)  
   - Why might the strongest person not always be the most fatigue-resistant?  
     \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

---
---

# VISIT 2: Exercise Physiology Laboratory (85–90 Minutes)
**Visualiser:** `physiology-lab-companion.html` *(Offline • Zero PII • Shield Mass: ON)*

## Part 2A: Physiology Instructor / Technician SOP

### Pre-Session Setup (15 mins before arrival)
- Prepare and calibrate: **Spirometer** (with single-use disposable mouthpieces/filters & nose clips), **Stadiometer**, **Blood Pressure Monitor / Sphygmomanometer**, **Motorised Treadmill & Online Gas Analyser** (calibrated to room air & reference gas), **BodPod** & **Harpenden / ISAK Skinfold Calipers** (demo ready), and **2 × Wattbikes**.
- Open `physiology-lab-companion.html` (Tab 0: Briefing) on the lab projector / tablet, confirm session memory is clean, and set out consent / health screening forms and Student Worksheets.

### Station 1 — Everyone Test: Lung Function (FVC & FEV₁) & Standing Height *(Visualiser: Tab 1)*
- **Equipment:** Spirometer & Stadiometer
- **Action:** Set the **Class Age Reference (14–20 yrs)** in Tab 1 to match the visiting year group. Measure each student's standing height (`cm`, shoes off). Fit a fresh disposable mouthpiece, instruct maximal inhalation followed by a sharp, maximal forced exhalation until lungs empty (~6 s). Record anonymous `Student #1, #2…`, optional `Male / Female` (for **Hankinson et al., 1999** predicted norms), Height (`cm`), `FVC` (`L`), and `FEV₁` (`L`) into Tab 1.
- **Talking Point:** *"Watch the live Height vs. FVC scatter plot build against the dashed **Hankinson (1999) predicted norm curves**! Taller frames usually have larger thoracic cavities and higher FVC, your **% Predicted FVC / FEV₁** compares you against the population norm for your height and age (typically ≥80% is within the normal range), and your **FEV₁/FVC ratio (%)** tells us how freely air flows out in the first second (typically 75–85% in healthy airways)."*

### Station 2 — Blood Pressure Demonstration *(Visualiser: Tab 2)*
- **Equipment:** Blood Pressure Monitor / Sphygmomanometer (1 Volunteer)
- **Action:** Seat one volunteer quietly for 2–3 minutes with arm supported at heart level. Take resting Systolic (`mmHg`), Diastolic (`mmHg`), and Resting HR (`bpm`) and enter into Tab 2. Use the quick comparison dropdown to contrast resting values with an endurance athlete or aerobic exercise response.
- **Safeguarding Note:** Emphasise clearly that a single lab demonstration reading is educational only and not a medical diagnosis.
- **Talking Point:** *"Systolic is peak arterial pressure during ventricular contraction; Diastolic is resting arterial pressure between beats. During aerobic exercise, Systolic rises sharply with cardiac output while Diastolic stays steady due to vasodilation in working muscles."*

### Station 3 — Treadmill VO₂ Max Test *(Visualiser: Tab 3)*
- **Equipment:** Motorised Treadmill & Online Gas Analyser (1 Screened Volunteer)
- **Action:** Fit HR strap and mask/mouthpiece cleanly. Start progressive incremental protocol (increasing speed and/or gradient each stage). Enter Stage label, `VO₂` (`ml/kg/min`), `HR` (`bpm`), and optional `RER` & `RPE (6–20)` live into Tab 3 to build the dual-axis progression curve and check VO₂ plateau (`ΔVO₂ < 2.1`) and `RER ≥ 1.10`.
- **Talking Point:** *"Recall the Fick Equation: $\text{VO}_2 = Q \times \text{a-vO}_2\text{ diff}$. Watch RER climb from ~0.80 (mixed fat/carb) to 1.00 (pure carbohydrate) and past 1.10 as anaerobic lactic acid buffering produces excess CO₂."*

### Station 4 — Body Composition Demos: BodPod & Skinfold Calipers *(Visualiser: Tab 4)*
- **Equipment:** COSMED BodPod & Harpenden / ISAK Skinfold Calipers *(Concept Demos — Zero Pupil Body Composition Projected)*
- **Action:** Walk students around the BodPod chamber and explain the tight clothing/swim-cap calibration principle, then demonstrate standard 4-site skinfold caliper technique (**Biceps, Triceps, Subscapular, Suprailiac** — pinching a double layer of skin + subcutaneous fat without muscle). Use Tab 4's two interactive demo modes (**BodPod** and **Skinfold Calipers — Durnin & Womersley, 1974**) with *reference athlete simulations* to compare **BodPod vs. Skinfold Calipers vs. BMI** on validity, tester reliability, cost, and portability.

### Station 5 — Wattbike Anaerobic Finale: 30s Wingate or 6s Peak Power *(Visualiser: Tab 5)*
- **Equipment:** 2 × Wattbikes (2 Volunteers)
- **Action:** Toggle Tab 5 between **30s Wingate** and **6s Peak Power** to match the chosen visit protocol. Adjust saddle/handlebar heights and run a warm-up before the all-out sprint on both Wattbikes. Enter Volunteer A & B **Peak Power (`W`)**, **Power-to-Weight (`W/kg`)**, and optional **Mean Power (`W`)** into Tab 5.
- **Talking Point:** *"In a **6-second Peak Power** test, we isolate the pure **ATP–PCr alactic system** and fast-twitch neuromuscular explosiveness before lactic acid builds up. In a **30-second Wingate**, seconds 0–10 rely on ATP–PCr for Peak Power while seconds 10–30 shift to **Anaerobic Glycolysis** as fatigue sets in. Compare raw Watts vs. W/kg — why can a lighter athlete with lower peak Watts still win Power-to-Weight?"*

### Wrap-Up & School Takeaway Report *(Visualiser: Tab 6)*
- **Action:** Review Class Wrap-Up highlights, export the 1-page **School Takeaway Report** (PDF or `.html`) for the teacher, save **Raw Stats (.txt)**, collect 60-second anonymous feedback, and click **Wipe Session Memory**.

---

## Part 2B: Printable Exercise Physiology Student Worksheet

### SportsLab @ CCCU — Exercise Physiology Lab Worksheet
**Name:** \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ &nbsp;&nbsp;&nbsp;&nbsp; **Date:** \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

1. **Station 1 — Lung Function & Height (Spirometry):**  
   - My Height: \_\_\_\_\_\_ cm &nbsp;|&nbsp; My FVC: \_\_\_\_\_\_ L *(Pred: \_\_\_\_\_\_ L)* &nbsp;|&nbsp; My FEV₁: \_\_\_\_\_\_ L *(Pred: \_\_\_\_\_\_ L)* &nbsp;|&nbsp; FEV₁/FVC Ratio: \_\_\_\_\_\_ %  
   - How did the class results compare to the **Hankinson (1999) predicted norm curves** as standing height increased?  
     \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_
2. **Station 2 — Blood Pressure Demo:**  
   - Demo Reading: \_\_\_\_\_\_ / \_\_\_\_\_\_ mmHg &nbsp;|&nbsp; Pulse Pressure: \_\_\_\_\_\_ mmHg  
   - During aerobic exercise, why does **Systolic** BP increase while **Diastolic** BP stays fairly constant?  
     \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_
3. **Station 3 — Treadmill VO₂ Max:**  
   - Volunteer Peak VO₂: \_\_\_\_\_\_ ml/kg/min &nbsp;|&nbsp; Max HR: \_\_\_\_\_\_ bpm &nbsp;|&nbsp; Peak RER: \_\_\_\_\_\_  
   - State two lab criteria used to confirm a performer has reached true maximal effort (VO₂max):  
     \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_
4. **Station 4 — Body Composition Demos (BodPod & 4-Site Skinfold Calipers):**  
   - Explain how the **BodPod** (Boyle's Law) and **4-Site Skinfold Calipers** (Biceps, Triceps, Subscapular, Suprailiac) estimate body fat %, and give one advantage and one limitation of each compared with BMI:  
     \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_
5. **Station 5 — Wattbike Anaerobic Showdown (30 s Wingate / 6 s Peak Power):**  
   - Protocol Used: **( 30 s Wingate / 6 s Peak Power )** &nbsp;|&nbsp; Vol A: \_\_\_\_\_\_ W (\_\_\_\_\_\_ W/kg) &nbsp;|&nbsp; Vol B: \_\_\_\_\_\_ W (\_\_\_\_\_\_ W/kg)  
   - Which energy system dominates a **6-second peak power** sprint, and what extra energy system takes over from **10–30 s** in a full Wingate?  
     \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

---
---

# VISIT 3: 12-Station Field Testing Circuit (60–90 Minutes)
**Visualiser:** `field-testing-companion.html` *(Offline • Zero PII • All 12 SportsLab Normative Sheets Built-In)*

## Part 3A: Field Testing Circuit Instructor / Technician SOP

### Pre-Session Setup (15–20 mins before arrival)
- Set up all **12 circuit stations** spaced safely around the sports hall or pitch, placing the corresponding laminated **SportsLab @ CCCU Protocol & Normative Sheet** at each station:
  1. **Standing Broad Jump (`m`)** — Broad jump mat / tape measure
  2. **Standing Vertical Jump (`cm`)** — Jump mat & waist belt digital display
  3. **Speed Bounce (`bounces / 30 s`)** — Eveque foam wedge, mat & stopwatch
  4. **Grip Strength (`kg`)** — Hand grip dynamometer
  5. **Back and Leg Strength (`kg`)** — Back & leg dynamometer *(ensure dial resets to zero and chain stays hooked!)*
  6. **Reaction Time / Ruler Drop (`cm`)** — 30 cm / 50 cm drop ruler
  7. **Y-Balance Test (`cm`)** — Y-Balance kit (Anterior, Posteromedial, Posterolateral)
  8. **Balance Stork Test (`s`)** — Flat surface & stopwatch (shoes off)
  9. **Alternating Wall Toss (`catches / 30 s`)** — Tennis ball, marked wall lines & stopwatch
  10. **Sit and Reach Test (`cm`)** — Sit & reach box (shoes off)
  11. **Sit-Ups Test (`reps / 30 s`)** — Gym mat & stopwatch
  12. **Press-Ups Test (`reps / 30 s`)** — Gym mat & stopwatch *(Male: Standard full body; Female: Modified bent knee)*
- Open `field-testing-companion.html` on the projector / tablet (runs 100% offline — zero Wi-Fi needed in sports halls!). Assign each pupil an anonymous **Bib / Code** (`Bib 01`, `Bib 02`, …).

### Running the Circuit & Big-Screen Leaderboards
- **Warm-Up (5–8 mins):** Lead a pulse raiser and dynamic mobility warm-up (vital for **Validity** and injury prevention on Broad Jump, Vertical Jump, Sit & Reach, and Back & Leg).
- **Circuit Rotation (40–55 mins):** Split pupils into pairs/small groups across the 12 stations (~3–4 minutes per station).
  - Enter scores on **Tab 1 (Enter Scores)** by Station (or batch by Athlete Card) using anonymous Bib codes + **Gender (Norms)** (`Male` / `Female`) so each student is rated against their exact SportsLab normative table in mixed-gender groups.
  - Project **Tab 2 (Leaderboards & Norms)** and toggle **Auto-Cycle Big Screen (7s)** so podiums and shaded normative zones rotate live while students circulate! Use **`Show: All (Mixed) | Male | Female`** to compare mixed or single-group tables.
- **Debrief & Takeaway Report (10 mins):**
  - Open **Tab 3 (All-Round & Radar)** to celebrate All-Round leaders and inspect anonymous 8-component Fitness Radars (linking to sport specificity).
  - Open **Tab 4 (Class Profile & Norm Sheets)** to discuss **Validity**, **Reliability**, and **Field vs. Lab testing**.
  - On **Tab 5 (Wrap-Up & Report)**, export the 1-page **School Takeaway Report** (PDF or `.html`) containing anonymous class means, gender-specific general population normative ratings, and classroom discussion questions, save **Raw Stats (.txt)**, and click **Wipe Session Memory**.

---

## Part 3B: Printable Student Field Testing Recording Card

### SportsLab @ CCCU — 12-Station Field Testing Scorecard
**Name (keep on paper only):** \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ &nbsp;&nbsp; **My Anonymous Bib #:** \_\_\_\_\_\_\_\_ &nbsp;&nbsp; **Date:** \_\_\_\_\_\_\_\_\_\_\_

| # | Station / Field Test | Fitness Component | My Best Score | SportsLab Norm Rating |
|---|---|---|---|---|
| 1 | **Standing Broad Jump** (`m`) | Power *(Skill)* | \_\_\_\_\_\_ m | \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ |
| 2 | **Standing Vertical Jump** (`cm`) | Power *(Skill)* | \_\_\_\_\_\_ cm | \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ |
| 3 | **Speed Bounce** (`30 s`) | Agility / Speed *(Skill)* | \_\_\_\_\_\_ bounces | \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ |
| 4 | **Grip Strength Dynamometer** (`kg`) | Muscular Strength *(Health)* | \_\_\_\_\_\_ kg | \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ |
| 5 | **Back & Leg Strength** (`kg` — *50% warm-up × 3 first!*) | Muscular Strength *(Health)* | \_\_\_\_\_\_ kg | \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ |
| 6 | **Reaction Time — Ruler Drop** (`cm`, *lowest wins*) | Reaction Time *(Skill)* | \_\_\_\_\_\_ cm | \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ |
| 7 | **Y-Balance Test** (`Ant + PM + PL` sum in `cm`) | Dynamic Balance *(Skill)* | \_\_\_\_\_\_ cm | \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ |
| 8 | **Balance Stork Test** (`s`, *shoes off*) | Static Balance *(Skill)* | \_\_\_\_\_\_ s | \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ |
| 9 | **Alternating Wall Toss** (`30 s`) | Coordination *(Skill)* | \_\_\_\_\_\_ catches | \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ |
| 10 | **Sit and Reach Test** (`cm`, *shoes off*) | Flexibility *(Health)* | \_\_\_\_\_\_ cm | \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ |
| 11 | **Sit-Ups Test** (`30 s`) | Muscular Endurance *(Health)* | \_\_\_\_\_\_ reps | \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ |
| 12 | **Press-Ups Test** (`30 s`) | Muscular Endurance *(Health)* | \_\_\_\_\_\_ reps | \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ |

**Reflection Questions (GCSE / BTEC / A-Level):**
1. **My Top Strength:** Which test gave your highest normative rating, and how does that fitness component help in your main sport?  
   \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_
2. **Priority Area for Development:** Pick one test rated lower than your others and name one specific training method to improve it:  
   \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_
3. **Reliability & Validity:** Name two protocol rules you followed today to ensure your results were valid and reliable:  
   \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_
