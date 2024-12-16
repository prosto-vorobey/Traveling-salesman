using travelingSalesman.points;

namespace travelingSalesman;

public static class MathPoints
{
    private static readonly Dictionary<(IPoint, IPoint), float> _distances = [];

    public static float GetDistance(IPoint point1, IPoint point2)
    {
        if (!_distances.ContainsKey((point1, point2)))
        {
            var distance = (float)Math.Sqrt(Math.Pow(point1.X - point2.X, 2) + Math.Pow(point1.Y - point2.Y, 2));
            _distances.Add((point1, point2), distance);
            _distances.Add((point2, point1), distance);
        }
        return _distances[(point1, point2)];

    }

    public static void Reset() => _distances.Clear();

}