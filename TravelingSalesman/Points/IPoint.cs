namespace travelingSalesman.points;

public interface IPoint
{
    double X {get;}
    double Y {get;}

    Cluster? ToCluster();

}
