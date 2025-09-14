using SplashKitSDK;

namespace EchoRunner;

public static class Program
{
    public static void Main()
    {
        var game = new EchoRunnerGame(800, 600);
        game.Run();
    }
}