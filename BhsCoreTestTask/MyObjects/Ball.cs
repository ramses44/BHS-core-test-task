namespace BhsCoreTestTask.MyObjects;

using VectorOnSurface = PointOnSurface;

/// \brief Ball object defined by position, radius, and velocity on a 2D surface
public class Ball : SceneObjectOnSurface {
    public double Radius { get; init; }
    public VectorOnSurface Velocity { get; set; }
    
    /// \brief Constructs a Ball with specified position, radius, and optional velocity.
    /// \param position Initial position of the ball on the surface.
    /// \param radius Radius of the ball.
    /// \param velocity Initial velocity vector of the ball on the surface (default is zero vector).
    public Ball(PointOnSurface position, double radius, VectorOnSurface velocity = default) : base(position) {
        Radius = radius;
        Velocity = velocity;
    }

}