# 3D Wave Third-Person Shooter with Destructible Terrain (Unity)

3D **third-person shooter** built in **Unity** featuring wave-based combat and **destructible volumetric terrain** generated and updated using the **Marching Cubes** algorithm. Both player projectiles and enemy projectiles dynamically deform and carve into the terrain during gameplay.

## Key Features

* **Third-Person Shooter Gameplay:** player movement, camera/aiming, shooting mechanics, and combat feedback.
* **Wave System:** progressive enemy waves with escalating challenge and spawning logic.
* **Destructible Terrain via Marching Cubes:** volumetric scalar field / density grid converted into mesh geometry using Marching Cubes, dynamically updated when projectiles impact the terrain.
* **Bidirectional Terrain Destruction:** terrain deformation is triggered by both player shots and enemy projectiles, altering cover and navigation dynamically throughout a match.

## Tech Stack & Requirements

* **Engine:** Unity 6
* **Language:** C#
* **Render Pipeline:** URP
* **Key Systems:** Marching Cubes mesh generation/rebuilding, projectile & collision handling, enemy wave controller.

## Repository Structure

* `Assets/` — Game scripts, scenes, prefabs, materials, shaders, and Marching Cubes implementation.
* `Packages/` — Package manifest (`manifest.json`) and lock file.
* `ProjectSettings/` — Unity project and physics/input/layer configuration.

## Getting Started

1. Clone this repository to your machine.
2. Open **Unity Hub**, click **Add** (or **Open**), and select the root project folder.
3. Open the main gameplay scene located in `Assets/[Scenes/MenuPrincipal.unity]` and press **Play** in the Unity Editor.

## Controls

* **Move:** `[WASD / Arrow Keys]`
* **Aim / Camera:** `[Mouse]`
* **Fire:** `[Left Click]`
* **Change Mode (Shooting/Modifying terrain):** `[X]`

## Technical Notes, Limitations & Future Improvements

* **Mesh regeneration & colliders:** updating Marching Cubes meshes and physics colliders on impact is a classic performance hotspot in real-time games—optimizing dirty chunks/regions or frame budgets helps keep framerate steady during heavy combat.
* **Cover & navigation:** as terrain is carved out by player and enemy fire, existing cover changes dynamically, which impacts combat flow and enemy positioning.
* **Future improvements:** chunk-based mesh updates, object pooling for projectiles/particles, audio/visual feedback on terrain deformation, or destructible props/objectives.