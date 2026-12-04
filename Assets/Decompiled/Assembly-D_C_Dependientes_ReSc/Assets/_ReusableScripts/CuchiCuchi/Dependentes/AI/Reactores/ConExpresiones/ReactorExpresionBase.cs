using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.ControlladoresDeColoDePrioridad;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.ConExpresiones
{
	public abstract class ReactorExpresionBase<TCalculo> : ReactorACalculoDeEstimuloConParaReactor<TCalculo> where TCalculo : class, ICalculoDeEstimulo
	{
		public int prioridadParaController = 1;

		public float duracion = 1f;

		public float ojosInTiempoMod = 1.75f;

		public float ojosOutTiempoMod = 2f;

		public float bocaInVelocityMod = 0.1f;

		public float bocaOutVelocityMod = 0.2f;

		protected Personalidad m_Personalidad;

		protected ICharacterHablador m_hablador;

		protected Func<bool> NoEstaHalando;

		protected IFemaleCharacterIdleable m_FemaleCharacterIdleable;

		protected ControladorDeGestosDeBoca m_ControladorDeGestosDeBoca;

		protected OjosExpresionController m_OjosExpresionController;

		protected ControladorDeGestosConHombros m_ControladorDeGestosConHombros;

		protected ControladorDeGestosConCabeza m_ControladorDeGestosConCabeza;

		protected ControlladorDeGestosFacialesEmocionales m_ControlladorDeGestosFaciales;

		public float probabilidadPorExpresividad
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.expresividad);
				return traitScore switch
				{
					HumanTraitScore.normal => 1f, 
					HumanTraitScore.alto => 1.05f, 
					HumanTraitScore.muyAlto => 1.1f, 
					HumanTraitScore.bajo => 0.952381f, 
					HumanTraitScore.muyBajo => 0.9090909f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float GetPropUsoBocaPorMuecas(float mod)
		{
			HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.muecas);
			return traitScore switch
			{
				HumanTraitScore.normal => 0.5f * mod, 
				HumanTraitScore.alto => 0.725f * mod, 
				HumanTraitScore.muyAlto => 0.95f * mod, 
				HumanTraitScore.bajo => 0.275f * mod, 
				HumanTraitScore.muyBajo => 0.05f * mod, 
				_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
			};
		}

		public float GetPropUsoBodyPorMimicas(float mod)
		{
			HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.mimicas);
			return traitScore switch
			{
				HumanTraitScore.normal => 0.5f * mod, 
				HumanTraitScore.alto => 0.725f * mod, 
				HumanTraitScore.muyAlto => 0.95f * mod, 
				HumanTraitScore.bajo => 0.275f * mod, 
				HumanTraitScore.muyBajo => 0.05f * mod, 
				_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
			};
		}

		public float GetModPorExpresividad(float normalValue = 1f, float mod = 1f, float initialDistance = 0.1f)
		{
			HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.expresividad);
			return traitScore switch
			{
				HumanTraitScore.normal => normalValue * mod, 
				HumanTraitScore.alto => (normalValue + initialDistance) * mod, 
				HumanTraitScore.muyAlto => (normalValue + initialDistance * 2f) * mod, 
				HumanTraitScore.bajo => 1f / (normalValue + initialDistance) * mod, 
				HumanTraitScore.muyBajo => 1f / (normalValue + initialDistance * 2f) * mod, 
				_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
			};
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_OjosExpresionController = this.GetComponentEnCharacter<OjosExpresionController>();
			if (m_OjosExpresionController == null)
			{
				throw new ArgumentNullException("m_OjosExpresionController", "m_OjosExpresionController null reference.");
			}
			m_ControladorDeGestosDeBoca = this.GetComponentEnRoot<ControladorDeGestosDeBoca>();
			if (m_ControladorDeGestosDeBoca == null)
			{
				throw new ArgumentNullException("m_ControladorDeGestosDeBoca", "m_ControladorDeGestosDeBoca null reference.");
			}
			m_ControladorDeGestosConHombros = this.GetComponentEnRoot<ControladorDeGestosConHombros>();
			if (m_ControladorDeGestosConHombros == null)
			{
				throw new ArgumentNullException("m_ControladorDeGestosConHombros", "m_ControladorDeGestosConHombros null reference.");
			}
			m_ControladorDeGestosConCabeza = this.GetComponentEnRoot<ControladorDeGestosConCabeza>();
			if (m_ControladorDeGestosConCabeza == null)
			{
				throw new ArgumentNullException("m_ControladorDeGestosConCabeza", "m_ControladorDeGestosConCabeza null reference.");
			}
			m_ControlladorDeGestosFaciales = this.GetComponentEnRoot<ControlladorDeGestosFacialesEmocionales>();
			if (m_ControlladorDeGestosFaciales == null)
			{
				throw new ArgumentNullException("m_ControlladorDeGestosFaciales", "m_ControlladorDeGestosFaciales null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_FemaleCharacterIdleable = this.GetComponentEnRoot<IFemaleCharacterIdleable>();
			if (m_FemaleCharacterIdleable == null)
			{
				throw new ArgumentNullException("m_FemaleCharacterIdleable", "m_FemaleCharacterIdleable null reference.");
			}
			m_hablador = this.GetComponentEnRoot<ICharacterHablador>();
			if (m_hablador == null)
			{
				throw new ArgumentNullException("m_hablador", "m_hablador null reference.");
			}
			NoEstaHalando = () => !m_hablador.estaHablando;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(TCalculo calculo)
		{
			return probabilidadPorExpresividad;
		}
	}
}
