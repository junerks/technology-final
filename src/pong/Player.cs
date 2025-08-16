using Godot;
using System;

namespace TechnologyFinal.Pong;

public partial class Player : Node2D
{
    [Export] public float ySize;
    [Export] Node2D topBoundary;
    [Export] Node2D bottomBoundary;

    [Export] float moveSpeed;
    [Export] string upInput;
    [Export] string downInput;
    float yVelocity, targetYPos, yPos;
    float input;

    public int score;

    public override void _Ready()
    {
        yPos = Position.Y;
    }

    public override void _PhysicsProcess(double delta)
    {
        input = Input.GetAxis(upInput, downInput);
        yVelocity = input * moveSpeed;

        targetYPos = yVelocity * (float)delta;
        yPos += targetYPos;

        yPos = Mathf.Clamp(yPos, topBoundary.Position.Y + (ySize/2), bottomBoundary.Position.Y - (ySize/2));
        Position = new Vector2(Position.X, yPos);
    }
}