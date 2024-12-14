namespace travelingSalesman;

public interface IChoiceClusterStrategy
{
    Cluster Choice(IPoint point, Cluster[] clusters);

}