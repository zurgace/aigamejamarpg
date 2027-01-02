# X (Twitter) reference links

X posts REX MODE shared as references, with the takeaways for this game and the decisions made. Dates are when REX MODE shared the post (America/Detroit, ET).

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
- **Takeaways:** REX MODE asked whether this could give the girls a more "sexy" feel. The post itself is about mesh topology; the useful part was keeping the body's shape during motion. Hand-rebuild the hips, pelvis, glutes, thighs, knees, shoulders and chest with clean quad loops, shrinkwrap onto the existing sculpt, and add corrective shapes for deep bends. The pose notes sent at the same time asked for more confident poses while keeping the outfits unchanged, tasteful and clearly adult.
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
