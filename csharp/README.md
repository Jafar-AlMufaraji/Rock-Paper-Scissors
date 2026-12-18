<div align="center">

# TRIO · Rock Paper Scissors

[![Latest release](https://img.shields.io/github/v/release/Jafar-AlMufaraji/Rock-Paper-Scissors?label=Release&color=16a085)](https://github.com/Jafar-AlMufaraji/Rock-Paper-Scissors/releases/latest)
[![Total release downloads](https://img.shields.io/github/downloads/Jafar-AlMufaraji/Rock-Paper-Scissors/total?label=Downloads&color=2776c4)](https://github.com/Jafar-AlMufaraji/Rock-Paper-Scissors/releases)

A three-round Windows game built with C# and Windows Forms. Play in English or Arabic, switch languages mid-match, and see every move on one screen.

**[Download for Windows x64 · Standalone EXE](https://github.com/Jafar-AlMufaraji/Rock-Paper-Scissors/releases/download/v1.1.0/Trio-v1.1.0-win-x64.exe)** · [How to play](#how-to-play) · [Build from source](#build-from-source) · [Run the checks](#run-the-checks)

<img src="docs/images/round-result.png" width="820" alt="TRIO in English. Scissors beat paper in the third round, bringing the score to one win each and one draw.">

</div>

## Play on Windows

1. [Download Trio-v1.1.0-win-x64.exe](https://github.com/Jafar-AlMufaraji/Rock-Paper-Scissors/releases/download/v1.1.0/Trio-v1.1.0-win-x64.exe) for 64-bit Windows.
2. Double-click the file to play. The .NET runtime is included, so there is no installer or ZIP file to unpack.

The [original TRIO ZIP](https://github.com/Jafar-AlMufaraji/Rock-Paper-Scissors/releases/download/v1.1.0/Trio-Windows.zip) remains available for players who already have the x64 .NET Desktop Runtime 11.

The game opens in Arabic. Select **English** in the upper-right corner to switch languages. The cards, scores, and round history change direction together. Your current match stays intact.

## How to play

Hover over a move to preview it. Click once or use a number key to play. The computer chooses one of the three moves with equal probability. Its animation slows to reveal the choice, then the scoreboard updates.

| Key | Move | Beats |
| :---: | --- | --- |
| `1` | Rock | Scissors |
| `2` | Paper | Rock |
| `3` | Scissors | Paper |

Every match lasts **three rounds**. A draw counts as a round and awards no point. The player with more wins takes the match. Equal scores mean a draw. Select **Play again** to reset the board.

<details>
<summary>See the move picker and round history</summary>

![Move selection in round two, showing all three controls and the result of the previous round](docs/images/move-picker.png)

</details>

## Build from source

Use Windows with the [.NET 11 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/11.0). The game and its checks use the .NET libraries included with the SDK.

```powershell
git clone https://github.com/Jafar-AlMufaraji/Rock-Paper-Scissors.git
cd Rock-Paper-Scissors/csharp
dotnet build Trio.slnx -c Release
dotnet run --project Trio -c Release --no-build
```

In Visual Studio 2026, open [Trio.slnx](Trio.slnx) with the **.NET desktop development** workload installed and set **Trio** as the startup project.

## Run the checks

Run this command from the csharp directory in a Windows desktop session.

```powershell
dotnet run --project Checks -c Release
```

The checks cover all **729 possible matches**. Each round has nine player–computer pairings, giving 9 × 9 × 9 sequences. The window checks also exercise keyboard input, double-click protection, language switching, the scoreboard, and replay.

To save screenshots of the test window, run `dotnet run --project Checks -c Release -- preview`.

## Inside the game

TRIO began as a [C++ console game](https://github.com/Jafar-AlMufaraji/Rock-Paper-Scissors/tree/main/cpp). This C# version keeps the three-round rules and separates the match logic from the Windows interface.

| Source | Responsibility |
| --- | --- |
| [Match.cs](Trio/Match.cs) | Resolves moves, records each round, and decides the match winner. |
| [ChoiceRoll.cs](Trio/ChoiceRoll.cs) | Samples the computer's move once, then animates the reveal independently of frame rate. |
| [MainForm.cs](Trio/MainForm.cs) · [Duel](Trio/MainForm.Duel.cs) · [Header](Trio/MainForm.Header.cs) | Coordinates input, bilingual layout, scores, and replay. |
| [Art.cs](Trio/Art.cs) · [GameButton.cs](Trio/GameButton.cs) · [Chime.cs](Trio/Chime.cs) | Draws the illustrations and buttons and generates sound effects in memory. |
| [Checks](Checks/) | Runs the rule and interface checks. |
