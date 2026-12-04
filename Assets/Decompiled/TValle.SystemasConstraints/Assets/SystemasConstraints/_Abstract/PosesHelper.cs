using UnityEngine;

namespace Assets.SystemasConstraints._Abstract
{
	public static class PosesHelper
	{
		public static Vector3 Posicion(this Matrix4x4 mat)
		{
			return mat.GetColumn(3);
		}

		public static Quaternion Rotacion(this Matrix4x4 mat)
		{
			return Quaternion.LookRotation(mat.GetColumn(2), mat.GetColumn(1));
		}

		public static Vector3 Escala(this Matrix4x4 mat)
		{
			return new Vector3(mat.GetColumn(0).magnitude, mat.GetColumn(1).magnitude, mat.GetColumn(2).magnitude);
		}

		public static Matrix4x4 ProducirLocalPose(Matrix4x4 boneBindPose, Matrix4x4 parentBindPose)
		{
			return (boneBindPose * parentBindPose.inverse).inverse;
		}
	}
}
