
# ContrBande Tounsia 🇹🇳

A 3D driving game inspired by Tunisian culture, featuring cargo-loaded pickup trucks, challenging roads, vehicle physics, and humorous gameplay.

## Features

- Multiple vehicles with different physical characteristics.
- Tunisian-inspired environments and circuits.
- Off-road driving, bumps, mud, and sand.
- Vehicle suspension and rollover physics.
- Cargo transport and humorous effects.

## Technologies

Unity 6 · C# · URP · WheelCollider · Git/GitHub

## Team

- Asma Daoud
- Lina Aounallah

## Asset Credits

- Toyota Land Cruiser model by [Author name]
- Source: [Sketchfab link]
- License: CC Attribution [version and link]
- Modifications: [if any]

### Code

- **CameraFollow.cs** — based on "unity-smooth-camera-follow" by healeycodes
  - Source: https://github.com/healeycodes/unity-smooth-camera-follow
  - License: MIT
  - Modifications: adapted for a car (follows car direction, relative height, looks ahead, LateUpdate, French comments)
- **SandEffect.cs** — based on `TireMarkCreate.cs` from "Randomation Vehicle Physics" by JustInvoke (Justin Couch)
  - Source: https://github.com/JustInvoke/Randomation-Vehicle-Physics
  - License: MIT
  - Modifications: kept only the debris particle logic, uses Unity's WheelCollider (GetGroundHit), French comments
- **TerrainDesert.cs** — based on `TerrainGenerator.cs` from "Simple Procedural Terrain" by Scrawk (Justin)
  - Source: https://github.com/Scrawk/Simple-Procedural-Terrain
  - License: MIT
  - Modifications: works on the scene's Terrain from the editor, TerrainLayer instead of SplatPrototype, added edge mountains + flat village area + road, palm trees only, French comments
- **CargoCounter.cs** — based on the OnTriggerEnter/OnTriggerExit example from the Unity documentation
  - Source: https://docs.unity3d.com/ScriptReference/MonoBehaviour.OnTriggerExit.html

### Fonts (used only to render the Arabic text images)

- **Aref Ruqaa** — The Aref Ruqaa Project Authors — https://github.com/alif-type/aref-ruqaa — SIL Open Font License 1.1
- **Amiri** — The Amiri Project Authors — https://github.com/aliftype/amiri — SIL Open Font License 1.1

### Textures and 3D assets

- Sand / rock textures — source to be completed (planned: "Arid ground textures" by pansapiens, https://opengameart.org/node/33424, CC0)
- Planned: Kenney (https://kenney.nl) — Retro Urban Kit, Nature Kit, Survival Kit, Car Kit — CC0
- Planned: Poly Haven (https://polyhaven.com) — textures, HDRI skies, rock models — CC0

See `JOURNAL_DE_TRAVAIL.md` for the detailed work log (in French).

## Status

🚧 Under development — Academic project.
