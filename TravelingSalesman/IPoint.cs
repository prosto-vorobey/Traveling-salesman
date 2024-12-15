namespace travelingSalesman;

public interface IPoint
{
    float X {get;}
    float Y {get;}

    Cluster? ToCluster();

}
