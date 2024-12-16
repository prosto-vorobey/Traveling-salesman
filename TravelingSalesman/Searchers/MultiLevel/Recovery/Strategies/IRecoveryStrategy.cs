using travelingSalesman.points;

namespace travelingSalesman.searchers.multiLevel.recovery.strategies;

public interface IRecoveryStrategy
{
    List<IPoint> GetPoints(Cluster[] clusters);

}