namespace Diijkstra
{
    class Edge
    {
        public Node TargetNode; // The target node of the edge
        public float Distance; // The distance between the source and target nodes

        // Constructor
        public Edge(Node targetNode, float distance)
        {
            TargetNode = targetNode;
            Distance = distance;
        }
    }
}
