using Godot;
using System;

public partial class MainMenu : Control
{
	private GameManager _gameManager;

	public override void _Ready()
	{
		// 1. Find the Global Game Manager
		// Note: "/root/GameManager" matches the name you gave it in Project Settings > Autoload
		_gameManager = GetNode<GameManager>("/root/GameManager");

		// 2. Find the Buttons
		// Check your Remote Scene tree or simply right-click the button in the editor -> "Copy Node Path"
		// Adjust these paths if your hierarchy is different!
		Button btnCellular = GetNode<Button>("CenterContainer/VBoxContainer/Cellular_Button");
		Button btnPerlin = GetNode<Button>("CenterContainer/VBoxContainer/Perlin_Button");
		Button btnWave = GetNode<Button>("CenterContainer/VBoxContainer/Wave_Button");
		Button btnBinary = GetNode<Button>("CenterContainer/VBoxContainer/Binary_Button");
		Button btnRandomWalk = GetNode<Button>("CenterContainer/VBoxContainer/Walk_Button");
		Button btnQuit = GetNode<Button>("CenterContainer/VBoxContainer/Quit_Button");

		// 3. Connect the "Pressed" signals to functions
		btnCellular.Pressed += OnCellularPressed;
		btnPerlin.Pressed += OnPerlinPressed;
		btnWave.Pressed += OnWavePressed;
		btnBinary.Pressed += OnBinaryPressed;
		btnRandomWalk.Pressed += OnRandomWalkPressed;
		btnQuit.Pressed += OnQuitPressed;

		btnCellular.GrabFocus();
	}

	private void OnCellularPressed()
	{
		// Tells the manager to load the scene with key "Cellular"
		_gameManager.LoadScene("Cellular");
	}

	private void OnPerlinPressed()
	{
		// Tells the manager to load the scene with key "Perlin"
		_gameManager.LoadScene("Perlin"); 
	}

	private void OnWavePressed()
	{
		// Tells the manager to load the scene with key "Wave"
		_gameManager.LoadScene("Wave");
	}

	private void OnBinaryPressed()
	{
		// Tells the manager to load the scene with key "Binary"
		_gameManager.LoadScene("Binary");
	}

	private void OnRandomWalkPressed()
	{
		// Tells the manager to load the scene with key "RandomWalk"
		_gameManager.LoadScene("RandomWalk");
	}

	private void OnQuitPressed()
	{
		_gameManager.QuitGame();
	}
}