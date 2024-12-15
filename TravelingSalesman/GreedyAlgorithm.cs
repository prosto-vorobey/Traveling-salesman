namespace travelingSalesman;

public class GreedyAlgorithm(IPoint[] points, IPoint startPoint, IPoint endPoint)
{
    private readonly List<IPoint> _points = [.. points.Where(point => point != startPoint && point != endPoint)];
    private readonly List<IPoint> _pointWay = [startPoint];
    
    public List<IPoint> GetWay()
    {
        while (_points.Count > 0)
        {
            _pointWay.Add(GetNearestPoint());
        }
        _pointWay.Add(endPoint);
        return _pointWay;
        
    }

    private IPoint GetNearestPoint()
    {
        var result = _points.MinBy(point => MathPoints.GetDistance(_pointWay.Last(), point));
        _points.Remove(result);
        return result;

    }

}