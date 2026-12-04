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

		private FixedList<Vector3> barycentric = new FixedList<Vector3>(MaxCount);

		public BuildBarycentrics(HairSettings settings)
		{
			this.settings = settings;
		}

		public void Build()
		{
			settings.RuntimeData.Barycentrics = new GpuBuffer<Vector3>(barycentric.Data, 12);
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
			settings.RuntimeData.Barycentrics.Dispose();
		}

		private void Gen(bool forceUpdate = false)
		{
			float num = 0.1f;
			int steps = 2;
			float num2 = 1f - num;
			float num3 = (1f - num2) * 0.5f;
			barycentric.Reset();
			Split(new Vector3(num2, num3, num3), new Vector3(num3, num2, num3), new Vector3(num3, num3, num2), steps);
			while (barycentric.Count < MaxCount)
			{
				Vector3 randomK = GetRandomK();
				if (!barycentric.Contains(randomK))
				{
					barycentric.Add(GetRandomK());
				}
			}
			settings.RuntimeData.Barycentrics.PushData();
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
			if (steps >= 0)
			{
				Split(b1, vector, b4, steps);
				Split(b2, vector, vector2, steps);
				Split(b3, vector2, b4, steps);
				Split(vector, vector2, b4, steps);
			}
		}

		private void TryAdd(Vector3 v)
		{
			if (!barycentric.Contains(v))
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
