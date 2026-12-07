# Factory Calculator

This app shows the production line you need in the game Satisfactory. You pick an item and how many you want per minute, and the page shows every step, the machines and the ore you need.

- You can change the node quality, the belt level and the pipe level.
- If the belt or the pipe cannot carry the planned amount, the page gives a warning.
- With the **Parallel flows** switch, the page splits the production into more flows.

![The page with 20 Rotor per minute on belt level Mk.1](docs/page.png)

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
