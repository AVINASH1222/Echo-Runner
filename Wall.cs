using SplashKitSDK;
using SKColor = SplashKitSDK.Color;

namespace EchoRunner;

public sealed class Wall
{
    public Rectangle Rect { get; }
    public SKColor Color { get; }

    public Wall(double x, double y, double width, double height, SKColor color)
    {
        Rect = SplashKit.RectangleFrom(x, y, width, height);
        Color = color;
    }

    public void Draw() => SplashKit.FillRectangle(Color, Rect);
}