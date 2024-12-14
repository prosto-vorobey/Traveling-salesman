namespace travelingSalesman;

public interface IPoint
{
    float X {get;}
    float Y {get;}

    float DistanceTo(IPoint point);

}
