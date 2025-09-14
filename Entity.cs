using System.Collections.Generic;
using SplashKitSDK;

namespace EchoRunner;

public abstract class Entity
{
    public bool IsAlive { get; protected set; } = true;

    public abstract void Update(List<Wall> walls);
    public abstract void Draw();
}

public abstract class CircleEntity : Entity
{
    public double X { get; protected set; }
    public double Y { get; protected set; }
    public double Radius { get; }
    public Color Color { get; }

    protected CircleEntity(double x, double y, double radius, Color color)
    {
        X = x; Y = y; Radius = radius; Color = color;
    }

    public Circle Circle => SplashKit.CircleAt(X, Y, Radius);

    public override void Draw() => SplashKit.FillCircle(Color, X, Y, Radius);

    public bool CollidesWith(CircleEntity other) => SplashKit.CirclesIntersect(Circle, other.Circle);
    public bool CollidesWith(Collectible c) => SplashKit.CirclesIntersect(Circle, c.Circle);
    public bool CollidesWith(Wall w) => Collision.CircleIntersectsRect(Circle, w.Rect);
}