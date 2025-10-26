using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'cutTheTree' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts following parameters:
     *  1. INTEGER_ARRAY data
     *  2. 2D_INTEGER_ARRAY edges
     */

    public static int cutTheTree(List<int> data, List<List<int>> edges)
    {
          int n = data.Count;

        List<List<int>> graph = new List<List<int>>();
        for (int i = 0; i < n; i++)
            graph.Add(new List<int>());

        foreach (var edge in edges)
        {
            int u = edge[0] - 1; 
            int v = edge[1] - 1;
            graph[u].Add(v);
            graph[v].Add(u);
        }

        int totalSum = data.Sum();
        int minDiff = int.MaxValue;
        bool[] visited = new bool[n];

        // DFS to calculate subtree sums
        int DFS(int node)
        {
            visited[node] = true;
            int subtreeSum = data[node];

            foreach (int neighbor in graph[node])
            {
                if (!visited[neighbor])
                {
                    int childSum = DFS(neighbor);
                    int diff = Math.Abs(totalSum - 2 * childSum);
                    minDiff = Math.Min(minDiff, diff);
                    subtreeSum += childSum;
                }
            }

            return subtreeSum;
        }

        DFS(0);

        return minDiff;
    }
}
    

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int n = Convert.ToInt32(Console.ReadLine().Trim());

        List<int> data = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(dataTemp => Convert.ToInt32(dataTemp)).ToList();

        List<List<int>> edges = new List<List<int>>();

        for (int i = 0; i < n - 1; i++)
        {
            edges.Add(Console.ReadLine().TrimEnd().Split(' ').ToList().Select(edgesTemp => Convert.ToInt32(edgesTemp)).ToList());
        }

        int result = Result.cutTheTree(data, edges);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
