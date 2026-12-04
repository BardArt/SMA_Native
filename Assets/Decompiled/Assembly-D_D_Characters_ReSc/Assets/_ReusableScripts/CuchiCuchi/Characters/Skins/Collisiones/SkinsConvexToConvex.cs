using System;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Collisiones
{
	public class SkinsConvexToConvex : AplicableBehaviour
	{
		[SerializeField]
		[ReadOnlyUI]
		private ConvexDynamicSkin m_ConvexDynamicSkin;

		[SerializeField]
		[ReadOnlyUI]
		private ManualCollisionBody m_ManualCollisionBody;

		[SerializeField]
		[ReadOnlyUI]
		private MeshCollider m_OwnCollider;

		private Rigidbody m_dynamic;

		private MassModifier m_masMod;

		public ConvexDynamicSkin skin => m_ConvexDynamicSkin;

		public Rigidbody dynamic => m_dynamic;

		public MeshCollider ownCollider => m_OwnCollider;

		public ManualCollisionBody manualCollisionBody => m_ManualCollisionBody;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
		}

		public void Init(int ownlayer, ConvexDynamicSkin skin)
		{
			if (skin == null)
			{
				throw new ArgumentNullException("skin", "skin null reference.");
			}
			if (!skin.isHitSkinInit)
			{
				throw new InvalidOperationException();
			}
			Transform tDynamic = base.transform.CreateChild(base.transform.name + "_Dynamic");
			tDynamic.position = skin.rigid.transform.position;
			tDynamic.rotation = skin.rigid.transform.rotation;
			TrasnformCopier trasnformCopier = tDynamic.gameObject.AddComponent<TrasnformCopier>();
			trasnformCopier.Init(copyScale: false, trasnformCopier.transform, skin.rigid.transform, GlobalUpdater.UpdateType.yieldFixedUpdate2);
			CopyCharacterTransfromAtribute copyCharacterTransfromAtribute = tDynamic.gameObject.AddComponent<CopyCharacterTransfromAtribute>();
			copyCharacterTransfromAtribute.copyScale = true;
			copyCharacterTransfromAtribute.Init(trasnformCopier.target);
			m_dynamic = tDynamic.gameObject.AddComponent<Rigidbody>();
			m_ManualCollisionBody = tDynamic.gameObject.AddComponent<ManualCollisionBody>();
			m_masMod = tDynamic.gameObject.AddComponent<MassModifier>();
			m_masMod.defaultMod = skin.rigid.GetComponent<MassModifier>()?.defaultMod ?? 1f;
			m_dynamic.constraints = RigidbodyConstraints.FreezeAll;
			m_ConvexDynamicSkin = skin;
			CopyColliders(firstTime: true);
			base.transform.ExecDeepChild(delegate
			{
				tDynamic.gameObject.layer = ownlayer;
			});
			CalculeMass();
			skin.onMeshColliderUpdated += Skin_onMeshColliderUpdated;
			Initialize();
		}

		private void Skin_onMeshColliderUpdated()
		{
			OnMeshColliderAltered();
		}

		private void CopyColliders(bool firstTime)
		{
			if (firstTime)
			{
				m_OwnCollider = ExtendedMonoBehaviour.CopyCollider(m_dynamic.gameObject, m_ConvexDynamicSkin.dynamicCollider);
			}
			else
			{
				ExtendedMonoBehaviour.CopyCollider(m_OwnCollider, m_ConvexDynamicSkin.dynamicCollider);
			}
		}

		public void CalculeMass()
		{
			m_dynamic.mass = m_ConvexDynamicSkin.rigid.mass;
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
		}

		protected virtual void OnMeshColliderAltered()
		{
			CopyColliders(firstTime: false);
			CalculeMass();
			m_masMod.defaultMod = m_ConvexDynamicSkin.rigid.GetComponent<MassModifier>()?.defaultMod ?? 1f;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (!quitting && m_ConvexDynamicSkin != null)
			{
				m_ConvexDynamicSkin.onMeshColliderUpdated -= Skin_onMeshColliderUpdated;
			}
		}
	}
}
