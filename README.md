# AR Balloon Sequence

An Android augmented reality game by [Dibyansh Garg](https://github.com/Dibyansh27). Find and pop the balloons numbered **1 through 10**, in order, before the 60-second timer reaches zero.

![A preview of numbered balloon models 6, 7 and 8 rendered from the Unity project](docs/balloons.webp)

## Play

Look around with the phone and line up the next number with the center of the camera. Tap the on-screen button to pop it. Other numbers stay in play and score no points. The balloons appear at random among 20 positions, drift upward and disappear after ten seconds.

Completing the sequence resets the score, timer and next number for a new round. Running out of time shows the final score and a restart button.

## Open the project

1. Open this folder in Unity 2022.3 LTS with Android Build Support, SDK, NDK and OpenJDK. The original project records 2022.3.0f1.
2. Let Unity resolve the packages in [Packages/manifest.json](Packages/manifest.json), including AR Foundation and ARCore XR Plugin 5.1.3.
3. Open [SampleScene](Assets/Scenes/SampleScene.unity). This is the numbered game scene.
4. Switch to Android in Build Settings. Use Build and Run with an ARCore-compatible phone and allow camera access when prompted.

## Implementation

| Component | Responsibility |
| --- | --- |
| [Ten numbered prefabs](Assets/Items/Balloon%20Prefabs) | Each number has its own model, material, texture and collider. |
| [SpawnScript](Assets/Scripts/SpawnScript.cs) | Chooses a random prefab and spawn point. |
| [BalloonScript](Assets/Scripts/BalloonScript.cs) | Moves balloons, manages their lifetime and tracks the next required number. |
| [ShootScript](Assets/Scripts/ShootScript.cs) | Checks the selected balloon against the sequence and advances the score. |
| [TimerScript](Assets/Scripts/TimerScript.cs) | Handles timeout, restart and completion of the sequence. |

## Verification

Run `python Tools/verify_project.py` to check the scene references, model and texture wiring, numbered prefabs, button bindings and score order. This uses only Python's standard library. For an on-device check, try selecting 2 before 1, complete a full sequence, then let a fresh round time out and restart it.

## Project history

This edition contains the numbered Unity project, with its ten custom balloon models and order-dependent gameplay. Some earlier AR scene, UI and pop sound resources come from [Arjun Rai’s AR-ShootingGame](https://github.com/arjun-rai912/AR-ShootingGame). Those resources remain credited to their respective creators.

The source snapshot keeps the original gameplay code and Unity asset IDs. The C# filenames match their MonoBehaviour classes so that a fresh editor import can attach the scripts. Unused prototype scenes, generic balloons, Unity cloud settings and generated build files are omitted.

