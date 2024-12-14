namespace travelingSalesman;

public class ClusteringSplitter(int count)
{
    private readonly List<int> _clustersStartPointIndexes = [];
    
    public Cluster[] Split()
    {
        if (_clustersStartPointIndexes.Count == 0)
        {
            FillStartIndexes();
            while (_clustersStartPointIndexes.Count < count)
            {
                _clustersStartPointIndexes.Add(Data.Instance.Distances.MaxDistancedPointIndex(_clustersStartPointIndexes));
            }
        }
        return [.. _clustersStartPointIndexes.Select(index => new Cluster(Data.Instance.Points[index]))];
        
    }

    private void FillStartIndexes()
    {
        var indexes = Data.Instance.Distances.MaxDistancedPointsIndexes();
        _clustersStartPointIndexes.Add(indexes.Item1);
        _clustersStartPointIndexes.Add(indexes.Item2);
        
    }
    
}