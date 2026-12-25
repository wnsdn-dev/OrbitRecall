# OrbitRecall

A spatial memory prototype for PICO. Watch the gold spheres, then repeat their order. The constellation spans three depth planes. A miss reveals the expected target and resets the sequence. Your longest cleared round stays on the device.

## Desktop smoke test

1. Install Git and Unity 2022.3.62f1 with Android Build Support. Open the repository root in Unity Hub. Allow the PICO Integration package to resolve.
2. Use the built-in render pipeline. Set Active Input Handling to Both and restart if prompted. Create and save a basic 3D scene with a MainCamera. The game bootstraps after scene load.
3. Press Play. Wait for REPEAT, then click the sphere that flashed. Check that the sequence grows by one. Intentionally miss and verify the gold correction and saved best after restart.

## PICO test plan

Switch to Android, select IL2CPP and ARM64, enable PICO under XR Plug-in Management and run project validation. Use a tracked XR Origin with one MainCamera and device tracking. Include Unlit/Color in Always Included Shaders. Add the saved scene to Build Settings. Build and run on the target emulator or headset.

Look at a target for 650 ms or use the right trigger while facing it. Look away between selections. Check alignment at both near and far targets, controller vibration and restart behavior.

## Status

AI-assisted prototype. Scene creation, loader setup, build and on-device verification are pending. No APK is included.
