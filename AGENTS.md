# Elemental Anomaly agent handoff

This file gives a new coding agent the context needed to continue this project. It is a handoff for development, not a specification for the next milestone. Read the user's latest milestone brief before choosing new work.

Last updated **29 November 2026**. This handoff distinguishes Edit-mode checks from user playtests. Recheck scene values before making changes.

## Assignment 3 handoff

Current route: **Main Menu → Fire → Water → Ice → Finale**. All three gameplay scenes are enabled. The finale is in the Ice Wing control room.

### Starting menu and inventory

- `Assets/Scenes/MainMenu.unity` opens first in builds. Start Game loads Fire; Quit exits the standalone game and stops Play mode in the Editor. The menu uses a still of the actual Fire reactor hall and supports mouse and keyboard navigation.
- Tab opens the shared inventory in all three gameplay scenes. Gameplay and audio pause, and the cursor is available until Tab closes it. Select a card by clicking it or using Up/Down and Enter. The Guard Baton, Ice maintenance badge, and Containment Log C-01 appear when collected. Copying the log opens the inventory with the log selected in Water. Baton ownership follows the existing pickup and sector snapshot, even when an elemental power is equipped.
- **Verified in Edit mode:** menu destination and navigation, saved menu-first build order, the inventory prefab and references in all three scenes, and base layout previews at 16:9 and 4:3. All three inventory cards have button, mouse, and keyboard bindings in the saved prefab. **Next playtest:** check the empty state, pick up the baton in Fire, then collect the badge and log in Water. Switch cards by mouse and keyboard, check that the items carry into Ice, and confirm Tab returns control to gameplay.
- Reviewed all five build scenes and removed repeated restart and completion captions, redundant inventory card subtitles, obsolete bypass labels, and decorative readouts. Inventory item names are centered, with item lore in the detail panel. Verified dialog, objective, signage, and ending UI references in Edit mode.

### Ice Wing — newest work

- In `Assets/Scenes/IceWing.unity`, use E at the sealed cryogenics door intercom. The Director appears as a black silhouette and opens with “You've already taken so much from us. We can't afford to lose more.” The choice keys are 1 and 2. C-01 can challenge the offer to call off security or say “I'm just taking back what was mine to begin with.” The second reply gets “Yours, huh? We'll see about that.” The two replies change only the dialogue.
- The compact Ice HUD hides during the exchange and returns afterward. C-01's powers are innate after the artifact fused with their body. Avoid dialogue implying they carry a separate artifact.
- The Director threatens C-01 if challenged and orders containment if C-01 claims the powers. After either reply, Fire equips automatically, a retreat shutter closes behind C-01, and two QuadShells pursue from the corridor. Get within about 2.7 m of the main cryogenics shutter and press X. The first Fire Burst works even with zero Fire charges, disables the shutter collider, and blasts the door inward with flame and impact audio. X then stays unlocked in Ice and works only while Fire is equipped. Subsequent bursts spend one Fire charge and stagger nearby bots in front of C-01. Use the emergency vent to refill.
- The former right-hand maintenance bypass is inactive. The main doorway now leads into an expanded Ice core hall, roughly 24 × 28 m with an 8.7 m ceiling. The lockdown corridor kept its original footprint. The core stand-in sits farther back on a wider plinth, with open side aisles. Four beam and support rows follow a regular spacing, three mirrored cooling bays align with the overhead light fixtures, and connected coolant pipes feed each bank. Floor frost, faceted ice, hanging icicles, and low vapour surround the core and cooling equipment.
- E at the Ice core restores and equips Ice with one charge. The core dims and the objective updates. Press 4 to re-equip Ice. Left click fires Freeze through the reticle, spending one charge per cast. It reaches 12 m and freezes the first QuadShell hit for four seconds without damaging it. It stops movement and contact damage until the ice clears. Solid cover blocks it. The frost vent on the right of the plinth gives one charge with E, recovers in five seconds, and supports a maximum of three charges.
- After absorption, the Director orders the cryogenics reserves to keep C-01 away from the control room. The radio subtitle leaves movement and aiming available. The west and east berths light up and release one 3 HP QuadShell each, 1.35 seconds apart. These bots pursue within the core hall. Freeze can isolate one while C-01 fights the other. The Fire vent to the left of the plinth gives one charge with E and recovers in six seconds. The HUD tracks both reserve kills. Defeating the pair clears this encounter and exposes that state for the control room route.
- **Verified in Unity Edit mode:** closed front shutter, raised retreat shutter, both bot references and patrol bounds, and static walking clearance into the core chamber after the front collider is removed. The two Ice interactions are within reach from clear approach positions. The saved scene includes the Freeze script, effects and sound, and has zero missing scripts.
- **Reserve encounter Edit-mode checks:** verified the core, HUD, and Director links, inactive initial reserve bots, shutter clearance, both launch paths toward the front of the plinth, the Fire refill approach, and zero missing scripts.
- After both reserve QuadShells are defeated, follow the Control Room sign at the far end of the right aisle. Equip Fire with 2 and press X within 2.7 m to blast the control-room shutter inward. This story breach also works at zero charges.
- Walk up to the Director in the open control room and press E. The camera frames both characters from the side based on the player's approach. The Director backs away using the Ely clip. Press Space to advance through Sheo's name reveal and use 1 to send the evidence to the authorities or 2 to destroy the facility. Sheo declares his chosen action, then the Director says "Damn you!" Advance both lines with Space before the cutscene starts. Space skips either cutscene to its written epilogue, with Replay and Main Menu controls.
- Destroying the facility shows the Fire reactor hall burning, the Water reservoir flooding its walkways, and ice spreading through the cryogenics hall. Sending the evidence shows the Director and the rigged head researcher being taken into custody in separate shots. Each shot uses two textured instances of `Assets/Models/swat.fbx` with the looping Rifle Aiming Idle clip and a hand-mounted `Gun_Rifle.fbx` prop. Both arrest shots rendered in Edit mode with the imported pose and both detainees visible. The officers and detainees stay at their marks during the arrest shots. The cameras move while the officers hold their rifles. Check both shots in the next playtest.
- **Finale Edit-mode checks:** verified the solid initial shutter, Fire Burst link, clear path through the entrance and across the former partition, reachable confrontation trigger, and ending screen references. The scripts compile, the ending scene is enabled in the build, and all five cutscene shots rendered in Edit mode with their camera and motion targets assigned. Playtest that the shutter stays shut after the fight until X. Watch both endings, test Space to skip, and check Replay and Main Menu.
- The Director uses the original Ely diffuse, normal, glow, and specular maps extracted from `Assets/director.fbx`. The four maps are assigned to the reveal material and verified in the saved Ice Wing dependencies. The backward-walk animation still comes from the separate Ely animation FBX.
- The face-to-face confrontation uses a static portrait rendered from the revealed Director model for his lines. Earlier intercom and radio lines retain the silhouette. The two new Ice Wing health packs use the shared 2 HP pickup behavior with interaction triggers, and both large crates have solid box colliders. Verified portrait references, pickup approaches and crate collision in Edit mode.
- Sheo uses the same textured visual prefab in Fire, Water, and Ice. Idle, walk, and backpedal loop. The jump clip plays at 1.32× speed with a 0.20-second takeoff blend and a 0.22-second landing blend. The clips run in place and the original CharacterController handles movement. The baton and Fire effects follow the animated hands. Sheo's rendered portrait appears during his Ice Wing intercom and control-room responses and choices. The intercom keeps the Director's silhouette on his lines. Verified the revised jump transitions and portrait references in Edit mode. Playtest backward movement, jumps from standing and moving, the baton swing, and both speakers in the intercom and finale.
- The held Guard Baton is 0.68 m long and Sheo grips it near the base. The imported downward attack clip blends over the upper body while the legs retain locomotion. Damage resolves during the downswing, and switching to an element or losing input before impact cancels the queued hit. Verified the three scene fits and the masked animation in Edit mode. Playtest damage timing while standing and moving.
- Sheo's grounded locomotion blends forward walking, backpedaling and the two imported strafes according to his velocity relative to his facing. The strafes loop in place. Reversals cross a neutral pose with damped direction parameters. Playtest both sides, diagonals, and landing or attacking while strafing.
- Fire, Water, and Ice refills use the shared `Maintenance Burner.prefab`. The floor-mounted heater has a feed pipe, a shutoff handle, a guarded flame, and a heating element that dims on depletion. The Ice refill colliders match the lower housing. Verified the prefab, flame, glow, and interaction references in Edit mode. The two Fire refills keep their 20-second recharge and the three Water and two Ice refills keep their six-second recharge. Check the extinguish and relight cycle in the next playtest.
- **Next playtest:** absorb Ice at the core and confirm the radio line leaves controls free. Freeze one reserve, switch to Fire or Baton, and defeat the other. Check that Freeze spends one charge and the frozen bot resumes after thawing. Defeat both and check that the HUD marks security defeated. Try the Fire and Ice refills, then confirm that a full Ice Wing restart resets the berths.

### Water

- The Fire transfer bay fades into Water after Fire is restored and the suppression shutter opens. The Water approach has two Fire-activated shutters, two six-second Fire vents, and two guards that can be bypassed. Two more 3 HP guards protect the vortex. Defeat both to drop its containment field.
- E at the vortex restores Water, gives one charge, and equips Water Cannon. The CCTV cutaway shows the researcher slam the console, order cryogenics sealed, and dispatch two QuadShells. Space skips the shot and still releases the bots. The shot uses a live CCTV feed, a rigged researcher, and a dark subtitle panel with a portrait. The first subtitle lasts 3.4 seconds, followed by a 1.2-second pause and a 6-second order.
- Hold LMB to fire Water Cannon for up to 1.5 seconds per charge. The stream pushes a guard continuously while it makes contact, up to 0.65 m horizontally per guard per burst, with no damage. Walls, ledges, and pursuit bounds limit the push. Use either service ledge to push the bridge along its raised guide rails. Its acceleration, top speed, and drag were adjusted for the shorter burst so a well-aimed charge can still reach the middle. The quest advances the first time the bridge comes within 0.55 m of center and keeps that progress if it coasts past. The green light tracks current alignment. A leaking standpipe gives one Water charge with E and recovers in four seconds. Falls return C-01 to the near deck with state and bridge position preserved. The old recovery stairs and sign were removed and the railing gap was closed.
- The far-deck office has a CCTV display, a separate workstation with Containment Log C-01, and the shared Ice maintenance badge in a wall dock. Tab opens the inventory with the collected badge and log. The badge unlocks the lift and turns its indicator green. C-01 must also copy the log to complete the objective before E can take the lift. The transition carries health, baton, equipped mode, powers, charges, badge, and the collected log into Ice.
- The Water flow has Edit-mode scene checks and user feedback from partial playtests. A complete Fire → Water → Ice run with the latest changes remains pending.

### Next implementation milestone

1. Run the complete standalone route and both endings with the user, then finish the Assignment 3 GDD and gameplay recording. The three planned character profiles are C-01, the researcher, and the Director.

## Working agreement with the user

- **The user handles Play mode, standalone playtesting, and in-game verification. Do not enter Play mode, drive gameplay, or run automated gameplay checks unless explicitly requested.** Static code, scene-reference, compilation, and asset checks are appropriate. Give the user a short, concrete playtest checklist after relevant changes.
- Work in agreed, manageable steps. The agent implements; the user directs the game, supplies assets, playtests, and adjusts the environment for spatial and visual coherence. Preserve those manual adjustments.
- Continue authorized work without repeatedly asking for permission. When asked for a plan or explanation only, do not implement it. New milestone requirements take precedence over the historical assignment checklist.
- Inspect the current checkout and scene before editing. Preserve unrelated work and explain significant uncertainty. Do not reset project settings or rebuild the level from an old setup script to simplify a task.
- Prefer the connected Unity Editor integration for scene, prefab, and material changes, with Undo and saved assets. Verify which tools are actually available; the bridge worked for this milestone and sometimes reconnects after script imports. Do not assume a CLI or package is installed. Preserve `.meta` files and GUIDs. Avoid hand-editing serialized scene/prefab YAML when an Editor API is available.
- Keep changes in Edit mode. If Play mode is active when persistent edits are needed, arrange an orderly exit and preserve the intended Edit-mode scene. Save a checkpoint before substantial scene changes; never treat temporary Play-mode state as the authoritative level.
- Keep this handoff current after meaningful milestones, especially controls, progression, scene transitions, verification results, and decisions that supersede older designs.

## Game concept and design authority

Elemental Anomaly is a single-player PC third-person 3D action-adventure. The protagonist encounters a gauntlet-like artifact that fuses with their body and disappears, leaving a mark and innate fire, water, and ice powers. A secret organization captures the unconscious protagonist and suppresses those powers. Escape involves exploring interconnected facility sectors, overcoming security, restoring powers through major elemental sources, and ultimately confronting the organization's leader.

The intended loop is exploration, combat, environmental problem solving, energy absorption, and choosing how to spend limited elemental charges. Major sources restore a power; smaller sources replenish ammunition. Elements have offensive, defensive, cleansing, and environmental roles. The setting is stylized industrial science fiction, with muted facility materials and distinct orange fire, blue water, and pale ice effects.

For implemented behavior, use the actual scripts and saved scene. For broader fiction, use the user's directions and original GDD. The later assignment report expanded the design with agent-authored details that the user intended to review. In particular, the exact water/ice abilities, numerical balance, counter cycle, sector dimensions, final encounter, and sector naming should not automatically be treated as approved canon.

Fire leads to the Water research labs. The researcher and the Director are separate characters. The researcher orders Ice sealed from a remote control room. The Director speaks to C-01 in Ice through the intercom.

## Technical baseline

| Item | Current baseline |
| --- | --- |
| Engine | Unity 6000.3.24f1; see `ProjectSettings/ProjectVersion.txt` |
| Rendering | URP 17.3.0; PC render pipeline asset in `Assets/Settings` |
| Cameras | Cinemachine 3.1.7 |
| Input | Input System 1.20.0 |
| UI | Existing uGUI Canvas and TextMeshPro, with an Input System EventSystem |
| Gameplay | MonoBehaviours and a CharacterController; namespace `ElementalAnomaly.Prototype` |
| Build order | `MainMenu.unity`, `SampleScene.unity` (Fire), `WaterResearchLabs.unity` (Water), `IceWing.unity` (Ice), `FacilityEndingShots.unity` (loaded additively after the final choice) |
| Source | `Assets/Scripts/Prototype` |
| Editor setup helpers | `Assets/Editor` |
| Scene mesh assets | `Assets/Models/FireSectorBlockout` |
| Repository | `https://github.com/alifahmy04/Assignment.git` |

The Water reinforcements and Ice lockdown bots use direct pursuit with obstacle checks and area limits. They have no NavMesh pathfinding. Other enemies remain stationary.

## Fire sector walkthrough

The Fire sector contains the original opening, Fire restoration, and escape puzzle.

1. The player starts in a clinical containment/observation chamber. A local cooling fault and automated evacuation explain why its doors open while wider security remains locked. The opening delay is 5 seconds, followed by about 2.5 seconds of door movement.
2. A corridor rack offers a Guard Baton through a contextual E prompt. The player begins without ownership of the baton.
3. In the large reactor hall, E at the major reactor restores fire and grants at least one charge. A scripted Cinemachine sequence shows the core shutting down and the first security gate opening.
4. Ambient fire vents supply charges after restoration. Optional maintenance space contains healing supplies.
5. The player shoots the marked orange heat detector beside the second shutter. Sprinklers, water audio, an alarm, warning lights, and the door-release sequence show the consequence. E and melee do not trigger this puzzle.
6. Entering the marked evacuation transfer bay after fire restoration and shutter release completes the stage. With the configured destination, the fade loads Water Research Labs.

### Controls and resource rules

These are baseline values; inspect serialized scene overrides when making changes.

| System | Behavior |
| --- | --- |
| Movement | WASD/arrows, camera-relative walking at 5 m/s; Shift sprint at 8 m/s; Space jump height parameter 1.2 m; gravity -25 m/s² |
| Camera | Mouse orbit; scroll zoom; hold RMB for closer shoulder aiming |
| Interaction | E selects the closest relevant target within about 2.4 m; lower-screen prompts disappear when out of range and explain unavailable actions |
| Modes | 1 equips the baton after pickup, 2 equips restored Fire, 3 equips restored Water, and 4 equips restored Ice |
| Baton | Collect first; left click/Enter attacks; 1 damage after a 0.56 s windup, 0.92 s minimum between animated swings, hit sphere centered 1.35 m ahead with 0.55 m radius; no charge cost |
| Fire | Left click spends 1 charge; capacity 3; 2 damage, 0.45 s cooldown; projectile speed 16 m/s, lifetime 3 s; camera aim query up to 40 m |
| Minor fire source | E grants 1 charge if restored and below capacity; particles/light extinguish, then return after 20 s; full capacity preserves the source |
| Health | Maximum 5 HP; basic enemy contact deals 1 damage on a 1 s per-enemy cooldown; no automatic healing |
| Medical supplies | Two packs restore up to 2 HP each; a smaller tube restores up to 1 HP; E only works while alive and injured; full health leaves the pickup intact; used items disappear |
| Basic enemies | 3 HP, contact damage, hit feedback, and deactivate on defeat. Response bots in Water and Ice pursue the player. |
| Failure | Zero HP or falling below Y -8 stops gameplay and offers a full scene restart; R/Enter/button |
| Completion | Requires restored fire, the open suppression route, and the player's center inside the arrival volume beyond the shutter; Replay/R restarts, Quit/Esc exits standalone; Editor Quit stops Play mode |

Restart reloads the scene, resets scene-owned events, and restores the stage-entry snapshot when one exists. There is no persistent save system. Failure and completion are mutually exclusive. Their cleanup restores time, audio, and cursor globals when unloading or leaving Play mode.

### Fire illumination decision

The original named, timed **Burn Bright** ability was replaced at the user's request. Equipped Fire uses the original passive illumination and hand flames. Equipped Water shows orbiting blue droplets and drips. Equipped Ice shows pale frost mist and crystalline particles. The equipped effects have no activation key, resource cost, or damage bonus. They remain visible at zero charges and clear on switching away. Water and Ice were previewed in Edit mode, and the original Fire particle settings were checked in all three gameplay scenes.

`PrototypeBurnBright.cs` retains its old class/component identity to preserve scene references. Its name does not mean the old active ability remains. Do not reintroduce the F ability or a damage buff from older handoff notes. The user specifically rejected a free 2-to-3 damage increase because it trivialized 3 HP enemies.

### Camera, lighting, and audio

- Cinemachine owns the rendering camera through a Brain. Exploration has orbit, obstacle avoidance, a default 5 m distance, 2–8 m zoom range, and 0.15 s zoom smoothing.
- RMB aiming uses a closer camera at about 2.5 m and 45° FOV, with a 0.25 s blend. Exploration FOV is 60°.
- Reactor restoration uses two shots plus return to gameplay, about 5.1 s total. Input locks, camera priorities, and interruption cleanup matter.
- Camera names: `CM Exploration`, `CM Aim`, `CM Reactor Shutdown`, `CM Exit Reveal`. Blend settings: `Assets/Settings/PrototypeCameraBlends.asset`.
- Dynamic light examples are equipped fire, reactor shutdown, vent depletion/regeneration, and emergency warning/status changes. The opening chamber also has amber evacuation lighting.
- Detector response: 1.5 s delay, 2 s shutter movement over 4.4 m, and an approximately 12 s sprinkler cycle. The shutter stays open after the cycle ends; the indicator changes red to green.
- The alarms/water retain spatial audio, but **Doppler is disabled**. The user previously reported camera-turning pitch artifacts, resolved by setting Doppler to zero. Preserve this.

## Source map

All filenames below are under `Assets/Scripts/Prototype` unless another folder is shown.

| Responsibility | Main files |
| --- | --- |
| Movement, health, progression | `PrototypePlayerController.cs`, `PrototypePlayerHealth.cs`, `PrototypePlayerProgression.cs` |
| Sheo model and locomotion | `PrototypeSheoVisual.cs`, `Assets/Prefabs/Sheo Visual.prefab`, `Assets/Animations/Sheo Locomotion.controller` |
| Shared proximity interface and prompts | `PrototypeFireInteractor.cs` declares `IPrototypeInteractable`; `PrototypeFireHud.cs` displays prompts and state |
| Starting menu and lore inventory | `PrototypeMainMenu.cs`, `PrototypeLoreInventory.cs` |
| Baton pickup and attack | `PrototypeMeleeToolPickup.cs`, `PrototypeMeleeWeapon.cs` |
| Fire attack and enemies | `PrototypeFireCombat.cs`, `PrototypeFireProjectile.cs`, `PrototypeDummyEnemy.cs` |
| Restoration and replenishment | `PrototypeFireReactor.cs`, `PrototypeAmbientFireSource.cs`, `PrototypeFireExitBarrier.cs` |
| Medical pickups | `PrototypeHealthPickup.cs` |
| Opening and objectives | `PrototypeContainmentOpening.cs`, `PrototypeWaterRecords.cs`, `PrototypeIceArrival.cs` |
| Water sector | `PrototypeWaterSource.cs`, `PrototypeWaterCoreBarrier.cs`, `PrototypeWaterCannon.cs`, `PrototypeWaterPlatform.cs`, `PrototypeBasinRecovery.cs`, `PrototypeWaterCutaway.cs` |
| Ice transition and lockdown | `PrototypeIceBadge.cs`, `PrototypeIceLift.cs`, `PrototypeIceBreach.cs`, `PrototypeFireBurst.cs`, `PrototypeReservoirPursuit.cs` |
| Ice restoration, replenishment, and Freeze | `PrototypeIceSource.cs`, `PrototypeIceFreeze.cs` |
| Ice core reserve encounter | `PrototypeIceCoreEncounter.cs`, `PrototypeIceSource.cs`, `PrototypeIceArrival.cs`, `PrototypeFireHud.cs` |
| Control room access and Director reveal | `PrototypeIceControlRoom.cs`, `PrototypeIceArrival.cs`, `PrototypeFireHud.cs` |
| Ending cutscenes | `PrototypeEndingSequence.cs`, `PrototypeIceControlRoom.cs`, `Assets/Scenes/FacilityEndingShots.unity` |
| Detector and safety-system puzzle | `PrototypeHeatDetector.cs`, `PrototypeFireSuppressionSystem.cs` |
| Camera input and cinematic | `PrototypeCinemachineExploration.cs`, `PrototypeReactorCinematic.cs` |
| Passive equipped light | `PrototypeBurnBright.cs` |
| Failure, completion UI, reset | `PrototypePlayerFailure.cs`, `PrototypeStageExit.cs` |
| Legacy camera fallback | `PrototypeThirdPersonCamera.cs`, `PrototypeSceneBootstrap.cs`; must respect the Cinemachine Brain |

## Level and visual baseline

The root **`Fire Reactor Room`** is deliberately retained. Under it, the major area names are:

| Area | Approximate internal dimensions and role |
| --- | --- |
| `00 Observation Chamber` | 8 × 12 m; clinical containment; a sealed observation booth is visible beside it |
| `01 Access Corridor` | 6 × 18 m; baton acquisition and transition into the larger hall |
| `02 Reactor Hall` | 24 × 30 m, about 10 m high; combat, restoration, and the first gate |
| `03 Maintenance Annex` | About 10.3 × 14 m; optional side room with a vent and medical supplies |
| `04 Exit Passage` | 6 × 12 m including the transfer bay; detector puzzle and stage exit |
| `05 Upper Service Structure` | Decorative upper structures; no current climbing/access route |

The opening sector spans roughly 34.3 × 72 m in plan, with approximately 1,140 m² of gross room floor before machinery/props. The player starts near `(0, 0.05, -25)`. The hall runs approximately Z 0–30, its first gate is near Z 30, the second shutter near Z 37, and arrival near Z 39.2–41.8. Check transforms before relying on coordinates; the user edits the environment.

Preserve material intent: metal plate flooring, corrugated industrial walls/ceilings, concrete reactor base, bright energized core, and rusted shutters/supports. Imported props retain their own atlas materials. Keep consistent human scale and sensible texture tiling when extending rooms. The maintenance annex is a side resource space, not an agreed mandatory darkness puzzle.

## Important implementation traps

### Editor setup scripts can change the scene

`Assets/Editor` contains `[InitializeOnLoad]` helpers, including `PrototypeSceneSetup`, `PrototypeCombatSetup`, `PrototypeFireAttackSetup`, and `PrototypeFireReactorRoomSetup`. Some run delayed setup and save scenes/assets after reload. They describe older scaffolding as well as the current project.

Preserve established names such as `Fire Reactor Room`, `Prototype Player`, and `Prototype Test Floor`, or update the helper guards as part of an intentional migration. Removing/renaming a guard object can regenerate obsolete geometry or a fallback camera. Do not casually rerun setup menu commands or old scripts from `tmp`. Check that helpers are safe before adding a second scene; they may otherwise populate it with prototype objects.

### Enemy glow must survive standalone builds

The last code milestone fixed red enemy emission that appeared in the Editor but disappeared in standalone. `PrototypeDummyEnemy.Awake` turns on `_EMISSION` at runtime; that alone did not ensure the required material/shader variant survived building.

The saved scene now references four dedicated materials in **`Assets/Materials/Enemy Glow`**. They preserve the source textures/normal maps and the scene's 0.13/0.15 glow strengths. The drone uses external material copies rather than editing its embedded FBX material. Saved materials have `_EMISSION` enabled and `MaterialGlobalIlluminationFlags.BakedEmissive`. The installed URP material validator derives the emission keyword from emissive flags, so clearing those flags can silently turn the keyword off again on reimport.

The October static check verified all six affected renderers, correct glow values, persisted keywords after reimport, scene build dependencies, and no missing scripts/Console errors. **A successful standalone retest of this fix was not reported in the conversation.** Ask the user for the result when it becomes relevant, or include it in their next build checklist. Do not claim runtime verification from a static material check.

## Validation and known limits

The user previously confirmed exploration/aiming/zoom, reactor cinematics, contextual prompts, detector response, medical healing, equipped fire illumination, failure/restart, and completion/replay/quit. Those are historical confirmations, not a guarantee after later changes.

Sheo's model uses the original capsule controller. The new locomotion and attachments, final choice, and both endings need in-game verification.

For relevant changes:

1. Inspect the current diff, scene, serialized references, and available Editor connection.
2. Make a bounded change while preserving user environment work and `.meta` identities.
3. Check compilation/Console, missing scripts, assigned references, and saved scene/assets when tools permit. If the Editor connection is unavailable, state that limit rather than implying those checks passed.
4. Give the user focused playtest steps. Builds/gameplay are user-operated by default unless the current task explicitly authorizes them.
5. After building, assess fresh scene/assembly data or build results. The copied Unity executable stub can retain an older timestamp even in a fresh build.

## Documents and historical assignment context

Use `DMET909 Assignment 3.pdf` in the project root for the current brief. Historical reference files may include:

- `Ali_58-6345_Assignment1.pdf`: original GDD and primary concept reference.
- `Elemental Anomaly Prototype Reflection.pdf`: original fire-room reflection.
- `DMET909 Assignment 1.pdf`, `DMET909 Lecture 1.pdf` through `DMET909 Lecture 4.pdf`, and `GDD Template.pdf`.
- The Assignment 2 brief was read from `C:/Users/alimf/Downloads/DMET909 Assignment 2.pdf`; it may not exist on another machine.
- `output/documents/Elemental Anomaly Assignment 2 Editable.docx`: latest agent-produced working report, intended for the user to fine-tune and return for cooperative editing.

The report has 30 object entries and 24 mechanics. It was revised to read as an expanded game design, removing repeated planned/implemented labels. The user prefers **no maps or diagrams** in that report and wants editable documents. Edit a returned/current document in place; do not regenerate over the user's revisions from old JSON/Python sources. The older PDF in the same output folder predates those Word revisions and must not be assumed current.

Historical Assignment 2 asked for multiple locations, at least 30 objects, concrete scale, boundaries and time, at least 20 mechanics, movement/interactions/traversal/weapons/resources, plus a prototype with at least five player-triggered world-changing actions, three Cinemachine behaviors, and three lighting behaviors. The broader written design did not require all its objects/mechanics to be built. The implemented fire slice was assessed against those minimums. These requirements and the old October deadline do not define the new milestone.

Optional historical notes and checkpoints are under ignored `tmp/lecture-review` and `tmp/baselines`. They may be unavailable on a clone and some are superseded, especially the old active Burn Bright notes. Use current source and this handoff first.

## Git and current checkout notes

- Latest checked commit: **`99dd49e` — Complete fire-sector prototype and exclude local documents**, on `main`. It was pushed to `origin/main` in the previous session. This handoff did not fetch or verify the remote again.
- `.gitignore` excludes PDFs (and their metas), `/output/`, `/tmp/`, and standard Unity-generated folders. Previously tracked PDFs and rendering scratch files were untracked while preserving local copies. They are not guaranteed to exist in a fresh clone; Git history was not rewritten.
- Keep source, scene, material/mesh assets and metas, package manifests/lockfile, and relevant project settings in version control. Audio and other binaries use the existing Git LFS configuration.
- At the start of this handoff there was an existing uncommitted change in `ProjectSettings/ProjectSettings.asset`: `preloadedAssets` had changed from the input-actions reference to an empty list. It was left untouched. Recheck `git diff` before deciding what it means or whether it belongs in a later commit.
- This handoff creation does not itself authorize a commit or push. Follow the user's current request and preserve unrelated local changes.

## Resuming work

Start with the latest user playtest notes. Verify the manual breach, the face-to-face dialogue, and both outcomes in a complete run.
