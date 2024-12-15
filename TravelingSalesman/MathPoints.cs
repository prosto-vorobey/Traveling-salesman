namespace travelingSalesman;

public static class MathPoints
{
    private static readonly Dictionary<(IPoint, IPoint), float> _distantions = []; //TODO: добавить обнуление

    public static float GetDistance(IPoint point1, IPoint point2)
    {
        _distantions.TryAdd((point1, point2), CalculateDistance(point1, point2)); //TODO: Проверять расстояние между точками в обратную сторону
        return _distantions[(point1, point2)];

    }

    private static float CalculateDistance(IPoint point1, IPoint point2) =>
        (float)Math.Sqrt(Math.Pow(point1.X - point2.X, 2) + Math.Pow(point1.Y - point2.Y, 2));

}