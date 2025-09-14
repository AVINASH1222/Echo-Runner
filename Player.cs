using System.Collections.Generic;
using SplashKitSDK;
using SKColor = SplashKitSDK.Color;

namespace EchoRunner;

public sealed class Player : CircleEntity
{
    private readonly Window _window;
    private readonly double _speed = 3.2;

    public List<Point2D> History { get; } = new List<Point2D>();

    public Player(Window window, double x, double y, double radius)
        : base(x, y, radius, SKColor.Cyan)
    {
        _window = window;
    }

    public override void Update(List<Wall> walls)
    {
        double prevX = X, prevY = Y;

        if (SplashKit.KeyDown(KeyCode.WKey) || SplashKit.KeyDown(KeyCode.UpKey)) Y -= _speed;
        if (SplashKit.KeyDown(KeyCode.SKey) || SplashKit.KeyDown(KeyCode.DownKey)) Y += _speed;
        if (SplashKit.KeyDown(KeyCode.AKey) || SplashKit.KeyDown(KeyCode.LeftKey)) X -= _speed;
        if (SplashKit.KeyDown(KeyCode.DKey) || SplashKit.KeyDown(KeyCode.RightKey)) X += _speed;

        if (X - Radius < 0) X = Radius;
        if (Y - Radius < 0) Y = Radius;
        if (X + Radius > _window.Width) X = _window.Width - Radius;
        if (Y + Radius > _window.Height) Y = _window.Height - Radius;

        foreach (var w in walls)
        {
            if (CollidesWith(w)) { X = prevX; Y = prevY; break; }
        }

        History.Add(new Point2D() { X = X, Y = Y });
        if (History.Count > 10000) History.RemoveAt(0);
    }
}