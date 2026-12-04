using System;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public interface IBindedTransform : IDisposable
	{
		string name { get; }

		Vector3 position { get; }

		Quaternion rotation { get; }

		Vector3 lossyScale { get; }

		Matrix4x4 worldToLocalMatrix { get; }

		Matrix4x4 localToWorldMatrix { get; }

		Vector3 InverseTransformPoint(Vector3 point);
	}
}
