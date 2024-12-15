namespace travelingSalesman;

public interface IRecoveryStrategy
{
    List<IPoint> GetPoints(Cluster[] clusters);

}