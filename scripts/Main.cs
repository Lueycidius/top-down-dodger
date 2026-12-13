using Godot;
using System;

public partial class Main : Node
{
    [Export]
    public PackedScene EnemyScene { get; set; }

    public override void _Ready()
    {
        StartNewGame();
    }

    public void StartNewGame()
    {
        // Player begins at the StartPosition (640, 360) and start the Enemy spawns
        var player = GetNode<Player>("Player");
        var startPosition = GetNode<Marker2D>("StartPosition");
        player.Position = startPosition.Position;

        GetNode<Timer>("EnemyTimer").Start();
    }

    // Connected to EnemyTimer's timeout signal
    private void OnEnemyTimerTimeout()
    {
        // 1. Create a new instance of the Enemy scene
        Enemy enemy = EnemyScene.Instantiate<Enemy>();

        // 2. Picks a random point along the screen-edge (the Path2D)
        var spawnLocation = GetNode<PathFollow2D>("EnemyPath/EnemySpawnLocation");
        spawnLocation.ProgressRatio = GD.Randf();

        // 3. Set the enemy's position to that random border location/position
        enemy.Position = spawnLocation.Position;

        // 4. Aim the enemy inward toward center of viewport, no matter which clockwise position Enemy spawns from on edge
        float direction = spawnLocation.Rotation + Mathf.Pi / 2.0f;
        direction += (float)GD.RandRange(-Mathf.Pi / 4.0, Mathf.Pi / 4.0);
        enemy.Rotation = direction;

        // 5. Vary enemy speed slightly to make mobs feel more alive/ less predictable
        enemy.Speed = (float)GD.RandRange(200.0, 400.0);

        // 6. Add the enemy into the active scene tree so it is visible and moves
        AddChild(enemy);
    }
}
