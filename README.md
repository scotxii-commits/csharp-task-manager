# C# Task Manager

Self-made demo / sample project with synthetic data only. Not production software; contains no private data or secrets.

A small C# console app to add, list, complete, and summarise tasks. Tasks persist in a local `tasks.json` file.

## Usage

```bash
dotnet run -- add "Clean sample spreadsheet"
dotnet run -- add "Write README"
dotnet run -- list
dotnet run -- complete 1
dotnet run -- summary
```

Set `TASK_MANAGER_FILE` to use a different JSON file.

## Acceptance example

After adding two tasks and completing task 1, `list` shows one checked and one open task, and `summary` reports `Total: 2`, `Done: 1`, `Open: 1`. See `sample_transcript.txt`.
