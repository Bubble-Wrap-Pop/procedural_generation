using Godot;
using System;
using System.Collections.Generic;

public partial class GameManager : Node
{
	// A dictionary to store our scene paths for easy access
	private Dictionary<string, string> _scenePaths = new Dictionary<string, string>
	{
		{ "Menu", "res://Scenes/Menus/MainMenu.tscn" },
		{ "Cellular", "res://Scenes/Demos/CellularDemo.tscn" },
		{ "Perlin", "res://Scenes/Demos/PerlinDemo.tscn" },
		{ "Wave", "res://Scenes/Demos/WaveFunctionCollapseDemo.tscn" },
		{"Binary", "res://Scenes/Demos/BinaryDemo.tscn"},
		{"RandomWalk", "res://Scenes/Demos/RandomWalkDemo.tscn"}
	};

	// Method to safely switch scenes by a simple name (e.g., "Cellular")
	public void LoadScene(string sceneKey)
	{
		if (_scenePaths.ContainsKey(sceneKey))
		{
			GetTree().ChangeSceneToFile(_scenePaths[sceneKey]);
		}
		else
		{
			GD.PrintErr($"GameManager: Scene key '{sceneKey}' not found!");
		}
	}

	// Helper to quit the game
	public void QuitGame()
	{
		GetTree().Quit();
	}
}