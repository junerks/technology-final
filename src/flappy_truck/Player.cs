using Godot;
using System;
using System.Net.Sockets;

namespace TechnologyFinal.FlappyTruck;

public partial class Player : CharacterBody2D
{
    [Export] string mainScenePath;

    [Export] Label playerScore;
    [Export] Area2D groundArea;

    [Export] float jumpVelocity;
    [Export] float gravity;
    Vector2 initialPos, velocity;

    public static Action OnScore;
    int score;

    public static bool gameOver;

    public override void _Ready()
    {
        Game.OnGameOver += GameOver;
        groundArea.BodyEntered += (Node2D body) =>
        {
            if (body.Name == "Player")
                GameOver();
        };

        OnScore += () =>
        {
            score++;
            playerScore.Text = $"{score}";
        };

        score = 0;
        gameOver = false;
        initialPos = Position;
    }

    public override void _PhysicsProcess(double delta)
    {
        velocity.Y += gravity * (float)delta;

        if (Input.IsActionJustPressed("flappy_bird_jump"))
            velocity.Y = -jumpVelocity;

        Velocity = velocity;
        MoveAndSlide();

        if (gameOver)
            GetTree().ChangeSceneToFile(mainScenePath);
    }

    public void Reset()
    {
        Position = initialPos;
    }

    void GameOver()
    {
        // Game Over Screen
        GD.Print($"YOUR SCORE: {score}");
        gameOver = true;

        OnScore = null;
        Game.OnGameOver -= GameOver;
    }
}
