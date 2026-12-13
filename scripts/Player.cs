using Godot;
using System;


//Class is public and inherits from Area2D node type to access 'Position' property and Viewport methods
public partial class Player : Area2D
{
	// Called when the node enters the scene tree for the first time.

	[Export] // Makes the field below editable in the Inspector in Godot

	public float Speed { get; set; } = 450.0f; //Initializing value of 450.0f (450 pixels per second)
private Vector2 _screenSize;
	public override void _Ready()
	{
		_screenSize = GetViewportRect().Size;  //Gets the size of the current viewport (1280x720) from Godot Project Settings
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		{
        // 1. Interpret User input to get a directional vector (-1 to +1 on each axis)
        Vector2 inputDirection = Input.GetVector("move_left", "move_right", "move_up", "move_down");

        // 2. Keep Player movement smooth regardless of what the frame rate is.
        Position += inputDirection * Speed * (float)delta;

        // 3. Restricts the Player to the current 1280x720 viewport in Project Settings.
        Position = new Vector2(
            x: Mathf.Clamp(Position.X, 0, _screenSize.X),
            y: Mathf.Clamp(Position.Y, 0, _screenSize.Y)
        );
    }
	}
}
