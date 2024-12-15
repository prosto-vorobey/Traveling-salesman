namespace travelingSalesman;

public class BruteForce(List<IPoint> initPoints) : ISearcher
{
    private readonly List<IPoint> _bestWay = initPoints; //TODO: посмотреть, не будет ли проблем без клонирования
    private float _bestLengthWay = initPoints.GetLengthWay();
    
    public List<IPoint> Search()
    {
        RecursivelySearchBestWay(_bestWay, 0);
        return _bestWay;

    }

    private void RecursivelySearchBestWay(List<IPoint> points, int startIndex)
    {
        for (var i = startIndex; i < points.Count - 1; i++)
        {
            for (var j = i + 1; j < points.Count; j++)
            {
                CheckNewWay(points, startIndex, j);
            }
        }
        
    }

    private void CheckNewWay(List<IPoint> way, int currentIndex, int swapIndex)
    {
        way = way.Swap(currentIndex, swapIndex);
        UpdateBestWay(way);
        RecursivelySearchBestWay(way, currentIndex + 1);

    }

    private void UpdateBestWay(List<IPoint> way)
    {
        if (_bestLengthWay < way.GetLengthWay()) return;
        _bestWay.Clear();
        _bestWay.AddRange(way);
        _bestLengthWay = _bestWay.GetLengthWay();

    }
    
}