using System.Collections.Generic;
using SplashKitSDK;
using SKColor = SplashKitSDK.Color;

namespace EchoRunner;

public sealed class EchoRunnerGame
{
    private readonly Window _window;
    private Player _player;
    private EchoGhost _ghost;
    private readonly List<Collectible> _collectibles = new List<Collectible>();
    private readonly List<Wall> _walls = new List<Wall>();

    private int _score = 0;
    private bool _gameOver = false;

    private const int GhostDelayFrames = 360;

    public EchoRunnerGame(int width, int height)
    {
        _window = new Window("Echo Runner", width, height);
        _player = new Player(_window, width / 2, height / 2, 12);

        BuildLevel();
        SpawnCollectibles(8);
    }

    private void BuildLevel()
    {
        int b = 24;
        _walls.Add(new Wall(0, 0, _window.Width, b, SKColor.Gray)); // top
        _walls.Add(new Wall(0, _window.Height - b, _window.Width, b, SKColor.Gray)); // bottom
        _walls.Add(new Wall(0, 0, b, _window.Height, SKColor.Gray)); // left
        _walls.Add(new Wall(_window.Width - b, 0, b, _window.Height, SKColor.Gray)); // right

        _walls.Add(new Wall(180, 100, 20, 300, SKColor.DarkGray));
        _walls.Add(new Wall(420, 200, 20, 300, SKColor.DarkGray));
        _walls.Add(new Wall(260, 150, 200, 20, SKColor.DarkGray));
        _walls.Add(new Wall(260, 380, 200, 20, SKColor.DarkGray));
    }

    private bool CollidesAnyWall(Circle c)
    {
        foreach (var w in _walls) if (Collision.CircleIntersectsRect(c, w.Rect)) return true;
        return false;
    }

    private void SpawnCollectibles(int count)
    {
        for (int i = 0; i < count; i++)
        {
            double x, y; int attempts = 0;
            do
            {
                x = SplashKit.Rnd(30, _window.Width - 30);
                y = SplashKit.Rnd(30, _window.Height - 30);
                attempts++;
                if (attempts > 200) break;
            }
            while (CollidesAnyWall(SplashKit.CircleAt(x, y, 8)));

            _collectibles.Add(new Collectible(x, y, 8));
        }
    }

    private void Reset()
    {
        _player = new Player(_window, _window.Width / 2, _window.Height / 2, 12);
        _ghost = null;
        _collectibles.Clear();
        _score = 0;
        SpawnCollectibles(8);
        _gameOver = false;
    }

    public void Run()
    {
        while (!_window.CloseRequested)
        {
            SplashKit.ProcessEvents();

            if (SplashKit.KeyTyped(KeyCode.EscapeKey)) _window.Close();
            if (SplashKit.KeyTyped(KeyCode.RKey)) Reset();

            if (!_gameOver)
            {
                _player.Update(_walls);

                if (_ghost == null && _player.History.Count > GhostDelayFrames)
                {
                    _ghost = new EchoGhost(_player, GhostDelayFrames, _player.Radius);
                }

                _ghost?.Update(_walls);

                if (_ghost != null && _player.CollidesWith(_ghost))
                {
                    _gameOver = true;
                }

                foreach (var c in _collectibles)
                {
                    if (c.IsAlive && _player.CollidesWith(c))
                    {
                        c.Collect();
                        _score += 10;
                    }
                }

                if (_collectibles.TrueForAll(c => !c.IsAlive))
                {
                    SpawnCollectibles(8);
                }
            }

            Draw();
            SplashKit.RefreshScreen(60);
        }
    }

    private void Draw()
    {
        SplashKit.ClearScreen(SKColor.Black);

        foreach (var w in _walls) w.Draw();
        foreach (var c in _collectibles) if (c.IsAlive) c.Draw();
        _ghost?.Draw();
        _player.Draw();

        for (int i = 0; i < _score / 10; i++)
            SplashKit.FillRectangle(SKColor.White, 10 + i * 12, 10, 10, 10);

        if (_gameOver)
        {
            SplashKit.FillRectangle(SplashKit.RGBAColor(0, 0, 0, 128), 0, _window.Height / 2 - 30, _window.Width, 60);
        }
    }
}