namespace travelingSalesman;

public class Program
{
    public static void Main()
    {
        var points = new DataRider(@"D:\Медиа\Универ\Задания\Магистратура 2024-2025\Спец. семинар\Задания\TravelingSalesman\TravelingSalesman\bin\Debug\net9.0\1. dj38.tsp").GetPoints();
        var searcher = new MultiLevelSearcher(new ScaleReduction(points, 16, new StaticChoicer()),
            new BetweenClustersPriorityRecovery());
        Console.WriteLine(searcher.Search().GetLengthWay());

    }

}