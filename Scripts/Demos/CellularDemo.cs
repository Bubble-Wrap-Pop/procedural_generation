using Godot;
using System;
using Algorithms;

public partial class CellularDemo : BaseDemo
{
    private TileMapLayer _tileMap;
    private HSlider _fillSlider;
    private HSlider _stepsSlider;
    private Label _fillLabel;
    private Label _stepsLabel;
    
    private int[,] _grid;

    public override void _Ready()
    {
        // 1. Run BaseDemo's setup first (Connects Back button & Camera)
        base._Ready();

        // 2. Get our local references
        _tileMap = GetNode<TileMapLayer>("TileMapLayer");
        
        var basePath = "UI/HUD/MarginContainer/PanelContainer/ControlsContainer/ScrollContainer/Hide_Box/SettingsContainer";
        // Note: This path must match exactly what you built in Step 2
        _fillSlider = GetNode<HSlider>($"{basePath}/Slider_Fill");
        _fillLabel = GetNode<Label>($"{basePath}/Label_Fill");
        _stepsSlider = GetNode<HSlider>($"{basePath}/Slider_Steps");
        _stepsLabel = GetNode<Label>($"{basePath}/Label_Steps");

        _fillSlider.ValueChanged += UpdateCellularLabels;
        _stepsSlider.ValueChanged += UpdateCellularLabels;

        UpdateCellularLabels(0);
        GenerateGrid();
    }

    private void UpdateCellularLabels(double value)
    {
        _fillLabel.Text = $"Initial Density: {_fillSlider.Value:F2}";
        _stepsLabel.Text = $"Num Steps: {_stepsSlider.Value}";
    }

    // This overrides the empty function in BaseDemo
    protected override void GenerateGrid()
    {
        // 1. Get Dimensions from the Parent class
        int w = MapWidth;
        int h = MapHeight;
        int steps = (int)_stepsSlider.Value;

        int fillPercent = (int)(_fillSlider.Value * 100);
        int seed = CurrentSeed;

        // 1. Run the Math
        _grid = CellularAutomata.GenerateRandomGrid(w, h, fillPercent, seed);

        // 2. Smooth it 5 times
        for (int i = 0; i < steps; i++)
        {
            _grid = CellularAutomata.SmoothGrid(_grid, w, h);
        }

        // 3. Draw it
        DrawGrid(w, h);
    }

    private void DrawGrid(int width, int height)
    {
        _tileMap.Clear();

        // 1. Calculate the size of the grid in pixels
        // We assume 24x24 because that is what was set in the TileSet
        int tileSize = 24; 
        float gridWidthPixels = width * tileSize;
        float gridHeightPixels = height * tileSize;

        // 2. Center the TileMap node
        // We move the node up and left by half the grid's size
        _tileMap.Position = new Vector2(-gridWidthPixels / 2, -gridHeightPixels / 2);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (_grid[x, y] == 1) // If it is a wall
                {
                    // Draw a white box at grid position x,y
                    // Source ID: 0
                    // Atlas Coords: (0, 0)
                    _tileMap.SetCell(new Vector2I(x, y), 0, new Vector2I(4, 0));
                }
                else
                {
                    _tileMap.SetCell(new Vector2I(x, y), 0, new Vector2I(5, 0));
                }
            }
        }
    }
}