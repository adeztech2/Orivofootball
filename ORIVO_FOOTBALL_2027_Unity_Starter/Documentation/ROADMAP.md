# ORIVO FOOTBALL 2027 — Development Roadmap

## Milestone 1 — Offline vertical slice
- Build a marked pitch and simple stadium environment.
- Create player and ball prefabs with original placeholder assets.
- Add one controllable player, AI teammate and AI opponent.
- Add goal triggers, score, timer, restart and results screen.
- Validate movement, collision, passing and shooting on a real Android phone.

## Milestone 2 — 11v11 foundation
- Formation positions and team-side logic.
- Player switching and possession awareness.
- Team shape, passing choices and defensive pressure.
- Goalkeeper controller and goal-mouth collision.
- Substitutions and basic match flow.

## Milestone 3 — Football systems
- Fouls, cards, throw-ins, corners, free kicks, penalties and offside.
- Stamina, player attributes, tactical presets and difficulty.
- Animations, foot contact, ball trapping and heading.
- Broadcast and dynamic cameras; replay controls.

## Milestone 4 — Offline modes
- Quick Match, Training, Tournament and Career.
- Local save data with versioning and migration.
- Team/player editor using original or licensed content.

## Milestone 5 — Online (only after offline quality)
- Backend identity, matchmaking, rankings and player profiles.
- Server-authoritative match simulation and anti-cheat validation.
- Reconnect handling, latency compensation and server monitoring.
- Start with a small controlled multiplayer prototype before 11v11.

## Quality gates
- No feature is complete until it works in a built Android app.
- Test on low-, mid- and high-range devices.
- Profile CPU, GPU, memory, battery and thermal behavior.
- Use ARM64 and test both touch controls and supported screen aspect ratios.
