namespace travelingSalesman;

public record Point(float X, float Y) : IPoint
{
    public Cluster? ToCluster() => null;

}