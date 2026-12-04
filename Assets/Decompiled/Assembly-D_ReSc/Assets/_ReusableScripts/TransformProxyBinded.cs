using System;
using UnityEngine;

namespace Assets._ReusableScripts
{
	[Serializable]
	public class TransformProxyBinded : IBindedTransform, IDisposable
	{
		protected TransformProxyBinded m_parent;

		protected Matrix4x4 referenceToLocal;

		public string name;

		string IBindedTransform.name => name;

		public Vector3 position => localToWorldMatrix.MultiplyPoint3x4(Vector3.zero);

		public Quaternion rotation
		{
			get
			{
				Matrix4x4 matrix4x = localToWorldMatrix;
				return Quaternion.LookRotation(matrix4x.MultiplyVector(Vector3.forward), matrix4x.MultiplyVector(Vector3.up));
			}
		}

		public Vector3 lossyScale => localToWorldMatrix.lossyScale;

		public Vector3 locaPosition => referenceToLocal.inverse.MultiplyPoint3x4(Vector3.zero);

		public Quaternion localRotation
		{
			get
			{
				Matrix4x4 inverse = referenceToLocal.inverse;
				return Quaternion.LookRotation(inverse.MultiplyVector(Vector3.forward), inverse.MultiplyVector(Vector3.up));
			}
		}

		public Vector3 localScale => referenceToLocal.lossyScale;

		public Matrix4x4 worldToLocalMatrix => localToWorldMatrix.inverse;

		public Matrix4x4 localToWorldMatrix
		{
			get
			{
				if (m_parent == null)
				{
					return referenceToLocal.inverse;
				}
				return m_parent.referenceToLocal.inverse * referenceToLocal.inverse;
			}
		}

		public TransformProxyBinded(Matrix4x4[] bindPoses, Transform[] bones, Transform original, SkinnedMeshRenderer skin)
		{
			if (original == null)
			{
				throw new ArgumentNullException("original", "original null reference.");
			}
			int num = Array.IndexOf(bones, original);
			if (num <= -1)
			{
				throw new InvalidOperationException();
			}
			referenceToLocal = bindPoses[num];
			name = original.name + "_Proxy";
			if (skin.transform.position != skin.rootBone.parent.position)
			{
				Debug.LogWarning("skin mesh render: " + skin.name + ", posiblemente des alineado");
			}
		}

		public TransformProxyBinded(Matrix4x4[] bindPoses, Transform[] bones, Transform original, Transform reference, TransformProxyBinded parent = null)
		{
			if (original == null)
			{
				throw new ArgumentNullException("original", "original null reference.");
			}
			int num = Array.IndexOf(bones, original);
			if (num <= -1)
			{
				throw new InvalidOperationException();
			}
			Matrix4x4 matrix4x = bindPoses[num];
			int num2 = Array.IndexOf(bones, reference);
			referenceToLocal = Math3dTvalle.LocalAToLocalB(bWorldToLocalMatrix: (num2 > -1) ? bindPoses[num2] : reference.worldToLocalMatrix, aLocalToWorldMatrix: matrix4x.inverse).inverse;
			name = original.name + "_Proxy";
			m_parent = parent;
		}

		public Vector3 InverseTransformPoint(Vector3 point)
		{
			return worldToLocalMatrix.MultiplyPoint3x4(point);
		}

		public void Dispose()
		{
		}

		public void Sync(Transform original, SkinnedMeshRenderer skin, TransformSyncFlags syncFlags)
		{
			if (skin.transform.position != skin.rootBone.parent.position)
			{
				Debug.LogWarning("skin mesh render: " + skin.name + ", posiblemente des alineado");
			}
			Sync(original, skin.transform, syncFlags);
		}

		public void Sync(Transform original, Transform reference, TransformSyncFlags syncFlags)
		{
			if (syncFlags != TransformSyncFlags.None)
			{
				Matrix4x4 matrix4x = Math3dTvalle.LocalAToLocalB(original, reference);
				Vector3 pos = locaPosition;
				Quaternion q = localRotation;
				Vector3 s = localScale;
				if (((int)syncFlags).HasFlag(1))
				{
					pos = matrix4x.MultiplyPoint3x4(Vector3.zero);
				}
				if (((int)syncFlags).HasFlag(1))
				{
					q = Quaternion.LookRotation(matrix4x.MultiplyVector(Vector3.forward), matrix4x.MultiplyVector(Vector3.up));
				}
				if (((int)syncFlags).HasFlag(2))
				{
					s = matrix4x.lossyScale;
				}
				Matrix4x4 identity = Matrix4x4.identity;
				identity.SetTRS(pos, q, s);
				referenceToLocal = identity.inverse;
			}
		}

		private static void DebugDraw(Matrix4x4 drawMatrix, Transform toWorld, Color color)
		{
			drawMatrix.MultiplyPoint3x4(Vector3.zero);
			Vector3 forward = drawMatrix.MultiplyVector(Vector3.forward);
			Vector3 upwards = drawMatrix.MultiplyVector(Vector3.up);
			Quaternion.LookRotation(forward, upwards);
		}
	}
}
