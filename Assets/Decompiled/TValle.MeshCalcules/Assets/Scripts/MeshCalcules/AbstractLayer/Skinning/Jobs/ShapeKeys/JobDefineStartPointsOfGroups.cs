using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs.ShapeKeys
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobDefineStartPointsOfGroups : IJob
	{
		public struct Grupo
		{
			public int vertIndex;

			public int start;

			public int end;

			public int cantidadDeShapeKeysQueTieneEsteVertice => end - (start - 1);
		}

		[ReadOnly]
		public int groupCount;

		[ReadOnly]
		public int vertexCount;

		[ReadOnly]
		public NativeArray<int> verticesDeSparcedIndicesPorVertices;

		public NativeArray<int> largoDeGrupos;

		public void Execute()
		{
			for (int i = 0; i < largoDeGrupos.Length; i++)
			{
				largoDeGrupos[i] = 0;
			}
			int length = verticesDeSparcedIndicesPorVertices.Length;
			if (length == 0)
			{
				return;
			}
			NativeList<Grupo> nativeList = new NativeList<Grupo>(vertexCount, Allocator.Temp);
			int num = verticesDeSparcedIndicesPorVertices[0];
			int start = 0;
			for (int j = 1; j < length; j++)
			{
				int num2 = verticesDeSparcedIndicesPorVertices[j];
				if (num2 != num || length - 1 == j)
				{
					Grupo value = new Grupo
					{
						start = start,
						end = j - 1
					};
					if (length - 1 == j)
					{
						value.end++;
					}
					value.vertIndex = num;
					nativeList.Add(in value);
					num = num2;
					start = j;
				}
			}
			int num3 = groupCount + 1;
			int num4;
			do
			{
				num3--;
				num4 = length / num3;
			}
			while (num4 == 0);
			int num5 = 0;
			for (int k = 0; k < num3; k++)
			{
				int num6 = 0;
				for (int l = num5; l < nativeList.Length; l++)
				{
					num6 += nativeList[l].cantidadDeShapeKeysQueTieneEsteVertice;
					if (num6 >= num4 || nativeList.Length - 1 == l)
					{
						num5 = l + 1;
						largoDeGrupos[k] = num6;
						break;
					}
				}
			}
			int num7 = 0;
			for (int m = 0; m < num3; m++)
			{
				num7 += largoDeGrupos[m];
			}
			if (num7 == length)
			{
				return;
			}
			throw new ArgumentException();
		}
	}
}
