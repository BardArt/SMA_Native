using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.ParaReactores.OjosExpresion
{
	public sealed class ParaReactorCerrarOjoConSemen : ParaReactor
	{
		private OjosExpresionController m_Controllador;

		private FemaleSimpleAi m_FemaleSimpleAi;

		[SerializeField]
		private float m_duracion = 5f;

		public float tiempoModIn = 1f;

		public float tiempoModOut = 1f;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Controllador = this.GetComponentEnCharacter<OjosExpresionController>();
			m_FemaleSimpleAi = this.GetComponentEnCharacter<FemaleSimpleAi>();
			if (m_Controllador == null)
			{
				throw new ArgumentNullException("m_Controllador", "m_Controllador null reference.");
			}
			if (m_FemaleSimpleAi == null)
			{
				throw new ArgumentNullException("m_FemaleSimpleAi", "m_FemaleSimpleAi null reference.");
			}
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
			bool flag = m_FemaleSimpleAi.SemenSobreAny(ParteDelCuerpoHumano.globosOculares, Side.L);
			bool flag2 = m_FemaleSimpleAi.SemenSobreAny(ParteDelCuerpoHumano.globosOculares, Side.R);
			flag |= m_FemaleSimpleAi.SemenSobreAny(ParteDelCuerpoHumano.ojos, Side.L);
			flag2 |= m_FemaleSimpleAi.SemenSobreAny(ParteDelCuerpoHumano.ojos, Side.R);
			DecidirExpresiones(flag, flag2, out var l, out var r, out var lw, out var rw);
			bool flag3 = false;
			if (l.HasValue)
			{
				flag3 |= m_Controllador.Cambiar(l.Value, -1, m_duracion, ControllerPrioridadConfig.prioridad, lw * 100f, tiempoModIn, tiempoModOut);
			}
			if (r.HasValue)
			{
				flag3 |= m_Controllador.Cambiar(r.Value, -1, m_duracion, ControllerPrioridadConfig.prioridad, rw * 100f, tiempoModIn, tiempoModOut);
			}
			return flag3;
		}

		private void DecidirExpresiones(bool semenSobreL, bool semenSobreR, out OjosExpresionController.Tipo? l, out OjosExpresionController.Tipo? r, out float lw, out float rw)
		{
			l = null;
			r = null;
			lw = 0f;
			rw = 0f;
			if (semenSobreL && semenSobreR)
			{
				l = OjosExpresionController.Tipo.guiñarL;
				r = OjosExpresionController.Tipo.guiñarR;
				lw = 1f;
				rw = 0.2f;
				return;
			}
			if (semenSobreL)
			{
				l = OjosExpresionController.Tipo.guiñarL;
				lw = 1f;
			}
			if (semenSobreR)
			{
				r = OjosExpresionController.Tipo.guiñarR;
				rw = 1f;
			}
		}
	}
}
