namespace travelingSalesman;

public class MultiLevelSearcher(IReductionStrategy reductionStrategy, IRecoveryStrategy recoveryStrategy) : ISearcher
{
    public List<IPoint> Search()
    {
        MathPoints.Reset();
        var result = reductionStrategy.GetPoints();
        if (result.Count < 2) throw new ArgumentException("Count points too small");
        result = new BruteForce(result).Search();
        while (result.First().ToCluster() != null)
        {
            result = recoveryStrategy.GetPoints(result.ToClusters());
        }
        return result;

    }
    
}
