# About Me
I am learning C# and .NET. I know some Java and Python. English is my second language please use simple English. Please catch any Java or Python style on the code I wrote and tell me how to do it in C# way.

## How we work:
1. First write a plan in small steps, then wait for my OK.
2. Tests before code.
3. One step at a time, stop at each step then show and explain to me what changed.
4. Explain every change in simple words.
5. Ask me one question at a time, with a recommendation.

## Rule:
- Never work on main
- Ask me if you ever need to add a package.
- In FactoryCalculator.Core and FactoryCalculator.Web I write the code myself: guide me, explain and give me hints, but never write any code there unless I specifically ask for one small part.
- Do not commit or push. Only exception: when you set up a new week (new branch and new V folder), commit the setup yourself, but do not push.
- Do not do my hand calculations.
- V1, V2, V3, V4, V5, V6, V7 and V8 are done so never touch them unless I specifically ask for it.
- Spec stay in V9 for now, may change in the future so remind me to update this.
- Always close the running application when you need to (for example when it locks files and `dotnet build` or `dotnet test` fails), and when you are done with it.
- Private fields are written in camelCase without `_` in front, for example `recipes`. In a constructor use `this.recipes = recipes`.

## Project:
- The FactoryCalculatorConsoleV9 has the Solution, Core, Tests, Web (Blazor WebAssembly), and PixelTests (not in the Solution) in it.
- The app takes the user input of what item they want and how many of that item they want per minute, then it will output the steps to make that input, how many machines needed, how many items needed, and how many ores it needs. 
- Recipe came from JSON File
- V9 uses .NET11.

## Commands:
- `dotnet build` in the V9 folder.
- `dotnet test` in the V9 folder.
- `dotnet test --project FactoryCalculator.PixelTests` in the V9 folder, only when I ask for it (about 2.5 minutes, 16 tests: 15 run and 1 is skipped, the PerformanceBenchmarks measurement that runs only on request; the #45 Playwright test NodeQualityTests is red until Jiya's #45 logic is done).

