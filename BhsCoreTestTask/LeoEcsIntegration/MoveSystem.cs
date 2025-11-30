using System;
using System.Linq;
using Leopotam.EcsLite;
using BhsCoreTestTask.MyObjects;
using BhsCoreTestTask.Helpers;

namespace BhsCoreTestTask.LeoEcsIntegration;

/// \brief Ecs component for wall
struct WallComponent {
    public double X0;
    public double Y0;
    public double X1;
    public double Y1;
}

/// \brief Ecs component for ball
struct BallComponent {
    public double X;
    public double Y;
    public double VX;
    public double VY;
    public double R;
}

/// \brief System to move balls and handle wall collisions
class MoveSystem : IEcsInitSystem, IEcsRunSystem {
    private readonly double kCalcPrecision = Config.Precision;

    private EcsFilter _wallFilter;
    private EcsFilter _ballFilter;
    private EcsPool<WallComponent> _wallsPool;
    private EcsPool<BallComponent> _ballsPool;

    /// \brief Initializes the movements system
    /// \param systems The ECS systems context
    public void Init(IEcsSystems systems) {
        // Get world and cache filters and pools
        var world = systems.GetWorld();

        _wallFilter = world.Filter<WallComponent>().End();
        _ballFilter = world.Filter<BallComponent>().End();

        _wallsPool = world.GetPool<WallComponent>();
        _ballsPool = world.GetPool<BallComponent>();
    }

    /// \brief Runs the system to move balls and handle collisions
    /// \param systems The ECS systems context
    public void Run(IEcsSystems systems) {
        var scene = systems.GetShared<Scene>();

        // Move each ball and update its position and velocity in the scene
        foreach (var entity in _ballFilter) {
            MoveBall(entity);

            ref var ballComponent = ref _ballsPool.Get(entity);

            // Now we have only one ball, so we can get the single one from the scene;
            // Scene with multiple movable objects requires more complex entity matching logic
            var ball = scene.Objects.OfType<Ball>().First();
            ball.Position = new PointOnSurface { X = ballComponent.X, Y = ballComponent.Y };
            ball.Velocity = new PointOnSurface { X = ballComponent.VX, Y = ballComponent.VY };
        }
    }

    /// \brief Moves ball, handling wall collisions
    /// \param ballEntity Entity index of the ball to move
    private void MoveBall(int ballEntity) {
        ref var ballComponent = ref _ballsPool.Get(ballEntity);

        // Build the ball's proposed route
        var routeSegment = new Segment(new Point(ballComponent.X, ballComponent.Y),
            new Point(ballComponent.X + ballComponent.VX, ballComponent.Y + ballComponent.VY));

        // Object to store the nearest obstruction found
        Segment? obstruction = null;

        // Check for collisions with each wall
        foreach (var wallEntity in _wallFilter) {
            ref var wallComponent = ref _wallsPool.Get(wallEntity);

            var wallSegment = new Segment(new Point(wallComponent.X0, wallComponent.Y0),
                new Point(wallComponent.X1, wallComponent.Y1));

            // If collision detected, perform binary search to find ball's last valid position
            if (Geometry.DistanceBetweenSegments(routeSegment, wallSegment) <= ballComponent.R) {
                var l = routeSegment.A;
                var r = routeSegment.B;

                while (r.X - l.X > kCalcPrecision || r.Y - l.Y > kCalcPrecision) {
                    routeSegment.B = (l + r) * 0.5;

                    if (Geometry.DistanceBetweenSegments(routeSegment, wallSegment) <= ballComponent.R) {
                        r = routeSegment.B;
                    } else {
                        l = routeSegment.B;
                    }
                }

                // Update proposed route and store obstruction
                routeSegment.B = l;
                obstruction = wallSegment;
            }
        }

        // Update ball position to the last valid point
        (ballComponent.X, ballComponent.Y) = (routeSegment.B.X, routeSegment.B.Y);
        
        // If the obstruction stopped the ball, reflect its velocity
        if (obstruction is Segment obstruction_) {
            var velocityVector = new Point(ballComponent.VX, ballComponent.VY);

            var d = obstruction_.B - obstruction_.A;
            var n = new Point(-d.Y, d.X);
            n *= 1 / Math.Sqrt(n.X * n.X + n.Y * n.Y);

            velocityVector += -n * (velocityVector.X * n.X + velocityVector.Y * n.Y) * 2;
            (ballComponent.VX, ballComponent.VY) = (velocityVector.X, velocityVector.Y);
        }
    }
}