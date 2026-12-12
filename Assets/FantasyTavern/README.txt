Fantasy Tavern: 104 semi-realistic fantasy props

Setup
1. Assets > Import Package > Custom Package, pick FantasyTavern.unitypackage.
2. Wait for the import to finish. An editor script then builds the materials and prefabs
   for your render pipeline (Built-in or URP). This takes about half a minute.
3. For the demo scene: Tools > Fantasy Tavern > Create Demo Scene.

Keep the FantasyTavern folder at Assets/FantasyTavern: the setup script looks for it there.
If the materials are pink, or you switched the render pipeline later, run
Tools > Fantasy Tavern > Rebuild Materials and Prefabs.

Using the props
- Drag the prefabs from Assets/FantasyTavern/Prefabs into your scene.
- Every prefab has colliders. The Castle and the Hut use mesh colliders, so characters can
  walk through the castle gate and around the courtyard.
- Light sources carry a point light called "Glow": Candle, Candle_Single, Cauldron, Lantern,
  Crystal_Cluster, Crystal_Ball, Jar_Mushrooms, Fireplace, Torch, Wall_Sconce and
  Floor_Candelabra.
- Models over 3,000 triangles have LOD0, LOD1 and LOD2 in a LODGroup.

Notes
- Supported: Built-in Render Pipeline and URP. HDRP is not supported.
- Tested in Unity 2022.3.62f3 (Built-in and URP 14). Linear colour space is recommended.
- Scale is in metres; every pivot sits on the floor.
- Turn on Bloom in post-processing for the soft glow of flames and crystals.
- Sparks and animated effects are not included; use the Particle System for those.
- Potion liquids use a transparent material; refraction is not simulated.
