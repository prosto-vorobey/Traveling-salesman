namespace travelingSalesman;

public static class MathPoints
{
    public static float GetDistance(IPoint point1, IPoint point2) 
        => (float)Math.Sqrt(Math.Pow(point1.X - point2.X, 2) + Math.Pow(point1.Y - point2.Y, 2));
    
}