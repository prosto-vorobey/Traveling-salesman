using System.Globalization;

namespace travelingSalesman;

public class DataRider(string path)
{
    public IPoint[] GetPoints() => [.. File.ReadAllLines(path).Select(line => GetPoint(line.Split(' ')))];

    private static Point GetPoint(string[] data) 
        => new Point(double.Parse(data[1], CultureInfo.InvariantCulture), double.Parse(data[2], CultureInfo.InvariantCulture));

}