using System;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.IK
{
	[Serializable]
	public class EstadosDeBone
	{
		public UpdateAutoId preID;

		public UpdateAutoId postID;

		public Transform bone;

		public Quaternion initialLocalRotation;

		public Vector3 initialLocalPosition;

		public BoneState initial;

		public BoneState preIK;

		public BoneState postIK;

		public void Init(Transform bone, Animator anim)
		{
			this.bone = bone;
			initial = new BoneState();
			initial.Init(bone, null, anim);
			preIK = new BoneState();
			preIK.Init(bone, initial, anim);
			postIK = new BoneState();
			postIK.Init(bone, initial, anim);
		}

		public void UpdateCurrentFramePreIKState()
		{
			if (!preID.IsCurrent())
			{
				UpdatePreIKState();
			}
		}

		public void UpdateCurrentFramePostIKState()
		{
			if (!postID.IsCurrent())
			{
				UpdatePostIKState();
			}
		}

		public void UpdatePreIKState()
		{
			preIK.Save();
			preID = UpdateAutoId.current;
		}

		public void UpdatePostIKState()
		{
			postIK.Save();
			postID = UpdateAutoId.current;
		}
	}
}
