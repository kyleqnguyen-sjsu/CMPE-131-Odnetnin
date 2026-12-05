# Odnetnin — SJSU Kart

**Race anytime. Anywhere.** SJSU Kart is a single-player 3D kart racing game built in Unity. It runs in the browser (WebGL), so there is nothing to download, and it uses simple keyboard controls.

It was built for **CMPE 131 (Software Engineering I)** at San Jose State University.

**Play it:** <https://bit.ly/4zCYuYB> (WebGL build on itch.io)

---

## Features

- **One kart, one track.** A 3D race track with a checkpoint-based lap system.
- **Realistic driving model.** The kart uses real units (horsepower, mph, g-force, degrees), with starting numbers modeled on a Dodge Challenger SRT Hellcat.
- **Drifting.** Hold Space while steering to slide the tail out and hold the slide with counter-steer.
- **KART Assists.** Traction control, ABS, a speed-sensitive steering limit, stability control and drift assist keep the kart controllable (see [How the driving works](#how-the-driving-works)).
- **Lap and time tracking.** A lap counter and race timer, with lap times saved between sessions.
- **Camera.** Third-person cinematic follow camera with dead zones, a side camera angle, and a field of view that widens with speed.
- **Audio.** Background music, adjustable volume, and an engine sound whose pitch rises with speed.
- **Menus and HUD.** Main menu, pause menu, controls page, volume and camera (FOV) settings, and a live HUD with speed, laps and timer.
- **Recovery tools.** Hold-to-respawn at the last safe spot on the track and hold-to-restart, so you never get stuck.

## Controls

| Key | Action |
|---|---|
| **W** | Accelerate |
| **S** | Brake / reverse |
| **A / D** | Steer left / right |
| **Space** | Drift (hold while steering) |
| **C** | Change camera view |
| **Hold 1** | Respawn at the last safe spot |
| **Hold R** | Restart the race |
| **Hold P** | Pause |
| **Esc** | Open or close the pause menu / go back in menus |

Respawn, restart and pause are *hold-to-activate*, so you can't trigger them by accident.

## How the driving works

Every physics step, `Kart Controller.cs` runs these jobs in order:

1. **Drift:** decides whether the kart is drifting and sets rear tire grip.
2. **Steering:** turns the front wheels.
3. **Pedals:** applies engine power and brakes.
4. **Stability:** stops the kart from spinning out.

The assists watch how much each tire is slipping and only step in when grip is being lost. Below about 11 mph they stay off, because slip readings are unreliable at low speed.

| Assist | What it does |
|---|---|
| **Traction Control (TCS)** | Cuts engine torque when the rear wheels spin. |
| **ABS** | Eases the brake on any wheel that starts to lock, so it keeps gripping and steering. |
| **Speed-sensitive steering limit** | Shrinks the maximum steering angle as speed rises, based on the physics of a turn, so the front tires don't just slide. |
| **Stability Control (SC)** | If the nose points more than 10° away from the direction of travel, applies a corrective yaw torque. |
| **Drift Assist (DA)** | While drifting, lowers rear grip and adds counter-steer so you hold the slide instead of fighting it. |

Traction control, stability control and the steering relief are skipped during a drift, so Space still gives you a slide.

The settings at the top of `Kart Controller.cs` (engine power, top speed, braking, grip, steering angle) are documented in the comments for quick tuning.

## Getting started

### Requirements

- **Unity 6000.5.9f1** (Unity 6). Use this exact version to avoid compatibility problems.
- Universal Render Pipeline (URP) and the Input System package (both included in the project).
- A desktop browser with WebGL support to play the web build.

### Run in the Unity Editor

1. Clone the repository:
   ```
   git clone https://github.com/kyleqnguyen-sjsu/CMPE-131-Odnetnin.git
   ```
2. Add the folder in Unity Hub and open it with Unity 6000.5.9f1.
3. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

The Build Settings scene order is `MainMenu` → `CombinedScene` (the race track).

### Build for the web

1. In Unity, go to **File → Build Profiles** and choose **Web**.
2. Make sure `MainMenu` and `CombinedScene` are in the scene list.
3. Build, then upload the output folder to a host such as itch.io.

The repository also contains prebuilt WebGL output in `SJSU-Kart/` and `SJSU-Kart-BetaRelease/`.

## Project structure

```
Assets/
├── Scenes/            MainMenu, CombinedScene (race), PhotoMode (dev-only)
├── Script/
│   ├── Kart Controller.cs   Driving physics and assists
│   ├── Kart Camera.cs       Follow camera
│   ├── SpeedFOV.cs          Field of view that changes with speed
│   ├── CameraSettings.cs    Saved FOV settings
│   ├── RaceCheckpoint.cs    Checkpoints
│   ├── LapCounter.cs        Lap progress
│   ├── Race Timer.cs        Race timer
│   ├── LapDataSO.cs         Lap data (ScriptableObject)
│   ├── LapSaveSystem.cs     Saves lap times (PlayerPrefs)
│   ├── SpeedHUD.cs          Speed display
│   ├── GameController.cs    Hold-to-restart and hold-to-pause
│   ├── Menu/                Main menu, pause menu, race HUD, volume
│   └── PhotoMode/           Dev-only photo mode tools
├── Audio/             Music and engine sounds
├── Prefabs/           Car, checkpoints, race HUD
├── Racing Car/        Car model and paint materials
└── Race track/        Track model and materials
```

### Checkpoints and laps

Checkpoints have IDs. The kart must pass them in order, and the lap count only goes up when it crosses the master checkpoint after a full circuit. Lap times are saved through a ScriptableObject into `PlayerPrefs`, and loaded again on later runs. The track, save system and car are separate, so new tracks and cars can be added without rewriting the rest.

### Photo Mode (developers only)

`Assets/Scenes/PhotoMode.unity` is an internal scene for marketing shots and is not in the Build Settings, so players can't reach it. It has a free camera, filters, camera effects (depth of field, ambient occlusion, bloom and more), and a car that can be placed, repainted, steered and aligned to the surface. It only runs in the Editor or a Development Build. Screenshots are saved to `Screenshots/`.

## Testing

- **Unit:** keyboard input, car physics, lap tracking and the race timer.
- **Component:** controller to physics, checkpoints to lap system, and the HUD.
- **System:** a full time-trial race, track and collisions, camera behavior and WebGL stability.
- **Release:** final build checks with no high-severity defects.

Testing was done in the Unity Editor and on the WebGL build hosted on itch.io. Bugs were tracked in a shared Google Sheet with a severity rating (Low, Medium or High) and steps to reproduce.

### Known issue

Driving the track backwards enough times can incorrectly trigger lap progress.

## Roadmap

- More maps (including an SJSU campus map)
- More cars
- More checkpoints and a better tracking system
- Multiplayer mode
- Better car stability and assists

## Team

| Role | Name |
|---|---|
| Project Manager | Kyle Nguyen |
| Product Marketing Manager | Johnny Rollins |
| System Architect (SA) | Hemang Mehra |
| Developer | Thanh Nguyen |
| Developer | Phuong Le Duy Trinh |
| QA | Jason Yeh |

## Credits

The project includes third-party art and audio (the `ARCADE - FREE Racing Car` package, track assets and sound files). Check each asset's license before reusing or redistributing them.
