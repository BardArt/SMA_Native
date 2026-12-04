using Assets.TValle.BeachGirl.Runtime.IK;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.LookAt
{
	[RequireComponent(typeof(LookAtIK))]
	public sealed class ProveedorDeDataDeLookAtIK : CustomMonobehaviour, LookAtIK_TargetTransformer.IProveedorDeData
	{
		private LookAtIK m_LookAtIK;

		private Animator m_anim;

		[SerializeField]
		private EstadosDeBone headEstado = new EstadosDeBone();

		[SerializeField]
		private EstadosDeBone neckEstado = new EstadosDeBone();

		[SerializeField]
		private EstadosDeBone chestEstado = new EstadosDeBone();

		[SerializeField]
		private EstadosDeBone spineEstado = new EstadosDeBone();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_LookAtIK = GetComponent<LookAtIK>();
			m_anim = this.GetComponentEnRoot<Animator>();
			headEstado.Init(m_anim.GetBoneTransform(HumanBodyBones.Head), m_anim);
			neckEstado.Init(m_anim.GetBoneTransform(HumanBodyBones.Neck), m_anim);
			chestEstado.Init(m_anim.GetBoneTransform(HumanBodyBones.Chest), m_anim);
			spineEstado.Init(m_anim.GetBoneTransform(HumanBodyBones.Spine), m_anim);
		}

		public BoneState ObtenerChestPreIKEstado()
		{
			chestEstado.UpdatePreIKState();
			return chestEstado.preIK;
		}

		public BoneState ObtenerHeadPreIKEstado()
		{
			headEstado.UpdatePreIKState();
			return headEstado.preIK;
		}

		public BoneState ObtenerNeckPreIKEstado()
		{
			neckEstado.UpdatePreIKState();
			return neckEstado.preIK;
		}

		public BoneState ObtenerLastBonePreIKEstado()
		{
			if (m_LookAtIK.solver.headWeight > 0f)
			{
				headEstado.UpdateCurrentFramePreIKState();
				return headEstado.preIK;
			}
			chestEstado.UpdateCurrentFramePreIKState();
			return chestEstado.preIK;
		}

		public BoneState ObtenerSpinePreIKEstado()
		{
			spineEstado.UpdatePreIKState();
			return spineEstado.preIK;
		}

		public BoneState ObtenerHeadPostIKEstado()
		{
			headEstado.UpdatePostIKState();
			return headEstado.postIK;
		}

		public BoneState ObtenerNeckPostIKEstado()
		{
			neckEstado.UpdatePostIKState();
			return neckEstado.postIK;
		}

		public BoneState ObtenerLastBonePostIKEstado()
		{
			if (m_LookAtIK.solver.headWeight > 0f)
			{
				headEstado.UpdateCurrentFramePostIKState();
				return headEstado.postIK;
			}
			chestEstado.UpdateCurrentFramePostIKState();
			return chestEstado.postIK;
		}

		public BoneState ObtenerChestPostIKEstado()
		{
			chestEstado.UpdatePostIKState();
			return chestEstado.postIK;
		}

		public BoneState ObtenerSpinePostIKEstado()
		{
			spineEstado.UpdatePostIKState();
			return spineEstado.postIK;
		}
	}
}
