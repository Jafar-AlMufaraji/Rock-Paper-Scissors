<div align="center">

# Rock Paper Scissors · C++

Three rounds against the computer, played entirely in the terminal.

**[Build and play](#build-and-play)** · [Rules](#how-to-play) · [Tests](#run-the-tests) · [TRIO for Windows](https://github.com/Jafar-AlMufaraji/trio-rock-paper-scissors)

<img src="docs/images/console.png" width="760" alt="Terminal preview showing the last round of a match, the two moves, the final score, and the replay prompt.">

</div>

## Build and play

Use a **C++17 compiler** and **CMake 3.16 or newer**. The game uses only the C++ standard library.

```sh
git clone https://github.com/Jafar-AlMufaraji/rock-paper-scissors-cpp.git
cd rock-paper-scissors-cpp
cmake -S . -B build -DCMAKE_BUILD_TYPE=Release
cmake --build build --config Release
```

| Environment | Run from the repository root |
| --- | --- |
| Windows with the Visual Studio generator | `.\build\Release\rps.exe` |
| Windows with Ninja | `.\build\rps.exe` |
| Linux or macOS with Make or Ninja | `./build/rps` |

In Visual Studio, you can also open the repository folder with the **Desktop development with C++** workload and CMake tools installed. Select `rps` as the startup target.

## How to play

Type a number and press **Enter**. The computer picks a move independently, with an equal chance of each one.

| Input | Move | Beats |
| :---: | --- | --- |
| `1` | Stone (rock) | Scissors |
| `2` | Paper | Stone |
| `3` | Scissors | Paper |

Every match lasts **exactly three rounds**. A tied round uses one turn and gives neither side a point. A single win and two draws are enough to win the match. If both players have the same number of wins, the match ends in a draw.

Enter `Y` to start a fresh match or `N` to exit. Invalid input prompts you to try again without spending a turn.

## Run the tests

After building, run the tests from the build directory.

```sh
cd build
ctest -C Release --output-on-failure
```

- [Rule tests](tests/rules.cpp) check all 729 possible matches against a table of expected outcomes. Each of the three rounds has nine possible pairs of moves.
- [Console tests](tests/console.cmake) run the executable with scripted input, including blank lines, invalid choices, replay, and input ending in the middle of a match.

## From console to desktop

This is the console project that led to [**TRIO**](https://github.com/Jafar-AlMufaraji/trio-rock-paper-scissors), a C# Windows Forms game with English and Arabic layouts, animated moves, and a round history.

The C++ version keeps the original three-round format. [The rules and scorekeeping](src/game.hpp) are independent of [the terminal prompts and computer move generator](src/main.cpp), so the same rules can be tested without playing interactively.
