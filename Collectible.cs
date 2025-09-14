using System.Collections.Generic;
using SplashKitSDK;
using SKColor = SplashKitSDK.Color;

namespace EchoRunner;

public sealed class Collectible : CircleEntity
{
    public Collectible(double x, double y, double radius)
        : base(x, y, radius, SKColor.Yellow) { }

    public override void Update(List<Wall> walls) { /* Passive object */ }

    public void Collect() => IsAlive = false;
}