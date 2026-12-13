using Godot;
using System;

//public class Enemy inherits from Area2D
public partial class Enemy : Area2D
{
    [Export]  // Makes the field below editable in the Inspector in Godot
    public float Speed { get; set; } = 300.0f;  //Initializing value of 300.0f (300 pixels per second)

    public override void _Process(double delta)
    {
        // Move forward along the direction the Enemy is rotated toward
        Vector2 forwardDirection = Vector2.Right.Rotated(Rotation);
        Position += forwardDirection * Speed * (float)delta;
    }

    // Method to be connected to VisibleOnScreenNotifier2D's signal (in Godot engine)
    private void OnScreenExited()
    {
        QueueFree(); // Removes the Enemy from the scene when it goes off-screen
    }
}
