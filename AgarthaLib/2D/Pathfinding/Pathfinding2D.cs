using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace AgarthaLib._2D.Pathfinding
{
    [Serializable] public abstract class Pathfinding2D
    {
        public Tilemap ActiveTilemap;

        public bool AllowDiagonalMovement = true;

        public Pathfinding2D(Tilemap tm, bool allowDiagonal = true)
        {
            ActiveTilemap = tm;
            AllowDiagonalMovement = allowDiagonal;
        }

        public abstract bool IsWalkable(Vector3Int position, TileBase tile);

        public bool TryFindPath(Vector3 start, Vector3 end, out List<Vector3> path)
        {
            path = FindPath(start, end);
            return path != null && path.Count > 0;
        }

        public bool TryFindPath(Vector3Int start, Vector3Int end, out List<Vector3Int> path)
        {
            path = FindPath(start, end);
            return path != null && path.Count > 0;
        }

        public List<Vector3> FindPath(Vector3 start, Vector3 end)
        {
            var map = ActiveTilemap;
            if (map == null) return null;

            var startInt = map.WorldToCell(start);
            var endInt = map.WorldToCell(end);

            var path = FindPath(startInt, endInt);
            if (path == null || path.Count == 0)
                return null;

            var worldPath = new List<Vector3>(path.Count);
            for (int i = 0; i < path.Count; i++)
                worldPath[i] = map.CellToWorld(path[i]);

            return worldPath;
        }

        public List<Vector3Int> FindPath(Vector3Int start, Vector3Int end)
        {
            if (start == end) return new(); // lol

            var map = ActiveTilemap;
            if (map == null) return null;

            var endTile = map.GetTile(end);
            if (!IsWalkable(end, endTile))
            {
                var area = map.GetAdjacentTiles(end, AllowDiagonalMovement)
                    .Where(q => IsWalkable(q.Key, q.Value)).ToList();
                if (area.Count == 0) return null;
                end = area.First().Key;
            }

            var startNode = new Pathfinding2DNode(start);
            var startNodeWorld = map.CellToWorld(start);

            var endNode = new Pathfinding2DNode(end);
            var endNodeWorld = map.CellToWorld(end);

            var openSet = new List<Pathfinding2DNode>() { startNode };
            var closedSet = new HashSet<Vector3Int>();

            var nodes = new Dictionary<Vector3Int, Pathfinding2DNode>
            {
                { start, startNode }
            };

            startNode.GCost = 0;
            startNode.HCost = Vector3.Distance(startNodeWorld, endNodeWorld);

            while (openSet.Count > 0)
            {
                var currentNode = GetLowestFCostNode(openSet);
                var currentWorldPos = map.CellToWorld(currentNode.Position);

                if (currentNode.Position == end)
                    return ReconstructPath(map, currentNode);

                openSet.Remove(currentNode);
                closedSet.Add(currentNode.Position);

                foreach (var neighbor in map.GetAdjacentTiles(currentNode.Position, AllowDiagonalMovement))
                {
                    var pos = neighbor.Key;
                    var posTiles = map.GetTile(pos);
                    if (closedSet.Contains(pos) || !IsWalkable(pos, posTiles))
                        continue;

                    var worldPos = map.CellToWorld(pos);
                    var tg = currentNode.GCost + Vector3.Distance(currentWorldPos, worldPos);

                    if (!nodes.TryGetValue(pos, out var nNode))
                    {
                        nNode = new Pathfinding2DNode(pos);
                        nodes[pos] = nNode;
                    }

                    if (tg < nNode.GCost || !openSet.Contains(nNode))
                    {
                        nNode.GCost = tg;
                        nNode.HCost = Vector3.Distance(worldPos, endNodeWorld);
                        nNode.Parent = currentNode;

                        if (!openSet.Contains(nNode))
                            openSet.Add(nNode);
                    }
                }
            }

            return null;
        }

        public List<Vector3> Truncate(List<Vector3> path)
        {
            var newPath = new List<Vector3>();
            var lastDelta = Vector3.zero;
            for (int i = 0; i < path.Count; i++)
            {
                if (i == 0)
                {
                    newPath.Add(path[i]);
                    continue;
                }
                var delta = path[i - 1] - path[i];

                if (delta != lastDelta)
                    newPath.Add(path[i - 1]);

                lastDelta = delta;
            }
            newPath.Add(path[^1]);
            return newPath;
        }

        public List<Vector3Int> Truncate(List<Vector3Int> path)
        {
            var newPath = new List<Vector3Int>();
            var lastDelta = Vector3Int.zero;
            for (int i = 0; i < path.Count; i++)
            {
                if (i == 0) continue;
                var delta = path[i - 1] - path[i];

                if (delta != lastDelta)
                    newPath.Add(path[i - 1]);

                lastDelta = delta;
            }
            newPath.Add(path[^1]);

            return newPath.Distinct().ToList();
        }

        private Pathfinding2DNode GetLowestFCostNode(List<Pathfinding2DNode> nodes)
        {
            var best = nodes[0];
            foreach (var node in nodes)
            {
                if (node.FCost < best.FCost
                || (node.FCost == best.FCost && node.HCost < best.HCost))
                    best = node;
            }
            return best;
        }

        private List<Vector3Int> ReconstructPath(Tilemap map, Pathfinding2DNode endNode)
        {
            var path = new List<Vector3Int>();
            var current = endNode;
            while (current != null)
            {
                path.Add(current.Position);
                current = current.Parent;
            }
            path.Reverse();
            return path;
        }
    }
}