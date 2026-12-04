using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.TValle.SystemasConstraints.RunTime.FixTransformConstraints.Abstracts
{
	internal class TransformsData : IDisposable
	{
		public TransformAccessArray constraintsAccess;

		private static ProfilerMarker MOVE_DATA_TRANSFORMARRAYS = new ProfilerMarker("SystemaStretchTo.MoverArrayData");

		public JobHandle UpdateData(JobHandle dependsOn)
		{
			return dependsOn;
		}

		public void UpdateUserTransforms(int index, Transform constraint)
		{
			try
			{
				constraintsAccess[index] = constraint;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void Dispose()
		{
			constraintsAccess.Dispose();
		}

		public void OnUsersChanged(Singleton systema, int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			TransformAccessArray to = new TransformAccessArray(usersCount);
			while (usersCount > to.length)
			{
				to.Add(null);
			}
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					UsuariosDeSystemaHandles.MoverArrayData(constraintsAccess, to, usersWentFromToIndexes, usersWentFromToIndexesCount);
				}
				Dispose();
			}
			constraintsAccess = to;
			if (constraintsAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
		}
	}
}
