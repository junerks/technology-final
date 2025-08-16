using Godot;
using System;

namespace TechnologyFinal.Pong;

public partial class Net : Node2D
{
    [Export] Texture2D texture;
    [Export] int amount;
    [Export] int offset;
    Vector2 pos;

    public override void _Ready()
    {
        for (int i = 0; i < amount; i++)
        {
            pos.Y = i * offset;
            var child = new Sprite2D { Position = pos, Texture = texture };
            AddChild(child);
        }
    }
}
