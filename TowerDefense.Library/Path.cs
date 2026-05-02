using System.Collections.Generic;
using System.Drawing;

namespace TowerDefense.Library
{
    public class Path
    {
        public List<PointF> Waypoints { get; private set; }
        public Path()
        {
            Waypoints = new List<PointF>();
        }
        public void AddPoint(float x, float y)
        {
            Waypoints.Add(new PointF(x, y));
        }
    }
}