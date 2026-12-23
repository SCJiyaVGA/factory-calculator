# Miner level: what was done, line by line

Branch: `miner-level` (made from `refactoring`). Date: 2026-12-23. All paths start in the V9 folder.
The line numbers are from this date. They move when the files change.

## 1. What the page does now

- There is one new dropdown at the top: **Miner level**, with Mk.1, Mk.2 and Mk.3.
- It changes **all** Miners. A Mk.2 Miner makes 2 times as much as Mk.1, a Mk.3 Miner makes 4 times as much.
- The total shows the level, for example `3 Miner Mk.2`, and changes when you pick another level.
- It starts on Mk.1. A new item or a new amount keeps the level, like Belt level.
- The Oil Extractor, Resource Well Extractor and Water Extractor do not change.

| Miner | Impure | Normal | Pure |
|---|---|---|---|
| Mk.1 | 30/min | 60/min | 120/min |
| Mk.2 | 60/min | 120/min | 240/min |
| Mk.3 | 120/min | 240/min | 480/min |

The belt is still a limit. On a Mk.1 belt (60/min) a Normal Mk.2 Miner makes 60, not 120.
So on a Mk.1 belt with Normal nodes, a higher Miner level does not change the number of Miners.

## 2. How a pick goes through the code

1. You pick Mk.2. `@bind` writes it into `minerLevel` (`Home.razor` line 241).
2. `levels` (line 244) now has a new value, because it holds the Miner level.
3. `GetPlan` sees that the levels are not the same as before, so it asks `Manifold.Plan` for a new plan.
4. `Manifold.Makers` (line 80) multiplies the node quality by the Miner level.
5. The page draws the new plan, and `ResultSummary` writes `Miner Mk.2` in the total.

## 3. Core

### `FactoryCalculator.Core/Enums/MinerLevel.cs` (new)

| Line | What it does |
|---|---|
| 1 | The namespace: the "address" of this type. It ends with `;`, so the whole file is in it. |
| 3-5 | Comments: what the enum is, and why Mk1 is first. |
| 6 | `public enum MinerLevel`: a type that can only be one of the names in the list. |
| 8-10 | The three levels. `Mk1` is first, so it has the number 0 and is the default value. |

### `FactoryCalculator.Core/Calculation/MinerLevels.cs` (new)

| Line | What it does |
|---|---|
| 1-4 | The namespace, and the two namespaces this file uses (`Enums` and `Models`). |
| 8 | `public static class`: a class with only rules. You never write `new MinerLevels()`. |
| 11 | `Multiplier` takes a level and gives a number. `level switch { ... }` picks one answer from the list. |
| 13-15 | Mk1 gives 1, Mk2 gives 2, Mk3 gives 4. |
| 16 | `_` means "anything else". A level that does not exist gives an error, not a wrong number. |
| 21 | `MultiplierFor` takes a machine and the levels. `LineLevels?` means that levels can be `null`. |
| 22 | If the machine is a Miner, use its level. If not, give 1.0, and times 1 changes nothing. |

Line 22 has two short C# signs:
- `levels?.Miner` means: when `levels` is null, do not crash, give null.
- `?? MinerLevel.Mk1` means: when the left side is null, use Mk1.

Java and Python tip: in Java you would write `levels != null ? levels.getMiner() : MK1`, and in Python `levels.miner if levels else MK1`. In C# use `?.` and `??`.

### `FactoryCalculator.Core/Models/LineLevels.cs` (changed)

| Line | What it does |
|---|---|
| 5, 7 | Comments: there are three levels now, and Miner is optional. |
| 9 | The record has a third value: `MinerLevel Miner = MinerLevel.Mk1`. The part after `=` is the default, so old code like `new LineLevels(belt, pipe)` still works. |

Why here: `LineLevels` already goes to every place that calculates, so no method needed a new parameter.
It is a `record`, so C# compares the values. That is why step 3 in part 2 works without extra code.

### `FactoryCalculator.Core/Calculation/Calculator.cs` (1 line changed)

| Line | What it does |
|---|---|
| 65 | Before: `multiplier` was only the node quality. Now it is node quality `*` Miner level. |

### `FactoryCalculator.Core/Calculation/Manifold.cs` (1 line changed, 1 comment added)

| Line | What it does |
|---|---|
| 46 | Comment: how the multiplier is made now. |
| 80 | The same change as in `Calculator.cs`. This is the line that the drawing on the page uses. |

`LineSpeeds.SpeedFactor` did not change. It gets the new multiplier, so the belt limit still works.

### `FactoryCalculator.Core/Display/DisplayName.cs` (2 methods added)

| Line | What it does |
|---|---|
| 23-24 | Comments. |
| 25-26 | `For(machine, level)`: a Miner gives `Miner Mk.2`, every other machine keeps its normal name. |
| 28-29 | `For(level)`: makes `Mk.2` from `Mk2`, by replacing `Mk` with `Mk.`. |

There are now four methods with the name `For`. C# picks the right one from the type you give it. This is called overloading, and Java has it too.

## 4. Web

### `FactoryCalculator.Web/Pages/Home.razor` (changed)

| Line | What it does |
|---|---|
| 94-96 | Comment about the new dropdown. |
| 97 | `form-field`: the box for one label and one input, the same as the other fields. |
| 98 | The label. `for="miner-level"` connects it to the dropdown with that id. |
| 99 | The dropdown. `@bind="minerLevel"` connects it to the field on line 241, in both directions. |
| 100 | A loop over every value of the enum. |
| 102 | One option: `value` is `Mk2` (for the code), the text is `Mk.2` (for you). |
| 157 | Gives the Miner level to the totals box. |
| 236 | Comment: `levels` puts three levels together now. |
| 239-240 | Comments about the new field. |
| 241 | The field `minerLevel`. It starts on Mk1. |
| 243 | Comment: why a new level makes a new plan. |
| 244 | `levels` now has the belt, the pipe and the Miner level. |

`ResetQuality` runs when you pick a new item. It does not touch `minerLevel`, so the level stays.

### `FactoryCalculator.Web/Components/ResultSummary.razor` (changed)

| Line | What it does |
|---|---|
| 7 | `@using` for the enums, because this file now uses `MinerLevel`. |
| 15 | Writes one total. It now calls `DisplayName.For` with the level, so a Miner shows its level. |
| 51 | Comment. |
| 52 | `[Parameter]`: a value that the page gives to this component. |

### `FactoryCalculator.Web/wwwroot/css/app.css` (changed)

| Line | What it does |
|---|---|
| 216 | The new dropdown gets the same look as the other fields. |
| 236 | The new dropdown gets the same blue ring when it is active. |
| 262-268 | Comment: how the top bar works. |
| 269-276 | The top bar has 7 columns, one for each field, with 20px between them. |
| 278-282 | The title "What do you want to make?" is always on its own row, above the fields. |
| 352-357 | Window under 1240px: 4 fields on the first row, 3 on the second. |
| 359-364 | Window under 900px: 2 fields on each row. |

This also fixes an old problem: since #45 there was no column for "Show details", so it dropped to a second row.

## 5. Spec

### `Spec.md` (changed)

| Line | What it says |
|---|---|
| 20-23 | The three levels, the numbers for Mk.2 and Mk.3, and that only Miners have a level. |
| 65-67 | The multipliers 1, 2 and 4, how they go together with quality, and that no level means Mk.1. |
| 77, 79, 120 | The formulas have the Miner level multiplier now. |
| 163-166 | The dropdown on the page, what keeps the level, and the text in the total. |
| 167, 177, 193 | Old lines that now also name the Miner level. |

The hand examples did not change. They are all on Mk.1, so their numbers are still right.

## 6. Tests

Sol 6.1 wrote the tests in this table first. Claude put them in the project.

| File | Lines | What they check |
|---|---|---|
| `FactoryCalculator.Tests/MinerLevelsTests.cs` (new) | whole file | The multipliers, the default Mk1, a bad level, other machines, and no levels. |
| `FactoryCalculator.Tests/ManifoldTests.cs` | from 748 | What a Miner makes, quality and level together, the belt limit, Extractors, and a whole plan. |
| `FactoryCalculator.Tests/CalculatorTests.cs` | from 795 | `Calculate` uses the level, and no Miner level is the same as Mk.1. |
| `FactoryCalculator.Tests/DisplayNameTests.cs` | from 137 | Only a Miner gets a level in its name. |
| `FactoryCalculator.Tests/Web/ResultSummaryTests.cs` | from 134 | The text in the totals box. |
| `FactoryCalculator.Tests/Web/HomeTests.cs` | from 1708 | The dropdown, the live total, node picks stay, the level stays, and the cards still say "Miner 1". |

Old tests that changed, only because the text is now `1 Miner Mk.1`: `HomeTests.cs` lines 266, 997, 1013, 1052 and 1227.

Claude wrote the browser tests:

| File | Lines | What they check |
|---|---|---|
| `FactoryCalculator.PixelTests/MinerLevelTests.cs` (new) | 11 | Pick Mk.2 in a real browser: `2 Miner Mk.1` becomes `1 Miner Mk.2`. |
| `FactoryCalculator.PixelTests/MinerLevelTests.cs` (new) | 45 | The top bar at 9 window widths: nothing is cut and no fields cover each other. |
| `FactoryCalculator.PixelTests/NodeQualityLayoutTests.cs` | 34 | The new dropdown has the same size and look as the other fields. |

## 7. How the work with AI went

| Step | Who | Result |
|---|---|---|
| 1. Old tests | Claude | 799 passed before any change. |
| 2. Spec and stubs | Claude | Empty methods, so the tests can build. |
| 3. Draft the tests | Sol 6.1 | About 4 minutes. It also found two old Spec lines that needed the new level. |
| 4. See them fail | Claude | 36 of 836 failed, as planned: the code was not there yet. |
| 5. Write the code | Claude | 836 passed. |
| 6. Review | Sol 6.1 | About 1.5 minutes, 1 round, no blocking problem. |
| 7. Browser tests | Claude | 44 passed. 1 benchmark did not run, it runs only on request. |

What to learn from this:
- **The tests came from another AI than the code.** So one AI does not only check its own ideas.
- **The tests failed first.** A test that never failed does not prove much.
- **Your answer made the code smaller.** The first idea was to copy node quality, with a dropdown on every card. You said that players use their best Miner everywhere, so one dropdown is enough. The AI did not think of that.
- **"No problem found" is not proof.** Please read the code yourself too.
