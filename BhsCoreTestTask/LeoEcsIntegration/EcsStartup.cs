using Leopotam.EcsLite;
using BhsCoreTestTask.MyObjects;

namespace BhsCoreTestTask.LeoEcsIntegration;

/// \brief Integration of LeoECS with MyObjects; initialization of world and systems
class EcsStartup {
    private EcsWorld _world;
    private IEcsSystems _systems;

    /// \brief Initializes ECS world and systems based on the given scene
    /// \param scene The scene to initialize from
    public void Init(Scene scene) {
        // Init ECS world
        _world = new EcsWorld();

        // Create entities and add components based on scene objects
        var wallPool = _world.GetPool<WallComponent>();
        var ballPool = _world.GetPool<BallComponent>();

        foreach (var obj in scene.Objects) {
            var entity = _world.NewEntity();

            if (obj is Wall wall) {
                ref var component = ref wallPool.Add(entity);

                component.X0 = wall.Position.X;
                component.Y0 = wall.Position.Y;
                component.X1 = wall.EndPosition.X;
                component.Y1 = wall.EndPosition.Y;
            } else if (obj is Ball ball) {
                ref var component = ref ballPool.Add(entity);

                component.X = ball.Position.X;
                component.Y = ball.Position.Y;
                component.VX = ball.Velocity.X;
                component.VY = ball.Velocity.Y;
                component.R = ball.Radius;
            }
        }

        // Init ECS systems
        _systems = new EcsSystems(_world, scene);
        _systems
            .Add(new MoveSystem())
            .Init();
    }

    /// \brief Runs one update loop of ECS systems
    public void UpdateLoop() { 
        _systems?.Run();
    }

    /// \brief Cleans up ECS world and systems
    public void Destroy() {
        if (_systems != null) {
            _systems.Destroy();
            _systems = null;
        }

        if (_world != null) {
            _world.Destroy();
            _world = null;
        }
    }
}