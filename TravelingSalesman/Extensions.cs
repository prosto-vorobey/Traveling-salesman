namespace travelingSalesman;

public static class Extensions
{
    public static List<IPoint> WithOut(this IReadOnlyList<IPoint> points, params IPoint[] withoutPoints)
        => [.. points.Where(point => !withoutPoints.Contains(point))];
    
    public static List<IPoint> Swap(this List<IPoint> points, int index1, int index2)
    {
        (points[index1], points[index2]) = (points[index2], points[index1]);
        return points;

    }
    
    public static float GetLengthWay(this List<IPoint> points)
    {
        var result = MathPoints.GetDistance(points.Last(), points.First());
        for (var i = 0; i < points.Count - 1; i++)
        {
            result += MathPoints.GetDistance(points[i], points[i + 1]);
        }
        return result;

    }
    
}