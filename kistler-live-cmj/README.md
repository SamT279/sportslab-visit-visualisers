# SportsLab @ CCCU — Live Kistler CMJ (1000 Hz MARS-Style Engine)

A **330 KB standalone 64-bit Windows `.exe`** that streams live **1000 Hz** vertical ground reaction force ($F_z$) directly from your **Kistler Force Plate (`9287BA` / `9287CA` / `9281`)** via **Kistler `DataServer.DataServer` COM** — **with BioWare completely closed** and **zero Python / Node / admin install required** on the Lab 1 PC.

## Quick Start on the Lab 1 Kistler PC (VH.0.03)
1. Copy **`SportsLab_Kistler_Live_CMJ.exe`** onto the Lab 1 PC (single self-contained file with both CCCU & SportsLab logos and the full dashboard embedded).
2. Make sure **BioWare is closed** and the **Kistler USB DAQ (`USB-2533`) is powered on**.
3. Double-click **`SportsLab_Kistler_Live_CMJ.exe`** — your browser opens the **Technician Control Panel** (`http://127.0.0.1:8765/`).
4. **Select your Plate (`FP1`, `FP2`, or `FP3`) and Pit (`A`–`H`):**
   - The app automatically reads all configured plates and their exact factory calibration sensitivities (`SR1`–`SR4`) from `C:\Kistler\BioWare\XML\Configuration.xml` (without ever modifying BioWare's files!).
   - Click the Pit (`A`–`H`) on the **VH.0.03 Pit Layout Map** (or Pit dropdown) to automatically map the correct cable channels (`Pit A: 1–8`, `B: 9–16`, `C: 17–24`, `D: 25–32`, `E: 33–40`, `F: 41–48`, `G: 49–56`, `H: 57–64`).
   - Click **Connect Plate** *(or **Apply & Switch Plate** at any time to switch plates/pits without opening BioWare!)*.
5. Click **Open Projector Window ↗** and drag that clean, giant-font window onto the lab's second screen (`DISPLAY3 • 1920×1200`).

## Hands-Free School Visit Flow
- **Empty Plate (`IDLE`):** Screen cues *"STEP ONTO PLATE & STAND STILL"*.
- **Pupil Steps On (`WEIGHING`):** Automatically measures quiet standing baseline for 1.0 s (raw body mass stays **shielded** on screen by default).
- **Green Cue + Beep (`READY`):** Flashes green **"READY — JUMP MAXIMALLY!"**.
- **Auto-Capture (`JUMPING → CAPTURED`):** Automatically detects Unweighting → Braking → Propulsion → Flight → Landing, calculates all **MARS-style CMJ variables** (Impulse–Momentum Height, Flight-Time Height, Take-off Velocity, Peak/Mean Force, Peak/Mean Power in `W` & `W/kg`, Countermovement Depth, Time to Take-off, RSI-modified, and Peak Landing Force), updates the live Class Leaderboard, and resets as soon as the pupil steps off.
- **Shortcut:** Press **Spacebar** (or click **Zero / Re-Arm Plate**) any time the plate is empty to re-zero offsets.
- **Safe Shutdown:** Closing the console window automatically stops acquisition and places the Kistler charge amplifier safely back into **Reset (`MeasureOff`)**.

## Testing Without a Force Plate
On any Windows PC without Kistler DataServer installed, double-clicking `SportsLab_Kistler_Live_CMJ.exe` automatically starts the **Built-In 1000 Hz Live Simulator** — click **Simulate Live Jump ▶** to preview the entire hands-free workflow and projector display.

## Rebuilding from Source
Run `powershell -ExecutionPolicy Bypass -File build.ps1` (uses Windows' built-in 64-bit `.NET Framework 4.x` `csc.exe` — zero external toolchains required).
