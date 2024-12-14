namespace travelingSalesman;

public class MultiLevelSearcher(IClusteringStrategy clusteringStrategy)
{
    private readonly IClusteringStrategy _clusteringStrategy = clusteringStrategy;
    public void Search()
    {
        
    }

    public void Clustering()
    {
        _clusteringStrategy.GetClusters();
        
    }
    
}