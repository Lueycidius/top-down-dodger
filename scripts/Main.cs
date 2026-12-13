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
        // Place the player at StartPosition (640, 360) and start the spawner
        var player = GetNode<Player>("Player");
        var startPosition = GetNode<Marker2D>("StartPosition");
        player.Position = startPosition.Position;

        GetNode<Timer>("EnemyTimer").Start();
    }

    // Connected to EnemyTimer's timeout signal
    private void OnEnemyTimerTimeout()
    {
        // 1. Create a new instance of our Enemy scene
        Enemy enemy = EnemyScene.Instantiate<Enemy>();

        // 2. Pick a random point along the screen-edge Path2D
        var spawnLocation = GetNode<PathFollow2D>("EnemyPath/EnemySpawnLocation");
        spawnLocation.ProgressRatio = GD.Randf();

        // 3. Set the enemy's position to that random border point
        enemy.Position = spawnLocation.Position;

        // 4. Aim the enemy inward (perpendicular to the clockwise path + slight randomness)
        float direction = spawnLocation.Rotation + Mathf.Pi / 2.0f;
        direction += (float)GD.RandRange(-Mathf.Pi / 4.0, Mathf.Pi / 4.0);
        enemy.Rotation = direction;

        // 5. Vary enemy speed slightly so waves feel organic
        enemy.Speed = (float)GD.RandRange(200.0, 400.0);

        // 6. Add the enemy into the active scene tree so it appears and moves
        AddChild(enemy);
    }
}
