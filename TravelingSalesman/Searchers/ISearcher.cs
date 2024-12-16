global using travelingSalesman.points;

namespace travelingSalesman.searchers;

public interface ISearcher
{
    List<IPoint> Search();

}
