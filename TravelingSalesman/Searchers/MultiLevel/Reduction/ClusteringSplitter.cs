using travelingSalesman.points;

namespace travelingSalesman.searchers.multiLevel.reduction;

public class ClusteringSplitter(IPoint[] points, int count)
{
    private readonly List<IPoint> _startPoints = [];
    
    public Cluster[] Split()
    {
        if (_startPoints.Count == 0)
        {
            FillStartIndexes();
            while (_startPoints.Count < count)
            {
                AddNewStartPointIndex();
            }
        }
        return [.. _startPoints.Select(point => new Cluster(point))];
        
    }

    private void FillStartIndexes()
    {
        var result = points.MaxDistancedPoints();
        _startPoints.Add(result.Item1);
        _startPoints.Add(result.Item2);
        
    }
    
    private void AddNewStartPointIndex() 
        => _startPoints.Add(points.WithOut([.. _startPoints]).MaxDistancedPoint(_startPoints));
    
}