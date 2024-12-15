namespace travelingSalesman;

public class BetweenClustersPriorityRecovery : IRecoveryStrategy
{
    private readonly List<IPoint> _pointsWay = [];
    private readonly Dictionary<Cluster, (IPoint StartPoint, IPoint EndPoint)> _controlPoints = [];
    
    public List<IPoint> GetPoints(Cluster[] clusters)
    {
        Refresh(clusters);
        AddControlPoints(clusters.Last(), clusters.First());
        for (var i = 0; i < clusters.Length - 1; i++)
        {
            AddControlPoints(clusters[i], clusters[i + 1]);
        }
        foreach (var cluster in _controlPoints.Keys)
        {
            _pointsWay.AddRange(new GreedyAlgorithm([..cluster.Points], 
                _controlPoints[cluster].StartPoint, _controlPoints[cluster].EndPoint).GetWay());
        }
        return _pointsWay;

    }

    private void Refresh(Cluster[] clusters)
    {
        _pointsWay.Clear();
        foreach (var cluster in clusters)
        {
            _controlPoints.Add(cluster, new());
        }
        
    }
    
    private void AddControlPoints(Cluster lastCluster, Cluster currentCluster) //TODO: Добавить проверки
    {
        IPoint? endPoint1 = null, startPoint2 = null;
        var minDistance = float.MaxValue;
        foreach (var point1 in lastCluster.Points)
        {
            foreach (var point2 in currentCluster.Points)
            {
                if (MathPoints.GetDistance(point1, point2) > minDistance) continue;
                minDistance = MathPoints.GetDistance(point1, point2);
                (endPoint1, startPoint2) = (point1, point2);

            }
        }
        _controlPoints[lastCluster] = new (_controlPoints[lastCluster].StartPoint, endPoint1);
        _controlPoints[currentCluster] = new (startPoint2, _controlPoints[lastCluster].EndPoint);

    }
    
}