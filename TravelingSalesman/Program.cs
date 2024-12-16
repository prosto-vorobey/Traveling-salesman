using travelingSalesman.dataReader;
using travelingSalesman.searchers.multiLevel;
using travelingSalesman.searchers.multiLevel.recovery.strategies;
using travelingSalesman.searchers.multiLevel.reduction.strategies;
using travelingSalesman.searchers.multiLevel.reduction.strategies.choiceCluster;

namespace travelingSalesman;

public class Program
{
    public static void Main()
    {
        var points = new DataReader(@"D:\Медиа\Универ\Задания\Магистратура 2024-2025\Спец. семинар\Задания\TravelingSalesman\TravelingSalesman\bin\Debug\net9.0\1. dj38.tsp").GetPoints();
        var searcher = new MultiLevelSearcher(new ScaleReduction(points, 16, new StaticChoicer()),
            new BetweenClustersPriorityRecovery());
        Console.WriteLine(searcher.Search().GetLengthWay());

    }

}