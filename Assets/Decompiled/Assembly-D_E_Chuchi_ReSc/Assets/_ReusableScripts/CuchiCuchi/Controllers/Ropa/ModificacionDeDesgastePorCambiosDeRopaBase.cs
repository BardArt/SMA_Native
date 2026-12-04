using System;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Ropa
{
	[RequireComponent(typeof(IHoleDesgastable))]
	public abstract class ModificacionDeDesgastePorCambiosDeRopaBase : CustomUpdatedMonobehaviourBase
	{
		private IHoleDesgastable m_desgastable;

		private ArmatureSkins m_ArmatureSkins;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_desgastable = GetComponent<IHoleDesgastable>();
			m_ArmatureSkins = this.GetComponentEnRoot<ArmatureSkins>();
			if (m_ArmatureSkins == null)
			{
				throw new ArgumentNullException("m_ArmatureSkins", "m_ArmatureSkins null reference.");
			}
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

		protected abstract float ObtenerModificacionDeDesgaste(PiezaDeRopaBase pieza);

		private void M_ArmatureSkins_skinAdded(ArmatureSkins arg1, Skin arg2)
		{
			PiezaDeRopaBase piezaDeRopaBase = arg2 as PiezaDeRopaBase;
			if (!(piezaDeRopaBase == null))
			{
				m_desgastable.anchura.modificable.ObtenerModificadorNotNull(arg2).valor.valor = ObtenerModificacionDeDesgaste(piezaDeRopaBase);
			}
		}

		private void M_ArmatureSkins_skinRemoved(ArmatureSkins arg1, Skin arg2)
		{
			if (!(arg2 as PiezaDeRopaBase == null))
			{
				m_desgastable.anchura.modificable.RemoverModificador(arg2);
			}
		}
	}
}
