using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.ParaReactores.OjosExpresion
{
	public sealed class ParaReactorCerrarOjosAlCoito : ParaReactor
	{
		private OjosExpresionController m_Controllador;

		private Personalidad m_Personalidad;

		private ControladoresBasicosDeFemale m_ControladoresBasicosDeFemale;

		[SerializeField]
		private float m_duracion = 5f;

		public float tiempoModIn = 1f;

		public float tiempoModOut = 1f;

		public float expresividadMod
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.expresividad);
				return traitScore switch
				{
					HumanTraitScore.normal => 1f, 
					HumanTraitScore.alto => 1.5f, 
					HumanTraitScore.muyAlto => 2f, 
					HumanTraitScore.bajo => 2f / 3f, 
					HumanTraitScore.muyBajo => 0.5f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Controllador = this.GetComponentEnCharacter<OjosExpresionController>();
			m_Personalidad = this.GetComponentEnCharacter<Personalidad>();
			m_ControladoresBasicosDeFemale = this.GetComponentEnCharacter<ControladoresBasicosDeFemale>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			if (m_Controllador == null)
			{
				throw new ArgumentNullException("m_Controllador", "m_Controllador null reference.");
			}
			if (m_ControladoresBasicosDeFemale == null)
			{
				throw new ArgumentNullException("m_ControladoresBasicosDeFemale", "m_ControladoresBasicosDeFemale null reference.");
			}
		}

		protected sealed override float ModificadorDeCoolDown(object arg)
		{
			return 1f;
		}

		protected override float ModificadorDeProbabilidadPorSegundo(object arg)
		{
			return expresividadMod;
		}

		protected sealed override bool ReaccionarArgumento(object arg)
		{
			if (!m_ControladoresBasicosDeFemale.bocaController.holeController.hole.isPenetrated && !m_ControladoresBasicosDeFemale.vagController.holeController.hole.isPenetrated && !m_ControladoresBasicosDeFemale.anusController.holeController.hole.isPenetrated)
			{
				return false;
			}
			Personalidad.Tipo tipo = m_Personalidad.ObtenerTipoMayorDeCurrentFrame(IgnorarEmociones: false);
			if (tipo == Personalidad.Tipo.pervertido || tipo == Personalidad.Tipo.exhibicionista)
			{
				return false;
			}
			return m_Controllador.Cambiar(OjosExpresionController.Tipo.cerrar, -1, m_duracion, ControllerPrioridadConfig.baja, 100f, tiempoModIn, tiempoModOut);
		}
	}
}
