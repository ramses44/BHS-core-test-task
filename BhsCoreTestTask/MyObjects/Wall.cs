namespace BhsCoreTestTask.MyObjects;

/// \brief Wall object defined by start and end positions on a 2D surface
public class Wall : SceneObjectOnSurface {
    public PointOnSurface EndPosition;
    
    /// \brief Constructs a Wall with specified start and end positions.
    /// \param startPosition The starting position of the wall on the surface.
    /// \param endPosition The ending position of the wall on the surface.
    public Wall(PointOnSurface startPosition, PointOnSurface endPosition) : base(startPosition) =>
        EndPosition = endPosition;
}