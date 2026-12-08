using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Assets.NewFeatures.StaticMorphBake;
using UnityEngine;

namespace Assets.NewFeatures.ClothAutoClip
{
    internal sealed class ClothMeshTopology : IDisposable
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct SurfaceSampleRef
        {
            public uint i0;
            public uint i1;
            public uint i2;
            public uint zoneMask;
            public float w0;
            public float w1;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Uint2
        {
            public uint x;
            public uint y;
        }

        private struct QuantizedPos : IEquatable<QuantizedPos>
        {
            public int x;
            public int y;
            public int z;

            public bool Equals(QuantizedPos other)
            {
                return x == other.x && y == other.y && z == other.z;
            }

            public override bool Equals(object obj)
            {
                return obj is QuantizedPos other && Equals(other);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    int h = x * 73856093;
                    h ^= y * 19349663;
                    h ^= z * 83492791;
                    return h;
                }
            }
        }

        private struct SampleBucketKey : IEquatable<SampleBucketKey>
        {
            public int x;
            public int y;
            public int z;
            public int octant;

            public bool Equals(SampleBucketKey other)
            {
                return x == other.x && y == other.y && z == other.z && octant == other.octant;
            }

            public override bool Equals(object obj)
            {
                return obj is SampleBucketKey other && Equals(other);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    int h = x * 73856093;
                    h ^= y * 19349663;
                    h ^= z * 83492791;
                    h ^= octant * 2654435761.GetHashCode();
                    return h;
                }
            }
        }

        private const int MaxNeighborsPerWeld = 12;
        private const float WeldQuantScale = 10000f;    // 0.1 mm UV-seam weld tolerance
        private const float SampleDedupSpacing = 0.0055f; // 5.5 mm uniform proxy spacing (collapses micro-tris in crotch/face!)
        private const float SubdivEdgeStep = 0.0070f;     // 7.0 mm max spacing on sparse garment triangles
        private const int MaxSubdivSteps = 5;

        private static readonly Dictionary<Mesh, ClothMeshTopology> s_cache =
            new Dictionary<Mesh, ClothMeshTopology>();

        public readonly int VertexCount;
        public readonly int TriangleCount;
        public readonly int SampleCount;
        public readonly int WeldCount;
        public readonly BodyZoneFlags SkinnedZones;

        public ComputeBuffer SampleRefsBuffer { get; private set; }
        public ComputeBuffer VertexZonesBuffer { get; private set; }
        public ComputeBuffer VertexChordPadBuffer { get; private set; }
        public ComputeBuffer VertToWeldBuffer { get; private set; }
        public ComputeBuffer WeldVertRangeBuffer { get; private set; }
        public ComputeBuffer WeldVertIndicesBuffer { get; private set; }
        public ComputeBuffer WeldNeighborRangeBuffer { get; private set; }
        public ComputeBuffer WeldNeighborIndicesBuffer { get; private set; }

        public bool IsValid =>
            VertexCount > 0 &&
            SampleCount > 0 &&
            SampleRefsBuffer != null &&
            VertexZonesBuffer != null;

        public static void ClearCache()
        {
            foreach (KeyValuePair<Mesh, ClothMeshTopology> kvp in s_cache)
            {
                kvp.Value?.Dispose();
            }
            s_cache.Clear();
        }

        public static ClothMeshTopology GetOrBuild(SkinnedMeshRenderer smr, bool needWeldGraph)
        {
            if (smr == null || smr.sharedMesh == null)
            {
                return null;
            }

            Mesh rawMesh = smr.sharedMesh;
            Mesh keyMesh = StaticMorphBaker.ResolveOriginalMesh(rawMesh);
            if (keyMesh == null)
            {
                keyMesh = rawMesh;
            }

            if (s_cache.TryGetValue(keyMesh, out ClothMeshTopology existing))
            {
                if (existing != null && existing.VertexCount == rawMesh.vertexCount &&
                    (!needWeldGraph || existing.VertToWeldBuffer != null))
                {
                    return existing;
                }

                existing?.Dispose();
                s_cache.Remove(keyMesh);
            }

            Mesh buildSource = keyMesh.isReadable ? keyMesh : (rawMesh.isReadable ? rawMesh : null);
            if (buildSource == null)
            {
                return null;
            }

            ClothMeshTopology built = new ClothMeshTopology(buildSource, smr.bones, needWeldGraph);
            if (!built.IsValid)
            {
                built.Dispose();
                return null;
            }

            s_cache[keyMesh] = built;
            return built;
        }

        private ClothMeshTopology(Mesh mesh, Transform[] bones, bool buildWeldGraph)
        {
            Vector3[] verts = mesh.vertices;
            VertexCount = verts != null ? verts.Length : 0;
            if (VertexCount == 0)
            {
                return;
            }

            Vector3[] normals = mesh.normals;
            bool hasNormals = normals != null && normals.Length == VertexCount;

            // Gather triangles across all submeshes
            int subMeshCount = mesh.subMeshCount;
            List<int> triIndices = new List<int>(VertexCount * 6);
            for (int s = 0; s < subMeshCount; s++)
            {
                if (mesh.GetTopology(s) != MeshTopology.Triangles)
                {
                    continue;
                }

                int[] subTris = mesh.GetTriangles(s);
                if (subTris == null)
                {
                    continue;
                }

                int triEnd = subTris.Length - (subTris.Length % 3);
                for (int i = 0; i < triEnd; i += 3)
                {
                    int a = subTris[i];
                    int b = subTris[i + 1];
                    int c = subTris[i + 2];
                    if (a == b || b == c || a == c)
                    {
                        continue;
                    }
                    if ((uint)a >= (uint)VertexCount || (uint)b >= (uint)VertexCount || (uint)c >= (uint)VertexCount)
                    {
                        continue;
                    }

                    triIndices.Add(a);
                    triIndices.Add(b);
                    triIndices.Add(c);
                }
            }

            TriangleCount = triIndices.Count / 3;
            if (TriangleCount == 0)
            {
                return;
            }

            // Classify per-vertex bone zone flags
            uint[] vertZones = BuildVertexZones(mesh, bones, VertexCount, out BodyZoneFlags unionZones);
            SkinnedZones = unionZones;

            VertexZonesBuffer = new ComputeBuffer(VertexCount, 4);
            VertexZonesBuffer.SetData(vertZones);

            // Build uniform ~5.5mm surface proxy samples:
            // - Collapses ultra-dense areas (3,800 micro-tris in crotch -> ~200 uniform samples)
            // - Subdivides coarse garment triangles (skirts/panties/pants) so faces have full coverage
            float invDedup = 1f / SampleDedupSpacing;
            HashSet<SampleBucketKey> occupied = new HashSet<SampleBucketKey>(VertexCount);
            List<SurfaceSampleRef> samples = new List<SurfaceSampleRef>(VertexCount);

            // 1. Add deduplicated mesh vertices first (exact surface anchors)
            for (int v = 0; v < VertexCount; v++)
            {
                Vector3 p = verts[v];
                Vector3 n = hasNormals ? normals[v] : Vector3.up;
                if (TryClaimBucket(occupied, p, n, invDedup))
                {
                    samples.Add(new SurfaceSampleRef
                    {
                        i0 = (uint)v,
                        i1 = (uint)v,
                        i2 = (uint)v,
                        zoneMask = vertZones[v],
                        w0 = 1f,
                        w1 = 0f
                    });
                }
            }

            // 2. Subdivide coarse triangle interiors so sparse garments never have chord gaps
            for (int t = 0; t < TriangleCount; t++)
            {
                int i0 = triIndices[t * 3];
                int i1 = triIndices[t * 3 + 1];
                int i2 = triIndices[t * 3 + 2];

                Vector3 p0 = verts[i0];
                Vector3 p1 = verts[i1];
                Vector3 p2 = verts[i2];

                float maxEdgeSq = Mathf.Max((p1 - p0).sqrMagnitude, Mathf.Max((p2 - p1).sqrMagnitude, (p0 - p2).sqrMagnitude));
                if (maxEdgeSq < SubdivEdgeStep * SubdivEdgeStep)
                {
                    continue;
                }

                float maxEdge = Mathf.Sqrt(maxEdgeSq);
                int steps = Mathf.Clamp(Mathf.CeilToInt(maxEdge / SubdivEdgeStep), 2, MaxSubdivSteps);
                float invSteps = 1f / steps;

                Vector3 faceN = Vector3.Cross(p1 - p0, p2 - p0);
                if (faceN.sqrMagnitude < 1e-12f)
                {
                    continue;
                }
                faceN.Normalize();

                Vector3 n0 = hasNormals ? normals[i0] : faceN;
                Vector3 n1 = hasNormals ? normals[i1] : faceN;
                Vector3 n2 = hasNormals ? normals[i2] : faceN;
                uint triZone = vertZones[i0] | vertZones[i1] | vertZones[i2];
                if (triZone == 0u)
                {
                    triZone = (uint)BodyZoneFlags.Torso;
                }

                for (int u = 0; u <= steps; u++)
                {
                    for (int v = 0; v <= steps - u; v++)
                    {
                        int w = steps - u - v;
                        // Skip the 3 corners (already covered in pass 1)
                        if ((u == steps) || (v == steps) || (w == steps))
                        {
                            continue;
                        }

                        float bw0 = u * invSteps;
                        float bw1 = v * invSteps;
                        float bw2 = w * invSteps;
                        Vector3 pos = p0 * bw0 + p1 * bw1 + p2 * bw2;
                        Vector3 nrm = n0 * bw0 + n1 * bw1 + n2 * bw2;
                        if (nrm.sqrMagnitude < 1e-8f)
                        {
                            nrm = faceN;
                        }

                        if (TryClaimBucket(occupied, pos, nrm, invDedup))
                        {
                            samples.Add(new SurfaceSampleRef
                            {
                                i0 = (uint)i0,
                                i1 = (uint)i1,
                                i2 = (uint)i2,
                                zoneMask = triZone,
                                w0 = bw0,
                                w1 = bw1
                            });
                        }
                    }
                }
            }

            SampleCount = samples.Count;
            if (SampleCount == 0)
            {
                return;
            }

            SampleRefsBuffer = new ComputeBuffer(SampleCount, 24);
            SampleRefsBuffer.SetData(samples);

            if (!buildWeldGraph)
            {
                return;
            }

            // Compute adaptive per-vertex chord padding from max incident edge length
            float[] maxVertEdgeSq = new float[VertexCount];
            for (int t = 0; t < TriangleCount; t++)
            {
                int a = triIndices[t * 3];
                int b = triIndices[t * 3 + 1];
                int c = triIndices[t * 3 + 2];

                float d01 = (verts[b] - verts[a]).sqrMagnitude;
                float d12 = (verts[c] - verts[b]).sqrMagnitude;
                float d20 = (verts[a] - verts[c]).sqrMagnitude;

                if (d01 > maxVertEdgeSq[a]) maxVertEdgeSq[a] = d01;
                if (d20 > maxVertEdgeSq[a]) maxVertEdgeSq[a] = d20;
                if (d01 > maxVertEdgeSq[b]) maxVertEdgeSq[b] = d01;
                if (d12 > maxVertEdgeSq[b]) maxVertEdgeSq[b] = d12;
                if (d12 > maxVertEdgeSq[c]) maxVertEdgeSq[c] = d12;
                if (d20 > maxVertEdgeSq[c]) maxVertEdgeSq[c] = d20;
            }

            float chordK = ClothAutoClipConfig.ChordCurvatureFactor;
            float maxChordPad = ClothAutoClipConfig.MaxChordPad;
            float[] chordPad = new float[VertexCount];
            for (int v = 0; v < VertexCount; v++)
            {
                chordPad[v] = Mathf.Min(maxVertEdgeSq[v] * chordK, maxChordPad);
            }

            VertexChordPadBuffer = new ComputeBuffer(VertexCount, 4);
            VertexChordPadBuffer.SetData(chordPad);

            // Weld coincident vertices (UV seams / folded hems) so smoothing never cracks seams
            uint[] vertToWeld = new uint[VertexCount];
            Dictionary<QuantizedPos, uint> posMap = new Dictionary<QuantizedPos, uint>(VertexCount);
            List<List<uint>> weldMembers = new List<List<uint>>(VertexCount);

            for (int v = 0; v < VertexCount; v++)
            {
                Vector3 p = verts[v];
                QuantizedPos qp = new QuantizedPos
                {
                    x = Mathf.RoundToInt(p.x * WeldQuantScale),
                    y = Mathf.RoundToInt(p.y * WeldQuantScale),
                    z = Mathf.RoundToInt(p.z * WeldQuantScale)
                };

                if (!posMap.TryGetValue(qp, out uint wId))
                {
                    wId = (uint)weldMembers.Count;
                    posMap.Add(qp, wId);
                    weldMembers.Add(new List<uint>(2) { (uint)v });
                }
                else
                {
                    weldMembers[(int)wId].Add((uint)v);
                }

                vertToWeld[v] = wId;
            }

            WeldCount = weldMembers.Count;

            Uint2[] weldVertRanges = new Uint2[WeldCount];
            uint[] weldVertIndices = new uint[VertexCount];
            uint cursor = 0u;
            for (int w = 0; w < WeldCount; w++)
            {
                List<uint> members = weldMembers[w];
                weldVertRanges[w] = new Uint2 { x = cursor, y = (uint)members.Count };
                for (int i = 0; i < members.Count; i++)
                {
                    weldVertIndices[cursor++] = members[i];
                }
            }

            // Build welded 1-ring adjacency graph
            List<uint>[] neighbors = new List<uint>[WeldCount];
            for (int w = 0; w < WeldCount; w++)
            {
                neighbors[w] = new List<uint>(6);
            }

            for (int t = 0; t < TriangleCount; t++)
            {
                uint wa = vertToWeld[triIndices[t * 3]];
                uint wb = vertToWeld[triIndices[t * 3 + 1]];
                uint wc = vertToWeld[triIndices[t * 3 + 2]];

                AddNeighbor(neighbors, wa, wb);
                AddNeighbor(neighbors, wb, wc);
                AddNeighbor(neighbors, wc, wa);
            }

            int totalNeighbors = 0;
            for (int w = 0; w < WeldCount; w++)
            {
                totalNeighbors += neighbors[w].Count;
            }

            Uint2[] nbRanges = new Uint2[WeldCount];
            uint[] nbIndices = new uint[Mathf.Max(1, totalNeighbors)];
            uint nbCursor = 0u;
            for (int w = 0; w < WeldCount; w++)
            {
                List<uint> nList = neighbors[w];
                nbRanges[w] = new Uint2 { x = nbCursor, y = (uint)nList.Count };
                for (int i = 0; i < nList.Count; i++)
                {
                    nbIndices[nbCursor++] = nList[i];
                }
            }

            VertToWeldBuffer = new ComputeBuffer(VertexCount, 4);
            VertToWeldBuffer.SetData(vertToWeld);

            WeldVertRangeBuffer = new ComputeBuffer(WeldCount, 8);
            WeldVertRangeBuffer.SetData(weldVertRanges);

            WeldVertIndicesBuffer = new ComputeBuffer(VertexCount, 4);
            WeldVertIndicesBuffer.SetData(weldVertIndices);

            WeldNeighborRangeBuffer = new ComputeBuffer(WeldCount, 8);
            WeldNeighborRangeBuffer.SetData(nbRanges);

            WeldNeighborIndicesBuffer = new ComputeBuffer(Mathf.Max(1, totalNeighbors), 4);
            WeldNeighborIndicesBuffer.SetData(nbIndices);
        }

        private static bool TryClaimBucket(HashSet<SampleBucketKey> occupied, Vector3 pos, Vector3 norm, float invDedup)
        {
            int oct = (norm.x >= 0f ? 1 : 0) | (norm.y >= 0f ? 2 : 0) | (norm.z >= 0f ? 4 : 0);
            SampleBucketKey key = new SampleBucketKey
            {
                x = Mathf.FloorToInt(pos.x * invDedup),
                y = Mathf.FloorToInt(pos.y * invDedup),
                z = Mathf.FloorToInt(pos.z * invDedup),
                octant = oct
            };
            return occupied.Add(key);
        }

        private static void AddNeighbor(List<uint>[] neighbors, uint a, uint b)
        {
            if (a == b)
            {
                return;
            }

            List<uint> la = neighbors[a];
            if (la.Count < MaxNeighborsPerWeld && !la.Contains(b))
            {
                la.Add(b);
            }

            List<uint> lb = neighbors[b];
            if (lb.Count < MaxNeighborsPerWeld && !lb.Contains(a))
            {
                lb.Add(a);
            }
        }

        private static uint[] BuildVertexZones(Mesh mesh, Transform[] bones, int vertexCount, out BodyZoneFlags unionZones)
        {
            uint[] vertZones = new uint[vertexCount];
            unionZones = BodyZoneFlags.None;

            BoneWeight[] weights = mesh.boneWeights;
            if (bones == null || bones.Length == 0 || weights == null || weights.Length != vertexCount)
            {
                unionZones = BodyZoneFlags.All;
                for (int i = 0; i < vertexCount; i++)
                {
                    vertZones[i] = (uint)BodyZoneFlags.All;
                }
                return vertZones;
            }

            uint[] boneZones = new uint[bones.Length];
            for (int b = 0; b < bones.Length; b++)
            {
                Transform bt = bones[b];
                boneZones[b] = bt != null ? (uint)ClothLayerClassifier.ClassifyBoneName(bt.name) : (uint)BodyZoneFlags.Torso;
            }

            int boneCount = boneZones.Length;
            uint unionMask = 0u;

            for (int v = 0; v < vertexCount; v++)
            {
                BoneWeight bw = weights[v];
                uint mask = 0u;

                if (bw.weight0 > 0.15f && (uint)bw.boneIndex0 < (uint)boneCount) mask |= boneZones[bw.boneIndex0];
                if (bw.weight1 > 0.15f && (uint)bw.boneIndex1 < (uint)boneCount) mask |= boneZones[bw.boneIndex1];
                if (bw.weight2 > 0.15f && (uint)bw.boneIndex2 < (uint)boneCount) mask |= boneZones[bw.boneIndex2];
                if (bw.weight3 > 0.15f && (uint)bw.boneIndex3 < (uint)boneCount) mask |= boneZones[bw.boneIndex3];

                if (mask == 0u && (uint)bw.boneIndex0 < (uint)boneCount)
                {
                    mask = boneZones[bw.boneIndex0];
                }
                if (mask == 0u)
                {
                    mask = (uint)BodyZoneFlags.Torso;
                }

                vertZones[v] = mask;
                unionMask |= mask;
            }

            unionZones = (BodyZoneFlags)unionMask;
            return vertZones;
        }

        public void Dispose()
        {
            SampleRefsBuffer?.Release();
            SampleRefsBuffer = null;
            VertexZonesBuffer?.Release();
            VertexZonesBuffer = null;
            VertexChordPadBuffer?.Release();
            VertexChordPadBuffer = null;
            VertToWeldBuffer?.Release();
            VertToWeldBuffer = null;
            WeldVertRangeBuffer?.Release();
            WeldVertRangeBuffer = null;
            WeldVertIndicesBuffer?.Release();
            WeldVertIndicesBuffer = null;
            WeldNeighborRangeBuffer?.Release();
            WeldNeighborRangeBuffer = null;
            WeldNeighborIndicesBuffer?.Release();
            WeldNeighborIndicesBuffer = null;
        }
    }
}
