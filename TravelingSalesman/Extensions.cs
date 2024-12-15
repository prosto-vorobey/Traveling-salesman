namespace travelingSalesman;

public static class Extensions
{
    public static float[,] GetDistances(this IPoint[] points)
    {
        var result = new float[points.Length,points.Length];
        for (var i = 0; i < points.Length; i++)
        {
            for (var j = 0; j < points.Length; i++)
            {
                result[i, j] = MathPoints.GetDistance(points[i], points[j]);
            }
        }
        return result;

    }
    
    public static (int, int) MaxDistancedPointsIndexes(this float[,] distances) //TODO: Заменить на взаимодействие с MathPoints
    {
        (int, int) result = new();
        var maxDistance = 0.0f;
        for (var i = 0; i < distances.GetLength(0); i++)
        {
            for (var j = 0; j < distances.GetLength(1); j++)
            {
                if (distances[i, j] < maxDistance) continue;
                result = (i, j);
                maxDistance = distances[i, j];
            }
        }
        return result;
        
    }

    public static int MaxDistancedPointIndex(this float[,] distances, List<int> indexes) //TODO: Заменить на взаимодействие с MathPoints
    {
        var result = 0;
        var maxDistance = 0.0f;
        for (var i = 0; i < distances.GetLength(0); i++)
        {
            var sum = indexes.Sum(index => distances[i, index]);
            if (sum < maxDistance || indexes.Contains(i)) continue;
            result = i;
            maxDistance = sum;
        }
        return result;
        
    }

    public static Dictionary<Cluster, (IPoint, IPoint)> ToControlPointsDictionary(this Cluster[] clusters)
    {
        Dictionary<Cluster, (IPoint, IPoint)> result = [];
        foreach (var cluster in clusters)
        {
            result.Add(cluster, new());   
        }
        return result;
        
    }

    public static Cluster[] ToClusters(this List<IPoint> points) => [.. points.Select(point => point.ToCluster())];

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
    
    public static (IPoint?, IPoint?) SelectNearestPoints(this List<IPoint> points1, List<IPoint> points2)
    {
        (IPoint?, IPoint?) result = new();
        var minDistance = float.MaxValue;
        foreach (var point1 in points1)
        {
            foreach (var point2 in points2)
            {
                if (MathPoints.GetDistance(point1, point2) > minDistance) continue;
                minDistance = MathPoints.GetDistance(point1, point2);
                result = (point1, point2);
            }
        }
        return result;

    }

    public static List<IPoint> WithOut(this IReadOnlyList<IPoint> points, params IPoint[] withoutPoints)
        => [.. points.Where(point => !withoutPoints.Contains(point))];

}