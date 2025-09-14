using System.Collections.Generic;
using SplashKitSDK;
using SKColor = SplashKitSDK.Color;

namespace EchoRunner;

public sealed class EchoGhost : CircleEntity
{
    private readonly Player _player;
    private readonly int _delayFrames;

    public EchoGhost(Player player, int delayFrames, double radius)
        : base(player.X, player.Y, radius, SKColor.OrangeRed)
    {
        _player = player;
        _delayFrames = delayFrames;
    }

    public override void Update(List<Wall> walls)
    {
        int idx = _player.History.Count - 1 - _delayFrames;
        if (idx >= 0 && idx < _player.History.Count)
        {
            var p = _player.History[idx];
            X = p.X;
            Y = p.Y;
        }
    }
}