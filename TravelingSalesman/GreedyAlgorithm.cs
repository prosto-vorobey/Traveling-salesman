namespace travelingSalesman;

public class GreedyAlgorithm(List<IPoint> points, IPoint startPoint, IPoint endPoint) : ISearcher
{
    private readonly List<IPoint> _points = [..points]; //TODO: посмотреть, не будет ли проблем без клонирования
    private readonly List<IPoint> _pointWay = [startPoint];
    
    public List<IPoint> Search()
    {
        if (_pointWay.Count > 1)
        {
            while (_points.Count > 0)
            {
                _pointWay.Add(GetNearestPoint());
            }
            _pointWay.Add(endPoint);
            
        }
        return _pointWay;
        
    }

    private IPoint GetNearestPoint()
    {
        var result = _points.MinBy(point => MathPoints.GetDistance(_pointWay.Last(), point));
        _points.Remove(result);
        return result;

    }

}