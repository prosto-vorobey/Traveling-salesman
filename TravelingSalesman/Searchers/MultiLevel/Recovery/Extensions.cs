using travelingSalesman.points;

namespace travelingSalesman.searchers.multiLevel.recovery;

public static class Extensions
{
    public static Cluster[] ToClusters(this List<IPoint> points) => [.. points.Select(point => point.ToCluster())];
    
    public static Dictionary<Cluster, (IPoint, IPoint)> ToControlPointsDictionary(this Cluster[] clusters)
    {
        Dictionary<Cluster, (IPoint, IPoint)> result = [];
        foreach (var cluster in clusters)
        {
            result.Add(cluster, new());   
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
    
}