using System;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public interface ITransform : IDisposable
	{
		Vector3 localPosition { get; set; }

		Quaternion localRotation { get; set; }

		Vector3 localScale { get; set; }

		Vector3 position { get; }

		Quaternion rotation { get; }

		Vector3 lossyScale { get; }

		Matrix4x4 worldToLocalMatrix { get; }

		Matrix4x4 localToWorldMatrix { get; }

		string name { get; }

		void SyncLocalModeTo(Transform hermano, TransformLocalSyncFlags syncFlags);

		void Sync(Transform other, Transform parent, TransformSyncFlags syncFlags);

		Vector3 InverseTransformPoint(Vector3 point);
	}
}
