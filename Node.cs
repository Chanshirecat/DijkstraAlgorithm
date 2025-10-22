namespace Diijkstra{
    class Node
    {
        public int Id; // The ID of the node
        public string CityName; // The name of the city represented by the node
        public float Distance;
        public List<Edge>? AdjacentEdges; // A list of edges adjacent to the node
        
        public Node? PreviousNode; // The node visited before this node on the shortest path

        // Constructor
        public Node(int id, string cityName)
        {
            Id = id;
            CityName = cityName;
        }

        public void AddEdges(List<Edge>? adjacentEdges){
            AdjacentEdges = adjacentEdges ?? new List<Edge>();

        }
    }
}
