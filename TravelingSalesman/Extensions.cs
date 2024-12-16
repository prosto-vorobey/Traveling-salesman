using travelingSalesman.points;

namespace travelingSalesman;

public static class Extensions
{
    public static List<IPoint> WithOut(this IEnumerable<IPoint> points, params IPoint[] withoutPoints)
        => [.. points.Where(point => !withoutPoints.Contains(point))];
    
    public static List<IPoint> Swap(this List<IPoint> points, int index1, int index2)
    {
        List<IPoint> result = [..points];
        (result[index1], result[index2]) = (result[index2], result[index1]);
        return result;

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