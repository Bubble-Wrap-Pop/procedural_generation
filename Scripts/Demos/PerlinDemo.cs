using Godot;
using System;
using Algorithms;

public partial class PerlinDemo : BaseDemo
{
    private TileMapLayer _tileMap;

    private HSlider _octaveSlider;
    private HSlider _deepThreshSlider;
	private HSlider _shallowThreshSlider;
	private HSlider _beachThreshSlider;
	private HSlider _grassThreshSlider;
	private HSlider _mountainThreshSlider;
    private HSlider _persistenceSlider;
    private HSlider _scaleSlider;
	private Label _octaveLabel;
    private Label _deepThreshLabel;
    private Label _shallowThreshLabel;
    private Label _beachThreshLabel;
    private Label _grassThreshLabel;
    private Label _mountainThreshLabel;
    private Label _persistenceLabel;
    private Label _scaleLabel;

    private CheckBox _fBmCheckBox;

    private VBoxContainer _thresholdBox;
    private Button _thresholdButton;
    private Label _thresholdLabel;

    private int[,] _grid;

    public override void _Ready()
    {
        // 1. Run BaseDemo's setup first (Connects Back button & Camera)
        base._Ready();

        // 2. Get our local references
        _tileMap = GetNode<TileMapLayer>("TileMapLayer");
        var basePath = "UI/HUD/MarginContainer/PanelContainer/ControlsContainer/ScrollContainer/Hide_Box/SettingsContainer";
        // Note: This path must match exactly what you built in Step 2
        _octaveSlider = GetNode<HSlider>($"{basePath}/Slider_Octaves");
        _octaveLabel = GetNode<Label>($"{basePath}/Label_Octaves");
        _deepThreshSlider = GetNode<HSlider>($"{basePath}/Threshold_Box/Slider_Deep_Thresh");
        _deepThreshLabel = GetNode<Label>($"{basePath}/Threshold_Box/Label_Deep_Thresh");
        _shallowThreshSlider = GetNode<HSlider>($"{basePath}/Threshold_Box/Slider_Shallow_Thresh");
        _shallowThreshLabel = GetNode<Label>($"{basePath}/Threshold_Box/Label_Shallow_Thresh");
        _beachThreshSlider = GetNode<HSlider>($"{basePath}/Threshold_Box/Slider_Beach_Thresh");
        _beachThreshLabel = GetNode<Label>($"{basePath}/Threshold_Box/Label_Beach_Thresh");
        _grassThreshSlider = GetNode<HSlider>($"{basePath}/Threshold_Box/Slider_Grass_Thresh");
        _grassThreshLabel = GetNode<Label>($"{basePath}/Threshold_Box/Label_Grass_Thresh");
        _mountainThreshSlider = GetNode<HSlider>($"{basePath}/Threshold_Box/Slider_Mountain_Thresh");
        _mountainThreshLabel = GetNode<Label>($"{basePath}/Threshold_Box/Label_Mountain_Thresh");
        _persistenceSlider = GetNode<HSlider>($"{basePath}/Slider_Persistence");
        _persistenceLabel = GetNode<Label>($"{basePath}/Label_Persistence");
        _scaleSlider = GetNode<HSlider>($"{basePath}/Slider_Scale");
        _scaleLabel = GetNode<Label>($"{basePath}/Label_Scale");

        _fBmCheckBox = GetNode<CheckBox>($"{basePath}/FBM_CheckBox");

        _thresholdBox = GetNode<VBoxContainer>($"{basePath}/Threshold_Box");
        _thresholdButton = GetNode<Button>($"{basePath}/Threshold_Button");
        _thresholdButton.Pressed += OnToggleThresholdBox;


        _octaveSlider.ValueChanged += UpdatePerlinLabels;
        _deepThreshSlider.ValueChanged += UpdatePerlinLabels;
        _shallowThreshSlider.ValueChanged += UpdatePerlinLabels;
        _beachThreshSlider.ValueChanged += UpdatePerlinLabels;
        _grassThreshSlider.ValueChanged += UpdatePerlinLabels;
        _mountainThreshSlider.ValueChanged += UpdatePerlinLabels;
        _persistenceSlider.ValueChanged += UpdatePerlinLabels;
        _scaleSlider.ValueChanged += UpdatePerlinLabels;

        UpdatePerlinLabels(0);
        GenerateGrid();
    }

    private void OnToggleThresholdBox()
    {
        _thresholdBox.Visible = !_thresholdBox.Visible;
        _thresholdButton.Text = $"{(_thresholdBox.Visible ? "Hide" : "Show")} Thresholds";
    }

    private void UpdatePerlinLabels(double value)
    {
        _octaveLabel.Text = $"Octave: {_octaveSlider.Value}";
        _deepThreshLabel.Text = $"Deep Threshold: {_deepThreshSlider.Value:F2}";
        _shallowThreshLabel.Text = $"Shallow Threshold: {_shallowThreshSlider.Value:F2}";
        _beachThreshLabel.Text = $"Beach Threshold: {_beachThreshSlider.Value:F2}";
        _grassThreshLabel.Text = $"Grass Threshold: {_grassThreshSlider.Value:F2}";
        _mountainThreshLabel.Text = $"Mountain Threshold: {_mountainThreshSlider.Value:F2}";
        _persistenceLabel.Text = $"Persistence: {_persistenceSlider.Value:F2}";
        _scaleLabel.Text = $"Frequency Scale: {_scaleSlider.Value:F2}";
    }

    // This overrides the empty function in BaseDemo
    protected override void GenerateGrid()
    {
        // 1. Get Dimensions from the Parent class
        int w = MapWidth;
        int h = MapHeight;
        bool fBm = _fBmCheckBox.ButtonPressed;
        int octave = (int)_octaveSlider.Value;

		float deepThreshold = (float)_deepThreshSlider.Value;
		float shallowThreshold = (float)_shallowThreshSlider.Value;
		float beachThreshold = (float)_beachThreshSlider.Value;
		float grassThreshold = (float)_grassThreshSlider.Value;
		float mountainThreshold = (float)_mountainThreshSlider.Value;
		float persistence = (float)_persistenceSlider.Value;
		float scale = (float)_scaleSlider.Value;

        int seed = CurrentSeed;

        _grid = PerlinNoise.GeneratePerlinNoiseGrid(w, h, fBm, octave, persistence, scale, deepThreshold, shallowThreshold, beachThreshold, grassThreshold, mountainThreshold, seed);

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
                if (_grid[x, y] == 0) // If it is a deep water
                {
                    _tileMap.SetCell(new Vector2I(x, y), 0, new Vector2I(5, 1));
                }
				else if (_grid[x, y] == 1) // If it is a shallow water
				{
					_tileMap.SetCell(new Vector2I(x, y), 0, new Vector2I(5, 0));
				}
				else if (_grid[x, y] == 2) // If it is a beach
				{
					_tileMap.SetCell(new Vector2I(x, y), 0, new Vector2I(3, 0));
				}
				else if (_grid[x, y] == 3) // If it is a grass
				{
					_tileMap.SetCell(new Vector2I(x, y), 0, new Vector2I(4, 0));
				}
				else if (_grid[x, y] == 4) // If it is a mountain
				{
					_tileMap.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 1));
				}
				else if (_grid[x, y] == 5) // If it is a snow
				{
					_tileMap.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 0));
				}
            }
        }
    }
}
