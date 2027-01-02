# X (Twitter) reference links

X posts REX MODE shared as references, with the takeaways for this game and the decisions made. Dates are when REX MODE shared the post (America/Detroit, ET).

The [link index](#link-index) lists every X and GitHub URL this Project can use, one line each.

## @Natural_cret

- **Link:** https://x.com/Natural_cret/status/2138929472229228598
- **Shared:** 2027-01-01
- **What it shows:** A Blender animator's tip that, during movement, the feet trace a saddle-shaped path and the hands trace a crescent.
- **Takeaways:** In edited runs, wall runs and cartwheels, check the foot and hand arcs with motion paths and avoid straight-line paths.
- **Status:** Recorded as an arc rule in [`docs/anim-refs/TEMPLATE.md`](../anim-refs/TEMPLATE.md) and cited in [`hero_cliff_dive.md`](../anim-refs/hero_cliff_dive.md), [`hero_self_catch.md`](../anim-refs/hero_self_catch.md), [`hero_wall_jump.md`](../anim-refs/hero_wall_jump.md) and [`hero_wall_run.md`](../anim-refs/hero_wall_run.md). Those four clip documents describe their saddle and crescent paths as planned interpretations.

## @gznnk_

- **Link:** https://x.com/gznnk_/status/2138981030761758960
- **Shared:** 2027-01-01
- **What it shows:** A modeling tip to add extra mesh around joints for clean knee bends, which the post says Neverness to Everness (NTE) models often do.
- **Takeaways:** Check the knees, elbows and hips of both the outfit and the plug suit in deep bends, and add edge loops where the auto-generated mesh pinches or collapses.
- **Status:** Applied by the 3D modeler to Lian and Iris, whose models are in [`Assets/_Game/Characters/Lian/Models/`](../../Assets/_Game/Characters/Lian/Models/) and [`Assets/_Game/Characters/Iris/Models/`](../../Assets/_Game/Characters/Iris/Models/). Later extended by the retopology from @DailyRabbitFeed below.

## @bei351009016

- **Link:** https://x.com/bei351009016/status/2138996988003635224
- **Shared:** 2027-01-01
- **What it shows:** A share of [the original post by @dycwjb5992363](https://x.com/dycwjb5992363/status/2138961160070390031) about 200 open-source 3D human motions (running, stops, turns, stairs, vaulting, parkour) and a text-to-motion tool.
- **Takeaways:** The motions are from [Ajian Motion](https://github.com/Ajian-Motion/ajian-motion), commit `f2fcfed`. The 3D modeler verified that the motion data is MIT-licensed and that retargeting works on the hero. The pack covers the hero's parkour moves but not most of Iris's acrobatics, such as cartwheels, boomerang moves and the thruster dive. Keep the MIT notice with redistributed motion or adaptations, and do not use the non-commercial demo character.
- **Status:** Applied to the hero's wall run, wall jump, cliff dive and self-catch in [`Assets/_Game/Characters/Protagonist/Animations/`](../../Assets/_Game/Characters/Protagonist/Animations/), and to additional locomotion clips. See [`docs/anim-refs/CREDITS.md`](../anim-refs/CREDITS.md), [`docs/animation/SOURCES_AND_LICENSES.md`](../animation/SOURCES_AND_LICENSES.md), [`docs/animation/licenses/AJIAN_MIT_LICENSE.txt`](../animation/licenses/AJIAN_MIT_LICENSE.txt) and [`AI_DISCLOSURE.md`](../../AI_DISCLOSURE.md).

## @maxt3chno

- **Link:** https://x.com/maxt3chno/status/2138612949530956207
- **Shared:** 2027-01-01
- **What it shows:** A comparison of AI-made 3D animation with and without a research and pose-approval step before animating.
- **Takeaways:** For every custom or edited animation clip: research the real movement and write one Markdown reference per clip; make cloud-generated key-pose images of our own character; get the coordinator's approval of those poses; only then build or edit the animation.
- **Status:** Adopted as a standing workflow for the 3D modeler. The workflow is in [`docs/anim-refs/TEMPLATE.md`](../anim-refs/TEMPLATE.md), and the resulting references are in [`docs/anim-refs/`](../anim-refs/) and [`docs/animation/anim-refs/`](../animation/anim-refs/).

## @cryptowluha

- **Link:** https://x.com/cryptowluha/status/2138267182588911958
- **Shared:** 2027-01-01
- **What it shows:** An image-card thread, "20 tricks to make a 3D game look realistic".
- **Takeaways:** Adapt the selected tricks, such as distance fog, lighting, baked occlusion, varied floor panels and edge highlights, to our stylized toon look and Unity URP performance budget. Flag or skip anything that conflicts with that look or with readability.
- **Status:** Applied in the Sector 1 Skybridge kit. The card-by-card record of what was applied, adapted or skipped is in [`concept-art/world/2027-01-01/sector1-kit3d-v2/REFERENCE_TRICKS.md`](../../concept-art/world/2027-01-01/sector1-kit3d-v2/REFERENCE_TRICKS.md); the earlier version is [`concept-art/world/2027-01-01/sector1-kit3d/REFERENCE_TRICKS.md`](../../concept-art/world/2027-01-01/sector1-kit3d/REFERENCE_TRICKS.md).

## @gognaa

- **Link:** https://x.com/gognaa/status/2137959034422776174
- **Shared:** 2027-01-01
- **What it shows:** An image-card thread, "20 game design tricks to make it addictive".
- **Takeaways:** Selected ideas include optional risky side routes with gold scrap, synergies between stolen abilities, mixed enemy counter types, alternating tension and release, showing ledges before the hero can reach them, a death screen with boss progress, and instant retry. Keep sequential level-ups; skip pick-one-of-three upgrades, the shrinking arena, ghost racing and a separate bank-or-lose currency.
- **Status:** Written into [`docs/GDD.md`](../GDD.md) section 4.8, "Game feel and hooks", where it is marked as proposed and its cards are labelled D. The early ledge and wall-run previews are recorded in the [Sector 1 kit v2 reference mapping](../../concept-art/world/2027-01-01/sector1-kit3d-v2/REFERENCE_TRICKS.md).

## @boilerplatedev

- **Link:** https://x.com/boilerplatedev/status/2138417351036985623
- **Shared:** 2027-01-01
- **What it shows:** An image-card thread, "12 game feel tricks to make it juicy".
- **Takeaways:** Prioritize coyote time, input buffering for jump, quick draw and dash, clear poses and sounds for white and red attack warnings, hit-stop that still captures input, sparks on sword hits, layered sounds, screen shake with an off switch, and a smoother camera for hallways and wall runs.
- **Status:** Written into [`docs/GDD.md`](../GDD.md) section 4.8, "Game feel and hooks", where it is marked as proposed and its cards are labelled F.

## @DailyRabbitFeed

- **Link:** https://x.com/DailyRabbitFeed/status/2138971877619925477
- **Shared:** 2027-01-01
- **What it shows:** A Blender tutorial on retopologizing an athletic character's legs and pelvis into clean quad loops that follow the muscles and joints.
- **Takeaways:** The post is about mesh topology. The useful part is keeping the body's shape during motion. Hand-rebuild the hips, pelvis, thighs, knees, shoulders and chest with clean quad loops, shrinkwrap onto the existing sculpt, and add corrective shapes for deep bends.
- **Status:** REX MODE approved the retopology, and the 3D modeler applied it to Lian and Iris in commit `94afe08`: [`Assets/_Game/Characters/Lian/Models/`](../../Assets/_Game/Characters/Lian/Models/) and [`Assets/_Game/Characters/Iris/Models/`](../../Assets/_Game/Characters/Iris/Models/). Six corrective shapes are driven by [`Assets/_Game/Scripts/Characters/CorrectiveShapeDriver.cs`](../../Assets/_Game/Scripts/Characters/CorrectiveShapeDriver.cs). When delivered, the retopology had been checked in Blender but not yet in Unity.

## @Bondy_888

- **Link:** https://x.com/Bondy_888/status/2138836359389552730
- **Shared:** 2027-01-01
- **What it shows:** A list of 11 open-source tools for using AI agents to build mechanical characters and worn surfaces in Blender.
- **Takeaways:** REX MODE asked to check whether all the tools comply and to use them if they improve the project. After a license check on 2027-01-01:
  - Approved (MIT): Dream Loop, Material Maker, Blender Agent Skills (without its `gallery/` art) and Blenderwright (Blender 5.2 and Xvfb, raw Python left off).
  - Skipped: PartCrafter (restrictions on Hunyuan output and the non-commercial RMBG model), Image 2 Sculpt (non-commercial MoGe weights) and Blender Cinematic Loops (no license).
  - The remaining four were usable but did not add anything beyond the approved tools.
- **Status:** Assigned to the 3D modeler on cloud compute for colour matching and subtle worn-chrome materials on the placeholder robots. The robot pass is in [`Assets/_Game/Art/Characters/Placeholders/`](../../Assets/_Game/Art/Characters/Placeholders/), but the tools themselves were not run; see [Other references](#other-references).

## @KASGAMESTUDIO

- **Link:** https://x.com/KASGAMESTUDIO/status/2138970241103474911
- **Shared:** 2027-01-01
- **What it shows:** A rigging demo that derives a game rig from a full anatomical rig, including scapulae and carpal and tarsal bones.
- **Takeaways:** Use it as a technique reference only; there is no asset to take. Improve shoulder and shoulder-blade deformation when arms are raised, building on Lian's and Iris's shoulder-raise correctives, and make finger poses wrap the katana, glaive, staff and revolvers. Keep bone names, GUIDs and the Unity Humanoid avatar valid.
- **Status:** Queued with the 3D modeler, on cloud compute only. Start with Lian and Iris, then the hero, after Lian's black hair recolour and the Boar and Hawk rig cleanup. Deliver before/after sheets for overhead arms and weapon grips, and update [`AI_DISCLOSURE.md`](../../AI_DISCLOSURE.md).

## Other references

- [Dream Loop](https://github.com/achimala/dream-loop) (MIT), from the @Bondy_888 post: compares renders against reference art. The robot colour-match pass in commit `cffa9bd` followed this approach with a custom CIELAB script. Dream Loop's own code was not run.
- [Material Maker](https://github.com/RodZill4/material-maker) (MIT), from the @Bondy_888 post: procedural textures for subtle worn chrome with edge scuffs on the placeholder robots, keeping the Synthwave look. It was not used; the robot materials were made with Blender procedurals instead. Any future use is limited to self-made graphs or community materials with a confirmed license.

Both are listed in the "Tools NOT Used" section of [`AI_DISCLOSURE.md`](../../AI_DISCLOSURE.md).

## @gznnk_ hands and fingers

- **Link:** https://x.com/gznnk_/status/2139326783313105206
- **Shared:** 2027-01-02
- **What it shows:** A before-and-after of a 3D character's hands and fingers, where hose-like finger bends were corrected.
- **Takeaways:** Use it as a hand and finger deformation check when reviewing weapon grips and raised-arm poses.
- **Status:** Recorded for REX MODE. Not yet applied.

## @tetumemo combat motion

- **Link:** https://x.com/tetumemo/status/2139289349376323754
- **Shared:** 2027-01-02
- **What it shows:** Combat motion from a rendered first frame, then pose transfer onto the rig.
- **Takeaways:** Combat motion from a rendered first frame, then pose transfer onto the rig. Source writeup: https://x.com/EsotericCofe/status/2139148565868126613
- **Status:** Recorded for REX MODE. Not yet applied.

## @EsotericCofe source writeup

- **Link:** https://x.com/EsotericCofe/status/2139148565868126613
- **Shared:** 2027-01-02
- **What it shows:** The source writeup behind the @tetumemo combat-motion post.
- **Takeaways:** Read this as the source writeup behind the tetumemo post.
- **Status:** Recorded for REX MODE. Not yet applied.

## @dycwjb5992363 Ajian Motion 6.5.1

- **Link:** https://x.com/dycwjb5992363/status/2139324417801072804
- **Shared:** 2027-01-02
- **What it shows:** Ajian Motion 6.5.1, 500 human motion clips.
- **Takeaways:** Ajian Motion 6.5.1, 500 human motion clips. Keep the MIT notice. Do not use the non-commercial demo character.
- **Status:** Recorded for REX MODE. Not yet applied.

## @lidamidorin modeling turntables

- **Link:** https://x.com/lidamidorin/status/2139256825778446778
- **Shared:** 2027-01-02
- **What it shows:** Modeling reference turntables.
- **Takeaways:** Modeling reference turntables. Skip any swimsuit reference for this jam.
- **Status:** Recorded for REX MODE. Not yet applied.

## @gznnk_ shoulder weights

- **Link:** https://x.com/gznnk_/status/2139266349931315213
- **Shared:** 2027-01-02
- **What it shows:** Shoulder weights solved from a raised-arm pose so the arm does not collapse.
- **Takeaways:** Shoulder weights solved from a raised-arm pose so the arm does not collapse.
- **Status:** Recorded for REX MODE. Not yet applied.

## @watasida_yoo follow-through clip

- **Link:** https://x.com/watasida_yoo/status/2139190403027095700
- **Shared:** 2027-01-02
- **What it shows:** A fixed-camera reference clip for hops, jog, and a turn, to check cloth and hair follow-through.
- **Takeaways:** Fixed-camera reference clip for hops, jog, and a turn, to check cloth and hair follow-through.
- **Status:** Recorded for REX MODE. Not yet applied.

## @howtoprompt__ Rust Blender MCP

- **Link:** https://x.com/howtoprompt__/status/2138941956910956679
- **Shared:** 2027-01-02
- **What it shows:** A post about a Rust Blender MCP server for agent control of modelling, materials, UVs, animation, rendering, and export.
- **Takeaways:** Post about a Rust Blender MCP server for agent control of modelling, materials, UVs, animation, rendering, and export. The repository is https://github.com/EL4CTEO/rust-blender-mcp. Not installed yet.
- **Status:** Recorded for REX MODE. Not installed.

## @Kong_Hank visual cheat sheets

- **Link:** https://x.com/Kong_Hank/status/2139218124473823558
- **Shared:** 2027-01-02
- **What it shows:** Visual Cheat Sheets Vol. 6, 10 stylized fire, magic, and spell VFX tricks, with before and after animated.
- **Takeaways:** Use it as a VFX timing and shader reference for fire, magic, and spell effects. Keep the effects readable in the stylized look. Do not copy the sheep art.
- **Status:** Recorded for REX MODE. Not yet applied.

## @0xMovez prompt cards

- **Link:** https://x.com/0xMovez/status/2139092005615517998
- **Shared:** 2027-01-01
- **What it shows:** Seven prompt cards labeled unofficial by @0xMovez: Realism, Render, Open City, Critics, Swarm, Bot Team, Factory.
- **Takeaways:** Check a screenshot against a reference and fix the biggest gap. Start world work from data, one sun and sky, and test the roads. Score looks, feel, sound, and speed, and keep a change only if one score rises and none fall. The swarm, bot-team, and factory cards are agent process, not game art. Do not switch this jam to photoreal.
- **Status:** Recorded for REX MODE. Not yet applied.

## @RYFTCORP 3D render cards

- **Link:** https://x.com/RYFTCORP/status/2139123218892177558
- **Shared:** 2027-01-01
- **What it shows:** Nine before-and-after 3D render cards: Explosions, Skin, Tornado, Bullet, Lava, Weapons, Ocean, Ground, Light. The prompts name RYFT MCP. Do not add that tool.
- **Takeaways:** Explosion timing is a short flash, a ground dust ring, a fireball that cools from white to black, debris, then smoke, with sound delayed by distance. A katana or rifle needs separate wood and metal, beveled edges, and wear only where hands rub. Light is one key, bounce, and contact shadows, checked at thumbnail size. Ground needs height variation, clumps, and fog. Skip the photoreal skin card for the stylized hero. Tornado, lava, and ocean are reference only unless the current wasteland already needs them.
- **Status:** Recorded for REX MODE. Not yet applied.

## @tetumemo Neko Animation

- **Link:** https://x.com/tetumemo/status/2139179894441677114
- **Shared:** 2027-01-02
- **What it shows:** A Japanese share of Neko Animation, an open-source 3D animation app made for AI. Original post: https://x.com/softpoo/status/2137408848491344170
- **Repo:** https://github.com/neko-legends/neko-animation redirects to https://github.com/neko-legends/neko-animator
- **Takeaways:** Pin the feet, then move the body, so a block or strike does not slide. Set key poses and fill the frames between. Pose fingers one by one. Match a pose from a picture. Export FBX, GLB, or VRM. The app and demo assets are MIT. `public/body/person.bin` is Apache 2.0 and needs its notice. Do not install it yet.
- **Status:** Recorded for REX MODE. Not installed.

## @RealMarvelX web game tools

- **Link:** https://x.com/realmarvelx/status/2138997778479001999
- **Shared:** 2027-01-02
- **What it shows:** A list of 20 GitHub repositories for building a 2D or 3D game with an AI coding agent.
- **Takeaways:** These are web or Three.js game tools, not Unity tools. Keep them as optional web-stack references. Do not treat them as Unity packages for this jam.
- **Status:** Recorded. The 20 repositories are listed under [Web and Three.js game tools](#web-and-threejs-game-tools).

## Project GitHub links

- https://github.com/zurgace/aigamejamarpg — public game repository for this jam.
- https://github.com/zurgace/aigamejamarpg/releases — Windows playtest builds, when a release is published.
- https://github.com/zurgace/aigamejamarpg/pull/5 — recorded pull request from `claude-mode` toward `main`.
- https://github.com/zurgace/aigamejamarpg/pull/6 — recorded pull request that merged into `claude-mode`.
- https://github.com/Ajian-Motion/ajian-motion — MIT human motion library used for parkour and locomotion retargets. Keep the MIT notice. Do not use the non-commercial demo character.
- https://github.com/gznnk/jiscribe — MIT SVG canvas that people and AI agents can edit together, useful for diagrams and mockups.
- https://github.com/theNoseKnows — GitHub profile for Elf (The Nose Knows).
- https://github.com/achimala/dream-loop — MIT render-to-reference comparison tool from the @Bondy_888 post. The code was not run.
- https://github.com/RodZill4/material-maker — MIT procedural texture tool from the @Bondy_888 post. It was not used.
- https://github.com/EL4CTEO/rust-blender-mcp — Apache-2.0 Blender MCP server. Needs Blender 4.2 or newer. Not installed yet.
- https://github.com/neko-legends/neko-animation — redirects to https://github.com/neko-legends/neko-animator. App and demo assets are MIT. `public/body/person.bin` is Apache 2.0 and needs its notice. Not installed yet.
- https://github.com/neko-legends/neko-animator — current Neko Animator repo. App and demo assets are MIT. `public/body/person.bin` is Apache 2.0 and needs its notice. Not installed yet.

## Web and Three.js game tools

These 20 repositories come from the @RealMarvelX post. They are web or Three.js game tools, not Unity tools.

- https://github.com/pmndrs/postprocessing — web / Three.js tool, not a Unity tool: bloom, blur, and other post effects.
- https://github.com/patriciogonzalezvivo/lygia — web / Three.js tool, not a Unity tool: reusable shaders for water, lighting, and materials.
- https://github.com/open-era/OpenVFX — web / Three.js tool, not a Unity tool: ready-made explosions, portals, lightning, and magic effects.
- https://github.com/PavelDoGreat/WebGL-Fluid-Simulation — web / Three.js tool, not a Unity tool: moving smoke and liquid effects.
- https://github.com/mxgmn/WaveFunctionCollapse — web / Three.js tool, not a Unity tool: generate maps and tile worlds from examples.
- https://github.com/dgreenheck/ez-tree — web / Three.js tool, not a Unity tool: generate trees and export them as 3D models.
- https://github.com/ZyFou/ProceduralTerrains — web / Three.js tool, not a Unity tool: mountains, landscapes, and planets.
- https://github.com/sparkjsdev/spark — web / Three.js tool, not a Unity tool: render 3D Gaussian splat scenes in Three.js.
- https://github.com/mrdoob/three.js — web / Three.js tool, not a Unity tool: browser 3D engine.
- https://github.com/BabylonJS/Babylon.js — web / Three.js tool, not a Unity tool: browser 3D game and rendering engine.
- https://github.com/playcanvas/engine — web / Three.js tool, not a Unity tool: web game engine that runs across devices.
- https://github.com/KilledByAPixel/LittleJS — web / Three.js tool, not a Unity tool: lightweight HTML5 game engine.
- https://github.com/phoboslab/q1k3 — web / Three.js tool, not a Unity tool: tiny browser FPS source to study.
- https://github.com/dimforge/rapier/tree/master/typescript — web / Three.js tool, not a Unity tool: Rapier physics for TypeScript and the web.
- https://github.com/yomotsu/camera-controls — web / Three.js tool, not a Unity tool: smooth camera movement and transitions.
- https://github.com/KilledByAPixel/ZzFX — web / Three.js tool, not a Unity tool: generate short game sound effects.
- https://github.com/juliangarnier/anime — web / Three.js tool, not a Unity tool: animate health bars, menus, and UI.
- https://github.com/yoannmoinet/nipplejs — web / Three.js tool, not a Unity tool: virtual joysticks for mobile web controls.
- https://github.com/dmotz/trystero — web / Three.js tool, not a Unity tool: peer-to-peer multiplayer without a custom game server.
- https://github.com/richardtallent/vite-plugin-singlefile — web / Three.js tool, not a Unity tool: bundle a web game into one HTML file.

## Link index

- https://x.com/Natural_cret/status/2138929472229228598 — foot and hand arc reference for runs, wall runs, and cartwheels.
- https://x.com/gznnk_/status/2138981030761758960 — add mesh around joints so knees and other bends stay clean.
- https://x.com/gznnk_/status/2139326783313105206 — before-and-after fix for 3D character hands and fingers that bent like a hose.
- https://x.com/bei351009016/status/2138996988003635224 — share of an open-source human motion pack and text-to-motion tool.
- https://x.com/dycwjb5992363/status/2138961160070390031 — original post for the 200 open-source 3D human motions.
- https://x.com/maxt3chno/status/2138612949530956207 — research and pose approval before AI 3D animation.
- https://x.com/cryptowluha/status/2138267182588911958 — 20 tricks for making a 3D game look more realistic.
- https://x.com/gognaa/status/2137959034422776174 — 20 game design tricks for hooks and replay.
- https://x.com/boilerplatedev/status/2138417351036985623 — 12 game feel tricks for jump, dash, hits, and camera.
- https://x.com/DailyRabbitFeed/status/2138971877619925477 — Blender retopology reference for clean quad loops on legs and pelvis.
- https://x.com/Bondy_888/status/2138836359389552730 — open-source Blender tools for mechanical characters and worn surfaces.
- https://x.com/KASGAMESTUDIO/status/2138970241103474911 — technique reference for deriving a game rig from an anatomical rig.
- https://x.com/realmarvelx/status/2138997778479001999 — lists 20 GitHub repos for building a 2D or 3D web game with an AI coding agent.
- https://x.com/tetumemo/status/2139289349376323754 — combat motion from a rendered first frame, then pose transfer onto the rig.
- https://x.com/EsotericCofe/status/2139148565868126613 — source writeup behind the tetumemo combat-motion post.
- https://x.com/dycwjb5992363/status/2139324417801072804 — Ajian Motion 6.5.1, 500 human motion clips.
- https://x.com/lidamidorin/status/2139256825778446778 — modeling reference turntables. Skip any swimsuit reference for this jam.
- https://x.com/gznnk_/status/2139266349931315213 — shoulder weights solved from a raised-arm pose so the arm does not collapse.
- https://x.com/watasida_yoo/status/2139190403027095700 — fixed-camera reference clip for hops, jog, and a turn, to check cloth and hair follow-through.
- https://x.com/howtoprompt__/status/2138941956910956679 — post about a Rust Blender MCP server for agent control of modelling, materials, UVs, animation, rendering, and export.
- https://x.com/Kong_Hank/status/2139218124473823558 — Visual Cheat Sheets Vol. 6, 10 stylized fire, magic, and spell VFX tricks, with before and after animated.
- https://x.com/0xMovez/status/2139092005615517998 — seven unofficial prompt cards for reference checks, world setup, scoring, and agent process. Do not switch this jam to photoreal.
- https://x.com/RYFTCORP/status/2139123218892177558 — nine before-and-after 3D render cards for explosions, weapons, light, and ground. Do not add RYFT MCP.
- https://x.com/tetumemo/status/2139179894441677114 — Japanese share of Neko Animation, an open-source 3D animation app made for AI.
- https://x.com/softpoo/status/2137408848491344170 — original post for Neko Animation.
- https://github.com/zurgace/aigamejamarpg — public game repository for this jam.
- https://github.com/zurgace/aigamejamarpg/releases — Windows playtest builds, when a release is published.
- https://github.com/zurgace/aigamejamarpg/pull/5 — recorded pull request from `claude-mode` toward `main`.
- https://github.com/zurgace/aigamejamarpg/pull/6 — recorded pull request that merged into `claude-mode`.
- https://github.com/Ajian-Motion/ajian-motion — MIT human motion library for parkour and locomotion retargets.
- https://github.com/gznnk/jiscribe — MIT SVG canvas for diagrams and mockups that people and agents can edit together.
- https://github.com/theNoseKnows — GitHub profile for Elf (The Nose Knows).
- https://github.com/achimala/dream-loop — MIT render-to-reference comparison tool. The code was not run.
- https://github.com/RodZill4/material-maker — MIT procedural texture tool. It was not used.
- https://github.com/EL4CTEO/rust-blender-mcp — Apache-2.0 Blender MCP server. Needs Blender 4.2 or newer. Not installed yet.
- https://github.com/neko-legends/neko-animation — redirects to https://github.com/neko-legends/neko-animator. App and demo assets are MIT. `public/body/person.bin` is Apache 2.0 and needs its notice. Not installed yet.
- https://github.com/neko-legends/neko-animator — current Neko Animator repo. App and demo assets are MIT. `public/body/person.bin` is Apache 2.0 and needs its notice. Not installed yet.
- https://github.com/pmndrs/postprocessing — web / Three.js tool, not a Unity tool: bloom, blur, and other post effects.
- https://github.com/patriciogonzalezvivo/lygia — web / Three.js tool, not a Unity tool: reusable shaders for water, lighting, and materials.
- https://github.com/open-era/OpenVFX — web / Three.js tool, not a Unity tool: ready-made explosions, portals, lightning, and magic effects.
- https://github.com/PavelDoGreat/WebGL-Fluid-Simulation — web / Three.js tool, not a Unity tool: moving smoke and liquid effects.
- https://github.com/mxgmn/WaveFunctionCollapse — web / Three.js tool, not a Unity tool: generate maps and tile worlds from examples.
- https://github.com/dgreenheck/ez-tree — web / Three.js tool, not a Unity tool: generate trees and export them as 3D models.
- https://github.com/ZyFou/ProceduralTerrains — web / Three.js tool, not a Unity tool: mountains, landscapes, and planets.
- https://github.com/sparkjsdev/spark — web / Three.js tool, not a Unity tool: render 3D Gaussian splat scenes in Three.js.
- https://github.com/mrdoob/three.js — web / Three.js tool, not a Unity tool: browser 3D engine.
- https://github.com/BabylonJS/Babylon.js — web / Three.js tool, not a Unity tool: browser 3D game and rendering engine.
- https://github.com/playcanvas/engine — web / Three.js tool, not a Unity tool: web game engine that runs across devices.
- https://github.com/KilledByAPixel/LittleJS — web / Three.js tool, not a Unity tool: lightweight HTML5 game engine.
- https://github.com/phoboslab/q1k3 — web / Three.js tool, not a Unity tool: tiny browser FPS source to study.
- https://github.com/dimforge/rapier/tree/master/typescript — web / Three.js tool, not a Unity tool: Rapier physics for TypeScript and the web.
- https://github.com/yomotsu/camera-controls — web / Three.js tool, not a Unity tool: smooth camera movement and transitions.
- https://github.com/KilledByAPixel/ZzFX — web / Three.js tool, not a Unity tool: generate short game sound effects.
- https://github.com/juliangarnier/anime — web / Three.js tool, not a Unity tool: animate health bars, menus, and UI.
- https://github.com/yoannmoinet/nipplejs — web / Three.js tool, not a Unity tool: virtual joysticks for mobile web controls.
- https://github.com/dmotz/trystero — web / Three.js tool, not a Unity tool: peer-to-peer multiplayer without a custom game server.
- https://github.com/richardtallent/vite-plugin-singlefile — web / Three.js tool, not a Unity tool: bundle a web game into one HTML file.
