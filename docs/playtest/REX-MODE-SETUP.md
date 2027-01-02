# REX MODE: make a Windows playtest build from your phone

Do this on github.com. Do not paste passwords into chat.

The game files live on the **claude-mode** branch. The GitHub default branch is **main**.

GitHub only shows **Run workflow** after `.github/workflows/build-windows.yml` is also on **main**. If you do not see that button, the workflow file is not on main yet. Ask for that file to be copied to main, then come back here.

## 1. Make a Unity password if you need one

1. Open https://id.unity.com
2. Sign in.
3. If you normally use Google or Apple, set a Unity password on that site.
4. Prefer a password with letters and numbers only. GameCI can fail when the password has special characters.
5. If the Unity account uses 2FA, CI login can fail. Then use the license-file fallback in step 3.

## 2. Add the two required secrets

1. Open https://github.com/zurgace/aigamejamarpg
2. Tap **Settings**.
3. Tap **Secrets and variables**, then **Actions**.
4. Tap **New repository secret**.
5. Name: `UNITY_EMAIL`  
   Secret: your Unity account email.  
   Tap **Add secret**.
6. Tap **New repository secret** again.
7. Name: `UNITY_PASSWORD`  
   Secret: your Unity password.  
   Tap **Add secret**.

## 3. Optional fallback: UNITY_LICENSE

Use this only if email and password fail, often because of 2FA.

1. On a computer with Unity Hub, sign in and activate a Personal license.
2. Find `Unity_lic.ulf`:
   - Windows: `C:\ProgramData\Unity\Unity_lic.ulf`
   - Mac: `/Library/Application Support/Unity/Unity_lic.ulf`
   - Linux: `~/.local/share/unity3d/Unity/Unity_lic.ulf`
3. Open that file and copy **all** of the text.
4. On GitHub: **Settings > Secrets and variables > Actions > New repository secret**.
5. Name: `UNITY_LICENSE`  
   Secret: the full file text.  
   Tap **Add secret**.

Keep `UNITY_EMAIL` and `UNITY_PASSWORD` even when you add the license file.

## 4. Run the build

1. Open https://github.com/zurgace/aigamejamarpg
2. Tap **Actions**.
3. Tap **Build Windows playtest**.
4. Tap **Run workflow**.
5. Set the branch to **claude-mode**.
6. Tap the green **Run workflow** button.
7. Wait. The first run can take a long time.

If the run is red, open it and read the error. The usual first failure is a missing secret or Unity login.

## 5. Get the download links

When the run is green:

1. Open https://github.com/zurgace/aigamejamarpg/releases
2. Open the newest **draft** named **Playtest** plus a number. The tag looks like `playtest-12`.
3. Download:
   - **AI Game Jam ARPG-Setup.exe** for friends
   - **AI Game Jam ARPG-Portable.zip** if a friend cannot run the installer
4. Send those files plus `docs/playtest/HOW-TO-PLAY-WINDOWS.md`.

The release stays a **draft**, so it is not a public download page. Only people who can edit the repo can see draft releases.

The same files are also on the Actions run as artifacts named `windows-installer` and `windows-portable-zip`. This repo is public, so those Actions artifacts can be downloaded by anyone who opens the run. Prefer the draft Release when you share with friends.

## Names to look for

| Thing | Name |
|---|---|
| Workflow | Build Windows playtest |
| Installer file | AI Game Jam ARPG-Setup.exe |
| Portable ZIP | AI Game Jam ARPG-Portable.zip |
| Artifact | windows-installer |
| Artifact | windows-portable-zip |
| Draft release tag | playtest-`<run number>` |
