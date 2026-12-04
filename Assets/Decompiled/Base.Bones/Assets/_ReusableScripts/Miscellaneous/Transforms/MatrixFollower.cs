using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Transforms
{
	public sealed class MatrixFollower : MatrixFollowerBase
	{
		public enum ScaleMod
		{
			lossy,
			local,
			ignoreLocal
		}

		public Transform target;

		public bool customUpdate;

		public GlobalUpdater.UpdateType updateEvent;

		public ScaleMod scaleMod;

		public override GlobalUpdater.UpdateType? updateEvent1
		{
			get
			{
				if (customUpdate)
				{
					return null;
				}
				return updateEvent;
			}
		}

		public override void OnUpdateEvent1()
		{
			Follow();
		}

		public void Init()
		{
			InitTransformTarget();
		}

		protected override void Followed()
		{
		}

		protected override bool Following()
		{
			return target != null;
		}

		protected override void FollowingValidarMatrix(ref Matrix4x4 matrix)
		{
		}

		protected override Matrix4x4 GetLocalToWorldMatrix()
		{
			switch (scaleMod)
			{
			case ScaleMod.lossy:
				return target.localToWorldMatrix;
			case ScaleMod.local:
			{
				Matrix4x4 identity2 = Matrix4x4.identity;
				identity2.SetTRS(target.position, target.rotation, target.localScale);
				return identity2;
			}
			case ScaleMod.ignoreLocal:
			{
				Matrix4x4 identity = Matrix4x4.identity;
				identity.SetTRS(target.position, target.rotation, target.parent.lossyScale);
				return identity;
			}
			default:
				throw new ArgumentOutOfRangeException(scaleMod.ToString());
			}
		}
	}
}
