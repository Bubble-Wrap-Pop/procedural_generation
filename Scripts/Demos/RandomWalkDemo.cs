using Godot;
using System;
using System.Collections.Generic;
using Algorithms;

public partial class RandomWalkDemo : BaseDemo
{
    private TileMapLayer _tileMap;
    
    private HSlider _minStepsSlider;
    private HSlider _maxStepsSlider;
    private HSlider _stepChanceSlider;
    private HSlider _branchChanceSlider;
    
    private Label _minStepsLabel;
    private Label _maxStepsLabel;
    private Label _stepChanceLabel;
    private Label _branchChanceLabel;

    private CheckButton _allowLoopsCheck;
    private CheckButton _allowBranchesCheck;
    private CheckButton _connectBranchesCheck;

	private Dictionary<(int x, int y), int> _graph;

    public override void _Ready()
    {
        base._Ready();

        // Hide the inherited size controls
        _widthSlider.Visible = false;
        _widthLabel.Visible = false;
        _heightSlider.Visible = false;
        _heightLabel.Visible = false;

        _tileMap = GetNode<TileMapLayer>("TileMapLayer");

        string basePath = "UI/HUD/MarginContainer/PanelContainer/ControlsContainer/ScrollContainer/Hide_Box/SettingsContainer";
        
        _minStepsSlider = GetNode<HSlider>($"{basePath}/Slider_Min_Steps");
        _minStepsLabel = GetNode<Label>($"{basePath}/Label_Min_Steps");
        
        _maxStepsSlider = GetNode<HSlider>($"{basePath}/Slider_Max_Steps");
        _maxStepsLabel = GetNode<Label>($"{basePath}/Label_Max_Steps");
        
        _stepChanceSlider = GetNode<HSlider>($"{basePath}/Slider_Step_Chance");
        _stepChanceLabel = GetNode<Label>($"{basePath}/Label_Step_Chance");
        
        _branchChanceSlider = GetNode<HSlider>($"{basePath}/Slider_Branch_Chance");
        _branchChanceLabel = GetNode<Label>($"{basePath}/Label_Branch_Chance");

        _allowLoopsCheck = GetNode<CheckButton>($"{basePath}/CheckButton_Allow_Loops");
        _allowBranchesCheck = GetNode<CheckButton>($"{basePath}/CheckButton_Allow_Branches");
        _connectBranchesCheck = GetNode<CheckButton>($"{basePath}/CheckButton_Connect_Branches");

        _minStepsSlider.ValueChanged += OnMinStepsChanged;
        _maxStepsSlider.ValueChanged += OnMaxStepsChanged;
        _stepChanceSlider.ValueChanged += UpdateLabels;
        _branchChanceSlider.ValueChanged += UpdateLabels;

        UpdateLabels(0);
        GenerateGrid();
    }

    private void OnMinStepsChanged(double value)
    {
        if (_minStepsSlider.Value > _maxStepsSlider.Value)
        {
            _maxStepsSlider.Value = _minStepsSlider.Value;
        }
        UpdateLabels(0);
    }

    private void OnMaxStepsChanged(double value)
    {
        if (_maxStepsSlider.Value < _minStepsSlider.Value)
        {
            _minStepsSlider.Value = _maxStepsSlider.Value;
        }
        UpdateLabels(0);
    }

    private void UpdateLabels(double value)
    {
        _minStepsLabel.Text = $"Min Steps: {_minStepsSlider.Value}";
        _maxStepsLabel.Text = $"Max Steps: {_maxStepsSlider.Value}";
        _stepChanceLabel.Text = $"Step Chance: {_stepChanceSlider.Value:F2}";
        _branchChanceLabel.Text = $"Branch Chance: {_branchChanceSlider.Value:F2}";
    }

    protected override void GenerateGrid()
    {
        int minSteps = (int)_minStepsSlider.Value;
        int maxSteps = (int)_maxStepsSlider.Value;
        float stepChance = (float)_stepChanceSlider.Value;
        float branchChance = (float)_branchChanceSlider.Value;
        bool allowLoops = _allowLoopsCheck.ButtonPressed;
        bool allowBranches = _allowBranchesCheck.ButtonPressed;
        bool connectBranches = _connectBranchesCheck.ButtonPressed;
        int seed = CurrentSeed;

        _graph = RandomWalk.GenerateGraph(minSteps, maxSteps, stepChance, branchChance, allowLoops, allowBranches, connectBranches, seed);
        
        DrawGrid();
    }

	private void DrawGrid()
    {
        _tileMap.Clear();
        _tileMap.Position = Vector2.Zero;

        foreach (var kvp in _graph)
        {
            int x = kvp.Key.x;
            int y = kvp.Key.y;
            int mask = kvp.Value;

            int atlasX = mask % 4;
            int atlasY = mask / 4;

            _tileMap.SetCell(new Vector2I(x, y), 0, new Vector2I(atlasX, atlasY));
        }
    }
}