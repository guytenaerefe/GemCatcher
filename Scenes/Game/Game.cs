using System;
using Godot;

public partial class Game : Node2D
{
	const double MARGIN = 50.0f;

	// private static readonly AudioStream EXPLODE_SOUND = GD.Load<AudioStream>("res://Assets/Sounds/explode.wav");

	// these aree commented out because we are now using PackedScene to instantiate them
	// [Export]
	// private Gem _gem;

	// [Export]
	// private Mimibou _mimibou;

	// [Export]
	// private Mimisophie _mimisophie;

	[Export] private int _lives = 5;
	[Export] private Timer _spawnTimer;
	[Export] private PackedScene _mimiBouScene;
	[Export] private PackedScene _mimiSophieScene;
	[Export] private PackedScene _extraLifeScene;
	[Export] private Label _scoreLabel;
	[Export] private Label _livesLabel;
	[Export] private AudioStreamPlayer _bgMusic;
	[Export] private AudioStreamPlayer2D _scoreEffect;
	[Export] private AudioStreamPlayer2D _extraLifeEffect;
	[Export] private AudioStream _gameOverEffect;
	[Export] private Label _gameOverLabel;
	[Export] private Button _playButton;

	private int _score = 0;

	// these are commented out because we are now using PackedScene to instantiate them, this is alternate to the direct item reference above
	// [Export]
	//  private NodePath _gemPath; // Gem	

	public override void _Ready()
	{
		// _gem = GetNode<Gem>(_gemPath);

		// this is now commented out because we are using PackedScene to instantiate them
		// _gem.OnScored += OnGemScored;
		// _mimibou.OnScored += OnMimibouScored;
		// _mimisophie.OnScored += OnMimisophieScored;
		_spawnTimer.Timeout += OnSpawnTimerTimeout;
		_playButton.Pressed += OnPlayButtonPressed;

		SpawnMimibou();
		SpawnMimisophie();
		_gameOverLabel.Visible = false;
		_playButton.Visible = false;
		_livesLabel.Text = $"{_lives}";
	}

	private void OnPlayButtonPressed()
	{
		GetTree().ReloadCurrentScene();
    }

    private void OnSpawnTimerTimeout()
	{
		var randSpawn = new Random();
		var choice = randSpawn.Next(0, 60);

		var viewportRect = GetViewportRect();
		var xPos = (float)GD.RandRange(
			viewportRect.Position.X + MARGIN,
			viewportRect.End.X - MARGIN);

		if (choice >= 0 && choice < 25)
		{
			SpawnMimibou(xPos);
		}
		else if (choice >= 25 && choice <= 50)
		{
			SpawnMimisophie(xPos);
		}
		else
		{
			SpawnLife(xPos);
		}
	}

	public override void _Process(double delta)
	{
	}

	private void DeductLife()
	{
		_lives--;
		_livesLabel.Text = $"{_lives}";

		GD.Print($"Lives left: {_lives}");

		if (_lives <= 0)
		{
			GameOver();
		}
	}

	private void SpawnMimibou(float xPos = 600.0f)
	{
		var mimibou = (Mimibou)_mimiBouScene.Instantiate();
		mimibou.OnScored += OnMimibouScored;
		mimibou.OnMimibouOffScreen += DeductLife;
		AddChild(mimibou);
		mimibou.Position = new Vector2(xPos, -100);
	}

	private void SpawnMimisophie(float xPos = 200.0f)
	{
		var mimisophie = (Mimisophie)_mimiSophieScene.Instantiate();
		mimisophie.OnScored += OnMimisophieScored;
		mimisophie.OnMimisophieOffScreen += DeductLife;
		AddChild(mimisophie);
		mimisophie.Position = new Vector2(xPos, -100);
	}

	private void SpawnLife(float xPos = 800.0f)
	{
		var gem = (Gem)_extraLifeScene.Instantiate();
		gem.OnExtraLife += OnExtraLife;
		// gem.OnLifeOffScreen += DeductLife;
		AddChild(gem);
		gem.Position = new Vector2(xPos, -100);
	}

	private void OnExtraLife()
	{
		_lives++;
		_livesLabel.Text = $"{_lives}";
		if (!_extraLifeEffect.Playing)
		{
			_extraLifeEffect.Play();
		}
		GD.Print($"Extra life collected! Lives now: {_lives}");
	}

	private void OnMimibouScored()
	{
		GD.Print("Mimibou collected from game!");

		_scoreEffect.Play();

		_score += 50;
		_scoreLabel.Text = $"{_score:000000}";
	}

	private void OnMimisophieScored()
	{
		_scoreEffect.Play();

		GD.Print("Mimisophie collected from game!");
		_score += 25;
		_scoreLabel.Text = $"{_score:000000}";
	}

	private void GameOver()
	{
		GD.Print("Game Over!");
		var children = GetChildren();
		foreach (var child in children)
		{
			child.SetProcess(false);
		}

		_spawnTimer.Stop();
		_bgMusic.Stop();

		_gameOverLabel.TopLevel = true;
		_gameOverLabel.Visible = true;
		_playButton.Visible = true;
		_scoreEffect.Stop();
		_extraLifeEffect.Stop();
		_scoreEffect.Stream = _gameOverEffect;
		_scoreEffect.Play();
	}
}

