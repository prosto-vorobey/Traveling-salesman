namespace travelingSalesman;

public class ScaleClustering(IPoint[] points, int countClusters) : IClusteringStrategy
{
    private readonly IPoint[] _points = points;
    private readonly float[,] _distances = points.GetDistances();
    private readonly List<int> _clustersStartPointIndexes = [];

    public Cluster[] GetClusters()
    {
        if (_clustersStartPointIndexes.Count == 0)
        {
            FillStartIndexes();
            while (_clustersStartPointIndexes.Count < countClusters)
            {
                _clustersStartPointIndexes.Add(_distances.MaxDistancedPointIndex(_clustersStartPointIndexes));
            }
        }
        return [.. _clustersStartPointIndexes.Select(index => new Cluster(_points[index]))];
        
    }

    private void FillStartIndexes()
    {
        var indexes = _distances.MaxDistancedPointsIndexes();
        _clustersStartPointIndexes.Add(indexes.Item1);
        _clustersStartPointIndexes.Add(indexes.Item2);
        
    }
    
}