using System.Collections.Generic;
using UnityEngine;

public static class Part3_ACOPathfinder
{
    public static List<ACOConnection> BuildConnections(List<GameObject> waypoints, float defaultPheromone)
    {
        var cons = new List<ACOConnection>();

        foreach (var wp in waypoints)
        {
            var mgr = wp.GetComponent<VisGraphWaypointManager>();
            if (!mgr) continue;

            foreach (var c in mgr.Connections)
            {
                if (c.ToNode == null) continue;

                var a = new ACOConnection();
                a.SetConnection(wp, c.ToNode, defaultPheromone);
                cons.Add(a);
            }
        }

        return cons;
    }

    public static List<GameObject> FindPathToGoal(
        GameObject start,
        GameObject goal,
        List<ACOConnection> connections,
        int iterations = 40,
        int ants = 30,
        int maxSteps = 200,
        float alpha = 1f,
        float beta = 2f,
        float evaporation = 0.4f,
        float Q = 0.8f
    )
    {
        if (start == null || goal == null) return new List<GameObject>();

        foreach (var e in connections)
        {
            if (e.PheromoneLevel <= 0f) e.PheromoneLevel = 1f;
            e.PathProbability = 0f;
        }

        List<GameObject> bestPath = new List<GameObject>();
        float bestLen = float.PositiveInfinity;

        for (int it = 0; it < iterations; it++)
        {
            var successfulEdges = new List<(List<ACOConnection> used, float len)>();

            for (int a = 0; a < ants; a++)
            {
                var used = new List<ACOConnection>();
                var visited = new HashSet<GameObject>();

                GameObject current = start;
                visited.Add(current);

                float len = 0f;
                int steps = 0;

                while (steps < maxSteps && current != goal)
                {
                    steps++;

                    var outgoing = GetOutgoing(current, connections);
                    if (outgoing.Count == 0) break;

                    var chosen = ChooseEdge(outgoing, visited, alpha, beta);
                    if (chosen == null) break;

                    used.Add(chosen);
                    len += chosen.Distance;

                    current = chosen.ToNode;
                    visited.Add(current);
                }

                if (current == goal)
                {
                    successfulEdges.Add((used, len));

                    if (len < bestLen)
                    {
                        bestLen = len;
                        bestPath = EdgesToNodes(start, used);
                    }
                }
            }

            foreach (var e in connections)
            {
                e.PheromoneLevel *= (1f - evaporation);
                e.PathProbability = 0f;
            }

            foreach (var s in successfulEdges)
            {
                float deposit = Q / Mathf.Max(s.len, 0.0001f);
                foreach (var e in s.used)
                    e.PheromoneLevel += deposit;
            }
        }

        return bestPath;
    }

    private static List<ACOConnection> GetOutgoing(GameObject from, List<ACOConnection> connections)
    {
        var list = new List<ACOConnection>();
        foreach (var e in connections)
            if (e.FromNode == from)
                list.Add(e);
        return list;
    }

    private static ACOConnection ChooseEdge(
        List<ACOConnection> outgoing,
        HashSet<GameObject> visited,
        float alpha,
        float beta
    )
    {
        var candidates = new List<ACOConnection>();
        foreach (var e in outgoing)
            if (!visited.Contains(e.ToNode))
                candidates.Add(e);

        if (candidates.Count == 0) candidates = outgoing;

        float sum = 0f;
        var weights = new float[candidates.Count];

        for (int i = 0; i < candidates.Count; i++)
        {
            var e = candidates[i];
            float tau = Mathf.Pow(Mathf.Max(e.PheromoneLevel, 0.0001f), alpha);
            float eta = Mathf.Pow(1f / Mathf.Max(e.Distance, 0.0001f), beta);
            float w = tau * eta;
            weights[i] = w;
            sum += w;
        }

        if (sum <= 0f) return candidates[Random.Range(0, candidates.Count)];

        float r = Random.value * sum;
        float acc = 0f;

        for (int i = 0; i < candidates.Count; i++)
        {
            acc += weights[i];
            if (r <= acc) return candidates[i];
        }

        return candidates[candidates.Count - 1];
    }

    private static List<GameObject> EdgesToNodes(GameObject start, List<ACOConnection> used)
    {
        var nodes = new List<GameObject> { start };
        foreach (var e in used) nodes.Add(e.ToNode);
        return nodes;
    }
}
