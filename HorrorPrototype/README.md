# Simple Horror Gameplay Prototype

## Start playing
Open `Assets/Scenes/Starting_Menu.unity`, press Play, then choose START GAME. The six existing scenes are enabled in Build Settings, with Starting_Menu first. You can also play a level directly; Retry restarts that level.

This is the user-approved **gameplay-first** version. It does not require a headset, Git or Cardboard. Android phone stereo VR and mobile deployment are deferred. No custom/generated models or sounds were imported. All environment/puzzle visuals use Unity cubes; monsters use a built-in capsule. TMP font essentials are included for UI.

## Controls
| Action | Keyboard/mouse | PS4-compatible Gamepad |
|---|---|---|
| Move | WASD | Left stick |
| Look | Mouse | Right stick |
| Interact | Look at object, press E | Look at object, press Cross |
| Flashlight | F | Square |
| Pause / close keypad | Escape | Options |
| Climb / descend after ladder interaction | W / S | Left stick forward / back |
| Leave ladder safely | C | Circle |
| Menu / keypad | Mouse clicks, arrows and Enter | D-pad / left stick + Cross |

Input is configured in `Input/Prototype.inputactions`, using the existing New Input System. Each player clones the action asset, so scene transitions do not disable another player's subscriptions. No jump, sprint, combat, batteries, save system or physical tracked-hand climbing is included.

## Scene progression
1. **Starting_Menu:** Start, Controls and Quit. Quit closes a standalone build, not the Unity Editor.
2. **Level1:** Safe ordered tutorial. Move at least one metre, look around, collect the green practice cube, toggle flashlight, then interact with the practice ladder and hold forward until the upper landing. The EXIT button unlocks after all steps and loads Level2. Instructions appear in the HUD. Do actions in the shown order.
3. **Level2:** Four green clue cubes show indexed digits. Collect all four; their order in the world does not matter. Use the password panel near the elevator and enter the four-digit code. Default: **0372**. The code is a string, so its leading zero is preserved. A correct guess without collecting all clues is rejected. Wrong codes clear the entry. All clues plus the correct code unlock the sliding elevator doors. Walk inside and use the back travel button.
4. **Level3:** Collect four gold key cubes. Three keys cannot unlock the elevator. Four open the doors; enter the cabin and use its button to load Level4.
5. **Level4:** A dark room with a camera-aimed toggle flashlight. Collect four brown wood cubes. Interact with the ladder once to repair and reveal rungs, then interact again and hold forward to climb. Repair alone does not win. Reaching the upper landing opens the escape screen with Play Again and Main Menu.
6. **Death_Menu:** A monster capture fades into this scene. Retry reloads the floor where you were caught and resets its items/puzzle/monster. Main Menu starts a fresh run through the menu.

Levels2/3 each have one slow capsule monster. It patrols, chases when the camera is within sight range with no wall obstruction, and returns to patrol after losing sight. It moves on a saved NavMesh; the elevator lobby from z=14.8 onward is safe and excluded from monster navigation. Player speed 3.4, monster chase speed 2.3. Pause and keypad entry stop time and block player movement; keypad solving is deliberately not timed in this simple version. Door closing blocks further input until the guarded transition completes.

## Replace the placeholders yourself
- New objects live under the **HorrorPrototype** scene root. The existing camera/lights remain present; the gameplay camera is parented under Player. Shared render-pipeline/profile assets are not rewritten.
- Each collectible, panel and exit has a logic root with `PrototypeObject` and a BoxCollider. Replace only its child **Visual_REPLACE_ME**, keeping the logic root, collider, serialized references and unique item ID. Disable/remove the replacement model's unwanted colliders, or adjust the root collider deliberately. The placeholder Visual collider is disabled; the logic-root collider is used for interaction.
- The monster's **Visual_REPLACE_ME** can be replaced while retaining its root NavMeshAgent and PrototypeMonster. Do not add a dynamic Rigidbody that fights the agent.
- Environment cubes can be replaced with appropriately sized meshes/colliders. After moving walls/floors or changing geometry, select `HorrorPrototype/Environment` in Level2/3 and rebake its NavMeshSurface. Keep the safe-lobby modifier and matching agent type.
- Password and requirement values are on `HorrorPrototype/Systems` in PrototypeLevel. Change the password to four numeric characters; clue labels and the HUD use that same value. Unique clue positions are 0–3. Keep required password/key/wood item count at four unless you also update the authored item layout and text.
- Ladder bottom and landing are empty Transform markers. Keep the climbing shaft free and the landing on top of the platform. Button-based climbing locks planar movement and restores normal movement on exit; it is not physical VR climbing.
- `Editor/PrototypeSceneBuilder.cs` is the construction source. It refuses to rebuild a populated scene so it cannot accidentally overwrite your replacement work. Edit scenes normally rather than deleting and rebuilding the root.

## Verification performed
- All gameplay scripts compile; no Console errors/warnings at completion.
- Each scene has exactly one Camera, AudioListener and EventSystem, and no missing scripts. All UI buttons have persistent callbacks. HUD uses canvas-stretch anchors; menu/keypad button dimensions are nonzero and within authored panels.
- Play Mode verified: keyboard movement and mouse look; ordered tutorial; unique practice collection; flashlight input; pause/resume; practice climb; tutorial exit to Level2.
- Separate middle/final-floor regression verified: monster on its NavMesh, chase and actual movement, wall-occluded sight, safe lobby, missing-clue and wrong-code rejection, leading-zero password, cabin occupancy, Level2→Level3 and Level3→Level4 travel, capture→Death_Menu→same-floor retry, item reset, three/four-key gate, wood gate, repair-before-climb, upper-landing escape and return to menu.
- Two diagnosed bugs were fixed and reverified: the tutorial movement event's per-frame threshold at high FPS, and monster vision incorrectly requiring a direct hit on the player collider instead of checking obstruction along the sight segment.
- Structural multi-angle scene capture verified the password floor layout. Runtime screenshots were saved under `Verification/` for your review. Automated image read-back is unavailable with this Editor's new EntityId interface, so screenshot appearance was **not visually inspected by the assistant**; do not treat screenshots alone as a passed visual test.
- `Verification/RuntimeResults.json` records the successful remaining-floor test. The tutorial passed in the preceding run. Tests use direct puzzle interaction calls for objective assertions plus simulated keyboard/mouse for the tutorial/climbing; they do not prove real PS4 Bluetooth connectivity or end-user click targeting.

## Still needs your device/manual checks
Try mouse clicking the menu/keypad and looking at each cube to interact; check text at your Game View resolution. Connect your PS4 controller and verify navigation, Cross selection and analog movement. Review the saved screenshots and tune lighting/monster difficulty after replacing visuals. Actual phone VR, PS4-on-Android pairing, physical headset comfort, Android build and mobile performance are not tested or configured in this gameplay-first delivery. Original Domain Reload/Enter Play Mode options were restored after testing. Editor is left outside Play Mode with Starting_Menu open.
