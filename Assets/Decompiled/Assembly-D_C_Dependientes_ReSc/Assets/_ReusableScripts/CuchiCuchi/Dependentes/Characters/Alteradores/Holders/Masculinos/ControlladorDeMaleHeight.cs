using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.Bones.V2.Abstracts;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders.Masculinos
{
	public sealed class ControlladorDeMaleHeight : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class BoneModding
		{
			[SerializeField]
			[ReadOnlyUI]
			private BaseBone m_bone;

			public ModificadorDeFloat x;

			public ModificadorDeFloat y;

			public ModificadorDeFloat z;

			public bool isValid => m_bone != null;

			public void Init(Transform bone, ControlladorDeMaleHeight controllador)
			{
				if (!(bone == null))
				{
					m_bone = bone.GetComponentNotNull<BaseBone, BoneHijo>();
					x = m_bone.modificableDeScalaLocal.x.modificable.ObtenerModificadorNotNull(controllador);
					y = m_bone.modificableDeScalaLocal.y.modificable.ObtenerModificadorNotNull(controllador);
					z = m_bone.modificableDeScalaLocal.z.modificable.ObtenerModificadorNotNull(controllador);
					m_bone.controlaScalaLocal = true;
				}
			}

			public void Destroy()
			{
				x?.TryRemoverDeOwner();
				y?.TryRemoverDeOwner();
				z?.TryRemoverDeOwner();
			}
		}

		private Character m_character;

		private PuppetMaster m_puppet;

		[SerializeField]
		private BoneModding m_skeletonBoneModding = new BoneModding();

		[SerializeField]
		private BoneModding m_puppetBoneModding = new BoneModding();

		[SerializeField]
		private ValorFlotanteBaseLibre m_alturaModding = new ValorFlotanteBaseLibre();

		private CoolDown m_updateScalaCoolDown = new CoolDown();

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.lateUpdate3;

		public ValorFlotanteBaseLibre alturaModding => m_alturaModding;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_alturaModding.ForceNewValue(1f, normalizar: false);
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			if (!m_character.isAwaken)
			{
				m_character.ManualAwake();
			}
			m_puppet = m_character.GetComponentInChildren<PuppetMaster>();
			m_skeletonBoneModding.Init(m_character.rootBoneTransform, this);
			m_puppetBoneModding.Init(m_puppet?.transform, this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_skeletonBoneModding.Destroy();
			m_puppetBoneModding.Destroy();
		}

		public override void OnUpdateEvent1()
		{
			if (!m_updateScalaCoolDown.isOn)
			{
				float num = 1f;
				if (Singleton<ConfiguracionGeneralDeCheats>.instance.appearanceCheatActivated)
				{
					num = Mathf.Clamp(Singleton<ConfiguracionGeneralDeCheats>.instance.current.heroHeight, 0.1f, 10f);
				}
				float valor = m_alturaModding.valorCalculado * num;
				if (m_skeletonBoneModding.isValid)
				{
					m_skeletonBoneModding.x.valor.valor = valor;
					m_skeletonBoneModding.y.valor.valor = valor;
					m_skeletonBoneModding.z.valor.valor = valor;
				}
				if (m_puppetBoneModding.isValid)
				{
					m_puppetBoneModding.x.valor.valor = valor;
					m_puppetBoneModding.y.valor.valor = valor;
					m_puppetBoneModding.z.valor.valor = valor;
				}
				m_updateScalaCoolDown.ApplyNext(0.1f);
			}
		}
	}
}
