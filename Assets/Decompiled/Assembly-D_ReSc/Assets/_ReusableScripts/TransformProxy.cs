using System;
using UnityEngine;

namespace Assets._ReusableScripts
{
	[Serializable]
	public class TransformProxy : ITransform, IDisposable
	{
		private bool disposedValue;

		protected Matrix4x4 localToWorldMatrix;

		public string name;

		public Vector3 localPosition;

		public Quaternion localRotation;

		public Vector3 localScale;

		public Vector3 position => localToWorldMatrix.MultiplyPoint3x4(Vector3.zero);

		public Quaternion rotation => localToWorldMatrix.rotation;

		public Vector3 lossyScale => localToWorldMatrix.lossyScale;

		Vector3 ITransform.localPosition
		{
			get
			{
				return localPosition;
			}
			set
			{
				localPosition = value;
			}
		}

		Quaternion ITransform.localRotation
		{
			get
			{
				return localRotation;
			}
			set
			{
				localRotation = value;
			}
		}

		Vector3 ITransform.localScale
		{
			get
			{
				return localScale;
			}
			set
			{
				localScale = value;
			}
		}

		public Matrix4x4 worldToLocalMatrix => localToWorldMatrix.inverse;

		Matrix4x4 ITransform.localToWorldMatrix => localToWorldMatrix;

		string ITransform.name => name;

		protected void Dispose(bool disposing)
		{
			if (!disposedValue)
			{
				disposedValue = true;
			}
		}

		public void Dispose()
		{
			Dispose(disposing: true);
		}

		public TransformProxy(Transform original)
		{
			if (original == null)
			{
				throw new ArgumentNullException("original", "original null reference.");
			}
			localToWorldMatrix = original.localToWorldMatrix;
			name = original.name + "_Proxy";
		}

		public TransformProxy(Transform other, Transform parent)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other", "other null reference.");
			}
			if (parent == null)
			{
				throw new ArgumentNullException("parent", "parent null reference.");
			}
			localPosition = parent.InverseTransformPoint(other.position);
			localRotation = Quaternion.Inverse(parent.rotation) * other.rotation;
			Quaternion quaternion = other.rotation;
			other.rotation = parent.rotation;
			Vector3 vector = parent.lossyScale;
			Vector3 vector2 = other.lossyScale;
			localScale = new Vector3(vector2.x / Mathf.Max(vector.x, 1E-05f), vector2.y / Mathf.Max(vector.y, 1E-05f), vector2.z / Mathf.Max(vector.z, 1E-05f));
			other.rotation = quaternion;
			localToWorldMatrix = other.localToWorldMatrix;
			name = other.name + "_Proxy";
		}

		public void SyncLocalModeTo(Transform hermano, TransformLocalSyncFlags syncFlags)
		{
			if (((int)syncFlags).HasFlag(1))
			{
				localPosition = hermano.localPosition;
			}
			if (((int)syncFlags).HasFlag(4))
			{
				localRotation = hermano.localRotation;
			}
			if (((int)syncFlags).HasFlag(2))
			{
				localScale = hermano.localScale;
			}
			Transform parent = hermano.parent;
			if (parent == null)
			{
				throw new NotSupportedException();
			}
			GetTRansWorldAtrib(parent, out var positionWorld, out var rotationWorld, out var lossyScaleWorld);
			localToWorldMatrix = Matrix4x4.identity;
			localToWorldMatrix.SetTRS(positionWorld, rotationWorld, lossyScaleWorld);
		}

		private void GetTRansWorldAtrib(Transform parent, out Vector3 positionWorld, out Quaternion rotationWorld, out Vector3 lossyScaleWorld)
		{
			try
			{
				Vector3 vector = parent.TransformPoint(localPosition);
				Quaternion quaternion = parent.rotation * localRotation;
				Matrix4x4 identity = Matrix4x4.identity;
				identity.SetTRS(vector, quaternion, parent.lossyScale);
				identity.SetColumn(0, new Vector4(identity.GetColumn(0).magnitude, 0f));
				identity.SetColumn(1, new Vector4(0f, identity.GetColumn(1).magnitude));
				identity.SetColumn(2, new Vector4(0f, 0f, identity.GetColumn(2).magnitude));
				identity.SetColumn(3, new Vector4(0f, 0f, 0f, 1f));
				lossyScaleWorld = identity.MultiplyPoint(localScale);
				positionWorld = vector;
				rotationWorld = quaternion;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public Vector3 InverseTransformPoint(Vector3 point)
		{
			return localToWorldMatrix.inverse.MultiplyPoint3x4(point);
		}

		public void Sync(Transform other, Transform parent, TransformSyncFlags syncFlags)
		{
			GetTRansWorldAtrib(parent, out var positionWorld, out var rotationWorld, out var lossyScaleWorld);
			if (((int)syncFlags).HasFlag(1))
			{
				localPosition = parent.InverseTransformPoint(other.position);
				positionWorld = other.position;
			}
			if (((int)syncFlags).HasFlag(4))
			{
				localRotation = Quaternion.Inverse(parent.rotation) * other.rotation;
				rotationWorld = other.rotation;
			}
			if (((int)syncFlags).HasFlag(2))
			{
				Quaternion quaternion = other.rotation;
				other.rotation = parent.rotation;
				Vector3 vector = parent.lossyScale;
				Vector3 vector2 = other.lossyScale;
				localScale = new Vector3(vector2.x / Mathf.Max(vector.x, 1E-05f), vector2.y / Mathf.Max(vector.y, 1E-05f), vector2.z / Mathf.Max(vector.z, 1E-05f));
				other.rotation = quaternion;
				lossyScaleWorld = vector2;
			}
			localToWorldMatrix = Matrix4x4.identity;
			localToWorldMatrix.SetTRS(positionWorld, rotationWorld, lossyScaleWorld);
		}
	}
}
