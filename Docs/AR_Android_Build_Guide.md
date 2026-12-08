# SwarmLab — Android AR Build Guide

Put the swarm lab on your real floor and walk among the robots, through your phone's camera.

You only do this setup **once**. After that, every change is just "Build and Run".

---

## 0. One-time: things on the phone

1. On your Android phone: **Settings → About phone → tap "Build number" 7 times** to unlock Developer options.
2. **Settings → System → Developer options → turn on "USB debugging".**
3. Plug the phone into the PC with a USB cable. When the phone asks **"Allow USB debugging?"**, tap **Allow**.
4. Your phone must support **ARCore** (almost every phone from the last ~6 years does). If unsure, install "Google Play Services for AR" from the Play Store — it's free.

---

## 1. One-time: Unity setup

### 1a. Add the Android module (if you haven't already)
Unity Hub → **Installs** → the ⋯ next to your Unity version → **Add modules** → tick **Android Build Support** (and its sub-items **Android SDK & NDK Tools**, **OpenJDK**) → Install. *(Big download, ~2–4 GB. Let it finish.)*

### 1b. Switch the project to Android
In Unity: **File → Build Profiles** (or **Build Settings**) → select **Android** → **Switch Platform**. Wait for it to re-import (one-time, a few minutes).

### 1c. Turn on ARCore
**Edit → Project Settings → XR Plug-in Management**:
- If it asks to install the package, click install.
- Click the **Android tab** (little robot icon).
- Tick **ARCore**.

### 1d. Required player settings
Still in **Project Settings → Player → Android → Other Settings**:
- **Graphics APIs**: remove **Vulkan** if present, leave **OpenGLES3** only. *(ARCore is happiest on GLES3.)*
- **Minimum API Level**: **Android 7.0 (API 24)** or higher.
- **Scripting Backend**: **IL2CPP**, and under **Target Architectures** tick **ARM64**. *(Play/Build won't deploy without ARM64.)*

---

## 2. Build the AR scene (do this once)

1. Make a new empty scene: **File → New Scene → Basic (URP)** → save it as `Assets/Scenes/SwarmLab_AR.unity`.
2. Create the AR rig from Unity's own menu (this wires up camera tracking correctly):
   - **GameObject → XR → AR Session**
   - **GameObject → XR → XR Origin (AR)**
3. Run the helper: top menu **SwarmLab → Finish AR Scene**.
   - It adds the plane + raycast managers, the tap-to-place swarm controller (`AR_Root`), and the touch dashboard, and removes the default camera.
4. **Save the scene** (Ctrl+S).

> If it pops a dialog saying "No XR Origin found", you skipped step 2 — create the rig, then run **SwarmLab → Finish AR Scene** again.

---

## 3. Put it on your phone

1. **File → Build Profiles / Build Settings** → **Scene List** → **Add Open Scenes** so `SwarmLab_AR` is ticked (and it's the one that loads — drag it to the top).
2. With the phone plugged in and USB debugging allowed: click **Build And Run**.
3. Pick a folder for the `.apk` (anywhere, e.g. `Builds/`), hit Save.
4. First build takes a while (IL2CPP compile). It installs and launches on the phone automatically.

---

## 4. Using the app

- Point the camera at your **floor** and move the phone slowly — ARCore finds the surface (you'll see it detect a plane).
- **Tap the floor** → the swarm lab drops there at ~1.5 m across.
- **Walk around and into it** — the robots stay anchored to that spot. Crouch and you're among them.
- **Tap again** anywhere to move the lab.
- The **on-screen buttons** switch experiments (Flocking, Rendezvous, Coverage, Foraging, Formation, Search & Rescue), inject faults (kill robots, jam comms), and export the CSV.

---

## 5. Re-building after a code change
Just **File → Build And Run** again. Steps 0–2 never need repeating.

---

## Troubleshooting
| Symptom | Fix |
|---|---|
| Black screen / no camera | Camera permission — the app asks on first launch, tap Allow. Re-launch if you missed it. |
| "Build And Run" greyed out | Phone not detected: re-plug USB, re-confirm "Allow USB debugging", check the cable is data-capable. |
| Robots don't appear after tapping | Keep moving the phone over a textured floor first so a plane is detected; tap the detected surface. |
| Gradle / SDK errors | Project Settings → Player → check Minimum API 24+, IL2CPP + ARM64, GLES3 only. |
