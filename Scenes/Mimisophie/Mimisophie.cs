using Godot;
using System;

public partial class Mimisophie : Area2D
{
	[Export]
	private float _speed = 350.0f;

	[Signal]
	public delegate void OnScoredEventHandler();

	[Signal]
	public delegate void OnMimisophieOffScreenEventHandler();

	public override void _Ready()
	{
		AreaEntered += OnAreaEntered;
	}

	public override void _Process(double delta)
	{
		Position += new Vector2(0, _speed * (float)delta);
		CheckHitBottom();
	}

	private void CheckHitBottom()
	{
		var viewport = GetViewportRect();
		if (Position.Y > viewport.End.Y)
		{
			EmitSignal(SignalName.OnMimisophieOffScreen);
			SetProcess(false);
			QueueFree();
		}
	}

	private void OnAreaEntered(Area2D area)
	{
		if (area is Paddle)
		{
			EmitSignal(SignalName.OnScored);
			QueueFree();
		}
	}
}
