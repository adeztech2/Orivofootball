# Scene and Prefab Setup

## 1. Create the scene
Create `Assets/Scenes/PrototypeMatch.unity` and save it.

Suggested hierarchy:
- `MatchSystems`
  - `MatchManager` (attach `MatchManager.cs`)
- `Pitch` (Plane, scale approximately 5, 1, 8; create your own marked pitch mesh/material)
- `Ball` (Sphere, scale 0.22; SphereCollider + Rigidbody + `BallController`)
- `HomeTeam` (empty GameObject)
- `AwayTeam` (empty GameObject)
- `Main Camera` (`CameraFollow`)
- `Canvas`
  - `PassButton`
  - `ShootButton`
  - `SprintButton`
  - `SwitchButton` (optional future hook)

## 2. Player prefab
1. Create a Capsule named `Player`.
2. Add `CharacterController` (height 1.8, radius 0.35, center Y 0.9).
3. Add `PlayerController`.
4. Add `SimpleTeamAI` only to AI-controlled players. Do not add it to the human-controlled player.
5. Assign the Ball object to the `ball` field in `PlayerController`.
6. Give each player a `homePosition` via the Inspector (or place the AI and use its starting position).
7. Duplicate players to create a small test team. For an 11v11 test, create 11 per side and assign AI to all except the controlled player.

## 3. Ball
- SphereCollider: enabled
- Rigidbody: mass 0.43, drag 0.05, angular drag 0.05
- Collision Detection: Continuous Dynamic
- Interpolate: Interpolate
- Assign the ball to every player controller.
- Tune `kickForce`, `passForce`, and `shootForce` in the Inspector.

## 4. Camera
Attach `CameraFollow` to Main Camera and assign the human player as `target`.
Suggested position offset: (0, 8, -10), follow speed: 5.

## 5. Match manager
Attach `MatchManager` to an empty object. Set `matchDurationSeconds` to 300 for a five-minute prototype. Assign optional UI Text references if using legacy UI Text. You can instead connect your own TextMeshPro UI via a small adapter.

## 6. Mobile controls
Add `MobileControlsUI` to a Canvas object. Assign the controlled player.
Connect Button OnClick:
- Pass -> `Pass()`
- Shoot -> `Shoot()`
- Sprint -> `ToggleSprint()`
- Clear sprint on Pointer Up using an EventTrigger or custom pointer handler.

For a joystick, forward the normalized direction to `SetMoveInput(Vector2)` while dragging and call `ClearMoveInput()` when released. Ensure the joystick graphic clamps its knob within its background.

## 7. First playable milestone
Do not start with online multiplayer. First make this offline test reliable:
- One pitch, one ball, one controlled player
- At least one AI opponent and one AI teammate
- Movement, pass, shot, ball collisions
- Goal trigger volumes that call `MatchManager.AddGoal(homeTeam)`
- Match timer and result display
Then expand to 22 players, goalkeeper logic, tactics, animations and match rules.
