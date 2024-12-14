namespace travelingSalesman;

public class MultiLevelSearcher(IReductionStrategy reductionStrategy)
{
    public void Search()
    {
        var points = reductionStrategy.GetPoints();
        
    }
    
}