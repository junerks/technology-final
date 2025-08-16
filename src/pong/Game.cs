using Godot;
using System;

namespace TechnologyFinal.Pong;

public partial class Game : Node2D
{
    [Export] string mainScenePath;

    [Export] Player player1;
    [Export] Player player2;
    [Export] Ball ball;

    [Export] Node2D leftBoundary;
    [Export] Node2D rightBoundary;

    [Export] Label player1Score;
    [Export] Label player2Score;

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventAction)
        {
            if (@event.IsActionPressed("pause"))
                GetTree().Paused = !GetTree().Paused;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (ball.Position.X >= rightBoundary.Position.X)
        {
            player1.score++;
            player1Score.Text = $"{player1.score}";
            ball.Reset();

            if (player1.score == 11)
                GameOver(1);
        }
        if (ball.Position.X <= leftBoundary.Position.X)
        {
            player2.score++;
            player2Score.Text = $"{player2.score}";
            ball.Reset();

            if (player2.score == 11)
                GameOver(2);
        }
    }

    void GameOver(int player)
    {
        // Game Over Screen
        GD.Print($"PLAYER {player} WINS!");
        GetTree().ChangeSceneToFile(mainScenePath);
    }
}
