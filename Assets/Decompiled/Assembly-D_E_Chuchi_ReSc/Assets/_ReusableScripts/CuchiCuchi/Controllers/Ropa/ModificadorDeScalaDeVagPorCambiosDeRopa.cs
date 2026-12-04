using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.Bones.V2.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Ropa
{
	public sealed class ModificadorDeScalaDeVagPorCambiosDeRopa : CustomUpdatedMonobehaviourBase
	{
		public float maxEstrechuraHorizontal = 0.85f;

		public float maxEstrechuraVertical = 0.95f;

		private BaseBone m_bone;

		private ArmatureSkins m_ArmatureSkins;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Transform boneTransform = this.GetRoot().bodyAnimator.GetBoneTransform(Singleton<MapasDeHuesos>.instance.mapas.vagLabiaBonesMap.vagLabiaRoot);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("vagLabiaRootBone", "vagLabiaRootBone null reference.");
			}
			m_ArmatureSkins = this.GetComponentEnRoot<ArmatureSkins>();
			if (m_ArmatureSkins == null)
			{
				throw new ArgumentNullException("m_ArmatureSkins", "m_ArmatureSkins null reference.");
			}
			m_bone = boneTransform.GetComponentNotNull<BaseBone, BoneHijo>();
			m_bone.controlaScalaLocal = true;
			m_ArmatureSkins.skinAdded += M_ArmatureSkins_skinAdded;
			m_ArmatureSkins.skinShowed += M_ArmatureSkins_skinAdded;
			m_ArmatureSkins.skinRemoved += M_ArmatureSkins_skinRemoved;
			m_ArmatureSkins.skinHidden += M_ArmatureSkins_skinRemoved;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_ArmatureSkins)
			{
				m_ArmatureSkins.skinAdded -= M_ArmatureSkins_skinAdded;
				m_ArmatureSkins.skinShowed -= M_ArmatureSkins_skinAdded;
				m_ArmatureSkins.skinRemoved -= M_ArmatureSkins_skinRemoved;
				m_ArmatureSkins.skinHidden -= M_ArmatureSkins_skinRemoved;
			}
		}

		private void M_ArmatureSkins_skinAdded(ArmatureSkins arg1, Skin arg2)
		{
			PiezaDeRopaBase piezaDeRopaBase = arg2 as PiezaDeRopaBase;
			if (!(piezaDeRopaBase == null))
			{
				float valor = Mathf.Lerp(1f, maxEstrechuraVertical, piezaDeRopaBase.dataDeRopa.vagConfig.estrechuraVertical);
				float valor2 = Mathf.Lerp(1f, maxEstrechuraHorizontal, piezaDeRopaBase.dataDeRopa.vagConfig.estrechuraHorizontal);
				ModificadorDeFloat modificadorDeFloat = m_bone.modificableDeScalaLocal.x.modificable.ObtenerModificadorNotNull(arg2);
				ModificadorDeFloat modificadorDeFloat2 = m_bone.modificableDeScalaLocal.z.modificable.ObtenerModificadorNotNull(arg2);
				modificadorDeFloat.valor.valor = valor2;
				modificadorDeFloat2.valor.valor = valor;
			}
		}

		private void M_ArmatureSkins_skinRemoved(ArmatureSkins arg1, Skin arg2)
		{
			if (!(arg2 as PiezaDeRopaBase == null))
			{
				m_bone.modificableDeScalaLocal.x.modificable.RemoverModificador(arg2);
				m_bone.modificableDeScalaLocal.z.modificable.RemoverModificador(arg2);
			}
		}
	}
}
