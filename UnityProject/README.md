# WAR-ZONE — Unity 3D Starter

This is a Unity project foundation for a cross-platform first-person shooter. It is intentionally kept on the `unity-3d-foundation` branch so the existing GitHub Pages game and URL remain unchanged.

## Targets
- Windows desktop
- Android and iOS touch controls
- WebGL browser build (subject to Unity version, browser memory and performance limits)

## Unity setup
1. Install Unity Hub and a current Unity LTS editor.
2. Create a **3D (URP)** project named `WAR-ZONE`.
3. Copy the contents of this `UnityProject` folder into the new project's `Assets` folder (preserving folders).
4. Create a scene named `Main`, add a floor, player capsule with CharacterController, a Camera as a child, and assign the scripts described below.
5. Add NavMesh components and bake a NavMesh for enemy navigation.
6. Add your licensed character, weapon, environment and animation assets. The scripts are gameplay foundations, not finished photorealistic art assets.

## Controls
- Desktop: WASD, mouse look, left click to fire, E to interact, R to reload.
- Touch: connect on-screen UI buttons/joystick to the public methods in `PlayerFPSController`.

## Important
A Unity WebGL build must be generated with Unity Editor before it can be published to GitHub Pages. The current Pages URL is preserved; do not change the repository name or Pages configuration. 8K textures are not recommended for mobile/WebGL; use platform-specific texture quality and resolution scaling.
