using Godot;
using System;

public partial class BaseDemo : Node2D
{
    protected Camera2D _camera;
    protected GameManager _gameManager;

    // Global UI
    protected HSlider _widthSlider;
    protected HSlider _heightSlider;
    protected Label _widthLabel;
    protected Label _heightLabel;
    protected SpinBox _seedInput;

    // Hide Box
    private Control _hideBox;
    private Button _hideButton;

    private Control _mainPanel;
    private Button _generateButton;

    // Helper properties for children to use
    public int MapWidth => (int)_widthSlider.Value;
    public int MapHeight => (int)_heightSlider.Value;
    public int CurrentSeed 
    {
        get 
        {
            int val = (int)_seedInput.Value;
            return val == 0 ? (int)DateTime.Now.Ticks : val;
        }
    }

    // Camera settings
    private float _zoomSpeed = 0.1f;
    private float _minZoom = 0.1f;
    private float _maxZoom = 5.0f;
    private bool _isDragging = false;

    public override void _Ready()
    {
        // 1. Get references
        _camera = GetNode<Camera2D>("Camera2D");
        _gameManager = GetNode<GameManager>("/root/GameManager");

        var basePath = "UI/HUD/MarginContainer/PanelContainer/ControlsContainer/";
        _hideBox = GetNode<Control>($"{basePath}ScrollContainer/Hide_Box");
        _hideButton = GetNode<Button>($"{basePath}Hide_Button");

        _mainPanel = GetNode<Control>("UI/HUD/MarginContainer/PanelContainer");
        
        // 2. Connect the Toggle Button
        _hideButton.Pressed += OnToggleHideBox;

        // 2. Connect UI buttons
        GetNode<Button>($"{basePath}/Back_Button").Pressed += Back;
        _generateButton = GetNode<Button>($"{basePath}ScrollContainer/Hide_Box/Generate_Button");
        _generateButton.Pressed += GenerateGrid;

        // 3. Get the Global Sliders
        _widthSlider = GetNode<HSlider>($"{basePath}ScrollContainer/Hide_Box/Slider_Width");
        _heightSlider = GetNode<HSlider>($"{basePath}ScrollContainer/Hide_Box/Slider_Height");
        _widthLabel = GetNode<Label>($"{basePath}ScrollContainer/Hide_Box/Label_Width");
        _heightLabel = GetNode<Label>($"{basePath}ScrollContainer/Hide_Box/Label_Height");
        _seedInput = GetNode<SpinBox>($"{basePath}ScrollContainer/Hide_Box/Input_Seed");

        _widthSlider.ValueChanged += UpdateLabels;
        _heightSlider.ValueChanged += UpdateLabels;

        // Initialize text
        UpdateLabels(0);
        _generateButton.GrabFocus();
    }

    private void OnToggleHideBox()
    {
        // Flip the visibility
        _hideBox.Visible = !_hideBox.Visible;

        // Update the button text
        if (_hideBox.Visible)
        {
            _hideButton.Text = "Hide Generation Options";
        }
        else
        {
            _hideButton.Text = "Show Generation Options";
        }
    }

    private void UpdateLabels(double value)
    {
        _widthLabel.Text = $"Map Width: {MapWidth}";
        _heightLabel.Text = $"Map Height: {MapHeight}";
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_mainPanel.GetGlobalRect().HasPoint(GetViewport().GetMousePosition())) return;

        if (@event is InputEventMouseButton mouseEvent)
        {
            // Pass the mouse position to the zoom function
            if (mouseEvent.ButtonIndex == MouseButton.WheelUp && mouseEvent.Pressed)
            {
                AdjustZoom(1.1f, mouseEvent.Position);
            }
            else if (mouseEvent.ButtonIndex == MouseButton.WheelDown && mouseEvent.Pressed)
            {
                AdjustZoom(0.9f, mouseEvent.Position);
            }

            if (mouseEvent.ButtonIndex == MouseButton.Left)
            {
                _isDragging = mouseEvent.Pressed;
            }
        }

        if (@event is InputEventMouseMotion motionEvent && _isDragging)
        {
            _camera.Position -= motionEvent.Relative / _camera.Zoom;
        }
    }

    private void AdjustZoom(float factor, Vector2 mousePosition)
    {
        // 1. Store the world position of the mouse BEFORE zooming
        Vector2 beforeZoomPos = GetGlobalMousePosition();

        // 2. Calculate and clamp the new zoom level
        Vector2 newZoom = _camera.Zoom * factor;
        newZoom.X = Mathf.Clamp(newZoom.X, _minZoom, _maxZoom);
        newZoom.Y = Mathf.Clamp(newZoom.Y, _minZoom, _maxZoom);
        _camera.Zoom = newZoom;

        // 3. Store the world position of the mouse AFTER zooming
        Vector2 afterZoomPos = GetGlobalMousePosition();

        // 4. Move the camera by the difference to "pin" the mouse to the world
        _camera.Position += (beforeZoomPos - afterZoomPos);
    }

    // This is virtual so children can add their own logic
    protected virtual void GenerateGrid()
    {
        GD.Print("Generate Grid in BaseDemo");
    }

    private void Back()
    {
        _gameManager.LoadScene("Menu");
    }
}