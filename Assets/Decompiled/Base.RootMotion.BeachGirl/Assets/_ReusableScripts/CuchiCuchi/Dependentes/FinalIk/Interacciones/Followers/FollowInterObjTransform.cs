using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Followers
{
	public class FollowInterObjTransform : InterObjIKPassMatrixFollower
	{
		public Transform target;

		protected override void LoadTarget()
		{
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
		}

		protected override bool Following()
		{
			return target != null;
		}

		protected override void Followed()
		{
		}

		protected override void FollowingValidarMatrix(ref Matrix4x4 matrix)
		{
		}

		protected override Matrix4x4 GetLocalToWorldMatrix()
		{
			return target.localToWorldMatrix;
		}
	}
}
