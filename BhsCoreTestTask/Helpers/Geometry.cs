using System;

namespace BhsCoreTestTask.Helpers;

/// \brief 2D point struct for geometry calculations
public struct Point { 
    public double X, Y;

    /// \brief Constructs a point with given coordinates
    /// \param x X coordinate
    /// \param y Y coordinate
    public Point(double x, double y) {
        X = x;
        Y = y;
    }

    public static Point operator -(Point p) => new Point(-p.X, -p.Y);
    public static Point operator +(Point p1, Point p2) => new Point(p1.X + p2.X, p1.Y + p2.Y);
    public static Point operator -(Point p1, Point p2) => new Point(p1.X - p2.X, p1.Y - p2.Y);
    public static Point operator *(Point p, double del) => new Point(p.X * del, p.Y * del);
}

/// \brief 2D line segment struct for geometry calculations
public struct Segment {
    public Point A, B;

    /// \brief Constructs a segment from two points
    /// \param a The starting point of the segment
    /// \param b The ending point of the segment
    public Segment(Point a, Point b) {
        A = a;
        B = b;
    }
}

/// \brief Geometry helper class for 2D calculations
public static class Geometry {
    /// \brief Calculates distance between two segments
    /// \param s1 First segment
    /// \param s2 Second segment
    /// \return Minimum distance between the two segments
    public static double DistanceBetweenSegments(Segment s1, Segment s2) {
        if (Intersects(ref s1, ref s2))
            return .0;

        var d1 = DistancePointToSegment(s1.A, ref s2);
        var d2 = DistancePointToSegment(s1.B, ref s2);
        var d3 = DistancePointToSegment(s2.A, ref s1);
        var d4 = DistancePointToSegment(s2.B, ref s1);

        return Math.Min(Math.Min(d1, d2), Math.Min(d3, d4));
    }

    /// \brief Checks if two segments intersect
    /// \param s1 First segment
    /// \param s2 Second segment
    /// \return True if segments intersect, false otherwise
    private static bool Intersects(ref Segment s1, ref Segment s2) {
        Point a = s1.A, b = s1.B, c = s2.A, d = s2.B;

        var d1 = Cross(new Point(b.X - a.X, b.Y - a.Y), new Point(c.X - a.X, c.Y - a.Y));
        var d2 = Cross(new Point(b.X - a.X, b.Y - a.Y), new Point(d.X - a.X, d.Y - a.Y));
        var d3 = Cross(new Point(d.X - c.X, d.Y - c.Y), new Point(a.X - c.X, a.Y - c.Y));
        var d4 = Cross(new Point(d.X - c.X, d.Y - c.Y), new Point(b.X - c.X, b.Y - c.Y));

        return ((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0)) &&
               ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0));
    }

    /// \brief Calculates cross product of two 2D vectors
    /// \param a First vector
    /// \param b Second vector
    /// \return Cross product value
    private static double Cross(Point a, Point b) => a.X * b.Y - a.Y * b.X; 

    /// \brief Calculates distance from point to segment
    /// \param p Point
    /// \param s Segment
    /// \return Minimum distance from point to segment
    private static double DistancePointToSegment(Point p, ref Segment s) {
        Point a = s.A, b = s.B;
        double dx = b.X - a.X, dy = b.Y - a.Y;
        double len2 = dx * dx + dy * dy;

        if (len2 == 0) {
            return Math.Sqrt((p.X - a.X) * (p.X - a.X) + (p.Y - a.Y) * (p.Y - a.Y));
        }

        var t = ((p.X - a.X) * dx + (p.Y - a.Y) * dy) / len2;
        t = Math.Max(0, Math.Min(1, t));

        var proj = new Point(a.X + t * dx, a.Y + t * dy);
        return Math.Sqrt((p.X - proj.X) * (p.X - proj.X) + (p.Y - proj.Y) * (p.Y - proj.Y));
    }
}