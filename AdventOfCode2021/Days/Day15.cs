namespace AdventOfCode2021.Days;

public class Day15 : Day
{
    // Unfinished Dijkstra attempt; it never produced an answer in Java either.
    public override string Part1(List<string> input)
    {
        List<string> unvisitedNodes = [];
        List<string> distances = [];

        for (int i = 0; i < input.Count; i++)
        {
            for (int j = 0; j < input[i].SplitIntoLetters().Length; j++)
            {
                if (i == 0 && j == 0)
                {
                    unvisitedNodes.Add(i + "," + j + ":" + 0);
                }
                else
                {
                    unvisitedNodes.Add(i + "," + j + ":" + input[0][j]);
                }
            }
        }

        distances.Add(unvisitedNodes[0]);
        unvisitedNodes.RemoveAt(0);

        foreach (string unvisitedNode in unvisitedNodes)
        {
            distances.Add(unvisitedNode.Split(":")[0] + ":" + 999999999);
        }

        string node = distances[0];

        while (true)
        {

            if (unvisitedNodes.Count == 0)
                break;

            // get nodes around the node
            int y = int.Parse(node.Split(":")[0].Split(",")[0]);
            int x = int.Parse(node.Split(":")[0].Split(",")[1]);

            string above = "";
            string below = "";
            string left = "";
            string right = "";

            foreach (string nodeAround in unvisitedNodes)
            {
                if (y - 1 >= 0)
                    if (nodeAround.Split(":")[0] == (y - 1) + "," + x)
                        above = nodeAround;
                if (y + 1 < input.Count)
                    if (nodeAround.Split(":")[0] == (y + 1) + "," + x)
                        below = nodeAround;
                if (x - 1 >= 0)
                    if (nodeAround.Split(":")[0] == y + "," + (x - 1))
                        left = nodeAround;
                if (x + 1 < input[0].Length)
                    if (nodeAround.Split(":")[0] == y + "," + (x + 1))
                        right = nodeAround;
            }

            // calculate their distance with (lastNode + cost)
            int aboveDistance = 0;
            int belowDistance = 0;
            int leftDistance = 0;
            int rightDistance = 0;

            if (above.Length != 0)
                aboveDistance = int.Parse(node.Split(":")[1]) + int.Parse(above.Split(":")[1]);
            if (below.Length != 0)
                belowDistance = int.Parse(node.Split(":")[1]) + int.Parse(below.Split(":")[1]);
            if (left.Length != 0)
                leftDistance = int.Parse(node.Split(":")[1]) + int.Parse(left.Split(":")[1]);
            if (right.Length != 0)
                rightDistance = int.Parse(node.Split(":")[1]) + int.Parse(right.Split(":")[1]);

            // update their distance if it is smaller than the previous one
            // (index loop: Java allows set() inside a for-each, C# throws when a foreach list changes)
            for (int k = 0; k < distances.Count; k++)
            {
                string distanceNode = distances[k];
                if (distanceNode.Split(":")[0] == above.Split(":")[0] && int.Parse(distanceNode.Split(":")[1]) > aboveDistance)
                    distances[distances.IndexOf(distanceNode)] = distanceNode.Split(":")[0] + ":" + aboveDistance;
                if (distanceNode.Split(":")[0] == below.Split(":")[0] && int.Parse(distanceNode.Split(":")[1]) > belowDistance)
                    distances[distances.IndexOf(distanceNode)] = distanceNode.Split(":")[0] + ":" + belowDistance;
                if (distanceNode.Split(":")[0] == left.Split(":")[0] && int.Parse(distanceNode.Split(":")[1]) > leftDistance)
                    distances[distances.IndexOf(distanceNode)] = distanceNode.Split(":")[0] + ":" + leftDistance;
                if (distanceNode.Split(":")[0] == right.Split(":")[0] && int.Parse(distanceNode.Split(":")[1]) > rightDistance)
                    distances[distances.IndexOf(distanceNode)] = distanceNode.Split(":")[0] + ":" + rightDistance;
            }

            // remove last checked node
            if (node != "0,0:0")
            {
                for (int i = 0; i < unvisitedNodes.Count; i++)
                {
                    string removeNode = unvisitedNodes[i];
                    if (removeNode.Split(":")[0] == node.Split(":")[0])
                        unvisitedNodes.RemoveAt(unvisitedNodes.IndexOf(removeNode));
                }
            }

            // set nextNode
            Dictionary<string, int> costs = new();
            if (above.Length != 0)
                costs[above] = int.Parse(above.Split(":")[1]);
            if (below.Length != 0)
                costs[below] = int.Parse(below.Split(":")[1]);
            if (left.Length != 0)
                costs[left] = int.Parse(left.Split(":")[1]);
            if (right.Length != 0)
                costs[right] = int.Parse(right.Split(":")[1]);

            node = "";
            foreach (string key in costs.Keys)
            {
                node = key;
                break;
            }
            foreach (string key in costs.Keys)
            {
                if (costs[key] < costs[node])
                    node = key;
            }
            foreach (string getCorrectDistance in distances)
            {
                if (node.Split(":")[0] == getCorrectDistance.Split(":")[0])
                    node = getCorrectDistance;
            }
        }

        return "TODO";
    }

    public override string Part2(List<string> input)
    {
        return "TODO";
    }
}
