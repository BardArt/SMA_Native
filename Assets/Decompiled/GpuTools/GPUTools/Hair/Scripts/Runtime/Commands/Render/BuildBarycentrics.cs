using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Common.Scripts.Tools;
using GPUTools.Common.Scripts.Tools.Commands;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Runtime.Commands.Render
{
	public class BuildBarycentrics : IBuildCommand
	{
		public static int MaxCount = 64;

		private readonly HairSettings settings;

		private FixedList<Vector3> barycentric = new FixedList<Vector3>(MaxCount * 2);

		private uint[] clumpIds = new uint[MaxCount * 2];

		private static Vector3[] evenRoots;

		public BuildBarycentrics(HairSettings settings)
		{
			this.settings = settings;
		}

		public void Build()
		{
			settings.RuntimeData.Barycentrics = new GpuBuffer<Vector3>(barycentric.Data, 12);
			settings.RuntimeData.HairClumpIds = new GpuBuffer<uint>(clumpIds, 4);
			Gen();
		}

		public void Dispatch()
		{
		}

		public void UpdateSettings()
		{
			Gen(forceUpdate: true);
		}

		public void Dispose()
		{
			settings.RuntimeData.Barycentrics?.Dispose();
			settings.RuntimeData.HairClumpIds?.Dispose();
		}

		private void Gen(bool forceUpdate = false)
		{
			float margin = 0.05f;
			int steps = 4;
			float dominant = 1f - margin * 2f;
			barycentric.Reset();
			Split(new Vector3(dominant, margin, margin), new Vector3(margin, dominant, margin), new Vector3(margin, margin, dominant), steps);
			while (barycentric.Count < MaxCount)
			{
				Vector3 randomK = GetRandomK();
				if (!barycentric.Contains(randomK))
				{
					barycentric.Add(randomK);
				}
			}

			Vector3[] roots = GetEvenRoots(MaxCount);
			for (int i = 0; i < MaxCount; i++)
			{
				barycentric.Add(roots[i]);
			}

			FillPackedClumpIds(barycentric.Data, MaxCount, clumpIds);
			settings.RuntimeData.Barycentrics.PushData();
			settings.RuntimeData.HairClumpIds.PushData();
		}

		public static Vector3[] GetEvenRoots(int count)
		{
			if (evenRoots != null && evenRoots.Length == count)
			{
				return evenRoots;
			}
			evenRoots = BuildEvenRoots(count);
			return evenRoots;
		}

		// Progressive farthest-point distribution in equilateral triangle coordinates so any prefix [0..N-1]
		// covers the scalp triangle evenly across all hair quality levels and distance LODs.
		private static Vector3[] BuildEvenRoots(int count)
		{
			int poolCount = count * 5;
			var rng = new System.Random(0x134d957);
			var candidates = new Vector3[poolCount];
			var cand2D = new Vector2[poolCount];
			const float sqrt3Over2 = 0.8660254f;

			for (int i = 0; i < poolCount; i++)
			{
				float u = (float)rng.NextDouble();
				float v = (float)rng.NextDouble();
				if (u + v > 1f)
				{
					u = 1f - u;
					v = 1f - v;
				}
				float w = 1f - u - v;
				// Pull slightly inward from triangle edges (margin 0.05, span 0.85) so roots stay well-formed.
				Vector3 b = new Vector3(0.05f + u * 0.85f, 0.05f + v * 0.85f, 0.05f + w * 0.85f);
				float invSum = 1f / (b.x + b.y + b.z);
				b *= invSum;
				candidates[i] = b;
				cand2D[i] = ToEquilateral2D(b, sqrt3Over2);
			}

			var result = new Vector3[count];
			var result2D = new Vector2[count];
			var used = new bool[poolCount];

			// Seed first root near triangle centroid.
			Vector2 centroid2D = ToEquilateral2D(new Vector3(1f / 3f, 1f / 3f, 1f / 3f), sqrt3Over2);
			int bestFirst = 0;
			float bestFirstDist = float.MaxValue;
			for (int i = 0; i < poolCount; i++)
			{
				float d = (cand2D[i] - centroid2D).sqrMagnitude;
				if (d < bestFirstDist)
				{
					bestFirstDist = d;
					bestFirst = i;
				}
			}
			used[bestFirst] = true;
			result[0] = candidates[bestFirst];
			result2D[0] = cand2D[bestFirst];

			var minDistSq = new float[poolCount];
			for (int i = 0; i < poolCount; i++)
			{
				minDistSq[i] = (cand2D[i] - result2D[0]).sqrMagnitude;
			}

			for (int k = 1; k < count; k++)
			{
				int best = -1;
				float bestScore = -1f;
				for (int i = 0; i < poolCount; i++)
				{
					if (used[i])
					{
						continue;
					}
					if (minDistSq[i] > bestScore)
					{
						bestScore = minDistSq[i];
						best = i;
					}
				}
				if (best < 0)
				{
					best = k % poolCount;
				}
				used[best] = true;
				result[k] = candidates[best];
				result2D[k] = cand2D[best];
				for (int i = 0; i < poolCount; i++)
				{
					if (used[i])
					{
						continue;
					}
					float d = (cand2D[i] - result2D[k]).sqrMagnitude;
					if (d < minDistSq[i])
					{
						minDistSq[i] = d;
					}
				}
			}

			return result;
		}

		private static Vector2 ToEquilateral2D(Vector3 b, float sqrt3Over2)
		{
			return new Vector2(b.y + 0.5f * b.z, b.z * sqrt3Over2);
		}

		private static void FillPackedClumpIds(Vector3[] data, int halfCount, uint[] dst)
		{
			const float sqrt3Over2 = 0.8660254f;
			int total = Mathf.Min(data.Length, dst.Length);
			int maxClumps = Mathf.Min(8, halfCount);
			var clump2D = new Vector2[maxClumps];
			for (int c = 0; c < maxClumps; c++)
			{
				clump2D[c] = ToEquilateral2D(data[halfCount + c], sqrt3Over2);
			}

			for (int i = 0; i < total; i++)
			{
				Vector2 p = ToEquilateral2D(data[i], sqrt3Over2);
				uint packed = 0u;
				int nearestIdx = 0;
				float nearestDist = float.MaxValue;
				for (int c = 0; c < maxClumps; c++)
				{
					float d = (clump2D[c] - p).sqrMagnitude;
					if (d < nearestDist)
					{
						nearestDist = d;
						nearestIdx = c;
					}
					packed |= ((uint)nearestIdx & 7u) << (c * 3);
				}
				dst[i] = packed;
			}
		}

		private void Split(Vector3 b1, Vector3 b2, Vector3 b3, int steps)
		{
			steps--;
			TryAdd(b1);
			TryAdd(b2);
			TryAdd(b3);
			Vector3 vector = (b1 + b2) * 0.5f;
			Vector3 vector2 = (b2 + b3) * 0.5f;
			Vector3 b4 = (b3 + b1) * 0.5f;
			if (steps >= 0 && barycentric.Count < MaxCount)
			{
				Split(b1, vector, b4, steps);
				Split(b2, vector, vector2, steps);
				Split(b3, vector2, b4, steps);
				Split(vector, vector2, b4, steps);
			}
		}

		private void TryAdd(Vector3 v)
		{
			if (barycentric.Count < MaxCount && !barycentric.Contains(v))
			{
				barycentric.Add(v);
			}
		}

		private Vector3 GetRandomK()
		{
			float num = Random.Range(0f, 1f);
			float num2 = Random.Range(0f, 1f);
			if (num + num2 > 1f)
			{
				num = 1f - num;
				num2 = 1f - num2;
			}
			float z = 1f - (num + num2);
			return new Vector3(num, num2, z);
		}
	}
}
