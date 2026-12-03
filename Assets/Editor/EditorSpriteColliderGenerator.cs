
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class EditorSpriteColliderGenerator : EditorWindow
{
    float resolution = 0.05f;
    float inset = 0.03f;
    float simplify = 0.02f;
    int maxVertices = 64;

    const int MAX_CELLS = 1000000;

    [MenuItem("Tools/Sprite Collider Generator")]
    static void Open()
    {
        GetWindow<EditorSpriteColliderGenerator>("Collider Generator");
    }

    void OnGUI()
    {
        GUILayout.Label("Sprite Collider Generator", EditorStyles.boldLabel);

        EditorGUILayout.HelpBox(
            "Combines child SpriteRenderer physics shapes into one editable PolygonCollider2D.",
            MessageType.Info
        );

        EditorGUILayout.Space(10);

        resolution = EditorGUILayout.Slider(
            "Resolution",
            resolution,
            0.01f,
            0.5f
        );

        inset = EditorGUILayout.FloatField("Inset", inset);

        simplify = EditorGUILayout.Slider(
            "Simplification",
            simplify,
            0f,
            0.2f
        );

        maxVertices = EditorGUILayout.IntSlider(
            "Max Vertices / Path",
            maxVertices,
            3,
            256
        );

        EditorGUILayout.Space(10);

        EditorGUILayout.HelpBox(
            "Smaller resolution = more accurate outlines but slower generation.\n" +
            "Inset shrinks both outer and inner boundaries.\n" +
            "Max Vertices limits each collider path.",
            MessageType.None
        );

        EditorGUILayout.Space(10);

        GUI.enabled = Selection.activeGameObject != null;

        if (GUILayout.Button("GENERATE COLLIDER", GUILayout.Height(38)))
        {
            Generate(Selection.activeGameObject);
        }

        GUI.enabled = true;
    }

    struct Edge
    {
        public Vector2Int a;
        public Vector2Int b;

        public Edge(Vector2Int a, Vector2Int b)
        {
            this.a = a;
            this.b = b;
        }
    }

    static long Key(Vector2Int p)
    {
        return ((long)p.x << 32) | (uint)p.y;
    }

    void Generate(GameObject target)
    {
        SpriteRenderer[] renderers =
            target.GetComponentsInChildren<SpriteRenderer>(true);

        List<Vector2[]> shapes = new List<Vector2[]>();

        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);

        foreach (SpriteRenderer renderer in renderers)
        {
            if (renderer.sprite == null)
                continue;

            int count = renderer.sprite.GetPhysicsOutlineCount();

            for (int i = 0; i < count; i++)
            {
                List<Vector2> points = new List<Vector2>();

                renderer.sprite.GetPhysicsOutline(i, points);

                if (points.Count < 3)
                    continue;

                Vector2[] converted = new Vector2[points.Count];

                for (int j = 0; j < points.Count; j++)
                {
                    Vector3 world =
                        renderer.transform.TransformPoint(points[j]);

                    Vector3 local =
                        target.transform.InverseTransformPoint(world);

                    converted[j] = new Vector2(local.x, local.y);

                    min = Vector2.Min(min, converted[j]);
                    max = Vector2.Max(max, converted[j]);
                }

                shapes.Add(converted);
            }
        }

        if (shapes.Count == 0)
        {
            Debug.LogWarning("No sprite physics shapes found.");
            return;
        }

        float cell = Mathf.Max(0.001f, resolution);

        int width = Mathf.CeilToInt((max.x - min.x) / cell) + 2;
        int height = Mathf.CeilToInt((max.y - min.y) / cell) + 2;

        if ((long)width * height > MAX_CELLS)
        {
            Debug.LogError(
                "Collider generation cancelled. Grid exceeds " +
                MAX_CELLS + " cells. Increase Resolution."
            );
            return;
        }

        bool[,] grid = new bool[width, height];

        // Rasterize and union all sprite shapes.

        foreach (Vector2[] shape in shapes)
        {
            Vector2 shapeMin = shape[0];
            Vector2 shapeMax = shape[0];

            foreach (Vector2 p in shape)
            {
                shapeMin = Vector2.Min(shapeMin, p);
                shapeMax = Vector2.Max(shapeMax, p);
            }

            int x0 = Mathf.Clamp(
                Mathf.FloorToInt((shapeMin.x - min.x) / cell), 0, width - 1
            );

            int x1 = Mathf.Clamp(
                Mathf.CeilToInt((shapeMax.x - min.x) / cell), 0, width - 1
            );

            int y0 = Mathf.Clamp(
                Mathf.FloorToInt((shapeMin.y - min.y) / cell), 0, height - 1
            );

            int y1 = Mathf.Clamp(
                Mathf.CeilToInt((shapeMax.y - min.y) / cell), 0, height - 1
            );

            for (int x = x0; x <= x1; x++)
            {
                for (int y = y0; y <= y1; y++)
                {
                    Vector2 p = min + new Vector2(
                        (x + 0.5f) * cell,
                        (y + 0.5f) * cell
                    );

                    if (InsidePolygon(p, shape))
                        grid[x, y] = true;
                }
            }
        }

        // Inset / morphological erosion.

        if (inset > 0)
        {
            bool[,] eroded = new bool[width, height];

            int radius = Mathf.CeilToInt(inset / cell);
            float radiusSq = (inset / cell) * (inset / cell);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (!grid[x, y])
                        continue;

                    bool valid = true;

                    for (int dx = -radius; dx <= radius && valid; dx++)
                    {
                        for (int dy = -radius; dy <= radius; dy++)
                        {
                            if (dx * dx + dy * dy > radiusSq)
                                continue;

                            int nx = x + dx;
                            int ny = y + dy;

                            if (nx < 0 || ny < 0 ||
                                nx >= width || ny >= height ||
                                !grid[nx, ny])
                            {
                                valid = false;
                                break;
                            }
                        }
                    }

                    eroded[x, y] = valid;
                }
            }

            grid = eroded;
        }

        // Extract boundary edges.

        List<Edge> edges = new List<Edge>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (!grid[x, y])
                    continue;

                if (y == 0 || !grid[x, y - 1])
                    edges.Add(new Edge(
                        new Vector2Int(x, y),
                        new Vector2Int(x + 1, y)
                    ));

                if (x == width - 1 || !grid[x + 1, y])
                    edges.Add(new Edge(
                        new Vector2Int(x + 1, y),
                        new Vector2Int(x + 1, y + 1)
                    ));

                if (y == height - 1 || !grid[x, y + 1])
                    edges.Add(new Edge(
                        new Vector2Int(x + 1, y + 1),
                        new Vector2Int(x, y + 1)
                    ));

                if (x == 0 || !grid[x - 1, y])
                    edges.Add(new Edge(
                        new Vector2Int(x, y + 1),
                        new Vector2Int(x, y)
                    ));
            }
        }

        // Build edge lookup.

        Dictionary<long, List<int>> lookup =
            new Dictionary<long, List<int>>();

        for (int i = 0; i < edges.Count; i++)
        {
            long key = Key(edges[i].a);

            if (!lookup.ContainsKey(key))
                lookup[key] = new List<int>();

            lookup[key].Add(i);
        }

        bool[] used = new bool[edges.Count];

        List<Vector2[]> paths = new List<Vector2[]>();

        // Trace closed boundaries.

        for (int i = 0; i < edges.Count; i++)
        {
            if (used[i])
                continue;

            List<Vector2Int> contour = new List<Vector2Int>();

            int current = i;
            Vector2Int start = edges[i].a;

            int safety = 0;

            while (!used[current] && safety++ < edges.Count + 1)
            {
                Edge edge = edges[current];

                used[current] = true;
                contour.Add(edge.a);

                if (edge.b == start)
                    break;

                long nextKey = Key(edge.b);

                if (!lookup.TryGetValue(nextKey, out List<int> candidates))
                    break;

                int next = -1;
                float bestTurn = float.NegativeInfinity;

                Vector2 incoming = edge.b - edge.a;

                foreach (int candidate in candidates)
                {
                    if (used[candidate])
                        continue;

                    Vector2 outgoing =
                        edges[candidate].b - edges[candidate].a;

                    float cross =
                        incoming.x * outgoing.y -
                        incoming.y * outgoing.x;

                    float dot = Vector2.Dot(incoming, outgoing);

                    float turn = Mathf.Atan2(cross, dot);

                    if (turn > bestTurn)
                    {
                        bestTurn = turn;
                        next = candidate;
                    }
                }

                if (next == -1)
                    break;

                current = next;
            }

            if (contour.Count < 3 ||
                edges[current].b != start)
                continue;

            List<Vector2> points = new List<Vector2>();

            foreach (Vector2Int p in contour)
            {
                points.Add(min + new Vector2(
                    p.x * cell,
                    p.y * cell
                ));
            }

            points = Simplify(points, simplify);

            if (points.Count > maxVertices)
                points = LimitVertices(points, maxVertices);

            if (points.Count >= 3)
                paths.Add(points.ToArray());
        }

        if (paths.Count == 0)
        {
            Debug.LogWarning(
                "No collider geometry remains. Try reducing Inset."
            );
            return;
        }

        // Create or update collider.

        PolygonCollider2D collider =
            target.GetComponent<PolygonCollider2D>();

        if (collider == null)
        {
            collider = Undo.AddComponent<PolygonCollider2D>(target);
        }
        else
        {
            Undo.RecordObject(collider, "Generate Sprite Collider");
        }

        collider.offset = Vector2.zero;
        collider.pathCount = paths.Count;

        for (int i = 0; i < paths.Count; i++)
            collider.SetPath(i, paths[i]);

        EditorUtility.SetDirty(collider);

        Debug.Log(
            "Collider generated on " + target.name +
            " | Paths: " + paths.Count +
            " | Vertices: " + GetVertexCount(paths)
        );
    }

    static bool InsidePolygon(Vector2 p, Vector2[] polygon)
    {
        bool inside = false;

        for (int i = 0, j = polygon.Length - 1;
             i < polygon.Length;
             j = i++)
        {
            Vector2 a = polygon[i];
            Vector2 b = polygon[j];

            if ((a.y > p.y) != (b.y > p.y) &&
                p.x < (b.x - a.x) * (p.y - a.y) /
                (b.y - a.y) + a.x)
            {
                inside = !inside;
            }
        }

        return inside;
    }

    static List<Vector2> Simplify(
        List<Vector2> points,
        float tolerance)
    {
        if (points.Count <= 3 || tolerance <= 0)
            return points;

        List<Vector2> result = new List<Vector2>(points);

        bool changed = true;

        while (changed && result.Count > 3)
        {
            changed = false;

            for (int i = 0; i < result.Count; i++)
            {
                Vector2 prev = result[
                    (i - 1 + result.Count) % result.Count
                ];

                Vector2 current = result[i];

                Vector2 next = result[
                    (i + 1) % result.Count
                ];

                float distance = DistanceToSegment(
                    current, prev, next
                );

                if (distance <= tolerance)
                {
                    result.RemoveAt(i);
                    changed = true;
                    break;
                }
            }
        }

        return result;
    }

    static List<Vector2> LimitVertices(
        List<Vector2> points,
        int limit)
    {
        List<Vector2> result = new List<Vector2>(points);

        while (result.Count > limit && result.Count > 3)
        {
            int remove = -1;
            float smallest = float.MaxValue;

            for (int i = 0; i < result.Count; i++)
            {
                Vector2 prev = result[
                    (i - 1 + result.Count) % result.Count
                ];

                Vector2 next = result[
                    (i + 1) % result.Count
                ];

                float distance = DistanceToSegment(
                    result[i], prev, next
                );

                if (distance < smallest)
                {
                    smallest = distance;
                    remove = i;
                }
            }

            if (remove == -1)
                break;

            result.RemoveAt(remove);
        }

        return result;
    }

    static float DistanceToSegment(
        Vector2 p,
        Vector2 a,
        Vector2 b)
    {
        Vector2 ab = b - a;

        float t = Mathf.Clamp01(
            Vector2.Dot(p - a, ab) /
            Mathf.Max(ab.sqrMagnitude, 0.000001f)
        );

        return Vector2.Distance(p, a + ab * t);
    }

    static int GetVertexCount(List<Vector2[]> paths)
    {
        int count = 0;

        foreach (Vector2[] path in paths)
            count += path.Length;

        return count;
    }

}
