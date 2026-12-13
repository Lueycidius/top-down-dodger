using Godot;
using System;

public partial class Enemy : Area2D
{
    [Export]
    public float Speed { get; set; } = 300.0f;

    public override void _Process(double delta)
    {
        // Move forward along the direction the Enemy is rotated toward
        Vector2 forwardDirection = Vector2.Right.Rotated(Rotation);
        Position += forwardDirection * Speed * (float)delta;
    }

    // We will connect this method to VisibleOnScreenNotifier2D's signal next!
    private void OnScreenExited()
    {
        QueueFree();
    }
}
