using SplashKitSDK;

namespace EchoRunner;

public static class Collision
{
    public static bool CircleIntersectsRect(Circle c, Rectangle r)
    {
        double closestX = Clamp(c.Center.X, r.X, r.X + r.Width);
        double closestY = Clamp(c.Center.Y, r.Y, r.Y + r.Height);
        double dx = c.Center.X - closestX;
        double dy = c.Center.Y - closestY;
        return dx * dx + dy * dy <= c.Radius * c.Radius;
    }

    public static double Clamp(double v, double min, double max)
    {
        if (v < min) return min;
        if (v > max) return max;
        return v;
    }
}