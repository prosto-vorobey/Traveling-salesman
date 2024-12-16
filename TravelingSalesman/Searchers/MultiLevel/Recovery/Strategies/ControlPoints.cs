using travelingSalesman.points;

namespace travelingSalesman.searchers.multiLevel.recovery.strategies;

public partial class BetweenClustersPriorityRecovery
{
    private class ControlPoints(Cluster[] clusters)
    {
        private readonly Dictionary<Cluster, (IPoint StartPoint, IPoint EndPoint)> _controlPoints
            = clusters.ToControlPointsDictionary();

        public void Search()
        {
            AddToControlPoints(clusters.Last(), clusters.First());
            for (var i = 0; i < clusters.Length - 1; i++)
            {
                AddToControlPoints(clusters[i], clusters[i + 1]);
            }
        }

        public List<IPoint> GetWayIntoCluster(Cluster cluster)
        {
            if (GetPointsWithoutControl(cluster).Count != 0)
            {
                return new GreedyAlgorithm(GetPointsWithoutControl(cluster), 
                    GetStartPoint(cluster), GetEndPoint(cluster)).Search();
            }
            return GetStartPoint(cluster) == GetEndPoint(cluster)
                ? [GetStartPoint(cluster)]
                : [GetStartPoint(cluster), GetEndPoint(cluster)];
            
        }

        private void AddToControlPoints(Cluster lastCluster, Cluster currentCluster)
        {
            (IPoint? EndPoint, IPoint? StartPoint) points 
                = GetPointsWithoutControl(lastCluster).SelectNearestPoints(GetPointsWithoutControl(currentCluster));
            points.EndPoint ??= lastCluster.InitPoint;
            points.StartPoint ??= currentCluster.InitPoint;
            _controlPoints[lastCluster] 
                = new(_controlPoints[lastCluster].StartPoint, points.EndPoint);
            _controlPoints[currentCluster] 
                = new(points.StartPoint, _controlPoints[currentCluster].EndPoint);
            
        }

        private List<IPoint> GetPointsWithoutControl(Cluster cluster)
            => cluster.Points.WithOut(GetStartPoint(cluster), GetEndPoint(cluster));
        
        private IPoint GetStartPoint(Cluster cluster) => _controlPoints[cluster].StartPoint;
        
        private IPoint GetEndPoint(Cluster cluster) => _controlPoints[cluster].EndPoint;
        
    }
    
}