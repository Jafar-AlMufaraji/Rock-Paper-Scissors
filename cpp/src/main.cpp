#include "game.hpp"

#include <iostream>
#include <optional>
#include <random>
#include <sstream>
#include <string>
#include <string_view>

constexpr int GameRounds = 3;

enGameChoice GetComputerChoice()
{
    static std::mt19937 engine{std::random_device{}()};
    static std::uniform_int_distribution<int> choice(1, 3);
    return static_cast<enGameChoice>(choice(engine));
}

std::string_view ChoiceName(enGameChoice choice)
{
    switch (choice)
    {
    case enGameChoice::Stone:    return "Stone";
    case enGameChoice::Paper:    return "Paper";
    case enGameChoice::Scissors: return "Scissors";
    }
    throw std::invalid_argument("Unknown choice");
}

std::string_view WinnerName(enWinner winner)
{
    switch (winner)
    {
    case enWinner::Player1:  return "Player1";
    case enWinner::Computer: return "Computer";
    case enWinner::Draw:     return "No Winner (Draw)";
    }
    throw std::invalid_argument("Unknown winner");
}

// Read an entire line so a malformed entry cannot leak into the next prompt.
std::optional<char> ReadKey(std::string_view prompt, std::string_view allowed,
                            std::string_view error)
{
    std::string line;
    while (true)
    {
        std::cout << prompt;
        if (!std::getline(std::cin, line))
            return std::nullopt;

        std::istringstream input(line);
        char key, extra;
        if ((input >> key) && !(input >> extra) && allowed.find(key) != std::string_view::npos)
            return key;
        std::cout << error << '\n';
    }
}

void PrintRoundResults(int number, enGameChoice player, enGameChoice computer, enWinner winner)
{
    std::cout << "\n____________ Round [" << number << "] ____________\n\n"
              << "Player1 Choice: " << ChoiceName(player) << '\n'
              << "Computer Choice: " << ChoiceName(computer) << '\n'
              << "Round Winner   : [" << WinnerName(winner) << "]\n"
              << "___________________________________\n";
}

std::optional<stGameResults> PlayGame()
{
    stGameResults score;
    for (int round = 1; round <= GameRounds; ++round)
    {
        std::cout << "\nRound [" << round << "] begins:\n";
        const auto key = ReadKey("Your Choice: [1] Stone  [2] Paper  [3] Scissors > ",
                                 "123", "Invalid choice. Enter 1, 2 or 3.");
        if (!key)
            return std::nullopt;

        const auto player = static_cast<enGameChoice>(*key - '0');
        const auto computer = GetComputerChoice();
        const auto winner = WhoWonTheRound(player, computer);
        score.Record(winner);
        PrintRoundResults(round, player, computer, winner);
    }
    return score;
}

int main()
{
    do
    {
        std::cout << "\n=== ROCK PAPER SCISSORS ===\n";
        const auto score = PlayGame();
        if (!score)
            break;

        std::cout << "\nGame Over! Winner: " << WinnerName(score->WhoWonTheGame()) << '\n'
                  << "Player1: " << score->Player1WinTimes
                  << "   Computer: " << score->ComputerWinTimes
                  << "   Draws: " << score->DrawTimes << "\n\n";

        const auto again = ReadKey("Do you want to play again? (Y/N): ",
                                   "YyNn", "Please enter Y or N.");
        if (!again || *again == 'N' || *again == 'n')
            break;
    } while (true);
    return 0;
}
