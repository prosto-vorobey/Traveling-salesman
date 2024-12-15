namespace travelingSalesman;

public class BruteForce(List<IPoint> initPoints) : ISearcher
{
    private readonly List<IPoint> _bestWay = [..initPoints];
    private float _bestLengthWay = initPoints.GetLengthWay();
    
    public List<IPoint> Search()
    {
        RecursivelySearch(_bestWay, 0);
        return _bestWay;

    }

    private void RecursivelySearch(List<IPoint> points, int startIndex) //TODO: Поправить логику алгоритма. Считает неправильно
    {
        for (var i = startIndex; i < points.Count - 1; i++)
        {
            for (var j = i + 1; j < points.Count; j++)
            {
                CheckNewWay(points, startIndex, j);
            }
        }
        
    }

    private void CheckNewWay(List<IPoint> points, int currentIndex, int swapIndex)
    {
        var way = points.Swap(currentIndex, swapIndex);
        UpdateBestWay(way);
        RecursivelySearch(way, currentIndex + 1);

    }

    private void UpdateBestWay(List<IPoint> way)
    {
        if (_bestLengthWay < way.GetLengthWay()) return;
        _bestWay.Clear();
        _bestWay.AddRange(way);
        _bestLengthWay = _bestWay.GetLengthWay();

    }
    
}