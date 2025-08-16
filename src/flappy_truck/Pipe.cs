using Godot;
using System;

namespace TechnologyFinal.FlappyTruck;
public partial class Pipe : Node2D
{
    [Export] float moveSpeed;
    [Export] Area2D scoreArea, topPipe, bottomPipe;
    float targetPos;

    public override void _Ready()
    {
        scoreArea.BodyEntered += (Node2D body) =>
        {
            if (body.Name == "Player")
            {
                Player.OnScore();
            };
        };

        topPipe.BodyEntered += (Node2D body) =>
        {
            if (body.Name == "Player")
            {
                Game.OnGameOver();
            };
        };

        bottomPipe.BodyEntered += (Node2D body) =>
        {
            if (body.Name == "Player")
            {
                Game.OnGameOver();
            };
        };
    }

    public override void _PhysicsProcess(double delta)
    {
        targetPos = moveSpeed * (float)delta;
        Position -= new Vector2(targetPos, 0f);
    }
}
