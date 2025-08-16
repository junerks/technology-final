using Godot;
using System;

namespace TechnologyFinal.Pong;

public partial class Ball : Node2D
{
    [Export] float size;
    [Export] Node2D topBoundary;
    [Export] Node2D bottomBoundary;
    [Export] Node2D rightBoundary;
    [Export] Node2D leftBoundary;

    [Export] Player player1;
    [Export] Player player2;

    [Export] float moveSpeed;
    float initialMoveSpeed;
    Vector2 velocity = Vector2.Right;
    Vector2 initialPos, targetPos;
    public Vector2 pos;

    public override void _Ready()
    {
        initialMoveSpeed = moveSpeed;
        initialPos = Position;
        pos = Position;
    }

    public override void _PhysicsProcess(double delta)
    {
        targetPos = velocity * moveSpeed * (float)delta;
        pos += targetPos;

        if (pos.Y <= topBoundary.Position.Y + size / 2 && velocity.Y < 0)
            velocity.Y = -velocity.Y;

        if (pos.Y >= bottomBoundary.Position.Y - size / 2 && velocity.Y > 0)
            velocity.Y = -velocity.Y;

        if ((IsCollidingWithPaddle(player1) && velocity.X < 0) || (IsCollidingWithPaddle(player2) && velocity.X > 0))
        {
            velocity.X = -velocity.X;

            float offset = pos.Y - player1.Position.Y;
            velocity.Y = offset * 0.005f;
            velocity = velocity.Normalized();

            moveSpeed += moveSpeed * 5 / 100;
        }

        Position = pos;
    }

    bool IsCollidingWithPaddle(Player paddle)
    {
        var paddlePos = paddle.Position;
        var halfPaddleHeight = paddle.ySize / 2;

        return pos.X - size / 2 < paddlePos.X + 5 && pos.X + size / 2 > paddlePos.X - 5 &&
               pos.Y + size / 2 > paddlePos.Y - halfPaddleHeight &&
               pos.Y - size / 2 < paddlePos.Y + halfPaddleHeight;
    }

    public void Reset()
    {
        velocity.Y = 0;
        velocity = velocity.Normalized();
        moveSpeed = initialMoveSpeed;
        pos = initialPos;
    }
}
