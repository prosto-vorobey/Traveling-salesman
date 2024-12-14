namespace travelingSalesman;

public class Data
{
    private IPoint[]? _points;
    private float[,]? _distances;
    private static Data? _instance;

    private Data() {}
    
    public static Data Instance => _instance ??= new Data();
    public IReadOnlyList<IPoint> Points => _points;
    public float[,] Distances => _distances ??= _points.GetDistances();

    public void SetPoints(IPoint[] points) => _points = points;

}