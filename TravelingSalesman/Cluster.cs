namespace travelingSalesman;

public class Cluster() : IPoint
{
    List<IPoint> _points = [];

    public float X {get; private set;}
    public float Y {get; private set;}

    public void AddPoint(IPoint point)
    {
        _points.Add(point);
        //TODO: Пересчитываем центр масс

    }

}