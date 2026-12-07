# Level 2 and Level 3 Layout Revision — 100 × 100 Units
This revision applies only to the two middle-level layouts. The user clarified the requested final size as **100 × 100 units** and selected **rooms and corridors**, not a maze. Preserve the completed gameplay-first prototype described below.

# Project Overview
- Game Title: Horror Prototype (existing working title).
- High-Level Concept: Enlarge the two collection-and-chase floors into simple connected room layouts with more cube walls. Preserve the password/key objectives and working elevator transitions.
- Players: Single player versus an existing AI monster on each affected floor.
- Inspiration / Reference Games: No new reference requested; readable escape-room corridors.
- Tone / Art Direction: Basic horror graybox using existing cube walls and materials; no custom models or imported art.
- Target Platform: Current Editor target is Android. This layout revision does not change platform, input, XR setup, or build configuration; Android/phone VR readiness is not part of this change.
- Screen Orientation / Resolution: Existing gameplay UI retained unchanged.
- Render Pipeline: Existing URP / PC_RPAsset, Unity 6000.6.3f1. No shared pipeline or lighting asset edits.

# Game Mechanics
## Core Gameplay Loop
Existing loop remains: explore → collect four unique clues or keys → unlock the elevator → enter its cabin → travel to the next scene. New walls create rooms and short branching corridors, breaking monster sightlines without creating an elaborate maze. In MDA terms, the geometry changes exploration and chase dynamics while keeping the mechanics intact; clear routes and room labels support player competence.

## Controls and Input Methods
Retain the existing New Input System player and interaction bindings, player dimensions, movement speed, flashlight behavior, pause and UI. Do not scale the Player, Monster, camera, interactable dimensions, or UI with the floor. The increased floor area naturally increases travel time; no unrequested speed or enemy-difficulty changes.

# UI
Keep HUD, password keypad, pause/death/ending screens and callbacks unchanged. Reposition existing world-space room/elevator signs with the new geometry; optionally add a few plain readable room/corridor signs using the existing font.

```text
Conceptual top-down layout (not a maze; final geometry must remain navigable)
              100-unit floor width
+------------------------------------------------+
|             Elevator / safe lobby              |
|                     exit                       |
| [Room C: item] -- corridor -- [Room D: item]     |
|       |                |               |       |
|       +------ connected turns ----------+      |
| [Room A: item] -- corridor -- [Room B: item]     |
|                 player entry                   |
+------------------------------------------------+
              100-unit floor length
```
Use a main spine and connected side passages, with approximately four main search rooms and several additional partition segments per scene. Give Level3 a different doorway/branch arrangement so it is not an exact copy of Level2.

# Key Asset & Context
- `Assets/Scenes/Level2.unity`: existing password floor and cube environment.
- `Assets/Scenes/Level3.unity`: existing key floor; active during inspection.
- `Assets/HorrorPrototype/Navigation/Level2.asset` and `Level3.asset`: rebake after geometry changes and preserve scene references.
- New `Assets/HorrorPrototype/Editor/RoomCorridorLayoutUpdater.cs`: focused, rerunnable layout updater; modify existing roots/components in place instead of invoking the initial scene builder, which refuses populated scenes. Only create new named partition walls/signs where needed; reruns must not duplicate them.
- `Assets/HorrorPrototype/README.md`: document the new dimensions, routes and relocated safe-lobby coordinates.
- Existing `PrototypeMonster.cs` has serialized `_safeLobbyZ = 14.8` and `PlayerSafe` compares the player's world z. Change only this serialized value on the two scene instances to match the relocated lobby; do not change shared defaults for unrelated levels.
- Existing `PrototypeObject.cs` checks `_cabin.bounds.Contains(player.position + Vector3.up)`, caches left/right door closed positions in Awake, and requires the floor gate before travel. Move cabin, doors, travel button and associated signs coherently, maintaining their dimensions and references.
- Inspection found **no Unity Terrain component** in loaded Level3. Its cube floor is currently **16 × 24 units** (384 square units). The requested 100 × 100 floor is 10,000 square units: an enlargement, not a quarter of the current floor. Do not create or modify a Terrain asset just to satisfy the wording.
- Existing walls: four outer walls, two dividers and two lobby segments; existing monster patrol points and collectibles currently fit the old floor. They must be relocated, not left clustered in one corner.
- Retain all existing item IDs, digit indices, code, required counts, script/component references, replacement Visual children and scene-transition destinations.

# Implementation Steps
1. **Preflight and impact analysis.** Inspect both scene hierarchies, existing geometry, NavMesh surfaces/agent type, obstacles/modifiers, patrol markers, script references and user replacement work. Run dependency/dependent analysis on the two scenes, NavMesh assets and any files to edit. Preserve unsaved user changes; do not overwrite a dirty scene blindly. Dependency: approval of this revision.
2. **Create the focused layout updater.** In `RoomCorridorLayoutUpdater.cs`, target Level2/Level3 explicitly and update named existing objects safely. Set cube floor to 100 × 100 with existing thickness. Suggested bounds: x = −50 to 50, z = 0 to 100, floor center (0, existing y, 50). Resize/reposition outer boundary walls at the corresponding edges while keeping human-scale wall height/thickness. Leave global prototype root scale at one. Dependency: Step1.
3. **Build rooms and corridors in Level2.** Reuse existing dividers, add named cube partitions for four connected search rooms with a main corridor and side connections. Target approximately 20–28 total boundary/partition wall segments rather than the old eight; final count follows doorway geometry. Keep main passages roughly 4–6 units wide, doorways at least 2 units clear, and no unavoidable disconnected rooms. Relocate four clue roots into separate rooms, maintain accessible interaction approaches, place keypad near the elevator entry, and move player spawn into a clear entry area. Dependency: Step2.
4. **Build a related but distinct Level3 layout.** Apply the same 100 × 100 footprint, with different room openings or branch offsets. Relocate four existing key roots into separate reachable rooms, preserve IDs and counts, and keep safe spawn clear of monster immediate detection. Dependency: Steps2–3.
5. **Relocate elevators and navigation markers.** Move both existing elevator assemblies to the far end of their floors, retaining cabin/door/button dimensions and alignments. Suggested safe-lobby boundary z = 90; set each scene monster's `_safeLobbyZ` to the chosen boundary and reposition/resize `SafeLobby_NoEnemyNav` to cover the full safe area. Reposition monster spawn and patrol markers in traversable non-safe rooms/corridors. Preserve left/right door references, gate checks and Level2→Level3 / Level3→Level4 destinations. Dependency: Steps3–4.
6. **Rebake navigation and save.** Rebake each affected NavMeshSurface using its existing matching agent type and collider geometry setup. Ensure all required room paths are connected, no patrol point is on a wall, and the safe lobby stays excluded. Update/save existing NavMesh assets using a supported editor workflow, without orphaning scene references or leaving a runtime-only bake. Save both scenes. Dependency: Step5.
7. **Verify and document.** Check numerical floor/wall bounds, wall-count increase, all item approaches, player/monster scale, door/cabin alignment and scene references. Capture top/isometric layouts and inspect for unintended overlaps. Test reachable paths and runtime chase/wall occlusion, collection gates, safe lobby and both elevator transitions after all edits. Update README with dimensions and safe-lobby location. Restore the user's originally loaded scene and any temporary testing settings. Dependency: Step6.

# Verification & Testing
- Each affected floor measures 100 × 100 in world x/z; collision covers the intended floor; perimeter walls agree with those bounds.
- Additional partitions create connected rooms/corridors, not sealed objectives or a one-way dead end with no escape route. No wall encloses a clue/key or overlaps a spawn/patrol marker.
- Paths exist from entry to each item and to the elevator lobby entrance; existing NavMesh radius/height fit doorways and corridors.
- Monster patrol/chase operates across the new layout, walls block sight, and no agent starts off NavMesh or enters/captures within the safe lobby.
- Four clues plus the exact code still unlock Level2; four distinct keys still unlock Level3; wrong/incomplete objectives do not permit elevator travel.
- Player can physically approach and operate keypad/travel panels within the unchanged interaction range; cabin occupancy gate and sliding-door movement remain valid.
- Scene loads still lead Level2→Level3→Level4; retry restores the correct floor. No UI/puzzle component references, item IDs or digit indices are lost.
- Levels1/4, menus, input backend, platform/XR settings, shared rendering assets and custom visual replacements remain unchanged.
- Save assets, inspect Console for errors, and report any hardware-dependent tests that were not performed. Do not claim an Android build or phone VR test passed from layout/Editor checks.

# Previous Gameplay-First Revision
# Current Execution Revision — Gameplay First (approved by user)
This section supersedes conflicting VR/platform and physical-hand requirements in the historical plan below. User chose “Gameplay first (recommended)” and requested completing the whole simple prototype with cubes/empties and separate scenes. Phone VR, Cardboard installation, Android builds, teleport and tracked hands are deferred, not blockers.

## Execution Scope
Use existing Assets/Scenes/Starting_Menu.unity, Level1.unity, Level2.unity, Level3.unity, Level4.unity and Death_Menu.unity. They currently contain default cameras/lights only; no gameplay scripts exist. Preserve defaults and shared URP assets. Add identifiable Prototype roots and reuse existing Main Camera without deleting existing objects. New Input System: keyboard/mouse plus PS4-compatible Gamepad bindings. WASD/left stick move; mouse/right stick look; E/Cross interact; F/Square flashlight; Escape/Options pause; W/left stick climbs when attached. Mouse cursor for menu/keypad, gamepad UI navigation. No generated/custom models or new packages.
- Starting menu: Start, Controls, Quit.
- Level1: safe ordered tutorial for moving, looking, collecting a practice cube, flashlight and a short button-based ladder; exit to Level2.
- Level2: collect four indexed clues; all four plus correct four-digit string unlock elevator. World-space keypad opens usable screen-space input UI. One slow capsule monster.
- Level3: four unique key cubes unlock elevator to Level4. One slow capsule monster.
- Level4: dark room, camera flashlight, four wood cubes, repair ladder then hold forward to climb to upper landing; ending menu. No monster during climbing.
- Elevators: explicit cabin occupancy, locked feedback, sliding door, guarded fade/async scene transition. Enemy cannot capture in safe lobby.
- Monster: baked NavMesh, patrol/chase/lost-sight, wall-occluded sight and catch checks, current-floor death/retry via Death_Menu.
- Pause, HUD, objective counters, retry/main menu, escape/restart; no combat/save/randomization/batteries.

## Execution Steps / Todos
1. Inspect recovered scenes, input and dependencies; prepare primitive-only foundation and fonts.
2. Implement player controller and interaction contracts with existing New Input System.
3. Implement objectives, guarded scene flow and pause state.
4. Implement menu/HUD/keypad/death/ending UI.
5. Build Level1 tutorial and starting/death menus.
6. Build Level2 clues/keypad/elevator.
7. Build Level3 keys/elevator.
8. Build Level4 flashlight/wood/repairable climb ladder.
9. Add and bake simple patrol/chase enemies for Levels2/3.
10. Verify all mechanics, UI and scene transitions; document controls and replacement workflow. Runtime tests only after implementation; no phone/headset verification claimed. Save scenes in each wiring command. Keep six scenes enabled in build list with Starting_Menu first. No standalone build requested for this gameplay-first iteration.

## Verification
Compile every script incrementally. Test uniqueness, wrong code/leading zeros/all-clues gate, key/wood gates, ladder repair versus actual completion, tutorial tasks, camera/collider references, cabin occupancy, NavMesh path/sight/capture/safe lobby, pause, retry and complete scene sequence. Capture scene structure and UI. Report any runtime/environment limitations explicitly.

# Historical Plan (superseded where conflicting)
# Project Overview
- Game Title: VR Horror Prototype (working title; user has no title yet).
- High-Level Concept: A short, single-player Android phone-viewer VR escape game with a PS4 controller.

## Approved Hardware Revision — supersedes conflicting PC VR requirements below
The user clarified the hardware is an Android phone in a simple viewer, controlled by a PS4 controller, and explicitly approved adapting to Cardboard VR and button-based climbing. No tracked hands are available. The original PC VR plan below remains historical context, but all implementation follows this revision:
- Target Android using Google Cardboard XR Plugin, not Standalone OpenXR. Keep installed XRI/OpenXR packages untouched but do not enable PC OpenXR for the Android build. Verify Cardboard compatibility and setup from its actual package and current official quickstart. Android Build Support is installed. Unity 6000.6.3f1 satisfies the quickstart minimum Unity 6000.0.23f1. Exact phone/viewer model is still unknown.
- VR rig: one head-tracked camera, CharacterController, gaze reticle and event-driven New Input System gamepad actions. PS4 paired to Android via Bluetooth: left stick move, right stick snap turn, Cross interact/gaze UI, Square flashlight, Options pause, Triangle recenter, Circle cancel/back. Keyboard/mouse fallback is for Editor development only.
- Replace direct/ray controller grabs with look-and-press collection, automatically banking unique items once. Flashlight is head-aimed and toggled by Square; no held object, tracked hands, or flashlight docking needed.
- Replace physical climbing and Climb Provider with an explicitly activated ladder: four wood pieces repair it; after repair, interact at the base and hold forward to climb, back to descend, Circle cancel. Keep head rotation free, constrain ladder position, and finish only at the upper landing. Tutorial teaches button-based climbing on a short practice ladder.
- World-space uGUI menu/keypad operated by gaze + Cross with large targets. No tracked-device UI module required; gaze event handling must honor wall occlusion.
- Simplify comfort alternative to gaze-targeted teleport via an explicit input/mode, restricted to permitted floor surfaces and disabled during climb, pause, transition, and ending. Do not teleport onto the ladder landing or bypass elevator gates.
- Keep four new level scenes, password + four clues, four keys, two gated elevator transitions, four woods, simple patrol/chase enemies on Levels 2/3, current-level retry, menu/pause/ending, plain primitives, and no generated/custom models.
- Use scene-local mobile-friendly URP lighting: very few realtime lights, no expensive postprocessing or shadow dependence, head flashlight in Level 4. Do not modify shared PC pipeline assets as a shortcut; validate the Android-assigned pipeline.
- Implement in the original ten slices: (1) Android/Cardboard setup; (2) phone/gamepad rig and sandbox; (3) objectives/flow; (4) gaze UI; (5) tutorial; (6) password/elevator; (7) keys; (8) flashlight/wood/button ladder; (9) enemies; (10) integration/tests/documentation.
- Verification is at the end of all implementation, not while scenes are still changing. Automated logic, layout, input configuration and build validation are possible in Editor; stereo head tracking, PS4 Bluetooth input, comfort and mobile frame time require the user's phone. Do not claim hardware checks passed without running them. Build an Android APK if required toolchain is available; report a concrete blocker if not.
- References: https://developers.google.com/cardboard/develop/unity/quickstart ; package versions and build requirements must be recorded from actual installed state.

- Players: Single player, with one simple AI pursuer in the middle levels.
- Inspiration / Reference Games: No specific reference requested; use familiar escape-room puzzle conventions rather than copying a commercial game.
- Tone / Art Direction: Simple atmospheric horror, readable objectives, graybox rooms. Only Unity primitive shapes and plain materials; no generated/imported custom models, rigging, character animation, or asset-store packs.
- Target Platform: Windows 64-bit PC VR, OpenXR headset with two tracked controllers. User selected PC VR; exact headset/runtime still needs checking during setup.
- Screen Orientation / Resolution: Headset-controlled stereo resolution; landscape desktop mirror at native window resolution. UI is world-space, not a flat-screen HUD.
- Render Pipeline: Existing URP 17.6.0, PC_RPAsset, Unity 6000.6.3f1.

## Confirmed Requirements and Scope
User selected enemy chase, PC VR, and physical climbing, then requested simplicity first. Build a small complete prototype incrementally, not a polished full horror game. Proposed scope defaults for approval: four wood pieces, deterministic password clues, one slow enemy per Level 2/3, no enemy in tutorial or final climbing area, and current-level reset on capture. No combat, health system, randomized puzzles, persistent save, multiplayer, complex hiding, flashlight batteries, or procedural levels.

## Current Project Findings
- Assets/Scenes/SampleScene.unity contains only Main Camera, Directional Light, and Global Volume. No existing gameplay scripts, VR rig, Canvas, or navigation components.
- Existing light: Directional, intensity 2, realtime, soft shadows. Ambient mode Skybox, intensity 1, Default-Skybox. No LightingSettings assigned. Preserve this scene rather than repurposing it.
- New Input System is active (activeInputHandler = 1); Input System 1.20.0 is installed. Assets/InputSystem_Actions.inputactions is a generic desktop/gamepad action asset, not a configured VR action set.
- AI Navigation 2.0.14, uGUI 2.6.0, and Test Framework 1.8.0 are installed.
- XR Interaction Toolkit, XR Plug-in Management, and OpenXR provider are not installed. The built-in XR module alone is not headset support.
- Current build list contains only SampleScene. No Assets/Plans directory or existing plan file was found, so this is the initial implementation plan.
- Read-only dependency inspection covered SampleScene and PC_RPAsset; the scene uses SampleSceneProfile and the pipeline uses PC_Renderer and other URP assets. Avoid modifying these shared assets unless necessary and approved. Repeat dependency/dependent analysis before each existing asset change, including build and input configuration.

# Game Mechanics
## Core Gameplay Loop
Observe the objective → explore a small floor → grab and collect required items → receive clear progress feedback → unlock the exit → move to the next floor. In MDA terms, collection and gates create exploration and suspense; the enemy supplies pressure. The tutorial and explicit counters support competence (SDT), keeping the college prototype understandable rather than cryptic.

### Starting Menu
World-space Start, Controls, and Quit buttons. Start begins a new run at Level 1. No save/load feature. Controls explains grip, trigger, movement, flashlight, and climbing. Quit closes a standalone build; in Editor it does not terminate Unity.

### Level 1 — Easy Tutorial
One bright, safe room. Sequential prompts teach moving, snap turning, grabbing a practice object, activating a button, and using a short practice ladder. Teach flashlight toggle with a practice light. Completed tasks unlock an exit button to Level 2. No time limit or enemy; prompts remain until the actual action succeeds.

### Level 2 — Four-Digit Password
Small corridor with four accessible clue locations and an elevator lobby. Each collectible clue identifies its position explicitly, e.g., “Digit 1: 3”; the default code is an inspector-configurable four-character string. Collect clues in any order, then enter the code on a world-space keypad. All four unique clues AND the correct code are required to unlock the elevator, so guessing cannot bypass collection. Display four slots in collected position order. Wrong input clears entry with a readable message; Clear and Backspace are available. Treat code as a string so leading zeros remain valid.

### Level 3 — Four Keys
Collect four distinct, labeled primitive key tokens. A shared inventory counter automatically banks each item on successful grab, so objects cannot be lost or counted twice. Four keys unlock the elevator panel. No separate key locks or physics insertion puzzle in this first version.

### Elevator Transitions — Levels 2 and 3
Elevator is a primitive lobby/cabin, simple sliding doors, and one travel button. Locked button reports missing requirements. After unlocking, the player enters the cabin and presses the button. Doors close, view fades, the next scene loads asynchronously, the player is placed safely at its arrival spawn, and doors open. No physically moving cabin or forced camera motion. Guard against repeated button presses, leaving before doors close, capture/transition races, and held items surviving incorrectly.

### Level 4 — Flashlight, Wood, and Ladder
Dark but navigable room; provide a handheld primitive flashlight with realtime spotlight, reliable retrieval/home position, and no battery mechanic. Four distinct wood blocks are banked on collection. At the ladder repair station, a button consumes the four-piece objective once and reveals missing rungs. The repaired ladder enables physical grip-based climbing. Use package-provided Climb Provider/Climb Interactable rather than a bespoke climbing physics system; constrain inappropriate lateral motion. Both hands must be free of the flashlight before climbing, so provide a clear flashlight dock at the ladder. Completion is triggered only at the upper landing, not by repair alone. Display “You escaped” with Restart and Main Menu buttons.

### Basic Enemy Chase
One capsule enemy on each of Levels 2 and 3. Minimal states: Patrol, Chase, Return, Disabled. Detect the player using range plus an obstruction-checked line of sight; chase the player’s floor-level projected position using a NavMeshAgent, never chase the elevated headset position directly. A short loss-of-sight delay returns it to patrol. Tune it slower than smooth player movement, with clear sightlines and a safe elevator lobby. No pursuit into elevators, tutorial, or ladder area. Contact triggers a gentle fade and Caught panel, not a camera shake or forced head rotation. Retry resets current-floor clues/keys and enemy to authored starting state. Restart menu is accessible without approaching the enemy.

## Controls and Input Methods
- Tracked headset: view orientation and room-scale motion.
- Controller grip: direct grab/select, including climbing grips.
- Controller trigger: UI ray activation and buttons.
- Left thumbstick: smooth movement by default for chase play; offer teleport as a comfort alternative.
- Right thumbstick: snap turning; no forced smooth camera rotation.
- Bound controller button: pause/menu. Flashlight uses an explicit bound button or reachable UI toggle; avoid conflicts with movement/menu bindings.
- Use action-based XR Interaction Toolkit configuration with InputActionAssets and event callbacks. Do not use legacy UnityEngine.Input APIs. Continuous locomotion/tracking may use package-managed value reads; collection, toggle, menu, and keypad behavior are event-driven.
- Disable locomotion during fades and UI failure screens. While climbing, climbing owns movement; suppress conflicting move/teleport input and restore it on release.
- Teleport targets must not bypass clue/key gates, locked elevator thresholds, or the unfinished ladder. No teleport point on upper landing until a legitimate climb completion.
- Climbing release uses controlled gravity and collision handling; provide a safe reset if the player falls/stalls. Ensure two-hand handoff and tracking loss do not launch the rig.
- XR simulator may aid Editor development, but simulated checks do not replace testing actual headset/controller behavior.

# UI
Use world-space uGUI Canvas with the XR-compatible UI input module, tracked-device graphic raycaster, and a single EventSystem per scene. Prefer simple labels and high-contrast buttons; do not attach a large screen overlay to the player's face.

```text
Starting menu (stationary panel approximately 1.5–2 m ahead)
+--------------------------------+
|       VR HORROR PROTOTYPE      |
|            [ START ]           |
|          [ CONTROLS ]          |
|            [ QUIT ]            |
+--------------------------------+

Objective panel at floor entry / optional wrist panel
[Floor 2: Find the password] [Clues 2/4]
[Digit 1: 3] [Digit 2: ?] [Digit 3: 7] [Digit 4: ?]

Password keypad
+----------------------------+
|        [ _ _ _ _ ]         |
|       [1] [2] [3]          |
|       [4] [5] [6]          |
|       [7] [8] [9]          |
| [Clear] [0] [Backspace]     |
|         [ ENTER ]          |
| Missing clues / Wrong code |
+----------------------------+

Elevator: [Keys 3/4] [LOCKED / TRAVEL]
Ladder:   [Wood 4/4] [REPAIR] → [Grip rungs to climb]
Caught:   [RETRY FLOOR] [MAIN MENU]
Ending:   [YOU ESCAPED] [RESTART] [MAIN MENU]
```
Aim for readable text, generous ray targets, distinct locked/unlocked feedback, and no color-only status communication. Tutorial panels use one instruction at a time. Pause freezes enemy/puzzle timers while preserving headset tracking. Use a stereo-compatible fade rather than a monoscopic overlay.

# Key Asset & Context
Create new content under Assets/VRHorror/, leaving SampleScene, existing input actions, and shared render pipeline assets unchanged where possible.
- Scenes/: MainMenu.unity, Level01_Tutorial.unity, Level02_Password.unity, Level03_Keys.unity, Level04_Escape.unity.
- Prefabs/: VRPlayer, CollectibleToken, PasswordPanel, ElevatorExit, Flashlight, RepairableLadder, EnemyPlaceholder, ObjectivePanel, PausePanel.
- Input/: VRHorrorActions.inputactions, or compatible XRI Starter Assets configuration copied/referenced without changing package source.
- Materials/: plain URP-compatible wall, floor, token, enemy, flashlight, and wood materials; cubes/capsules/cylinders only.
- Scripts/Core/: GameSession.cs (flow and retry), LevelObjectiveController.cs (current floor requirements), SceneTransitionController.cs (single guarded async transition + fade), PauseController.cs.
- Scripts/Interaction/: CollectibleObjective.cs (stable unique ID, type, optional digit position/value; register once), FlashlightController.cs (toggle/retrieve/dock), TutorialController.cs (ordered event checks).
- Scripts/Puzzles/: PasswordPanelController.cs (AppendDigit, Backspace, Clear, Submit), ElevatorController.cs (gate, occupancy, doors, travel), LadderRepairController.cs (requirements, rung activation), LadderCompletionTrigger.cs (legitimate upper landing completion).
- Scripts/AI/: SimpleEnemyController.cs (patrol/chase/return and capture), references to player and authored patrol points.
- Scripts/UI/: ObjectiveView.cs, MenuController.cs, CaughtView.cs, EndingView.cs; serialized references, not fragile name-based scene lookup.
- Navigation/: baked NavMesh data for Levels 2/3, matching humanoid agent type, floors/walls collected from Environment hierarchy only. Exclude tokens, rig, and UI from bake. Enemy does not need ladder links.
- Tests/EditMode/: ObjectiveTests.cs, PasswordTests.cs, FlowGateTests.cs; Tests/PlayMode/: InteractionAndTransitionTests.cs.
- Documentation/: README.md with setup, controller bindings, scene sequence, reset behavior, test steps, and college demonstration checklist.
- Project configuration: compatible XR packages in Packages/manifest.json plus lockfile; generated XR configuration under Assets/XR/; Standalone OpenXR provider; build scene order. Do not edit package source or add Unity-generated defines.

## Technical Approach and Alternatives
- Recommended: XRI + OpenXR, separate scenes, reusable small components, baked NavMesh enemy, package climbing. More initial package setup but avoids duplicating VR interaction/locomotion systems and keeps each level easy to grade and debug.
- Alternative: one large scene with all floors enabled/disabled. Faster initial scene wiring but more lighting/navigation/state coupling and greater risk of cross-level interactions. Not selected for the complete four-level prototype.
- Avoid custom VR movement/climbing physics in this first project. Official XRI 3.0.11 documentation confirms Climb Provider supports Climb Interactable and XR Origin motion opposite the selecting hand. Actual package version must be selected and verified for this Editor before relying on APIs: https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.0/manual/climb-provider.html

# Implementation Steps
1. **Validate and configure VR foundation.** Inspect dependencies and current settings before edits. Resolve released Editor-compatible XR Interaction Toolkit, XR Plug-in Management, and OpenXR versions through Package Manager; record actual resolved versions and verify their own docs/samples. Configure Windows OpenXR and needed controller interaction profiles, run project validation, keep the New Input System. Confirm the user's installed PC OpenXR runtime and headset connection. Dependency: plan approval and available compatible packages; if incompatible, stop and report rather than weakening guards.
2. **Create VRPlayer and interaction sandbox in Level01_Tutorial.** Configure one XR Origin, stereo camera/audio listener, action-based controller poses, direct/ray interactors, move/snap/teleport providers, climbing provider, collision, and fade. Add a practice token, tracked UI button, and short ladder. Files: VRPlayer prefab, Input/ actions, Level01 scene. Dependency: Step 1. Verify real controller input and stereo UI before constructing the remaining scenes.
3. **Implement reusable objectives and floor flow.** Add Core scripts and CollectibleObjective. Collection banks unique items once, disables their interaction, and updates progress via events. Define clean current-level reset and validated scene destinations. No persistence across app restarts. Dependency: Step 2.
4. **Build menu, pause, objective, failure, and ending UI.** Create world-space prefabs and UI scripts; configure XR UI plumbing. Connect Start, Retry, Main Menu, and Quit. Files: MainMenu scene, UI prefabs/scripts. Dependency: Steps 2–3. Test controller ray click and no duplicate EventSystems.
5. **Finish safe tutorial.** Wire actual completed actions to ordered prompts and exit. Use a small practice ladder so physical climbing is learned before darkness. No enemy here. Files: TutorialController, Level01 scene. Dependency: Steps 2–4.
6. **Implement Level 2 password and reusable elevator.** Create primitive corridor/lobby, four indexed clues, panel and elevator prefabs. Implement PasswordPanelController and ElevatorController with occupancy and idempotent travel gate. Wire fade/async load, safe arrival, and progress feedback. Dependency: Steps 3–5. Validate four clues plus correct password and leading-zero support before adding enemy pressure.
7. **Implement Level 3 key collection.** Reuse objectives/elevator with four unique key tokens, different placements, and Level04 destination. Files: Level03 scene and serialized configuration. Dependency: Step 6. Verify complete reset and locked exit.
8. **Implement Level 4 flashlight and physical ladder escape.** Build primitive wood tokens, dark room, ladder/dock/landing. Add flashlight toggle and retrieval, four-piece repair, disabled-before-repair climb interactables, controlled handover/release, and legitimate landing trigger. Configure scene-local low ambient and a limited realtime spotlight; preserve shared pipeline settings. Files: Level04, Flashlight and RepairableLadder prefabs, ladder/flashlight scripts. Dependency: Steps 2–4 and 7. Verify physical climbing on hardware; if unavailable, mark it unverified rather than claiming completion.
9. **Add minimal enemy to Levels 2/3.** Bake NavMesh for each Environment hierarchy; surface/agent use the same type (initial human-sized capsule, about 0.3 m radius and 1.8 m height). Use ample corridor clearance; tune after testing. Implement patrol/chase/return, wall-occluded vision, slower speed, safe lobbies, capture fade, and retry. No non-kinematic Rigidbody alongside active NavMeshAgent, and no agent/obstacle combination on enemy. Dependency: Steps 6–7. Make puzzle completion reachable before tuning tension.
10. **Integrate, verify, and document.** Set new scene build order, verify spawn/rig lifetime so only one active camera/rig exists, run automated and headset tests, build Windows standalone, and provide README/checklist. Keep graybox visuals and avoid scope expansion. Dependency: all previous steps.

# Verification & Testing
## Automated Checks
- Unique collections: repeated grabs count once; duplicate/invalid IDs are rejected; only the correct item category affects its floor.
- Password: exactly four digits, correct clue ordering, leading zeros, clear/backspace, incomplete clues, wrong codes, repeated Submit, already-unlocked panel.
- Gates: three keys/wood cannot unlock; fourth unique item can; repair occurs once; wrong-floor items do not satisfy objectives.
- Flow: tutorial task order, only one travel request accepted, only configured scene transitions allowed, retry restores current floor state, new run resets all state.
- Play Mode: collection events update UI, gate state and doors agree, held items clean up on travel, elevator occupancy is required, repaired ladder alone does not finish game, pause/capture/travel requests cannot race.

## Manual PC VR Checks
- Verify runtime initialized, two controllers tracked, headset stereo image and correct height, one audio listener/camera rig, no errors or missing references.
- Menu usable in both eyes; keypad can be operated using controller rays; readable clue positions and counters.
- Complete tutorial and full four-floor sequence without inspector intervention.
- Test passwords containing 0 and repeated digits; collect clues out of order; try keypad before collecting all clues.
- Try leaving elevator before doors close and pressing travel repeatedly; confirm safe destination and no forced camera movement.
- Enemy respects walls, follows valid NavMesh paths, cannot capture through walls or in safe elevator zones, and resets on retry. Confirm no enemy in tutorial/climbing area.
- Flashlight works when grabbed, released, docked, retrieved, and toggled; cannot be permanently lost. Dark room remains solvable without excessive brightness.
- Climb with either hand, alternate grips, hold two grips, release both, lose tracking, reach top, fall, and pause mid-climb. No launch, floor clipping, locomotion conflict, or teleport bypass. Seated users can reach necessary interactions where feasible.
- Test comfort teleport option; gate integrity must remain valid and clearly document how teleport changes chase difficulty.
- Restart after escape and return to menu from each floor; confirm no stale items, UI, enemies, or input subscriptions.
- Measure CPU/GPU frame time on the actual presentation PC/headset; aim for stable headset refresh (e.g. 90 Hz requires approximately 11.1 ms per frame). Report measured results rather than guaranteeing hardware-independent performance.

## Build and College Demonstration
- Windows 64-bit standalone with MainMenu first, then Levels 1–4 in build settings. Verify on the intended OpenXR runtime outside Editor.
- Demonstrate: Start → tutorial → collect/enter password → elevator → four keys → elevator → flashlight/four woods → repair/physical climb → escape.
- Run EditMode and PlayMode tests with installed Test Framework and check Console for compile errors/exceptions. Document any hardware-dependent validation still outstanding.
- Deliver a small understandable prototype, source comments, control/setup README, and known limitations. No custom model creation in this implementation.
