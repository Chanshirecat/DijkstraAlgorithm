####Dijkstra's Shortest Path Algorithm
This program uses Dijkstra's shortest path algorithm to find the shortest path from a starting node to all other nodes in a weighted graph.

###Requirements
.NET Core 3.1 or higher installed on your system

input.txt file with graph data in the following format:
Node1, Node2 distance1, Node3 distance2, ...
Node2, Node1 distance1, Node3 distance3, ...
Node3, Node1 distance2, Node2 distance3, ...


- The Distance values should be positive floating point numbers.
- The starting node should be specified in the program code by modifying the startCity variable in the Main method.

###Installation
- Navigate to the root directory of the project in your terminal/command prompt
- Run dotnet run to build and run the program
- Output will be written to the console and to a file named output.txt in the root directory

###Example Usage

Given an input file named input.txt with the following content:

Vienna, Berlin 6.3, Prague 3.7, Budapest 2.8
Berlin, Vienna 6.3, Prague 2.2, Warsaw 7.1
Prague, Vienna 3.7, Berlin 2.2, Warsaw 5.5, Budapest 4.8
Budapest, Vienna 2.8, Prague 4.8
Warsaw, Berlin 7.1, Prague 5.5

- To find the shortest path from Vienna to all other nodes, run the program with the following modifications:
string startCity = "Vienna";

- use dotnet run

Output:

 Vienna Distance = 0
 Berlin Distance = 6.3
 Prague Distance = 3.7
 Budapest Distance = 2.8
 Warsaw Distance = 8.4
 
The output will also be written to a file named output.txt in the root directory.