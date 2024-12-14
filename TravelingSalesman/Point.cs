namespace travelingSalesman;

public record Point(float X, float Y) : IPoint
{
    public float DistanceTo(IPoint point) => (float)Math.Sqrt(Math.Pow(X - point.X, 2) + Math.Pow(Y - point.Y, 2));

}
