# Sprite Flight

A small 2D survival/dodge game made in Unity. The player holds the left mouse button to turn
the ship toward the cursor and thrust. Score goes up with time survived (elapsed seconds x 10).
Hitting anything (an obstacle or a wall) destroys the ship, plays an explosion, and shows a Restart button
that reloads the scene.

## Tech stack
- **Unity 6000.6.4f1** (Unity 6), **URP 2D** renderer
- **Input System** package (new input), e.g. `Mouse.current`. There is no touch support yet.
- **UI Toolkit** (UIDocument + UXML), not uGUI, for the HUD
- 2D physics with zero gravity everywhere, so everything moves like it's in space

## Deployment (important)
- The game is shipped as a **Web (WebGL) build** and uploaded to **Unity Play**. The user tests there.
- Screen size and aspect ratio **vary**: the embedded frame on the Unity Play page, fullscreen on any monitor,
  and mobile. The project's default web canvas is 960x600 (`ProjectSettings.asset`: `defaultScreenWidthWeb/HeightWeb`).
- Build profiles: `Assets/Settings/Build Profiles/Web.asset`, `Windows.asset`.
- The Editor Game view is often wide "Free Aspect", which hides aspect-ratio bugs. **Test in Game view at
  960x600, 16:9, 4:3 and portrait (1080x1920)** before rebuilding.

## Project layout
| Path | Purpose |
|---|---|
| `Assets/Scenes/game.unity` | The only gameplay scene |
| `Assets/Scenes/Scripts/PlayerController.cs` | Input, thrust, score, HUD hookup, death and restart |
| `Assets/Scenes/Scripts/Obstacle.cs` | Random size (0.5–2) and random initial push (50–150 force) on Start |
| `Assets/Scenes/Scripts/ScreenBorders.cs` | Fits the 4 walls to the camera's view edges and re-fits them on resize; pulls stray bodies back inside |
| `Assets/Prefabs/obstacle.prefab` | Obstacle (Rigidbody2D + collider + `Obstacle`) |
| `Assets/Prefabs/ExplosionEffect.prefab` | Particle effect spawned when the player dies |
| `Assets/Materials/Phys_Bouncy.physicsMaterial2D` | Bounciness 1, friction 0.4, so obstacles keep bouncing |
| `Assets/UI/UILayout.uxml` | HUD: `ScoreLabel` and `RestartButton` (the code looks both up by name) |
| `Assets/UI Toolkit/PanelSettings.asset` | Scale With Screen Size, reference 1200x800, matches width |
| `Assets/Welcome/`, `Assets/Settings/Scenes/URP2DSceneTemplate.unity` | Unused leftovers from the 2D template |

Note: the scripts live in `Assets/Scenes/Scripts/`, not `Assets/Scripts/`.

## Scene setup (game.unity)
- **Main Camera**: orthographic, size 7.5, at (0.1, 0.1). The visible height is always 15 units; the width is 15 x aspect.
- **Player**: `PlayerController` (thrustForce 2, scoreMultiplier 10), a Rigidbody2D, and references to the UIDocument
  and ExplosionEffect.
- **Borders**: parent of `Border_top`, `Border_bottom`, `Border_left` and `Border_right`, which are white 1x1 square
  sprites with BoxCollider2D, scaled up. The `ScreenBorders` component on `Borders` positions them at runtime, so their
  positions in the scene don't matter.
- **Obstacles**: 6 hand-placed `obstacle` prefab instances. Some start outside a 16:10 view, and `ScreenBorders`
  clamps them inside.
- **GameUI**: UIDocument using `UILayout.uxml` + `PanelSettings`.

## Conventions / rules for changes
- Keep anything that depends on layout or the camera **independent of resolution and aspect ratio**. Derive positions from
  `Camera.main.orthographicSize` and `Camera.main.aspect`, never from hard-coded world coordinates near the screen edges.
- HUD text must stay readable over the white walls. `ScoreLabel` has a dark semi-transparent background for this reason.
- **No per-frame `Debug.Log`**: it is very slow in WebGL builds.
- When editing `.unity` / `.prefab` YAML by hand, keep fileIDs unique and create a `.meta` file (with a new GUID)
  for every new script.
- The user reviews changes in the Editor and then on Unity Play. Remind them to rebuild and re-upload for web changes.

## Known issues / ideas
- Thrust is applied in `Update` instead of `FixedUpdate`, so it depends on frame rate.
- `Mouse.current` is used without a null check, and there are no touch controls (mobile web).
- Touching a wall kills the player (any collision triggers death).
- The obstacles are fixed and hand-placed. Ideas: random spawn positions, spawning over time / difficulty ramp,
  a saved high score (PlayerPrefs), and audio.
- The code formatting/indentation in `PlayerController.cs` is inconsistent.
