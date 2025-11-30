using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Threading;
using BhsCoreTestTask.MyObjects;
using BhsCoreTestTask.LeoEcsIntegration;

namespace BhsCoreTestTask;

/// \brief Main application window for the ECS simulation.
/// \details Hosts the Avalonia UI and drives the ECS update loop.
public sealed partial class MainWindow : Window {
    private readonly Scene _scene;
    private readonly EcsStartup _ecs;
    private readonly Canvas _canvas;
    private readonly Ellipse _ballShape;
    private readonly DispatcherTimer _timer;

    /// \brief Constructs the main window and initializes scene, ECS and timer.
    public MainWindow() {
        // Init Avalonia window
        Width = Config.WindowWidth;
        Height = Config.WindowHeight;
        Background = new SolidColorBrush(Config.BackgroundColor);

        // Init scene and ECS
        _scene = BuildScene();
        _ecs = new EcsStartup();
        _ecs.Init(_scene);

        // Init canvas and shapes
        _canvas = new Canvas { Width = Width, Height = Height, Background = Brushes.Transparent };
        Content = new Viewbox { Stretch = Stretch.Uniform, Child = _canvas };

        foreach (var wall in _scene.Objects.OfType<Wall>())
            _canvas.Children.Add(CreateWallShape(wall));

        _ballShape = new Ellipse {
            Width = Config.BallRadius * 2, Height = Config.BallRadius * 2, Fill = new SolidColorBrush(Config.BallColor)
        };
        _canvas.Children.Add(_ballShape);
        UpdateBallVisual();

        // Init and start timer
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(Config.TimerIntervalMs) };
        _timer.Tick += (_, _) => {
            _ecs.UpdateLoop();
            UpdateBallVisual();
        };
        _timer.Start();
    }

    /// \brief Builds the initial scene (walls and ball) from configuration.
    /// \return Constructed scene object.
    private Scene BuildScene() {
        // Add walls and ball to the scene from the configuration
        var scene = new Scene();

        foreach (var wall in Config.WallPositions) {
            scene.Objects.Add(new Wall(new PointOnSurface { X = wall[0][0], Y = wall[0][1] },
                new PointOnSurface { X = wall[1][0], Y = wall[1][1] }));
        }

        scene.Objects.Add(new Ball(new PointOnSurface { X = Config.StartBallPositionX, Y = Config.StartBallPositionY },
            Config.BallRadius, new PointOnSurface { X = Config.StartBallVelocityX, Y = Config.StartBallVelocityY }));

        return scene;
    }
    
    /// \brief Creates a visual shape for a wall.
    /// \param wall Wall object to create shape for.
    /// \return Shape representing the wall.
    private static Shape CreateWallShape(Wall wall) => new Line {
        StartPoint = new Point(wall.Position.X, wall.Position.Y),
        EndPoint = new Point(wall.EndPosition.X, wall.EndPosition.Y),
        Stroke = new SolidColorBrush(Config.WallColor),
        StrokeThickness = 1
    };
    
    /// \brief Updates the ball shape to match the current scene state.
    private void UpdateBallVisual() {
        // Get ball from the scene and update its shape
        var ball = _scene.Objects.OfType<Ball>().FirstOrDefault();
        if (ball is null) return;

        Canvas.SetLeft(_ballShape, ball.Position.X - ball.Radius);
        Canvas.SetTop(_ballShape, ball.Position.Y - ball.Radius);
        _ballShape.Width = ball.Radius * 2;
        _ballShape.Height = ball.Radius * 2;
    }
    
    /// \brief Stops the timer and destroys the ECS on window close.
    /// \param e Close event arguments.
    protected override void OnClosed(EventArgs e) {
        // Stop simulation timer and destroy ECS
        _timer.Stop();
        _ecs.Destroy();

        base.OnClosed(e);
    }
}