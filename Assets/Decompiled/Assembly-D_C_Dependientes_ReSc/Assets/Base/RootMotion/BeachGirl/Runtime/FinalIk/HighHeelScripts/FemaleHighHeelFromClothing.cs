using System;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.HighHeelScripts
{
	[RequireComponent(typeof(FemaleHighHeelSystem))]
	public class FemaleHighHeelFromClothing : CustomMonobehaviour
	{
		private FemaleHighHeelSystem m_FemaleHighHeelSystem;

		private ArmatureSkins m_ArmatureSkins;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_FemaleHighHeelSystem = GetComponent<FemaleHighHeelSystem>();
			m_ArmatureSkins = this.GetComponentEnRoot<ArmatureSkins>();
			if (m_ArmatureSkins == null)
			{
				throw new ArgumentNullException("m_ArmatureSkins", "m_ArmatureSkins null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_ArmatureSkins.skinRemoved += M_ArmatureSkins_skinRemoved;
			m_ArmatureSkins.skinHidden += M_ArmatureSkins_skinHidden;
			m_ArmatureSkins.skinAdded += M_ArmatureSkins_skinAdded;
			m_ArmatureSkins.skinShowed += M_ArmatureSkins_skinShowed;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_ArmatureSkins != null)
			{
				m_ArmatureSkins.skinRemoved -= M_ArmatureSkins_skinRemoved;
				m_ArmatureSkins.skinHidden -= M_ArmatureSkins_skinHidden;
				m_ArmatureSkins.skinAdded -= M_ArmatureSkins_skinAdded;
				m_ArmatureSkins.skinShowed -= M_ArmatureSkins_skinShowed;
			}
		}

		private void M_ArmatureSkins_skinShowed(ArmatureSkins arg1, Skin arg2)
		{
			AddHeelState(arg2);
		}

		private void M_ArmatureSkins_skinAdded(ArmatureSkins arg1, Skin arg2)
		{
			AddHeelState(arg2);
		}

		private void M_ArmatureSkins_skinHidden(ArmatureSkins arg1, Skin arg2)
		{
			RemoveHeelState(arg2);
		}

		private void M_ArmatureSkins_skinRemoved(ArmatureSkins arg1, Skin arg2)
		{
			RemoveHeelState(arg2);
		}

		private void RemoveHeelState(Skin skin)
		{
			PiezaDeRopaBase piezaDeRopaBase = skin as PiezaDeRopaBase;
			if (!(piezaDeRopaBase == null))
			{
				RemoveHeelState(piezaDeRopaBase);
			}
		}

		private void AddHeelState(Skin skin)
		{
			PiezaDeRopaBase piezaDeRopaBase = skin as PiezaDeRopaBase;
			if (!(piezaDeRopaBase == null))
			{
				AddHeelState(piezaDeRopaBase);
			}
		}

		private void RemoveHeelState(PiezaDeRopaBase ropa)
		{
			m_FemaleHighHeelSystem.heelHeight.RemoverModificador(ropa);
			m_FemaleHighHeelSystem.toeHeight.RemoverModificador(ropa);
			m_FemaleHighHeelSystem.heelPoseWeight.RemoverModificador(ropa);
			m_FemaleHighHeelSystem.toePoseWeight.RemoverModificador(ropa);
		}

		private void AddHeelState(PiezaDeRopaBase ropa)
		{
			ModificadorDeFloat modificadorDeFloat = m_FemaleHighHeelSystem.heelHeight.ObtenerModificadorNotNull(ropa);
			ModificadorDeFloat modificadorDeFloat2 = m_FemaleHighHeelSystem.toeHeight.ObtenerModificadorNotNull(ropa);
			modificadorDeFloat.valor.valor = ropa.dataDeRopa.shoesConfig.heelHeigth;
			modificadorDeFloat2.valor.valor = ropa.dataDeRopa.shoesConfig.toeHeigth;
			ModificadorDeFloat modificadorDeFloat3 = m_FemaleHighHeelSystem.heelPoseWeight.ObtenerModificadorNotNull(ropa);
			ModificadorDeFloat modificadorDeFloat4 = m_FemaleHighHeelSystem.toePoseWeight.ObtenerModificadorNotNull(ropa);
			modificadorDeFloat3.valor.valor = ropa.dataDeRopa.shoesConfig.heelPoseWeigth;
			modificadorDeFloat4.valor.valor = ropa.dataDeRopa.shoesConfig.toePoseWeigth;
		}
	}
}
