using System.Collections.Generic;
using Avalonia;

namespace BhsCoreTestTask.MyObjects;

/// \brief Scene containing objects on a 2D surface
public class Scene {
    public List<SceneObjectOnSurface> Objects { get; init; } = [];
}
