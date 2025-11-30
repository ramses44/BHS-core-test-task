using Avalonia.Media;

namespace BhsCoreTestTask;

/// \brief Configuration settings for the ECS simulation and visualization.
public static class Config {
    // Constants
    public const double Precision = 10e-5;

    // Simulation settings
    public const double TimerIntervalMs = 16;

    // Visualization settings
    public const int WindowWidth = 600;
    public const int WindowHeight = 600;
    public static readonly Color BackgroundColor = Colors.Black;
    public static readonly Color WallColor = Colors.White;
    public static readonly Color BallColor = Colors.Orange;

    // Initial object settings (ball)
    public const double BallRadius = 10;
    public const double StartBallPositionX = 200;
    public const double StartBallPositionY = 200;
    public const double StartBallVelocityX = 10;
    public const double StartBallVelocityY = 3;

    // Initial object settings (walls)
    public static readonly double[][][] WallPositions = [
        [[100, 200], [400, 100]],
        [[400, 100], [500, 400]],
        [[500, 400], [200, 500]],
        [[200, 500], [100, 200]]
    ];
}