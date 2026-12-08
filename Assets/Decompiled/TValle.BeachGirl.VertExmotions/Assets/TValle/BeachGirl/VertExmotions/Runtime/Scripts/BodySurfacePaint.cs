using System.Collections.Generic;
using UnityEngine;

namespace Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts
{
	public sealed class BodySurfacePaint
	{
		private struct TriBounds
		{
			public float minX;
			public float minY;
			public float minZ;
			public float maxX;
			public float maxY;
			public float maxZ;
		}

		private struct Node
		{
			public float minX;
			public float minY;
			public float minZ;
			public float maxX;
			public float maxY;
			public float maxZ;
			public int left;
			public int right;
			public int start;
			public int count;
		}

		private const int LeafMaxTriangles = 8;

		private static int s_sharedFrame = -1;

		private static readonly Dictionary<EntityId, BodySurfacePaint> s_sharedCache = new Dictionary<EntityId, BodySurfacePaint>();

		private readonly Vector3[] m_vertices;

		private readonly Color32[] m_colors;

		private readonly int[] m_triangles;

		private readonly int[] m_order;

		private readonly Node[] m_nodes;

		private readonly int m_root;

		public Vector3[] Vertices => m_vertices;

		public int[] Triangles => m_triangles;

		public static void ClearSharedCache()
		{
			s_sharedCache.Clear();
			s_sharedFrame = -1;
		}

		public static BodySurfacePaint GetShared(SkinnedMeshRenderer bodySmr)
		{
			if (bodySmr == null || bodySmr.sharedMesh == null)
			{
				return null;
			}
			int frameCount = Time.frameCount;
			if (s_sharedFrame != frameCount)
			{
				s_sharedCache.Clear();
				s_sharedFrame = frameCount;
			}
			EntityId entityId = bodySmr.GetEntityId();
			if (s_sharedCache.TryGetValue(entityId, out BodySurfacePaint value))
			{
				return value;
			}
			Vector3[] vertices = BakeWorld(bodySmr);
			int[] triangles = bodySmr.sharedMesh.triangles;
			if (vertices == null || triangles == null || triangles.Length < 3)
			{
				return null;
			}
			value = new BodySurfacePaint(vertices, triangles);
			s_sharedCache[entityId] = value;
			return value;
		}

		public static Bounds WorldBounds(SkinnedMeshRenderer smr)
		{
			if (smr == null)
			{
				return default(Bounds);
			}
			return smr.bounds;
		}

		public static Vector3[] BakeWorld(SkinnedMeshRenderer smr)
		{
			Mesh mesh = new Mesh();
			smr.BakeMesh(mesh, useScale: true);
			Vector3[] vertices = mesh.vertices;
			if (Application.isPlaying)
			{
				Object.Destroy(mesh);
			}
			else
			{
				Object.DestroyImmediate(mesh);
			}
			Matrix4x4 matrix4x = Matrix4x4.TRS(smr.transform.position, smr.transform.rotation, Vector3.one);
			for (int i = 0; i < vertices.Length; i++)
			{
				vertices[i] = matrix4x.MultiplyPoint3x4(vertices[i]);
			}
			return vertices;
		}

		public BodySurfacePaint(Vector3[] vertices, int[] triangles)
			: this(vertices, null, triangles)
		{
		}

		public BodySurfacePaint(Vector3[] vertices, Color32[] colors, int[] triangles)
		{
			m_vertices = vertices;
			m_colors = colors;
			m_triangles = triangles;
			int num = ((triangles != null) ? (triangles.Length / 3) : 0);
			if (num <= 0)
			{
				m_order = new int[0];
				m_nodes = new Node[0];
				m_root = -1;
				return;
			}
			m_order = new int[num];
			TriBounds[] array = new TriBounds[num];
			float[] array2 = new float[num];
			float[] array3 = new float[num];
			float[] array4 = new float[num];
			for (int i = 0; i < num; i++)
			{
				m_order[i] = i;
				Vector3 vector = vertices[triangles[i * 3]];
				Vector3 vector2 = vertices[triangles[i * 3 + 1]];
				Vector3 vector3 = vertices[triangles[i * 3 + 2]];
				TriBounds triBounds = default(TriBounds);
				triBounds.minX = Mathf.Min(vector.x, Mathf.Min(vector2.x, vector3.x));
				triBounds.minY = Mathf.Min(vector.y, Mathf.Min(vector2.y, vector3.y));
				triBounds.minZ = Mathf.Min(vector.z, Mathf.Min(vector2.z, vector3.z));
				triBounds.maxX = Mathf.Max(vector.x, Mathf.Max(vector2.x, vector3.x));
				triBounds.maxY = Mathf.Max(vector.y, Mathf.Max(vector2.y, vector3.y));
				triBounds.maxZ = Mathf.Max(vector.z, Mathf.Max(vector2.z, vector3.z));
				array[i] = triBounds;
				array2[i] = (vector.x + vector2.x + vector3.x) * (1f / 3f);
				array3[i] = (vector.y + vector2.y + vector3.y) * (1f / 3f);
				array4[i] = (vector.z + vector2.z + vector3.z) * (1f / 3f);
			}
			m_nodes = new Node[num * 2];
			int nextNode = 0;
			m_root = Build(0, num, array, array2, array3, array4, ref nextNode);
		}

		private int Build(int start, int count, TriBounds[] triBounds, float[] cx, float[] cy, float[] cz, ref int nextNode)
		{
			int num = nextNode++;
			TriBounds triBounds2 = triBounds[m_order[start]];
			float num2 = triBounds2.minX;
			float num3 = triBounds2.minY;
			float num4 = triBounds2.minZ;
			float num5 = triBounds2.maxX;
			float num6 = triBounds2.maxY;
			float num7 = triBounds2.maxZ;
			for (int i = 1; i < count; i++)
			{
				TriBounds triBounds3 = triBounds[m_order[start + i]];
				if (triBounds3.minX < num2) num2 = triBounds3.minX;
				if (triBounds3.minY < num3) num3 = triBounds3.minY;
				if (triBounds3.minZ < num4) num4 = triBounds3.minZ;
				if (triBounds3.maxX > num5) num5 = triBounds3.maxX;
				if (triBounds3.maxY > num6) num6 = triBounds3.maxY;
				if (triBounds3.maxZ > num7) num7 = triBounds3.maxZ;
			}
			Node node = default(Node);
			node.minX = num2;
			node.minY = num3;
			node.minZ = num4;
			node.maxX = num5;
			node.maxY = num6;
			node.maxZ = num7;
			if (count <= LeafMaxTriangles)
			{
				node.left = -1;
				node.right = -1;
				node.start = start;
				node.count = count;
				m_nodes[num] = node;
				return num;
			}
			float num8 = num5 - num2;
			float num9 = num6 - num3;
			float num10 = num7 - num4;
			float[] keys = ((num8 >= num9 && num8 >= num10) ? cx : ((num9 >= num10) ? cy : cz));
			int num11 = count >> 1;
			NthElement(m_order, keys, start, start + count - 1, start + num11);
			node.left = Build(start, num11, triBounds, cx, cy, cz, ref nextNode);
			node.right = Build(start + num11, count - num11, triBounds, cx, cy, cz, ref nextNode);
			node.start = 0;
			node.count = 0;
			m_nodes[num] = node;
			return num;
		}

		private static void NthElement(int[] order, float[] keys, int left, int right, int nth)
		{
			while (left < right)
			{
				int num = left + ((right - left) >> 1);
				float num2 = keys[order[left]];
				float num3 = keys[order[num]];
				float num4 = keys[order[right]];
				int num5 = ((num2 < num3) ? ((num3 < num4) ? num : ((num2 < num4) ? right : left)) : ((num2 < num4) ? left : ((num3 < num4) ? right : num)));
				float num6 = keys[order[num5]];
				int num7 = order[num5];
				order[num5] = order[right];
				order[right] = num7;
				int num8 = left;
				for (int i = left; i < right; i++)
				{
					if (keys[order[i]] < num6)
					{
						int num9 = order[num8];
						order[num8] = order[i];
						order[i] = num9;
						num8++;
					}
				}
				int num10 = order[num8];
				order[num8] = order[right];
				order[right] = num10;
				if (num8 == nth)
				{
					return;
				}
				if (nth < num8)
				{
					right = num8 - 1;
				}
				else
				{
					left = num8 + 1;
				}
			}
		}

		public bool TrySampleClosest(Vector3 point, float fullDistance, float zeroDistance, float scale, out int i0, out int i1, out int i2, out Vector3 bary, out float fade)
		{
			i0 = 0;
			i1 = 0;
			i2 = 0;
			bary = Vector3.zero;
			fade = 0f;
			if (m_root < 0)
			{
				return false;
			}
			float bestSq = zeroDistance * zeroDistance;
			int best = -1;
			Vector3 weights = Vector3.zero;
			Find(point, ref bestSq, ref best, ref weights);
			if (best < 0)
			{
				return false;
			}
			float num = Mathf.Sqrt(bestSq);
			float num2 = ((zeroDistance > fullDistance) ? (1f - Mathf.Clamp01((num - fullDistance) / (zeroDistance - fullDistance))) : ((num <= fullDistance) ? 1f : 0f));
			fade = num2 * scale;
			if (fade <= 0f)
			{
				return false;
			}
			i0 = m_triangles[best * 3];
			i1 = m_triangles[best * 3 + 1];
			i2 = m_triangles[best * 3 + 2];
			bary = weights;
			return true;
		}

		public Color Sample(Vector3 point, float fullDistance, float zeroDistance, float scale)
		{
			if (m_colors == null || !TrySampleClosest(point, fullDistance, zeroDistance, scale, out var i0, out var i1, out var i2, out var bary, out var fade))
			{
				return Color.clear;
			}
			Color32 c = m_colors[i0];
			Color32 c2 = m_colors[i1];
			Color32 c3 = m_colors[i2];
			const float inv255 = 1f / 255f;
			float r = (c.r * bary.x + c2.r * bary.y + c3.r * bary.z) * inv255 * fade;
			float g = (c.g * bary.x + c2.g * bary.y + c3.g * bary.z) * inv255 * fade;
			float b = (c.b * bary.x + c2.b * bary.y + c3.b * bary.z) * inv255 * fade;
			float a = (c.a * bary.x + c2.a * bary.y + c3.a * bary.z) * inv255;
			return new Color(r, g, b, a);
		}

		private static float SqrDistanceToNode(ref Node n, Vector3 p)
		{
			float num = ((p.x < n.minX) ? (n.minX - p.x) : ((p.x > n.maxX) ? (p.x - n.maxX) : 0f));
			float num2 = ((p.y < n.minY) ? (n.minY - p.y) : ((p.y > n.maxY) ? (p.y - n.maxY) : 0f));
			float num3 = ((p.z < n.minZ) ? (n.minZ - p.z) : ((p.z > n.maxZ) ? (p.z - n.maxZ) : 0f));
			return num * num + num2 * num2 + num3 * num3;
		}

		private unsafe void Find(Vector3 point, ref float bestSq, ref int best, ref Vector3 weights)
		{
			int* ptr = stackalloc int[64];
			int num = 0;
			ptr[num++] = m_root;
			while (num > 0)
			{
				int num2 = ptr[--num];
				Node node = m_nodes[num2];
				if (SqrDistanceToNode(ref node, point) >= bestSq)
				{
					continue;
				}
				if (node.count > 0)
				{
					int num3 = node.start + node.count;
					for (int i = node.start; i < num3; i++)
					{
						int num4 = m_order[i];
						Vector3 vector = m_vertices[m_triangles[num4 * 3]];
						Vector3 vector2 = m_vertices[m_triangles[num4 * 3 + 1]];
						Vector3 vector3 = m_vertices[m_triangles[num4 * 3 + 2]];
						Vector3 vector4 = ClosestWeights(point, vector, vector2, vector3);
						Vector3 vector5 = vector * vector4.x + vector2 * vector4.y + vector3 * vector4.z - point;
						float sqrMagnitude = vector5.sqrMagnitude;
						if (sqrMagnitude < bestSq)
						{
							bestSq = sqrMagnitude;
							best = num4;
							weights = vector4;
						}
					}
					continue;
				}
				float num5 = SqrDistanceToNode(ref m_nodes[node.left], point);
				float num6 = SqrDistanceToNode(ref m_nodes[node.right], point);
				if (num5 < num6)
				{
					if (num6 < bestSq && num < 64) ptr[num++] = node.right;
					if (num5 < bestSq && num < 64) ptr[num++] = node.left;
				}
				else
				{
					if (num5 < bestSq && num < 64) ptr[num++] = node.left;
					if (num6 < bestSq && num < 64) ptr[num++] = node.right;
				}
			}
		}

		private static Vector3 ClosestWeights(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
		{
			Vector3 vector = b - a;
			Vector3 vector2 = c - a;
			Vector3 rhs = p - a;
			float num = Vector3.Dot(vector, rhs);
			float num2 = Vector3.Dot(vector2, rhs);
			if (num <= 0f && num2 <= 0f)
			{
				return new Vector3(1f, 0f, 0f);
			}
			Vector3 rhs2 = p - b;
			float num3 = Vector3.Dot(vector, rhs2);
			float num4 = Vector3.Dot(vector2, rhs2);
			if (num3 >= 0f && num4 <= num3)
			{
				return new Vector3(0f, 1f, 0f);
			}
			float num5 = num * num4 - num3 * num2;
			if (num5 <= 0f && num >= 0f && num3 <= 0f)
			{
				float num6 = num / (num - num3);
				return new Vector3(1f - num6, num6, 0f);
			}
			Vector3 rhs3 = p - c;
			float num7 = Vector3.Dot(vector, rhs3);
			float num8 = Vector3.Dot(vector2, rhs3);
			if (num8 >= 0f && num7 <= num8)
			{
				return new Vector3(0f, 0f, 1f);
			}
			float num9 = num7 * num2 - num * num8;
			if (num9 <= 0f && num2 >= 0f && num8 <= 0f)
			{
				float num10 = num2 / (num2 - num8);
				return new Vector3(1f - num10, 0f, num10);
			}
			float num11 = num3 * num8 - num7 * num4;
			if (num11 <= 0f && num4 - num3 >= 0f && num7 - num8 >= 0f)
			{
				float num12 = (num4 - num3) / (num4 - num3 + (num7 - num8));
				return new Vector3(0f, 1f - num12, num12);
			}
			float num13 = 1f / (num11 + num9 + num5);
			float num14 = num9 * num13;
			float num15 = num5 * num13;
			return new Vector3(1f - num14 - num15, num14, num15);
		}
	}
}
