namespace travelingSalesman;

public class ScaleClustering(int scale) : IClusteringStrategy
{
    private int _countClusters = 0;

    private int CountClusters
    {
        get
        {
            if (_countClusters == 0) _countClusters = Data.Instance.Points.Count / scale;
            return _countClusters;
        }
        
    }
    
    public Cluster[] GetClusters()
    {
        var result = new ClusteringSplitter(CountClusters).Split();
        
        return result;
    }
    
}