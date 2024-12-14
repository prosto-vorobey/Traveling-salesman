namespace travelingSalesman;

public class ClusteringSplitter(IPoint[] points, int count)
{
    private readonly float[,] _distances = points.GetDistances();
    private readonly List<int> _clustersStartPointIndexes = [];
    
    public Cluster[] Split()
    {
        if (_clustersStartPointIndexes.Count == 0)
        {
            FillStartIndexes();
            while (_clustersStartPointIndexes.Count < count)
            {
                AddNewStartPointIndex();
            }
        }
        return [.. _clustersStartPointIndexes.Select(index => new Cluster(points[index]))];
        
    }

    private void FillStartIndexes()
    {
        var indexes = _distances.MaxDistancedPointsIndexes();
        _clustersStartPointIndexes.Add(indexes.Item1);
        _clustersStartPointIndexes.Add(indexes.Item2);
        
    }
    
    private void AddNewStartPointIndex() => _clustersStartPointIndexes.Add(_distances.MaxDistancedPointIndex(_clustersStartPointIndexes));
    
}