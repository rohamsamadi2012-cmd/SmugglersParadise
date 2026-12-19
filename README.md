# Smuggler's Paradise

**Made By Roham Samadi**

Smuggler's Paradise is a .NET MAUI game about trust, set in a lawless port. It is a themed adaptation of *The Evolution of Trust* by Nicky Case (ncase.me/trust), which builds on Robert Axelrod's *The Evolution of Cooperation*. The game is made for learning. You play short deals, watch how other crews act, and learn why trust grows or breaks.

DISCLAIMER: The UI design is AI-assisted, but the game's backend and logic is designed and implemented by humans.

---

## How the game works

The game uses the Trust game, which is an iterated Prisoner's Dilemma. Two sides play one deal. Each side holds 1 coin and picks one of two moves:

- **Go fair** — put your coin in the shared drop.
- **Cheat** — keep your coin.

Each coin in the drop pays 3 coins to the other side. With the classic rules, one round gives these coins:

| You / Them | They go fair | They cheat |
| --- | --- | --- |
| **You go fair** | You +2 · Them +2 | You −1 · Them +3 |
| **You cheat** | You +3 · Them −1 | You 0 · Them 0 |

So cheating always gives 1 coin more than going fair in the same round. In a one-time deal, cheating is the safer move. When both sides go fair, both gain +2. This is the "win-win" that makes trust useful.

---

## The main menu

The home page has these controls:

- **Theme picker** — choose System Default, Light, or Dark.
- **Language picker** — choose English or Persian (فارسی). Persian switches the layout to right-to-left and uses the Vazirmatn font. All text, numbers, and buttons have Persian translations.
- **Payoff tiles** — a quick reminder of the three main results: both fair (+2 each), cheat a fair deal (+3 vs −1), both cheat (0 each).
- **Progress card** — shows how many of the four campaign jobs you finished.
- **Start Game** — opens the campaign (the four jobs).
- **Play against AI** — opens the side game with six AI rivals.
- **Game Rules** — opens the field manual (the tutorial page).

The app saves your theme, language, and campaign progress on the device.

---

## The campaign: four jobs

Each job teaches one part of the "Smuggler's Code". Job 1 is open at the start. Finish a job to unlock the next one. You can play a finished job again at any time.

### Job 1 — The One-Time Deal

- **Topic:** one-off game and dominant strategy.
- **Story:** a stranger at the dock offers one drop. You will never meet again.
- **Play:** there is one round. Pick Go fair or Cheat.
- **What happens:** the stranger always cheats. If you cheat, you both keep your coins and get 0 each. If you go fair, you lose 1 and the stranger gains +3.
- **Lesson:** in a one-time deal, cheating scores 1 coin more in all cases. Both players have the same reason to cheat. This is the Prisoner's Dilemma: what is best for each player alone leaves both worse off.
- Each result shows both scores, why it happened, and what each side did. You can play again or move to the next job.

### Job 2 — The Regular Route

- **Topic:** repeated game and reciprocity.
- **Story:** you visit five contacts, one after another. Their names stay hidden until each route ends.
- **Play:** in each round, pick Go fair or Cheat. The contact picks at the same time. A route lasts 3 to 7 rounds, and you do not see the last round coming. Each round shows what both sides did, the score, and a running log.
- **Contacts:** Copycat, Always Cheat, Always Cooperate, Grudger, and Detective (in this order).
- **End of a contact:** the contact is revealed with its name, rule, and lesson. Then you meet the next contact.
- **End of the route:** you see your total coins, the contacts' total coins, and a summary. You can play the route again or move to the next job.
- **Lesson:** in a repeated game, the best move depends on what comes next. Copycat starts fair, rewards fair play, and punishes cheating at once. It is nice, but not naive.

### Job 3 — The Smugglers' Tournament

- **Topic:** round robin and Copycat's edge.
- **Play:** five crews each play every other crew one time, in 10-round matches. That makes 10 matches in total.
- **Bet:** first pick the crew you think will score the most coins in total. Then run the tournament.
- **Reveal:** matches are shown one at a time. Each match shows the two crews, the final score, and the round list. In the round list, `F` means fair and `C` means cheat, with the first crew before the slash and the second crew after it (for example `F/C`).
- **Standings:** at the end, all five crews are ranked by total coins. Each row shows wins, losses, and draws. The winner is highlighted.
- **Lesson:** Copycat is nice, but not naive. It starts fair, rewards fair play, and punishes cheating at once. In a repeated game with the same crews, reciprocity wins. Finishing the tournament completes Job 3.

### Job 4 — Evolution of the Coast

- **Topic:** evolution and the three barriers to trust.
- **Setup:** 25 smugglers start in the port. In each generation, every pair of smugglers plays a match. Then the 5 lowest scorers leave and the 5 highest scorers are cloned. This repeats for 12 generations.
- **Presets:** pick a ready-made rule set to see how rules change the outcome:

  | Preset | Rounds | Both fair | Mistakes | Starting crews | Lesson |
  | --- | --- | --- | --- | --- | --- |
  | Classic port | 10 | +2 | 0% | 15 Always Cooperate, 5 Always Cheat, 5 Copycat | With 10 rounds, a real win-win, and no mistakes, fair reciprocity wins. |
  | Few meetings | 1 | +2 | 0% | 23 Always Cooperate, 1 Always Cheat, 1 Copycat | With one round per match, cheating pays and trust cannot grow. |
  | No win-win | 10 | +1 | 0% | 23 Always Cooperate, 1 Always Cheat, 1 Copycat | When fair together pays only +1, cheating keeps a strong edge. |
  | A little noise | 10 | +2 | 5% | 13 Always Cheat, 3 each of Copycat, Copykitten, Simpleton, Random | A little miscommunication rewards forgiveness. |
  | Noisy port | 10 | +2 | 20% | 23 Always Cooperate, 1 Always Cheat, 1 Copycat | Too many mistakes make fair crews look like cheaters, and trust breaks down. |

- **Custom sandbox:** change the rules yourself:
  - Rounds per match: 1 to 20.
  - Both-fair reward: 0 to 3 coins each.
  - Mistake chance: 0% to 30% (a mistake flips a move by accident).
  - Starting crews: add or remove any of the 8 crews, up to 20 of one crew and 40 smugglers in total.
- **Watch it run:** step through one generation at a time with **Next port →**, or run all 12 generations at once with **Run all 12**. Population bars show how many smugglers follow each rule. A log records what happened each generation. An insight card names the champion crew (highest average coins) and the leading crew.
- **Result:** at the end you see which crew leads the port and a lesson for the rules you chose. You can play again with the same rules or go back to the campaign. Finishing a run completes Job 4.
- **Lesson:** what the game is, defines what the players do. Change the number of rounds, the reward for going fair together, or the level of mistakes, and the winning behavior changes.

---

## Play against AI (side game)

In this mode you face one rival for 8 rounds. You pick the rival from a list. Each rival has a name, a title, and a short description shown under the name. After you pick one, the page shows that rival's rule. Then press **Start match**.

In each round:

1. Pick **Go fair** or **Cheat**.
2. The rival picks at the same time, using its own rule.
3. You see what both sides did, the coins you both gained or lost, and a comment from the rival.
4. Press **Next round →**. At the end, press **See result →**.

The result page shows the winner, the final coins, a closing comment from the rival, the rival's full rule, and a lesson. From there you can start a rematch or pick another rival.

The six rivals:

| Rival | Title | How they act |
| --- | --- | --- |
| Darya | The Mirror with a Grudge | Starts fair and copies your last move. If you cheat her twice in total, she cheats forever. |
| Rostam | The Forgiving Giant | Starts fair. After each cheat, he cheats back once, then returns to fair. |
| Officer Bahram | The Inspector | Tests you first: fair, cheat, fair, fair. If you cheated in those rounds, he copies you after that. If not, he cheats you for the rest of the match. |
| Narges | The Score Chaser | Plays fair while she is level or ahead. When she falls behind on coins, she cheats until she is level again. |
| Magician Kian | The Last-Three Trick | Opens fair, fair, cheat. After that, he plays whichever move you used most in your last three rounds. |
| Queen Shirin | The Queen of the Final Round | Plays fair, except the last two rounds. If you cheat her, she cheats you back the next round. |

---

## Game Rules (the field manual)

The **Game Rules** page is the tutorial. It explains:

1. **One deal** — the coin rules, the payoff table, and why cheating is safer in a one-time deal (the Prisoner's Dilemma).
2. **More than once** — the three barriers to trust:
   - **Repeat interactions** — trust needs a future. The same people must expect to meet again. When the last round is known, everyone has a reason to cheat at the end.
   - **Possible win-wins** — both going fair must create value (+2 each), not just move coins from one pocket to another.
   - **Low miscommunication** — a small chance of mistakes pays to forgive. Too many mistakes make every partner look like a cheater.
3. **Meet the crews** — all eight crews with their rules and lessons.
4. **The big lesson** — what the game is, defines what the players do. Build relationships. Find win-wins. Communicate clearly.

---

## The eight crews

Each crew follows one fixed rule. You meet the first five on the Regular Route and in the tournament. All eight can appear in the evolution simulation.

| Crew | Alias | Rule |
| --- | --- | --- |
| Copycat | The Mirror Runner | Starts fair, then copies your last move. |
| Always Cheat | The Dockside Pirate | Cheats every round. |
| Always Cooperate | The True Believer | Goes fair every round. |
| Grudger | The Old Grudge | Starts fair. After one cheat, it cheats forever. |
| Detective | The Inspector | Opens fair, cheat, fair, fair. Copies you if you ever cheat; cheats you if you never cheat. |
| Copykitten | The Forgiving Fox | Starts fair. Cheats back only after you cheat it twice in a row. |
| Simpleton | The Lucky Drunk | Starts fair. If you went fair, it repeats its last move. If you cheated, it flips its last move. |
| Random | The Dice Thrower | Goes fair or cheats at random, 50/50. |

---

## Features

- Four-job campaign with unlocking and saved progress.
- Side game against six AI rivals with unique rules and voices.
- Evolution simulation with five presets and a custom sandbox.
- Full English and Persian (RTL) text, with the Vazirmatn font for Persian.
- Light, Dark, and System Default themes.
- Custom dropdown pickers and smooth animations across the app.

---

## Tech and project layout

The game is built with .NET 10 and .NET MAUI. It targets Windows, Android, iOS, and Mac Catalyst.

- `MainPage.cs` — home page, theme and language pickers, navigation.
- `CampaignPage.cs` — the four-job list with lock and completion state.
- `OneOffPage.cs`, `RepeatedRoutePage.cs`, `TournamentPage.cs`, `EvolutionPage.cs` — the four jobs.
- `VersusAiPage.cs` — the Play against AI mode.
- `TutorialPage.cs` — the Game Rules page.
- `Game/` — the rules and logic: payoffs, strategies, matches, tournaments, and evolution.
- `Services/` — saved progress, themes, and English/Persian text.
- `Ui/UiKit.cs` — shared colors, controls, dropdown pickers, and animations.
- `Resources/Fonts/` — OpenSans (English) and Vazirmatn (Persian).

### Build and run (Windows)

```bash
dotnet build SmugglersParadise/SmugglersParadise.csproj -f net10.0-windows10.0.19041.0
```

Then run the app from:

```
SmugglersParadise/bin/Debug/net10.0-windows10.0.19041.0/win-x64/SmugglersParadise.exe
```

---

## Credits

- **Made By Roham Samadi**
- Inspired by *The Evolution of Trust* by Nicky Case (ncase.me/trust).
- Builds on *The Evolution of Cooperation* by Robert Axelrod.
- Persian font: Vazirmatn by Saber Rastikerdar (SIL Open Font License).
- This is a themed adaptation for learning.
