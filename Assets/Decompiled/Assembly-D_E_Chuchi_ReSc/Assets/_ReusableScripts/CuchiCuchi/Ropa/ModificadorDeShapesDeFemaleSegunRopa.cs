using System;
using Assets.Base.BeachGirl.Controladores.Shapes.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public sealed class ModificadorDeShapesDeFemaleSegunRopa : CustomMonobehaviour
	{
		private ArmatureSkins m_ArmatureSkins;

		private ControlladorDeShapeDePezonesFlat m_ControlladorDeShapeDePezonesFlat;

		private ControlladorDeShapeDeTipoDePezones m_ControlladorDeShapeDeTipoDePezones;

		public event Action<ModificadorDeShapesDeFemaleSegunRopa> pezonesUpdated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ArmatureSkins = this.GetComponentEnRoot<ArmatureSkins>();
			if (m_ArmatureSkins == null)
			{
				throw new ArgumentNullException("m_ArmatureSkins", "m_ArmatureSkins null reference.");
			}
			m_ControlladorDeShapeDePezonesFlat = this.GetComponentEnRoot<ControlladorDeShapeDePezonesFlat>();
			if (m_ControlladorDeShapeDePezonesFlat == null)
			{
				throw new ArgumentNullException("m_ControlladorDeShapeDePezonesFlat", "m_ControlladorDeShapeDePezonesFlat null reference.");
			}
			m_ControlladorDeShapeDeTipoDePezones = this.GetComponentEnRoot<ControlladorDeShapeDeTipoDePezones>();
			if (m_ControlladorDeShapeDeTipoDePezones == null)
			{
				throw new ArgumentNullException("m_ControlladorDeShapeDeTipoDePezones", "m_ControlladorDeShapeDeTipoDePezones null reference.");
			}
			m_ArmatureSkins.skinAdded += M_ArmatureSkins_skinAdded;
			m_ArmatureSkins.skinRemoved += M_ArmatureSkins_skinRemoved;
			m_ArmatureSkins.skinHidden += M_ArmatureSkins_skinHidden;
			m_ArmatureSkins.skinShowed += M_ArmatureSkins_skinShowed;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_ArmatureSkins != null)
			{
				m_ArmatureSkins.skinAdded -= M_ArmatureSkins_skinAdded;
				m_ArmatureSkins.skinRemoved -= M_ArmatureSkins_skinRemoved;
				m_ArmatureSkins.skinHidden -= M_ArmatureSkins_skinHidden;
				m_ArmatureSkins.skinShowed -= M_ArmatureSkins_skinShowed;
			}
		}

		private void M_ArmatureSkins_skinRemoved(ArmatureSkins arg1, Skin arg2)
		{
			PiezaDeRopaBase piezaDeRopaBase = arg2 as PiezaDeRopaBase;
			if (!(piezaDeRopaBase == null))
			{
				UpdatePezonShapes(piezaDeRopaBase, removing: true);
			}
		}

		private void M_ArmatureSkins_skinHidden(ArmatureSkins arg1, Skin arg2)
		{
			PiezaDeRopaBase piezaDeRopaBase = arg2 as PiezaDeRopaBase;
			if (!(piezaDeRopaBase == null))
			{
				UpdatePezonShapes(piezaDeRopaBase, removing: true);
			}
		}

		private void M_ArmatureSkins_skinAdded(ArmatureSkins arg1, Skin arg2)
		{
			PiezaDeRopaBase piezaDeRopaBase = arg2 as PiezaDeRopaBase;
			if (!(piezaDeRopaBase == null))
			{
				UpdatePezonShapes(piezaDeRopaBase, removing: false);
			}
		}

		private void M_ArmatureSkins_skinShowed(ArmatureSkins arg1, Skin arg2)
		{
			PiezaDeRopaBase piezaDeRopaBase = arg2 as PiezaDeRopaBase;
			if (!(piezaDeRopaBase == null))
			{
				UpdatePezonShapes(piezaDeRopaBase, removing: false);
			}
		}

		public void UpdatePezonShapes(PiezaDeRopaBase ropa, bool removing)
		{
			if (removing)
			{
				m_ControlladorDeShapeDeTipoDePezones.modificableGeneral.RemoverModificador(ropa);
				m_ControlladorDeShapeDePezonesFlat.GetModificablesDeShape(0).adicionable.RemoverModificador(ropa);
			}
			else
			{
				ModificadorDeFloat modificadorDeFloat = m_ControlladorDeShapeDeTipoDePezones.modificableGeneral.ObtenerModificadorNotNull(ropa);
				float valor = Mathf.InverseLerp(0f, 1f, ropa.dataDeRopa.senosConfig.modificadorDeShapeDePezonV2);
				modificadorDeFloat.valor.valor = valor;
				ModificadorDeFloat modificadorDeFloat2 = m_ControlladorDeShapeDePezonesFlat.GetModificablesDeShape(0).adicionable.ObtenerModificadorNotNull(ropa);
				float valor2 = Mathf.Lerp(0f, 100f, Mathf.InverseLerp(0f, -1f, ropa.dataDeRopa.senosConfig.modificadorDeShapeDePezonV2));
				modificadorDeFloat2.valor.valor = valor2;
			}
			this.pezonesUpdated?.Invoke(this);
		}
	}
}
