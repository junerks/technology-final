using Godot;
using System;

namespace TechnologyFinal.FlappyTruck;
public partial class PipeSpawner : Node2D
{
    [Export] string pipeScenePath;
    [Export] float minYPos;
    [Export] float maxYPos;
    [Export] Node2D leftBoundary;
    [Export] Timer timer;
    readonly Random random = new Random();

    public override void _Ready()
    {
        timer.Timeout += SpawnPipe;
    }

    public override void _PhysicsProcess(double delta)
    {
        for (int i = 0; i < GetChildCount(); i++)
        {
            var pipe = GetChildOrNull<Pipe>(i);

            if (pipe is null)
                break;

            if (pipe.GlobalPosition.X <= leftBoundary.Position.X)
                pipe.QueueFree();
        }
    }

    void SpawnPipe()
    {
        var spawnPos = new Vector2(0f, (float)random.NextDouble() * (maxYPos - minYPos) + minYPos);
        var pipeScene = GD.Load<PackedScene>(pipeScenePath);
        var pipeInstance = pipeScene.Instantiate();
        AddChild(pipeInstance);

        // Get last child
        var pipe = GetChildOrNull<Pipe>(GetChildCount() - 1);
        if (pipe is not null)
            pipe.Position = spawnPos;
    }
}
