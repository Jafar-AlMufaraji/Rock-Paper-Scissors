<div align="center">

# Rock Paper Scissors

Three rounds against the computer. Play in a terminal or watch the moves unfold in TRIO for Windows.

**[Play TRIO on Windows x64](https://github.com/Jafar-AlMufaraji/Rock-Paper-Scissors/releases/download/v1.1.0/Trio-v1.1.0-win-x64.exe)** · [Download the console game](https://github.com/Jafar-AlMufaraji/Rock-Paper-Scissors/releases/download/cpp-v1.0.0/Rock-Paper-Scissors-CPP-v1.0.0-win-x64.exe) · [All releases](https://github.com/Jafar-AlMufaraji/Rock-Paper-Scissors/releases)

<img src="csharp/docs/images/round-result.png" width="820" alt="TRIO showing both moves, the score and the history of a three-round match.">

</div>

## Choose an edition

| Release | What you get | Source and build instructions |
| --- | --- | --- |
| [TRIO v1.1.0](https://github.com/Jafar-AlMufaraji/Rock-Paper-Scissors/releases/tag/v1.1.0) | Standalone Windows x64 executable with .NET included | [C# and Windows Forms](csharp/) |
| [TRIO v1.0.0](https://github.com/Jafar-AlMufaraji/Rock-Paper-Scissors/releases/tag/v1.0.0) | Original Windows ZIP requiring .NET Desktop Runtime 11 x64 | [Original source](https://github.com/Jafar-AlMufaraji/Rock-Paper-Scissors/tree/v1.0.0) |
| [Console v1.0.0](https://github.com/Jafar-AlMufaraji/Rock-Paper-Scissors/releases/tag/cpp-v1.0.0) | Windows x64 executable and portable C++17 source | [C++ and CMake](cpp/) |

## How to play

Choose **1** for rock, **2** for paper or **3** for scissors. Rock beats scissors, scissors cut paper and paper covers rock. Each win earns one point. Draws count toward the three rounds. The higher score wins.

**TRIO** opens in Arabic. Select **English** in the top right to switch languages without losing your score. Click a move or use the number keys. Watch the computer reveal its choice and review the round history.

**Console** runs in a terminal. Press Enter after each choice, then type Y to play again or N to exit.

| TRIO move picker | Console match |
| :---: | :---: |
| ![Move picker](csharp/docs/images/move-picker.png) | ![Terminal scoreboard](cpp/docs/images/console.png) |

## Testing

Both editions check all 729 possible three-round matches. The [Windows checks](csharp/Checks/) also cover input, language switching and replay. The [console tests](cpp/tests/) include invalid input and interrupted matches.
