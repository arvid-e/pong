using Godot;
using System;

public partial class Player2 : CharacterBody2D
{
    [Export]
    public int Speed { get; set; } = 400;

    public void GetInput()
    {
        Vector2 inputDirection = Input.GetVector("player2_left", "player2_right", "player2_up", "player2_down");
        Velocity = inputDirection * Speed;
    }

    public override void _PhysicsProcess(double delta)
    {
        GetInput();
        MoveAndSlide();
    }

}
