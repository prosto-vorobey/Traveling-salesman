using travelingSalesman.points;

namespace  travelingSalesman.searchers.multiLevel.reduction.strategies.choiceCluster;

public class StaticChoicer : IChoiceClusterStrategy
{
    public Cluster Choice(IPoint point, Cluster[] clusters) 
        => clusters.MinBy(cluster => MathPoints.GetDistance(point, cluster.InitPoint));
    
}