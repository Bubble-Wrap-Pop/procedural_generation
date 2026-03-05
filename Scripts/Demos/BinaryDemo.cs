using Godot;
using System;
using Algorithms;

public partial class BinaryDemo : BaseDemo
{
    private TileMapLayer _tileMap;
    private HSlider _minDepthSlider;
    private HSlider _maxDepthSlider;
    private HSlider _splitSlider;
    private Label _minDepthLabel;
    private Label _maxDepthLabel;
    private Label _splitLabel;

	private int[,] _grid;

    public override void _Ready()
    {
        base._Ready();

        _tileMap = GetNode<TileMapLayer>("TileMapLayer");

        string basePath = "UI/HUD/MarginContainer/PanelContainer/ControlsContainer/ScrollContainer/Hide_Box/SettingsContainer";
        
        _minDepthSlider = GetNode<HSlider>($"{basePath}/Slider_Min_Depth");
        _minDepthLabel = GetNode<Label>($"{basePath}/Label_Min_Depth");
        
        _maxDepthSlider = GetNode<HSlider>($"{basePath}/Slider_Max_Depth");
        _maxDepthLabel = GetNode<Label>($"{basePath}/Label_Max_Depth");
        
        _splitSlider = GetNode<HSlider>($"{basePath}/Slider_Split");
        _splitLabel = GetNode<Label>($"{basePath}/Label_Split");

        _minDepthSlider.ValueChanged += OnMinDepthSliderValueChanged;
        _maxDepthSlider.ValueChanged += OnMaxDepthSliderValueChanged;
        _splitSlider.ValueChanged += UpdateLabels;

        UpdateLabels(0);
        GenerateGrid();
    }

	private void OnMinDepthSliderValueChanged(double value)
	{
		if (value > _maxDepthSlider.Value)
		{
			_maxDepthSlider.Value = value;
		}
		UpdateLabels(0);
	}

	private void OnMaxDepthSliderValueChanged(double value)
	{
		if (value < _minDepthSlider.Value)
		{
			_minDepthSlider.Value = value;
		}
		UpdateLabels(0);
	}

    private void UpdateLabels(double value)
    {
        _minDepthLabel.Text = $"Min Depth: {_minDepthSlider.Value}";
        _maxDepthLabel.Text = $"Max Depth: {_maxDepthSlider.Value}";
        _splitLabel.Text = $"Split Chance: {_splitSlider.Value:F2}";
    }

    protected override void GenerateGrid()
    {
        int w = MapWidth;
        int h = MapHeight;
        int minDepth = (int)_minDepthSlider.Value;
        int maxDepth = (int)_maxDepthSlider.Value;
        float splitChance = (float)_splitSlider.Value;
        int seed = CurrentSeed;

        _grid = BinarySpacePartitioning.GenerateGrid(w, h, minDepth, maxDepth, splitChance, seed);
        DrawGrid(w, h);
    }

	// private void DrawGrid(int width, int height)
	// {
	// 	_tileMap.Clear();

	// 	int tileSize = 24;
	// 	float gridWidthPixels = width * tileSize;
	// 	float gridHeightPixels = height * tileSize;

	// 	_tileMap.Position = new Vector2(-gridWidthPixels / 2, -gridHeightPixels / 2);

	// 	for (int x = 0; x < width; x++)
	// 	{
	// 		for (int y = 0; y < height; y++)
	// 		{
	// 			if (_grid[x, y] == 0)
	// 			{
	// 				_tileMap.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 1));
	// 			}
	// 			else
	// 			{
	// 				_tileMap.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 0));
    //             }
    //         }
    //     }
    // }

    private void DrawGrid(int width, int height)
    {
        _tileMap.Clear();

        int tileSize = 24; 
        float gridWidthPixels = width * tileSize;
        float gridHeightPixels = height * tileSize;

        _tileMap.Position = new Vector2(-gridWidthPixels / 2, -gridHeightPixels / 2);

        Godot.Collections.Array<Vector2I> floorCells = new Godot.Collections.Array<Vector2I>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (_grid[x, y] == 1) 
                {
                    floorCells.Add(new Vector2I(x, y));
                }
            }
        }

        _tileMap.SetCellsTerrainConnect(floorCells, 0, 0);
    }
}