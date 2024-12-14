namespace travelingSalesman;

public class Cluster(IPoint initPoint) : IPoint
{
    private readonly List<IPoint> _points = [initPoint];

    public float X {get; private set;}
    public float Y {get; private set;}
    public IPoint InitPoint => _points.First();

    public float DistanceTo(IPoint point) => (float)Math.Sqrt(Math.Pow(X - point.X, 2) + Math.Pow(Y - point.Y, 2)); //TODO: выделить функцию вычисления расстояния в отдельный класс
    
    public void AddPoint(IPoint point)
    {
        _points.Add(point);
        //TODO: Пересчитываем центр масс

    }

}