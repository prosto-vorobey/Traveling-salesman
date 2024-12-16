using travelingSalesman.points;

namespace  travelingSalesman.searchers.multiLevel.reduction.strategies;

public interface IReductionStrategy
{
    List<IPoint> GetPoints();

}