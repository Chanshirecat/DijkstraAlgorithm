# Code Review Report
Course: C# Development SS 2023 (4 ECTS, 3 SWS)

Student ID: cc211040

BCC Group: Group B

Name: Nathalie Klinger

Your Project Topic: Dijkstra’s Algorithm

#

### A Short Summary about the Algorithm (What is the Background and the Motivation of having such an algorithm?): 
Dijkstra’s algorithm is a graph search algorithm that solves the single-source shortest path problem for a graph with positive edge weights. It maintains a list of unvisited nodes and calculates the tentative distance for each adjacent node by summing the distance from the start node to the current node and the weight of the edge connecting the current node to the adjacent node. The algorithm then selects the unvisited node that is marked with the smallest tentative distance and repeats the process until all nodes have been visited.

### Implementation Detail

#### Implementation Logic Explanation:
The implementation first initializes the distances to all nodes to infinity, except for the source node, which is 0. It then initializes the list of visited and unvisited nodes and a dictionary to store the shortest path from the source to each node. The algorithm loops until all nodes have been visited and, in each iteration, gets the node with the smallest distance from the start node. It then removes the current node from the unvisited list and adds it to the visited list. The algorithm calculates the tentative distances to the adjacent nodes, updates the distance if it's smaller than the current distance, and builds the shortest path for the current node. It then adds the shortest path to the dictionary.

#### Achievements:
1. The implementation successfully finds the shortest path between the source node and all other nodes in the graph.
2. The implementation uses a dictionary to store the shortest path from the source to each node, which makes it easy to access the path from any node to the source. I had to do a lot of research to use dictionaries because I never used them before, so I'm proud that this approach works.
3. The implementation uses a Graph class to represent the graph, which encapsulates the data and methods related to the graph and makes the code more modular and reusable.

### Learned Knowledge from the Project

#### Major Challenges and Solutions:
1. Understanding how to use a dictionary to store and access data was a challenge. This was solved by reading the documentation and experimenting with the code.
2. Parsing the input and building the graph from the input was also a challenge. This was solved by breaking down the problem into smaller subproblems and testing each subproblem separately before integrating them into the final implementation.

#### Minor Challenges and Solutions:
1. Finding the node with the smallest distance from a list of nodes was a minor challenge. It was solved by iterating through the list of nodes and comparing the distances of each node with the current minimum distance. If a node has a smaller distance than the current minimum, it becomes the new minimum.

2. Updating the distance of a node in the graph was also another small challenge. This was solved by adding a method to the Graph class that takes a node name and a distance and updates the distance of the node with that name in the graph.

### Reflections on the Own Project:
If I had more time, I would improve the user interface by adding error handling and better feedback to the user. I would also add more test cases to ensure the correctness of the implementation.

Also, I decided to go for the implementation with the dictionary instead of using Matrices because the Matrices sounded scary. Next time, I will do more research on both approaches before deciding on which to use. 

### Reflections on the Projects learned during the Presentation:
During the presentations, I learned several valuable insights for improving my coding practices. 
1. One of these was the importance of understanding your code so that you can clearly explain it to others. Your peers might ask specific questions you should be able to answer.
2. Additionally, organizing your code in a clean and intuitive structure can make it easier to navigate and maintain over time.
3. Using version control tools like Git can help to manage changes. Always keep a working version of your code before implementing the next feature!
4.  I also learned the benefits of writing an algorithm by hand and creating pseudo code to plan out the implementation process.
5.   Finally, testing your code with various test cases can help to identify and fix errors more efficiently. 