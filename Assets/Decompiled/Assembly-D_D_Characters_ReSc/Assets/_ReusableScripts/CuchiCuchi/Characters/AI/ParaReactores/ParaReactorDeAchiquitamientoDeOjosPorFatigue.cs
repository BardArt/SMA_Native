using System;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.AI.ParaReactores
{
	public class ParaReactorDeAchiquitamientoDeOjosPorFatigue : ReactorPadre
	{
		private OjosExpresionController m_Controllador;

		private Character m_Character;

		public float tiempoModIn = 5f;

		public float tiempoModOut = 5f;

		[SerializeField]
		private float m_duracion = 30f;

		protected override bool puedeReaccionarANullos => true;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.probabilidadPorSegundo = 100f;
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = this.GetComponentEnCharacter<Character>();
			m_Controllador = this.GetComponentEnCharacter<OjosExpresionController>();
			if (m_Controllador == null)
			{
				throw new ArgumentNullException("m_Controllador", "m_Controllador null reference.");
			}
		}

		public override bool ReactorPadrePuedeReaccionar(ReactorPadre padre, object arg, out bool negarTodos)
		{
			negarTodos = false;
			return true;
		}

		protected sealed override bool ArgumentoEsValido(object arg)
		{
			return true;
		}

		protected sealed override float ModificadorDeCoolDown(object arg)
		{
			return 1f;
		}

		protected override float ModificadorDeProbabilidadPorSegundo(object arg)
		{
			return 1f;
		}

		protected sealed override bool ReaccionarArgumento(object arg)
		{
			float applyableFatigueMod = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, m_Character.ID_UnicoString, 2f);
			if (applyableFatigueMod <= 0f)
			{
				return false;
			}
			bool num = m_Controllador.Cambiar(OjosExpresionController.Tipo.achiquitar, -1, m_duracion, ControllerPrioridadConfig.baja, applyableFatigueMod * 100f, tiempoModIn, tiempoModOut);
			if (num)
			{
				baseConfig.coolDownGeneral = m_duracion * 0.333f;
			}
			return num;
		}
	}
}
