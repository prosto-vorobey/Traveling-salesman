namespace travelingSalesman;

public class StaticChoicer : IChoiceClusterStrategy
{
    public Cluster Choice(IPoint point, Cluster[] clusters) => clusters.MinBy(cluster => point.DistanceTo(cluster.InitPoint));
    
}