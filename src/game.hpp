#pragma once

#include <stdexcept>

enum class enGameChoice { Stone = 1, Paper, Scissors };
enum class enWinner { Player1, Computer, Draw };

inline enWinner WhoWonTheRound(enGameChoice player, enGameChoice computer)
{
    if (player == computer)
        return enWinner::Draw;

    switch (player)
    {
    case enGameChoice::Stone:
        return computer == enGameChoice::Paper ? enWinner::Computer : enWinner::Player1;
    case enGameChoice::Paper:
        return computer == enGameChoice::Scissors ? enWinner::Computer : enWinner::Player1;
    case enGameChoice::Scissors:
        return computer == enGameChoice::Stone ? enWinner::Computer : enWinner::Player1;
    }
    throw std::invalid_argument("Unknown player choice");
}

struct stGameResults
{
    int Player1WinTimes = 0;
    int ComputerWinTimes = 0;
    int DrawTimes = 0;

    void Record(enWinner winner)
    {
        switch (winner)
        {
        case enWinner::Player1:  ++Player1WinTimes; break;
        case enWinner::Computer: ++ComputerWinTimes; break;
        case enWinner::Draw:     ++DrawTimes; break;
        }
    }

    enWinner WhoWonTheGame() const
    {
        if (Player1WinTimes > ComputerWinTimes)
            return enWinner::Player1;
        if (ComputerWinTimes > Player1WinTimes)
            return enWinner::Computer;
        return enWinner::Draw;
    }
};
