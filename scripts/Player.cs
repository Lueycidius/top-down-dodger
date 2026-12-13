using Godot;
using System;

public partial class Player : Area2D
{
	// Called when the node enters the scene tree for the first time.
	[Export]
	public float Speed { get; set; } = 450.0f;
private Vector2 _screenSize;
	public override void _Ready()
	{
		_screenSize = GetViewportRect().Size;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		{
        // 1. Read input into a directional vector (-1 to +1 on each axis)
        Vector2 inputDirection = Input.GetVector("move_left", "move_right", "move_up", "move_down");

        // 2. Move the player smoothly regardless of frame rate
        Position += inputDirection * Speed * (float)delta;

        // 3. Keep the player inside the 1280x720 viewport
        Position = new Vector2(
            x: Mathf.Clamp(Position.X, 0, _screenSize.X),
            y: Mathf.Clamp(Position.Y, 0, _screenSize.Y)
        );
    }
	}
}
