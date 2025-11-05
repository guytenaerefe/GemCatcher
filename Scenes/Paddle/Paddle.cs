using Godot;

public partial class Paddle : Area2D
{
	[Export]
	private float _speed = 300.0f;
	[Export]
	private float _margin = 50.0f;
	public override void _Ready()
	{
	}

	public override void _Process(double delta)
	{
		if (Input.IsActionPressed("right"))
		{
			Position += new Vector2(_speed * (float)delta, 0);
		}
		if (Input.IsActionPressed("left"))
		{
			Position -= new Vector2(_speed * (float)delta, 0);
		}

		var viewport = GetViewportRect();

		if (Position.X < viewport.Position.X + _margin)
		{
			Position = new Vector2(viewport.Position.X + _margin, Position.Y);
		}
		if (Position.X > viewport.End.X - _margin) 
		{
			Position = new Vector2(viewport.End.X - _margin, Position.Y);
		}
	}
}
