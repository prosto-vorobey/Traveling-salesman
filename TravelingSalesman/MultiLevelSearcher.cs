namespace travelingSalesman;

public class MultiLevelSearcher(IReductionStrategy reductionStrategy, IRecoveryStrategy recoveryStrategy) : ISearcher
{
    public List<IPoint> Search()
    {
        var result = reductionStrategy.GetPoints();
        result = new BruteForce(result).Search();
        while (result.First().ToCluster() != null)
        {
            result = recoveryStrategy.GetPoints(result.ToClusters());
        }
        return result;

    }
    
}
