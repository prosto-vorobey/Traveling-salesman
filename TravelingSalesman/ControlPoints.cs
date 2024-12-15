namespace travelingSalesman;

public partial class BetweenClustersPriorityRecovery
{
    private class ControlPoints(Cluster[] clusters)
    {
        private readonly Dictionary<Cluster, (IPoint StartPoint, IPoint EndPoint)> _controlPoints
            = clusters.ToControlPointsDictionary();

        public void Search()
        {
            AddControlPoints(clusters.Last(), clusters.First());
            for (var i = 0; i < clusters.Length - 1; i++)
            {
                AddControlPoints(clusters[i], clusters[i + 1]);
            }
        }

        public List<IPoint> GetWayIntoCluster(Cluster cluster)
            => new GreedyAlgorithm(GetPointsWithoutControl(cluster), GetStartPoint(cluster), GetEndPoint(cluster)).Search(); //TODO: Добавить проверки

        private void AddControlPoints(Cluster lastCluster, Cluster currentCluster) //TODO: Добавить проверки
        {
            IPoint? endPoint1 = null, startPoint2 = null;
            var minDistance = float.MaxValue;
            foreach (var point1 in lastCluster.Points)
            {
                foreach (var point2 in currentCluster.Points)
                {
                    if (MathPoints.GetDistance(point1, point2) > minDistance) continue;
                    minDistance = MathPoints.GetDistance(point1, point2);
                    (endPoint1, startPoint2) = (point1, point2);
                }
            }

            _controlPoints[lastCluster] = new(_controlPoints[lastCluster].StartPoint, endPoint1);
            _controlPoints[currentCluster] = new(startPoint2, _controlPoints[lastCluster].EndPoint);
        }

        private List<IPoint> GetPointsWithoutControl(Cluster cluster)
            => [.. cluster.Points.Where(point => point != GetStartPoint(cluster) && point != GetEndPoint(cluster))];
        
        private IPoint GetStartPoint(Cluster cluster) => _controlPoints[cluster].StartPoint;
        
        private IPoint GetEndPoint(Cluster cluster) => _controlPoints[cluster].EndPoint;
        
    }
    
}