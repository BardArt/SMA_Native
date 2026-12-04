using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	public class BodyCollidersContraCharacter : CustomUpdatedMonobehaviourBase
	{
		private class Par
		{
			public Transform bone;

			public Collider collider;

			public void Sync()
			{
				collider.transform.SetPositionAndRotation(bone.position, bone.rotation);
				collider.transform.localScale = bone.lossyScale;
			}
		}

		[SerializeField]
		private float m_headRadius = 0.075f;

		[SerializeField]
		private float m_hipsRadius = 0.1f;

		[SerializeField]
		private float m_rodillasRadius = 0.055f;

		[SerializeField]
		private float m_spine1Radius = 0.1f;

		[SerializeField]
		private float m_spine2Radius = 0.1f;

		private List<Par> m_pares = new List<Par>();

		public override int updateEvent1Index => 53;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Animator componentInChildren = GetComponentInParent<Character>().GetComponentInChildren<Animator>();
			int characterController = Singleton<ConfiguracionGeneral>.instance.layers.characterController;
			Instanciar(base.transform, componentInChildren, HumanBodyBones.Hips, m_pares, characterController, m_hipsRadius);
			Instanciar(base.transform, componentInChildren, HumanBodyBones.LeftLowerLeg, m_pares, characterController, m_rodillasRadius);
			Instanciar(base.transform, componentInChildren, HumanBodyBones.RightLowerLeg, m_pares, characterController, m_rodillasRadius);
			Instanciar(base.transform, componentInChildren, HumanBodyBones.Head, m_pares, characterController, m_headRadius);
			Instanciar(base.transform, componentInChildren, HumanBodyBones.Spine, m_pares, characterController, m_spine1Radius);
			Instanciar(base.transform, componentInChildren, HumanBodyBones.Chest, m_pares, characterController, m_spine2Radius);
			SyncColliders();
		}

		private static void Instanciar(Transform transform, Animator anim, HumanBodyBones boneEnum, List<Par> result, int layer, float radius)
		{
			Transform bone = null;
			SphereCollider collider = null;
			Instanciar(transform, ref collider, ref bone, anim, boneEnum, result, layer);
			collider.radius = radius;
		}

		private static void Instanciar<TCollider>(Transform transform, ref TCollider collider, ref Transform bone, Animator anim, HumanBodyBones boneEnum, List<Par> result, int layer) where TCollider : Collider
		{
			bone = anim.GetBoneTransform(boneEnum);
			collider = transform.CreateChild(boneEnum.ToString()).gameObject.AddComponent<TCollider>();
			collider.gameObject.layer = layer;
			Par par = new Par();
			par.bone = bone;
			par.collider = collider;
			result.Add(par);
		}

		public void SyncColliders()
		{
			for (int i = 0; i < m_pares.Count; i++)
			{
				m_pares[i].Sync();
			}
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			SyncColliders();
		}
	}
}
