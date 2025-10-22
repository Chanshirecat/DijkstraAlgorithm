using System;
using System.Collections.Generic;
using System.IO;

namespace Diijkstra
{
    class Program
    {
        private static void Main(string[] args)
        {
            // Read input from file
            string[] inputLines = File.ReadAllLines("input.txt");
            Console.WriteLine(inputLines);

            // Create graph
            Graph graph = new Graph();


            // Parse input and add nodes/edges to graph
            for (int i = 0; i < inputLines.Length; i ++) // line is the nodes information that includes the edges
            {
                string[] nodeInfo = inputLines[i].Split(",");
                string nodeName = nodeInfo[0];

                graph.AddNode(new Node(i, nodeName));
            }


            for(int i = 0; i < graph.GetNodes().Count; i ++){ // Adds edges info
                List<Edge> edges = new List<Edge>();
                string[] receivedInfo = inputLines[i].Split(",");
                
                for(int j = 1; j < receivedInfo.Length; j ++){ // Everything after the name are the edges
                    string[] edgesInfo = receivedInfo[j].Split(" ");
                    graph.AddEdge(graph.GetNode(i), graph.GetNode(edgesInfo[0]), float.Parse(edgesInfo[1]));
                    edges.Add(new Edge(graph.GetNode(edgesInfo[0]), float.Parse(edgesInfo[1])));
                }
                graph.GetNode(i).AddEdges(edges);
            }

               // Get start node
            // string startCity = args[0];
            string startCity = "Vienna";
            Node startNode = graph.GetNodes().Find(n => n.CityName == startCity);
            if (startNode == null)
            {
                Console.WriteLine($"No city named {startCity} found in graph.");
                return;
            }

            // Performs Diijkstra algorithm
            DiijkstraAlgorithm diijkstra = new DiijkstraAlgorithm(graph);
            Dictionary<Node, List<Node>> shortestPaths = diijkstra.FindShortestPaths(startNode);

            string output = "";
            // Prints shortest paths
            foreach (KeyValuePair<Node, List<Node>> kvp in shortestPaths)
            {
                output = output + $" {kvp.Key.CityName} Distance = {kvp.Key.Distance}\n";
            }
            Console.WriteLine($"{output}");
            StreamWriter writer = new StreamWriter("output.txt");
            writer.WriteLine(output);
            writer.Close();
        }
    }
}