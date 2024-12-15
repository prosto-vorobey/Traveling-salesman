namespace travelingSalesman;

public class MultiLevelSearcher(IReductionStrategy reductionStrategy, IRecoveryStrategy recoveryStrategy)
{
    public void Search()
    {
        var points = reductionStrategy.GetPoints();
        
    }
    
}