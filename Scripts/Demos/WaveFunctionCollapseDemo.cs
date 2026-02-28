using Godot;
using System;
using Algorithms;

public partial class WaveFunctionCollapseDemo : BaseDemo
{
    private TileMapLayer _tileMap;
    private OptionButton _weightPresetSelector;
    private int[,] _grid;

    // Weight presets as static arrays
    private static readonly int[][] WeightPresets = new int[][]
    {
        // 0: Balanced
        new int[] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 },
        
        // 1: Only Corners
        new int[] { 0, 0, 0, 1, 0, 0, 1, 0, 0, 1, 0, 0, 1, 0, 0, 0 },
        
        // 2: Prefer Vertical Roads
        new int[] { 1, 1, 1, 1, 1, 10, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 },
        
        // 3: Prefer Horizontal Roads
        new int[] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 10, 1, 1, 1, 1, 1 },
        
        // 4: Prefer 4-Way Intersection
        new int[] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 10 }
    };

    private static readonly string[] PresetNames = new string[]
    {
        "Balanced",
        "Only Corners",
        "Prefer Vertical Roads",
        "Prefer Horizontal Roads",
        "Prefer 4-Way Intersection"
    };

    public override void _Ready()
    {
        // Run BaseDemo's setup first (Connects Back button & Camera)
        base._Ready();

        // Get our local references
        _tileMap = GetNode<TileMapLayer>("TileMapLayer");
        
        var basePath = "UI/HUD/MarginContainer/PanelContainer/ControlsContainer/ScrollContainer/Hide_Box/SettingsContainer";
        _weightPresetSelector = GetNode<OptionButton>($"{basePath}/OptionButton_WeightPreset");

        GenerateGrid();
    }

    // This overrides the empty function in BaseDemo
    protected override void GenerateGrid()
    {
        // Get Dimensions from the Parent class
        int w = MapWidth;
        int h = MapHeight;
        int seed = CurrentSeed;

        // Get selected weight preset
        int selectedIndex = _weightPresetSelector.Selected;
        int[] tileWeights = null;
        if (selectedIndex >= 0 && selectedIndex < WeightPresets.Length)
        {
            tileWeights = WeightPresets[selectedIndex];
        }

        // Run the WFC algorithm
        _grid = WaveFunctionCollapse.GenerateGrid(w, h, seed, tileWeights);

        // Draw it
        DrawGrid(w, h);
    }

    private void DrawGrid(int width, int height)
    {
        _tileMap.Clear();

        // Calculate the size of the grid in pixels
        int tileSize = 32; 
        float gridWidthPixels = width * tileSize;
        float gridHeightPixels = height * tileSize;

        // Center the TileMap node
        _tileMap.Position = new Vector2(-gridWidthPixels / 2, -gridHeightPixels / 2);

        // Map tile IDs to atlas coordinates and set cells
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                int tileId = _grid[x, y];
                
                // Map tile ID to atlas coordinates
                int atlasX = tileId % 4;
                int atlasY = tileId / 4;
                
                // Set cell with source ID 0 and atlas coordinates
                _tileMap.SetCell(new Vector2I(x, y), 0, new Vector2I(atlasX, atlasY));
            }
        }
    }
}
