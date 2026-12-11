# Minimap 1.2.0 (optimized / WreckMP-safe / Low-End mode)

Based on Minimap 1.1.3 by RedJohn260 (decompiled with ilspycmd).

## Performance
- Map cameras (small + big) render ONLY while their map is visible (before: both rendered every frame).
- Icon update: no per-icon GetComponent / new Vector3[4] / SetParent every frame (corners cached, parent set once).
- Day/night texture check: once per second, SetActive only on change (before: FSM string lookup + 2x SetActive per frame).
- Compass toggle only on change; junk car / bale status read from cached FSM vars twice per second.
- Zoom effect and big-map camera input are skipped when the map is hidden.
- ActiveStatusDetector no longer has an Update() on 11 objects.

## Low-End PC mode (new checkbox: Mod Settings -> Minimap -> Performance; reload save to apply)
- Map cameras render by hand ~8x/s (small) and ~20x/s (big) instead of every frame.
- Render textures are scaled to 50% and MSAA is turned off on them.
- Icons are repositioned ~12x/s.

## Bug fixes
- Removed icons were never destroyed (only the Image component was) -> leaked GameObjects.
- Icons whose owner was destroyed caused NullReferenceException every frame.
- Job icons blinked forever (ActiveStatusDetector.Update does not run on inactive objects).
- Big map camera reacted to mouse buttons/scroll while the map was closed.
- Load failure was reported as "Loaded successfully" and then spammed errors every frame from Update.
- Stale useless read of Minimap.xml on load; corrupted save file now falls back to defaults.
- Static icon lists are cleared on each load.

## WreckMP / multiplayer safety
- Every game object except PLAYER/SUN/MAP is optional: a missing/renamed object (vehicles, jobs, bus stops by child index, junk cars, hand camera, PlayerSpeed) only skips that icon instead of aborting the entire load.
- Blink/darts setup is guarded; Update/Save do nothing if the mod did not load.
- NOTE: other WreckMP players are not shown on the map (needs WreckMP player object names / API).

## Build
dotnet build -c Release   (references are taken from the game's Managed folder, see Minimap.csproj)

## Defaults (1.2.0)
- Small map is anchored to the top-right screen corner by default (old saved positions are reset once; dragging still works and is saved).
- Big map: Ctrl+Shift (hold Ctrl, press Shift). Hide/show minimap: Ctrl+Tab. New key IDs are used, so old saved keybinds do not override these; everything can still be rebound in Mod Settings -> Keybinds.
