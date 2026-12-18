# Factory Calculator

This app shows the production line you need in the game Satisfactory. You pick an item and how many you want per minute, and the page shows every step, the machines and the ore you need.

- You can change the node quality, the belt level and the pipe level.
- Every item on the way has its own main belts (or main pipes for fluids), like a manifold in the game: the machines that make an item put it on a main belt, and the machines that need it take it off with a splitter. When a belt is full, a new main belt starts.
- The page draws the belts from the ores at the top down to the item you want, with a line from every splitter to the machine it feeds. The "Show details" switch shows the list of mergers and splitters of every belt.
- When the item you want is more than one belt or pipe can carry, the output box shows a warning with what one belt really carries.

![The page with 100 Screw per minute on belt level Mk.1](docs/page.png)

## How to start the page

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download).

Every week of the project has its own folder (`FactoryCalculatorConsoleV1`, `V2`, ...). The newest folder, the one with the highest number, has the current code.

1. Open a terminal in the newest `FactoryCalculatorConsole` folder.
2. Start the page:

   ```shell
   dotnet run --project FactoryCalculator.Web
   ```

3. Open <http://localhost:5090> in your browser.
4. To stop the page, press `Ctrl+C` in the terminal.

## How to run the tests

In the same folder:

```shell
dotnet test
```

## Who did what

This is a learning project. I worked together with Claude Code, an AI coding tool.

- **Me:** the logic and the methods, and how the page works.
- **Claude Code:** the layout, the styling and the tests.
- **The Spec (shared):** I wrote the first version and do the hand calculations. Claude Code adds the changes for each new issue, and I check every change.

## What I learned

- C#: records, enums, DTOs and reading a JSON file
- Blazor: `@bind`, to connect the page to my code
- Tests before code, and small improvements over time
- Git and GitHub: branches, commits, issues and pull requests
- How to prompt Claude Code, and how to challenge what it gives me
