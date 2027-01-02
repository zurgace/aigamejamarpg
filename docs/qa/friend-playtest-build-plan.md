# Friend playtest build: fastest path (Jan 1, 2027)

## Rule check first (quoted from the FAQ snapshot sources/faq-2027-01-01.md)
- "Do not solicit downloads or playtesting from jam members."
- "Do not ask jam members to playtest."
- So testers must not be jam members (jam Discord participants). Whether private friends who are also in the jam Discord may test: [UNCONFIRMED, ask #submission-support]
- Keep the friend build private. No playtest requests on the itch page, trailer, cover, description, or jam Discord.

## Recommended path: Windows x64 Mono build in GitHub Actions (GameCI)
Why: Windows is the jam target. Mono builds from a Linux runner, so no Windows runner or local PC is needed.
1. Add `.github/workflows/build-windows.yml` (coordinator commits it):
   - actions/checkout with `lfs: true`, cache `Library/`
   - `game-ci/unity-builder@v4`, `targetPlatform: StandaloneWindows64`, `unityVersion: 6000.7.1f1`
   - `actions/upload-artifact@v4` with the `build/StandaloneWindows64` folder
   - Trigger: workflow_dispatch plus pushes to claude-mode
2. REX MODE adds repo secrets himself in GitHub Settings > Secrets and variables > Actions. Never paste them in chat:
   - `UNITY_EMAIL`, `UNITY_PASSWORD` (account password; GameCI warns special characters can break it; Google/Apple logins need a password set on id.unity.com)
   - `UNITY_LICENSE` = contents of `Unity_lic.ulf` (Linux: `~/.local/share/unity3d/Unity/Unity_lic.ulf`) after activating Personal in Unity Hub. Reported: a machine-bound .ulf falls back to email/password activation on the runner, so try email/password only first if no machine is handy.
3. Run the workflow, download the artifact, zip it as the friend build.

## Blockers / risks
- **License:** only REX MODE can provide Unity credentials. 2FA on the Unity account may break CI activation [UNCONFIRMED].
- **Editor image:** a GameCI Docker image for 6000.7.1f1 must exist [UNCONFIRMED, check hub.docker.com/r/unityci/editor tags]. Fallback: nearest 6000.7.x tag or `customImage`.
- **First compile ever:** every review so far was static. Expect compile errors or missing references on the first run, so budget 1–3 fix cycles.
- **LFS quota:** checkout with LFS pulls the models and textures each run. GitHub's free LFS bandwidth is limited, so cache or limit runs.
- **Actions minutes:** a private repo uses monthly free minutes; a Unity build is roughly 20–40+ min.
- **Platform:** friends on Windows run it natively. Linux friends can use Proton (see proton-test-recipe.md).

## Web build (WebGL) alternative
- Same workflow with `targetPlatform: WebGL`. It needs the Web module in the image.
- Cons: URP toon shading and performance are unverified in browser, memory limits, controller quirks, and hosting must stay private (GitHub Pages is public on free plans). Use only if a friend can't run Windows.

## Fallback if CI activation fails
- REX MODE builds on his home PC (Unity Hub AUR `unityhub`, 6000.7.1f1 + Windows Build Support (Mono)) when he's back, or remotely over Tailscale only if he explicitly OKs it.

## Distribution (private)
- Share the ZIP directly (Drive link or a GitHub artifact for collaborators), or use a separate restricted itch.io project with download keys. Whether a restricted draft can later become the jam page: [UNCONFIRMED, ask #submission-support]

## Minimal friend-playtest checklist
1. Build ZIP unzips and `.exe` launches (SmartScreen "More info > Run anyway" is expected, no signing).
2. Title screen shows; Start works; hair picker and girl pick proceed.
3. Movement, camera, jump, sword strings, quick draw, dodge dash respond on keyboard/mouse and controller.
4. Protagonist model (or capsule fallback) visible and facing forward.
5. Tutorial and first sector playable; Lian fight can be won.
6. No soft-locks, falling through floors, or stuck UI; note the time and place of any.
7. Reach the ending/credits if time allows; note total time and deaths.
8. Report: PC specs (GPU), settings used, FPS feel, crashes (attach `%USERPROFILE%\AppData\LocalLow\<Company>\<Product>\Player.log`), the top 3 confusing moments.
