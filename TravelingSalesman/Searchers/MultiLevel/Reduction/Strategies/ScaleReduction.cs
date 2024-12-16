using travelingSalesman.points;
using travelingSalesman.searchers.multiLevel.reduction.strategies.choiceCluster;

namespace travelingSalesman.searchers.multiLevel.reduction.strategies;

public class ScaleReduction(IPoint[] points, int scale, IChoiceClusterStrategy choiceClusterStrategy) : IReductionStrategy
{
    private readonly List<IPoint> _points = [..points];

    private int CountClusters => _points.Count / scale;
    
    public List<IPoint> GetPoints()
    {
        while(_points.Count > 8)
        {
            UpdatePoints(Clustering());
        }
        return _points;
        
    }

    private Cluster[] Clustering()
    {
        var result = new ClusteringSplitter([.._points], CountClusters).Split();
        foreach (var point in _points.WithOut([.. result.Select(cluster => cluster.InitPoint)]))
        {
            choiceClusterStrategy.Choice(point, result).AddPoint(point);
        }
        return result;

    }

    private void UpdatePoints(Cluster[] clusters)
    {
        _points.Clear();
        _points.AddRange(clusters);
        
    }

}