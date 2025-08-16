using Godot;
using Godot.Collections;
using System;

namespace TechnologyFinal;
public partial class Game : Node2D
{
    [Export] Array<Button> buttons;
    [Export] string[] scenePaths;

    public override void _Ready()
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            int index = i;
            buttons[index].Pressed += () => GetTree().ChangeSceneToFile(scenePaths[index]);
        }
    }
}
