namespace Diijkstra
{
    class DiijkstraAlgorithm
    {
        private Graph graph;

        public DiijkstraAlgorithm(Graph graph)
        {
            this.graph = graph;
        }

        public Dictionary<Node, List<Node>> FindShortestPaths(Node source)
        {
            // Initialises the distances to all nodes to infinity, except for the source node, which is 0
            Dictionary<Node, float> distances = new Dictionary<Node, float>();
            foreach (Node n in graph.GetNodes())
            {
                distances[n] = float.PositiveInfinity;
                graph.ChangeNodeDistance(n.CityName, distances[n]);
            }
            distances[source] = 0;
            // Node lookedNode = distances.FirstOrDefault(x => x.Key.CityName == n.CityName).Key;
            graph.ChangeNodeDistance(source.CityName, distances[source]);


            // Initialises the list of visited and unvisited nodes
            List<Node> visitedNodes = new List<Node>();
            List<Node> unvisitedNodes = new List<Node>(graph.GetNodes());

            // Dictionary to store the shortest path from the source to each node
            Dictionary<Node, List<Node>> shortestPaths = new Dictionary<Node, List<Node>>();

            // Loops until all nodes have been visited
            while (unvisitedNodes.Count > 0)
            {

                // Gets the node with the smallest distance from the start node
                Node currentNode = GetNodeWithSmallestDistance(unvisitedNodes, distances);

                // Removes the current node from the unvisited list and adds it to the visited list
                unvisitedNodes.Remove(currentNode);
                visitedNodes.Add(currentNode);

                // Calculates the tentative distances to the adjacent nodes

                List<Edge> theseEdges = graph.GetEdges(currentNode);
                for(int i = 0; i < theseEdges.Count; i ++)
                {
                    Node adjacentNode = theseEdges[i].TargetNode;
                    float distanceToAdjacentNode = distances[currentNode] + theseEdges[i].Distance;

                    // Updates the distance if it's smaller than the current distance
                    if (distanceToAdjacentNode < distances[adjacentNode])
                    {
                        distances[adjacentNode] = distanceToAdjacentNode;
                        graph.ChangeNodeDistance(adjacentNode.CityName, distances[adjacentNode]);
                        adjacentNode.PreviousNode = currentNode;
                    }
                }

                // Builds the shortest path for the current node
                List<Node> shortestPath = new List<Node>();
                Node previousNode = currentNode;
                while (previousNode != null)
                {
                    shortestPath.Add(previousNode);
                    previousNode = previousNode.PreviousNode;
                }
                shortestPath.Reverse();

                // Adds the shortest path to the dictionary
                shortestPaths[currentNode] = shortestPath;
            }

            // Returns the dictionary of shortest paths
            return shortestPaths;
        }

        // Gets the node with the smallest distance from a list of nodes
        private Node GetNodeWithSmallestDistance(List<Node> nodes, Dictionary<Node, float> distances)
        {
            Node smallestNode = nodes[0];
            foreach (Node n in nodes)
            {
                if (distances[n] < distances[smallestNode])
                {
                    smallestNode = n;
                }
            }
            return smallestNode;
        }
    }
}