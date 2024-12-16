namespace travelingSalesman;

public record Point(double X, double Y) : IPoint
{
    public Cluster? ToCluster() => null;

}