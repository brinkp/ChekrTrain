using Check.Models;
using Check.ViewModels;

namespace ChekrTrain;

internal class Program
{
    // Which packages do we need for reinforcement learning.
    // How big should the matrix be?
    // What data type should the matrix be?
    // Is it better to rewrite the entire solution in C++?
    // Store intermediate results after each N games.
    // When restarting the app start with the last intermediate results.    public static async Task Main(string[] args)

    static int Main(string[] args)
    {
        Position position = new Position();

        PositionViewModel positionViewModel = new PositionViewModel(position);

        positionViewModel.PlayRandom();

        Console.WriteLine("Hello, World!");
        Console.WriteLine("Please train me...");
        Console.ReadKey();

        return 0;
    }
}