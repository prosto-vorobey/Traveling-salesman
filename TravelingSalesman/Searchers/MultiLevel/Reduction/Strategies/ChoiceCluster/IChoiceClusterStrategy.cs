using travelingSalesman.points;

namespace travelingSalesman.searchers.multiLevel.reduction.strategies.choiceCluster;

public interface IChoiceClusterStrategy
{
    Cluster Choice(IPoint point, Cluster[] clusters);

}