using Godot;

public partial class Gem : Area2D
{
	[Export]
	private float _speed = 350.0f;

	[Signal]
	public delegate void OnExtraLifeEventHandler();

	[Signal]
	public delegate void OnLifeOffScreenEventHandler();

	public override void _Ready()
	{
		AreaEntered += OnAreaEntered;
	}

	public override void _Process(double delta)
	{
		Position += new Vector2(0, _speed * (float)delta);
	}

	private void CheckHitBottom()
	{
		var viewport = GetViewportRect();
		if (Position.Y > viewport.End.Y)
		{
			EmitSignal(SignalName.OnLifeOffScreen);
			SetProcess(false);
		}
	}

	private void OnAreaEntered(Area2D area)
	{
		if (area is Paddle)
		{
			EmitSignal(SignalName.OnExtraLife);
			QueueFree();
		}
	}
}
