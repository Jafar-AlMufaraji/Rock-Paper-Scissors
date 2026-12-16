#include "game.hpp"
#include <array>
#include <iostream>
#include <stdexcept>

void Check(bool passed, const char* problem)
{
    if (!passed)
        throw std::runtime_error(problem);
}

int main()
{
    using Choice = enGameChoice;
    using Winner = enWinner;

    // Rows are the player's move, columns the computer's. Both use menu order.
    constexpr std::array moves{Choice::Stone, Choice::Paper, Choice::Scissors};
    constexpr Winner expected[3][3] = {
        {Winner::Draw, Winner::Computer, Winner::Player1},
        {Winner::Player1, Winner::Draw, Winner::Computer},
        {Winner::Computer, Winner::Player1, Winner::Draw}
    };

    // Three base-nine digits encode all three player/computer pairings.
    for (int match = 0; match < 729; ++match)
    {
        int digits = match;
        int wins = 0, losses = 0;
        stGameResults score;
        for (int round = 0; round < 3; ++round)
        {
            const int pair = digits % 9;
            digits /= 9;
            const int player = pair / 3;
            const int computer = pair % 3;
            const Winner wanted = expected[player][computer];
            const Winner actual = WhoWonTheRound(moves[player], moves[computer]);
            Check(actual == wanted, "Wrong round winner");
            score.Record(actual);
            wins += wanted == Winner::Player1;
            losses += wanted == Winner::Computer;
        }
        Check(score.Player1WinTimes == wins && score.ComputerWinTimes == losses &&
              score.DrawTimes == 3 - wins - losses, "Wrong match totals");
        const Winner winner = wins == losses ? Winner::Draw :
                              wins > losses ? Winner::Player1 : Winner::Computer;
        Check(score.WhoWonTheGame() == winner, "Wrong match winner");
    }
    std::cout << "Passed all 729 three-round matches.\n";
}
