using System;
using System.Collections.Generic;
namespace diplom.Server.Algorithms.ACO
{
    public class Ant
    {
        public int Id { get; }
        public List<int> Path { get; private set; }
        public double PathLength { get; private set; }
        private HashSet<int> VisitedNodes { get; }

        public Ant(int id)
        {
            Id = id;
            Path = new List<int>();
            PathLength = 0;
            VisitedNodes = new HashSet<int>();
        }

        public void VisitNode(int node, double distance)
        {
            Path.Add(node);
            VisitedNodes.Add(node);
            PathLength += distance;
        }

        public bool HasVisited(int node)
        {
            return VisitedNodes.Contains(node);
        }

        public void Reset()
        {
            Path.Clear();
            VisitedNodes.Clear();
            PathLength = 0;
        }
    }
}
