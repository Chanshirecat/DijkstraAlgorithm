namespace Diijkstra{
    class Graph
        {
            private List<Node> nodes;
            private Dictionary<Node, List<Edge>> edges;

            // Constructor
            public Graph()
            {
                nodes = new List<Node>();
                edges = new Dictionary<Node, List<Edge>>();
            }

            // Adds a node to the graph
            public void AddNode(Node node)
            {
                nodes.Add(node);
                edges[node] = new List<Edge>();
            }

            public void ChangeNodeDistance(string name, float newDistance){
                for(int i = 0; i < nodes.Count; i ++){
                    if(nodes[i].CityName == name){
                        nodes[i].Distance = newDistance;
                    }
                }
            }

            // Adds an edge to the graph between two nodes with a given distance
            public void AddEdge(Node source, Node target, float distance)
            {
                edges[source].Add(new Edge(target, distance));
            }

            // Returns a list of all nodes in the graph
            public List<Node> GetNodes()
            {
                return nodes;
            }

            // Returns a list of all edges adjacent to a given node in the graph
            public List<Edge> GetEdges(Node node)
            {
                return node.AdjacentEdges;
            }

            public Node GetNode(string findName){
                for(int i = 0; i < nodes.Count; i ++){
                    if(nodes[i].CityName == findName){
                        return nodes[i];
                    }
                }
                return null;
            }

            public Node GetNode(int findInt){
                return nodes[findInt];
            }
        }
}