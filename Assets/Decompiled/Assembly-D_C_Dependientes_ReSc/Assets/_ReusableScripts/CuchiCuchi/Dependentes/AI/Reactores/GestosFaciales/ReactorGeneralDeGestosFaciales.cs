using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.GestosFaciales
{
	public sealed class ReactorGeneralDeGestosFaciales : ReactorGestosFacialesBase<ICalculoDeEstimulo>
	{
		private List<ControlladorDeGestosFacialesEmocionales.TipoDeExpresion> m_tiposTemp = new List<ControlladorDeGestosFacialesEmocionales.TipoDeExpresion>();

		private List<float> m_modsTemp = new List<float>();

		protected override bool CalculoEsValido(ICalculoDeEstimulo calculo)
		{
			if (calculo is ICalculoDeEstimuloVisual calculoDeEstimuloVisual)
			{
				if (calculoDeEstimuloVisual.estimulo.tipo == DireccionDeEstimulo.recibida && calculoDeEstimuloVisual.estimulo.angleDesdePuntoVisual > 45f)
				{
					return false;
				}
				if (calculoDeEstimuloVisual.estimulo.tipo == DireccionDeEstimulo.dada && !calculoDeEstimuloVisual.estimulanteParte.EsPenetrador() && calculoDeEstimuloVisual.estimulanteParte != ParteQuePuedeEstimular.semen)
				{
					return false;
				}
			}
			return true;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			if (calculo.causoMaxValue)
			{
				return 0f;
			}
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			if (calculo.causoMaxValue)
			{
				return 100000000f;
			}
			return 1f;
		}

		protected override bool ReaccionarCalculoBlokeandoParaReactor(ICalculoDeEstimulo calculo, out float blokearTiempo)
		{
			try
			{
				ICalculoDeEstimuloCoitalHole obj = calculo as ICalculoDeEstimuloCoitalHole;
				float w = WeightPorEmocion(calculo);
				WeightPorPartes(calculo, ref w);
				ICalculoDeEstimuloConEstado obj2 = calculo as ICalculoDeEstimuloConEstado;
				float t = 0f;
				if (obj2 != null)
				{
					ReactorSegundario.GetEstadoConMasEstimuloTotal(calculo, out var estado);
					t = estado.severidadConPost.OutPow(1.25f);
					w = Mathf.Lerp(w * 0.75f, w, t);
				}
				if (obj != null)
				{
					w = w.OutPow(Mathf.Lerp(1f, 1.5f, t));
				}
				if (calculo is ICalculoDeEstimuloVisual calculoDeEstimuloVisual)
				{
					w *= Mathf.InverseLerp(90f, 0f, calculoDeEstimuloVisual.estimulo.angleDesdePuntoVisual).OutPow(3f);
				}
				if (calculo.causoMaxValue)
				{
					w = 1f;
				}
				if (config.durationRandom >= config.duration)
				{
					throw new InvalidOperationException();
				}
				float duracion = (blokearTiempo = config.duration + UnityEngine.Random.Range(0f - config.durationRandom, config.durationRandom) * base.duracionModPorExpresividad);
				bool flag = false;
				Parcer(calculo, calculo.emocion.reaccion, m_tiposTemp, m_modsTemp);
				for (int i = 0; i < m_tiposTemp.Count; i++)
				{
					float num = m_modsTemp[i] * w;
					if (num > 0f)
					{
						flag = dependencias.controller.Cambiar(m_tiposTemp[i], duracion, num) || flag;
					}
				}
				return flag;
			}
			finally
			{
				m_tiposTemp.Clear();
				m_modsTemp.Clear();
			}
		}
	}
}
