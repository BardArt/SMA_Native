using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.ControlladoresDeColoDePrioridad;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters
{
	public class CharacterGestuable : AplicableCustomMonobehaviour, ICharacterGestuable
	{
		private ControladorDeGestosDeBoca m_ControladorDeGestosDeBoca;

		private ForcedUpdateId m_updateID;

		[ReadOnlyUI]
		[SerializeField]
		private CharacterEstadoDeBoca m_CharacterGestuableUsoDeBocaPorUser;

		[ReadOnlyUI]
		[SerializeField]
		private CharacterEstadoDeBoca m_CharacterGestuableUsoDeBocaReal;

		private Boca m_boca;

		private ICharacterRespirador m_ICharacterRespirador;

		[SerializeField]
		private ModificableDeBool m_bocaSelladaOverrideOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		[SerializeField]
		private ModificableDeBool m_bocaAbiertaOverrideOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		public ModificableDeBool bocaSelladaOverrideOR => m_bocaSelladaOverrideOR;

		public ModificableDeBool bocaAbiertaOverrideOR => m_bocaAbiertaOverrideOR;

		public CharacterEstadoDeBoca estadoDeBocaPorUser
		{
			get
			{
				if (!m_updateID.IsCurrent())
				{
					UpdateUsoDeBoca();
				}
				return m_CharacterGestuableUsoDeBocaPorUser;
			}
		}

		public CharacterEstadoDeBoca estadoDeBocaReal
		{
			get
			{
				if (!m_updateID.IsCurrent())
				{
					UpdateUsoDeBoca();
				}
				return m_CharacterGestuableUsoDeBocaReal;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ControladorDeGestosDeBoca = this.GetComponentEnRoot<ControladorDeGestosDeBoca>();
			m_ICharacterRespirador = this.GetComponentEnRoot<ICharacterRespirador>();
			m_boca = this.GetComponentEnRoot<Boca>();
			if (m_boca == null)
			{
				throw new ArgumentNullException("m_boca", "m_boca null reference.");
			}
			if (m_ICharacterRespirador == null)
			{
				throw new ArgumentNullException("m_ICharacterRespirador", "m_ICharacterRespirador null reference.");
			}
		}

		private void PorUser(bool bocaSellada, bool bocaAbierta)
		{
			if (bocaSellada || (m_boca.hole.isPenetrated && m_boca.presionEstaAislada))
			{
				m_CharacterGestuableUsoDeBocaPorUser = CharacterEstadoDeBoca.sellada;
			}
			else if (m_ICharacterRespirador.ahogado)
			{
				m_CharacterGestuableUsoDeBocaPorUser = CharacterEstadoDeBoca.abiertaSinEnergia;
			}
			else if (bocaAbierta || m_boca.hole.isPenetrated || m_ICharacterRespirador.canzado)
			{
				m_CharacterGestuableUsoDeBocaPorUser = CharacterEstadoDeBoca.abierta;
			}
			else
			{
				m_CharacterGestuableUsoDeBocaPorUser = CharacterEstadoDeBoca.None;
			}
		}

		private void Real(bool bocaSellada, bool bocaAbierta)
		{
			if (bocaSellada || m_boca.presionEstaAislada)
			{
				m_CharacterGestuableUsoDeBocaReal = CharacterEstadoDeBoca.sellada;
				return;
			}
			if (m_ICharacterRespirador.ahogado)
			{
				m_CharacterGestuableUsoDeBocaReal = CharacterEstadoDeBoca.abiertaSinEnergia;
				return;
			}
			if (bocaAbierta || m_boca.hole.isPenetrated || m_ICharacterRespirador.canzado)
			{
				m_CharacterGestuableUsoDeBocaReal = CharacterEstadoDeBoca.abierta;
				return;
			}
			ControladorDeGestosDeBoca.Orden orden = m_ControladorDeGestosDeBoca.currentStado.FirstOrDefaultEjecutandose();
			if (orden == null)
			{
				m_CharacterGestuableUsoDeBocaReal = CharacterEstadoDeBoca.None;
			}
			else if (orden.tipoDeGesto.AbreLaBoca() && orden.weight > 0.333f)
			{
				m_CharacterGestuableUsoDeBocaReal = CharacterEstadoDeBoca.abierta;
			}
			else if (orden.tipoDeGesto.AprietaLaBoca() && orden.weight > 0.666f)
			{
				m_CharacterGestuableUsoDeBocaReal = CharacterEstadoDeBoca.sellada;
			}
			else
			{
				m_CharacterGestuableUsoDeBocaReal = CharacterEstadoDeBoca.None;
			}
		}

		public void UpdateUsoDeBoca()
		{
			bool bocaSellada = m_bocaSelladaOverrideOR.Or(valor: false);
			bool bocaAbierta = m_bocaAbiertaOverrideOR.Or(valor: false);
			PorUser(bocaSellada, bocaAbierta);
			Real(bocaSellada, bocaAbierta);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Recalculate Estados"
			};
		}

		protected override void OnAplicar2()
		{
			UpdateUsoDeBoca();
		}
	}
}
