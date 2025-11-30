namespace BhsCoreTestTask.MyObjects;

/// \brief Base class for objects on a 2D surface
public abstract class SceneObjectOnSurface {
    public PointOnSurface Position;
    
    /// \brief Constructs a SceneObjectOnSurface at the given position.
    /// \param position Position on the surface.
    protected SceneObjectOnSurface(PointOnSurface position) => Position = position;
}

/// \brief 2D point on a surface
public struct PointOnSurface {
    public double X, Y;
    
    /// \brief Constructs a PointOnSurface with given coordinates.
    /// \param x X coordinate.
    /// \param y Y coordinate.
    public PointOnSurface(double x, double y) {
        X = x;
        Y = y;
    }
}