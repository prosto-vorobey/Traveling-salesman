using travelingSalesman.points;

namespace travelingSalesman.searchers.multiLevel.reduction;

public static class Extensions
{
    public static (IPoint, IPoint) MaxDistancedPoints(this IPoint[] points)
    {
        (IPoint, IPoint) result = new();
        var maxDistance = 0.0f;
        foreach (var point1 in points)
        {
            foreach (var point2 in points)
            {
                if (point1 == point2) continue;
                if (MathPoints.GetDistance(point1, point2) < maxDistance) continue;
                result = (point1, point2);
                maxDistance = MathPoints.GetDistance(point1, point2);
            }
        }
        return result;
        
    }
    
    public static IPoint MaxDistancedPoint(this List<IPoint> points, List<IPoint> currentPoints)
        => points.MaxBy(point => currentPoints.Sum(currentPoint => MathPoints.GetDistance(point, currentPoint)));

}