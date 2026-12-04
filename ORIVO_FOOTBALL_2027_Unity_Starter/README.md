# ORIVO FOOTBALL 2027 — Unity Starter Project

**ADEZ TECH** · Android-first · Unity 6 · C# · 3D football prototype

This package is a **starter source project**, not a finished commercial game or APK. It provides a clean foundation for the first offline-match milestone. You must create/import the project in Unity, add licensed/original 3D assets, configure scenes and prefabs, then build and test on Android.

## Included
- Third-person footballer movement using `CharacterController`
- Ball Rigidbody setup and kick/pass/shoot actions
- Match clock and score tracking
- Basic follow camera
- Simple autonomous player movement toward tactical home positions / ball
- Mobile UI button hooks and joystick-style movement API
- Setup guide and Android build checklist

## Not included yet
- Finished 22-player match with polished animations and tactics
- Licensed club/player names, likenesses, kits, stadiums or commentary
- Production goalkeeper AI, referees, fouls, offside, set pieces or replay system
- Career, tournament save progression, online multiplayer, backend or admin panel
- A compiled or device-tested APK

## Quick start
1. Install **Unity 6 LTS** using Unity Hub. Include Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Create a new **3D (URP)** project named `ORIVO_FOOTBALL_2027`.
3. Close Unity and copy this package's `Assets/` folder into the new project folder, merging if prompted.
4. Reopen Unity and allow scripts to compile.
5. Follow `Documentation/SCENE_SETUP.md` to create the pitch, player, ball, camera and UI.
6. Press Play and test keyboard controls in the Editor.
7. Configure Android Player Settings and build an ARM64 APK only after testing.

## Prototype controls
Editor keyboard:
- WASD / Arrow keys: move
- Left Shift: sprint
- Space: kick the ball (when close)
- Q: pass
- E: shoot

Mobile:
- Add UI buttons and connect their `OnClick` events to `MobileControlsUI` methods.
- A virtual joystick can call `SetMoveInput(Vector2)` / `ClearMoveInput()` from pointer-drag events. The included API is ready for a joystick UI, but the visual joystick prefab is not included.

## Important
Use only original or properly licensed assets and player/team identities. Do not copy eFootball/PES assets, code, branding or likenesses. This starter uses primitive/placeholder geometry until you add your own assets.
