namespace travelingSalesman.points;

public record Cluster(IPoint InitPoint) : IPoint
{
    private readonly List<IPoint> _points = [InitPoint];

    public double X { get; private set; } = InitPoint.X;
    public double Y { get; private set; } = InitPoint.Y;

    public Cluster? ToCluster() => this;

    public IReadOnlyList<IPoint> Points => _points;
    
    public void AddPoint(IPoint point)
    {
        _points.Add(point);
        UpdateCenterMass();

    }
    
    private void UpdateCenterMass()
    {
        X = _points.Sum(clusterPoint => clusterPoint.X) / _points.Count;
        Y = _points.Sum(clusterPoint => clusterPoint.Y) / _points.Count;

    }

}