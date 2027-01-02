# Playtest Feedback Form

Based on GDD v0.6.6, [`integration-checklist.md`](integration-checklist.md) and the friend-playtest priorities in `mapping.md`.

**Team setup:** Prefill the build/commit before sending. Section 1 is the team copy; send only the copy-paste form in Section 2. Questions 4, 8 and 9 have short written answers; the rest are quick choices. The triage thresholds are proposed team defaults. The form works for both the minimum Sector 1 playtest and the full MVP. Send it privately to friends outside the jam: `mapping.md` records the official rule against soliciting playtesters from jam members.

## 1. Feedback form (team copy)

**About 5 minutes:** roughly 1 minute for the session details and 4 minutes for 10 questions.

Thanks for trying our early katana action game! This takes about 5 minutes. Honest answers help, and it's fine if you stopped early. Answer for your first run, and use the "didn't reach / try" option if something wasn't in your game.

Optional: Record your screen while you play, and send a short clip of any bug. If you'd rather not record, a written description is enough. Keep private information out of recordings. Please keep answers and clips friendly and stream-safe.

### Your session

Build / commit (copy from the message with your download): [BUILD / COMMIT]  
Date played:  
Tester handle (a nickname is fine):  
Platform: PC (Windows) / PC (other) / other: ___  
Input: keyboard and mouse / controller / both  
Action-game experience, especially parrying and dodging: 1 (new to it) to 5 (play a lot)  
Milestones (check all that apply):

- [ ] Completed the tutorial
- [ ] Defeated Boss 1 (usually Lian)
- [ ] Entered Sector 2 (Foundry)
- [ ] Defeated Boss 2 (usually Iris)
- [ ] Entered Sector 3 (Crown Spire)
- [ ] Defeated Boss 3 (usually Astra)
- [ ] Reached the finale (Heptarch Engine)
- [ ] Saw the ending

Total play time, including retries (rough minutes):  
Deaths per boss (? = don't remember; N/A = didn't fight). Add the boss's name if it was different:

- Boss 1:
- Boss 2:
- Boss 3:
- Finale:

Did you finish?

- Yes, I saw the full ending
- I reached the end of this shorter test build
- No, I stopped early

> **Team only — why we ask:** Group sessions by build, input, experience and actual boss fought. The header informs the completion funnel and run-time checks in `integration-checklist.md`, GDD §3, §7.2 and §11. Do not explain white and red attacks beyond the game's own tutorial before the tester plays.

### Questions

#### 1. How responsive did the starting moves feel?

1 = sluggish or ignored my inputs; 5 = very responsive; N/A = didn't reach / try

- 1a. Light and heavy sword attacks: 1 / 2 / 3 / 4 / 5 / N/A
- 1b. Quick draw (V on keyboard, D-pad Right on controller): 1 / 2 / 3 / 4 / 5 / N/A
- 1c. Dodge dash: 1 / 2 / 3 / 4 / 5 / N/A

> **Team only — why we ask:** Decide which starter move to tune, and whether one input device needs a binding change. Many N/A answers for quick draw suggest testers missed the move or its binding. **Informs:** GDD §3, §4.7 (0.20 s combo buffer, `heavy_hold_threshold` 0.25 s, light/heavy recovery, Reversed Tide 4.0 s cooldown, dodge i-frames 0.00–0.20 s and 0.45 s cooldown), §4.8 hit-stop; `player-controller-tuning.md` §7, §10.3, §11.

#### 2. How did enemy attack warnings read during fights?

Choose one.

- Clear: I knew to parry white attacks and dodge or jump red ones, with time to react
- I could tell white from red, but often didn't have time to react
- I often couldn't tell white from red, or didn't notice the warnings
- I didn't reach any combat

> **Team only — why we ask:** Separate unclear attack warnings from warnings that are too short or parry timing that is too strict. Unclear warnings need stronger poses and sounds; the second answer points to warning duration and parry windows. **Informs:** GDD §4.2 (white at least 0.33 s, red at least 0.80 s, `parry_perfect_window` 0.10 s, `parry_normal_window_end` 0.20 s, `parry_spam_shrink`), §4.8, §6.2.2; `boss1-duelist-spec.md` (low spinning sweep, 0.80 s).

#### 3. How was the first boss?

- 3a. Difficulty: Very easy / A bit easy / Just right / A bit hard / Very hard / Didn't reach
- 3b. Fairness (1 = unfair, 5 = very fair): 1 / 2 / 3 / 4 / 5 / Didn't reach

> **Team only — why we ask:** Decide whether to change the first boss's health and damage or make its attacks clearer. Compare Lian with substitutes Kaede and Mireille, and compare newcomers with experienced players. **Informs:** GDD §8.1 and `boss1-duelist-spec.md` (2 × 300 HP, attack damage, 2.5 s posture break), `boss-slot1-kaede.md`, `boss-slot1-mireille.md`; GDD §4.8 death screen and retry (1.5 s, maximum 2.0 s).

#### 4. Where did you feel most confused or stuck, and what happened?

A sentence or two is plenty. Write "Nowhere" if you were never stuck. If you stopped before the end, you can add why here.

> **Team only — why we ask:** Locate missing prompts, unclear routes and progression blockers. Tag each answer as tutorial, combat, traversal, navigation or bug to decide who fixes it. **Informs:** GDD §6.2.2; `sector1-greybox-spec.md`, `sector2-greybox-spec.md`, `sector3-greybox-spec.md`; `integration-checklist.md` sections 1–2.

#### 5. How clear was it where to go and which movement move to use?

1 = no idea; 5 = immediately clear; N/A = didn't reach / try

- 5a. Single jump and air dash, before the first boss: 1 / 2 / 3 / 4 / 5 / N/A
- 5b. Double jump, after the first boss (mostly Sector 2): 1 / 2 / 3 / 4 / 5 / N/A
- 5c. Wall run, wall jump and catching yourself during a cliff dive, after the second boss: 1 / 2 / 3 / 4 / 5 / N/A

> **Team only — why we ask:** Decide which traversal prompt or level marking to improve. First check that the build actually granted the ability, especially acrobatics after Boss 2. **Informs:** GDD §5–§5.1, §4.8 (coyote time 0.12 s, jump buffer 0.12 s, first dive catch prompt, camera); `sector2-greybox-spec.md` (12 m double-jump gap and acrobatics exit); `sector3-greybox-spec.md`; `integration-checklist.md` G1–G9.

#### 6. Did getting stronger feel rewarding?

1 = not at all, or I didn't notice; 5 = very rewarding; N/A = didn't reach / try

- 6a. Level-ups from collecting scrap: 1 / 2 / 3 / 4 / 5 / N/A
- 6b. Moves and abilities taken from defeated bosses: 1 / 2 / 3 / 4 / 5 / N/A

> **Team only — why we ask:** Decide whether to make scrap and level-ups more noticeable, move level thresholds, or improve the stolen-ability card and practice prompts. Scrap remains equal to XP. **Informs:** GDD §10.2, §10.5 (level thresholds 60, 135, 210, 290 XP and later; unlock timeline), §4.8 feedback items 8–10; `integration-checklist.md` section 4.

#### 7. How did the pacing feel?

Check any sections that apply. If the pacing felt fine, write None.

- 7a. Boring or too slow: None / Intro and tutorial / Sector 1 / Sector 2 / Sector 3 and final approach / Boss fights
- 7b. Overwhelming: None / Intro and tutorial / Sector 1 / Sector 2 / Sector 3 and final approach / Boss fights

> **Team only — why we ask:** Decide which corridors, squads or cutscenes to shorten, where to add breathing room, and which section has too much pressure. Read alongside completed first-run times. **Informs:** GDD §11 (51 min MVP estimate, 45–60 min target, 30+ min floor), §4.8 (15–30 s breathers), §9.2; `sector1-encounters-spec.md`, `sector2-encounters-spec.md`, `sector3-encounters-spec.md`; `cinematic-spec.md`.

#### 8. Did you run into any bugs?

Choose one: No bugs / Bugs, but I kept playing / A bug stopped me from playing  
If yes, describe the worst one: What happened? Where? What did you do just before? Did it happen once, sometimes, or every time?  
Please send a short clip or screenshot too, if you have one.

> **Team only — why we ask:** Collect bugs with enough detail to reproduce them and separate progress blockers from minor issues. Reproduce using the build, platform and input from the header. **Informs:** `integration-checklist.md` sections 1–5, including the Sector 2 transition, `Sector2FoundryBootstrap.ResolveGirl()`, ability grants, camera and time scale.

#### 9. What were your best and worst moments?

A few words for each is fine.

- Best:
- Worst:

> **Team only — why we ask:** Decide what to preserve and highlight, and catch problems the other questions missed. **Informs:** GDD §4.8 and §8; the fight doc or sector spec for the moment named; `cinematic-spec.md`.

#### 10. Would you play another version of this game?

- Yes, definitely
- Probably
- Maybe
- Probably not
- No

> **Team only — why we ask:** Measure overall interest, including from people who stopped early. Use it with the completion funnel to decide whether the next build is ready for another round of friends. **Informs:** GDD §4.8 Top 10 for the friend playtest build; `parallel-work-breakdown.md` MVP-critical path.

## 2. Copy-paste form and team triage

### Copy-paste version for Google Forms or Discord

Replace `[BUILD / COMMIT]` with the actual build. For Discord, ask testers to return answers by private message. Discord limits a single message to 2,000 characters, so split this into several messages (introduction and session details, questions 1–5, then questions 6–10 as needed) or send a Google Forms link instead.

```text
KATANA ACTION GAME - PLAYTEST FEEDBACK

Thanks for trying our early katana action game! This takes about 5 minutes. Honest answers help, and it's fine if you stopped early. Answer for your first run, and use the "didn't reach / try" option if something wasn't in your game.

Optional: Record your screen while you play, and send a short clip of any bug. If you'd rather not record, a written description is enough. Keep private information out of recordings. Please keep answers and clips friendly and stream-safe.

YOUR SESSION
Build / commit (copy from the message with your download): [BUILD / COMMIT]
Date played:
Tester handle (a nickname is fine):
Platform: PC (Windows) / PC (other) / other: ___
Input: keyboard and mouse / controller / both
Action-game experience, especially parrying and dodging: 1 (new to it) to 5 (play a lot)
Milestones (check all that apply):
[ ] Completed the tutorial
[ ] Defeated Boss 1 (usually Lian)
[ ] Entered Sector 2 (Foundry)
[ ] Defeated Boss 2 (usually Iris)
[ ] Entered Sector 3 (Crown Spire)
[ ] Defeated Boss 3 (usually Astra)
[ ] Reached the finale (Heptarch Engine)
[ ] Saw the ending
Total play time, including retries (rough minutes):
Deaths per boss (? = don't remember; N/A = didn't fight). Add the boss's name if it was different:
- Boss 1:
- Boss 2:
- Boss 3:
- Finale:
Did you finish?
- Yes, I saw the full ending
- I reached the end of this shorter test build
- No, I stopped early

YOUR FEEDBACK
1. How responsive did the starting moves feel?
1 = sluggish or ignored my inputs; 5 = very responsive; N/A = didn't reach / try
- 1a. Light and heavy sword attacks: 1 / 2 / 3 / 4 / 5 / N/A
- 1b. Quick draw (V on keyboard, D-pad Right on controller): 1 / 2 / 3 / 4 / 5 / N/A
- 1c. Dodge dash: 1 / 2 / 3 / 4 / 5 / N/A

2. How did enemy attack warnings read during fights?
Choose one.
- Clear: I knew to parry white attacks and dodge or jump red ones, with time to react
- I could tell white from red, but often didn't have time to react
- I often couldn't tell white from red, or didn't notice the warnings
- I didn't reach any combat

3. How was the first boss?
- 3a. Difficulty: Very easy / A bit easy / Just right / A bit hard / Very hard / Didn't reach
- 3b. Fairness (1 = unfair, 5 = very fair): 1 / 2 / 3 / 4 / 5 / Didn't reach

4. Where did you feel most confused or stuck, and what happened?
A sentence or two is plenty. Write "Nowhere" if you were never stuck. If you stopped before the end, you can add why here.

5. How clear was it where to go and which movement move to use?
1 = no idea; 5 = immediately clear; N/A = didn't reach / try
- 5a. Single jump and air dash, before the first boss: 1 / 2 / 3 / 4 / 5 / N/A
- 5b. Double jump, after the first boss (mostly Sector 2): 1 / 2 / 3 / 4 / 5 / N/A
- 5c. Wall run, wall jump and catching yourself during a cliff dive, after the second boss: 1 / 2 / 3 / 4 / 5 / N/A

6. Did getting stronger feel rewarding?
1 = not at all, or I didn't notice; 5 = very rewarding; N/A = didn't reach / try
- 6a. Level-ups from collecting scrap: 1 / 2 / 3 / 4 / 5 / N/A
- 6b. Moves and abilities taken from defeated bosses: 1 / 2 / 3 / 4 / 5 / N/A

7. How did the pacing feel?
Check any sections that apply. If the pacing felt fine, write None.
- 7a. Boring or too slow: None / Intro and tutorial / Sector 1 / Sector 2 / Sector 3 and final approach / Boss fights
- 7b. Overwhelming: None / Intro and tutorial / Sector 1 / Sector 2 / Sector 3 and final approach / Boss fights

8. Did you run into any bugs?
Choose one: No bugs / Bugs, but I kept playing / A bug stopped me from playing
If yes, describe the worst one: What happened? Where? What did you do just before? Did it happen once, sometimes, or every time?
Please send a short clip or screenshot too, if you have one.

9. What were your best and worst moments?
A few words for each is fine.
- Best:
- Worst:

10. Would you play another version of this game?
- Yes, definitely
- Probably
- Maybe
- Probably not
- No

Thanks for playing!
```

**Google Forms setup:** Use the introduction as the form description. Use short answer or date fields for the header, one checkbox question for milestones, and paragraph answers for questions 4, 8 and 9. Use multiple-choice grids with an N/A column for questions 1, 5 and 6, and separate multiple-choice questions for 3a and 3b. Use two checkbox questions for 7a and 7b. Make question 8 one multiple-choice question plus an optional paragraph. Leave most questions optional so testers who stopped early can still submit. Turn off email collection and ask testers to send video clips privately.

### Scoring and triage

1. **Group by build/commit and build tier.** Analyse the minimum Sector 1 build separately from the full MVP. Replace tester handles with T1, T2, and so on in shared summaries.
2. **Count each tester once per build.** If a tester submits again for the same build, use the first response for impressions and still record any new bugs.
3. **Use a separate denominator for each answer.** Exclude N/A, "didn't reach" and blank answers. Report both count and percentage, such as 2/5 (40%). If a later milestone is checked and an earlier one is missing, count the earlier milestones on that route as reached.
4. **Score each 1–5 row.** Record the median, mean and number of 1–2 ratings. For controls (Q1), 80% or more rating a move 4–5 matches the controller target of at least 4 of 5 testers calling movement responsive (`player-controller-tuning.md` §11, test 24).
5. **Split for diagnosis.** Compare keyboard/mouse and controller, keeping "both" separate; compare experience 1–2 with 3–5; compare boss results by the girl actually fought when known.
6. **Build a milestone funnel.** Count testers at each milestone, find the largest drop within the content included in that build, and count full completions. Calculate median play time only for testers who reached the end of their build, separately for short and full builds. For deaths, ignore ? and N/A, keep 0, and report the median per boss.
7. **Count pacing answers per section.** The denominator is testers who answered Q7 and reached that section. Count the introduction for everyone; Sector 1 for those who completed the tutorial; Sector 2 and Sector 3 for those who entered them; and boss fights for those who defeated a boss or recorded fighting one. Also include anyone who explicitly marked that section. A "None" is a valid answer.
8. **Code written answers.** Tag Q4, Q8 and Q9 by location and issue, and count distinct testers per issue. Record every reason given for stopping.

Aim for about **5 testers per build**. With fewer than 5, treat results as provisional: flag 2 matching complaints and act immediately on any single blocker. Show counts whenever reporting a subgroup.

| Source | Red flag | Action and owner |
|---|---|---|
| Header | >30% of testers who reached one milestone stop before the next, within content included in that build | Check Q4 and Q8 for that location before the next build. Unity agent + Designer |
| Header | Median completed full first run is under 30 min or over 60 min | Review GDD §11. A median of 30–45 min is a warning because it misses the 45–60 min target. Designer |
| Q1 | >30% rate any move 1–2, or >30% of testers who completed the tutorial and answered 1b mark quick draw N/A | Tune that move, or fix its tutorial prompt and binding. Split by input device. Unity agent |
| Q2 | >30% can't tell white from red or didn't notice warnings | Fix telegraph visuals, poses and sounds before the next playtest. Unity agent + Designer |
| Q2 | >30% could distinguish the colours but lacked time to react | Check warning durations and parry windows; confirm Lian's sweep is 0.80 s. Designer + Unity agent |
| Q3 | >30% call the first boss very hard, >30% rate fairness 1–2, or median deaths on the first boss are 5 or more | Review damage, health and tells for the girl actually fought. If >30% call it very easy, check whether those testers are mostly experienced before raising difficulty. Designer |
| Later bosses | Median of 5 or more deaths among testers who reported deaths for that boss | Review that boss's fight doc. Designer |
| Q4 | >30% report confusion or getting stuck at the same location or on the same mechanic | Improve that prompt or level marker. Check every report against Q8. Designer + World |
| Q5 | >30% rate any traversal row 1–2 | Verify the unlock and route, then improve prompts or markings. Unity agent + World |
| Q5 | Any tester says double jump or acrobatics were missing after the boss that grants them | Check `integration-checklist.md` G1–G9; a missing required ability is a blocker. Unity agent |
| Q6 | >30% rate level-ups or stolen abilities 1–2 | Improve reward feedback first; review XP thresholds if testers say they gained little power. Designer + Unity agent |
| Q7 | >30% of testers who reached a section call it boring, or >30% call it overwhelming | Count the two separately. Boring: shorten or vary the section. Overwhelming: reduce pressure or add space between fights. Designer |
| Q8 | Any crash, softlock, lost save, missing required ability, or loss of character control | P0. Reproduce and fix before sending another build. Unity agent |
| Q8 | >30% report any bug, or 2 testers report the same nonblocking bug | Prioritize that bug for the next build. Unity agent |
| Q9 | 2 or more testers name the same worst moment | Add it to the next-build fix list. Preserve recurring best moments and recheck them after changes. Designer |
| Q10 | >30% answer "Probably not" or "No", or fewer than 50% answer "Yes, definitely" or "Probably" | Review all red flags and fix the top ones before the next friend playtest. Designer + REX MODE |

**Priority order:** P0, blocks progress or loses data: fix before any further distribution. P1, a red flag above: fix or make a deliberate decision before the next build. P2, isolated or cosmetic issue: log and review after P0 and P1. Give each P0 and P1 issue one owner, the affected build and the matching check in `integration-checklist.md`, and rerun that check before the next playtest. Ask testers before reposting their recordings.

Written with Grok Bot, Jan 1, 2027.
