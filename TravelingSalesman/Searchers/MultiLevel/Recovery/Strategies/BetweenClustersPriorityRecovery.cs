using travelingSalesman.points;

namespace travelingSalesman.searchers.multiLevel.recovery.strategies;

public partial class BetweenClustersPriorityRecovery : IRecoveryStrategy
{
    public List<IPoint> GetPoints(Cluster[] clusters)
    {
        List<IPoint> result = [];
        var controlPoints = new ControlPoints(clusters);
        controlPoints.Search();
        foreach (var cluster in clusters)
        {
            result.AddRange(controlPoints.GetWayIntoCluster(cluster));
        }
        return result;
        
    }
    
}
