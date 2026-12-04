using System;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Cambiadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Personalidades.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.AI.Reactores.Emociones
{
	public class ReactorCambioDeConsentPorFotoSobrePartes : ReactorACalculoDeEstimulo<ICalculoDeEstimuloVisual>
	{
		private ConsentNecesario m_ConsentNecesario;

		private ConsentToHero m_ConsentToHero;

		private Personalidad m_Personalidad;

		private ConsentPorInteraciones m_ConsentPorInteraciones;

		private IntKeyFloatValueDictionary m_addiciones = new IntKeyFloatValueDictionary();

		private Character m_Char;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_ConsentToHero = this.GetComponentEnRoot<ConsentToHero>();
			if (m_ConsentToHero == null)
			{
				throw new ArgumentNullException("m_ConsentToHero", "m_ConsentToHero null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_ConsentNecesario = this.GetComponentEnRoot<ConsentNecesario>();
			if (m_ConsentNecesario == null)
			{
				throw new ArgumentNullException("m_ConsentNecesario", "m_ConsentNecesario null reference.");
			}
			m_ConsentPorInteraciones = this.GetComponentEnRoot<ConsentPorInteraciones>();
			if (m_ConsentPorInteraciones == null)
			{
				throw new ArgumentNullException("m_ConsentPorInteraciones", "m_ConsentPorInteraciones null reference.");
			}
			m_Char = this.GetComponentEnRoot<Character>();
			if (m_Char == null)
			{
				throw new ArgumentNullException("m_Char", "m_Char null reference.");
			}
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloVisual calculo)
		{
			if (calculo.tipo != TipoDeCalculoDeEstimulo.frame)
			{
				return false;
			}
			if (calculo.estimulo.tipoDeEstimuloVisual != TipoDeEstimuloVisual.fotografiada)
			{
				return false;
			}
			if (calculo.emocion.reaccion != ReaccionHumana.placer)
			{
				return false;
			}
			if (!YaAceptoModelaje())
			{
				return false;
			}
			m_ConsentNecesario.EsConsentidoMaximoConJerarquia(calculo, out var offsetMod);
			if (offsetMod < 0.5f)
			{
				return false;
			}
			return true;
		}

		private bool YaAceptoModelaje()
		{
			return MemoriaDeSMAModelosFemeninas.AceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, m_Char.ID_UnicoString);
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloVisual calculo)
		{
			if (m_ConsentPorInteraciones.alMaximo || m_ConsentToHero.valueAtMax)
			{
				return false;
			}
			MapaDePersonalidad personalidad = m_Personalidad.currentPersonalidad.personalidad;
			if (personalidad == null)
			{
				return false;
			}
			float num = personalidad.CurrentMaxConsentPorInteraciones() / 2f / (float)ParteDelCuerpoHumanoHelper.partesDeInteraccionFemenina.Count;
			float num2 = Mathf.InverseLerp(90f, 20f, calculo.estimulo.angleDesdePuntoVisual).OutPow(2f);
			if (num2 <= 0f)
			{
				return false;
			}
			float num3 = Mathf.InverseLerp(2f, 0.3f, calculo.estimulo.distancia).OutPow(2f);
			if (num3 <= 0f)
			{
				return false;
			}
			bool result = false;
			for (int i = 0; i < calculo.estimulo.partesDelCuerpoHumanoEstimuladas.Count; i++)
			{
				ParteDelCuerpoHumano key = calculo.estimulo.partesDelCuerpoHumanoEstimuladas[i];
				if (!m_addiciones.TryGetValue((int)key, out var value))
				{
					value = 0f;
					m_addiciones.Add((int)key, value);
				}
				if (!(value >= 1f))
				{
					float num4 = num2 * num3;
					float num5 = Mathf.Clamp(num4, 0f, 1f - value);
					if (!(num5 <= 0f))
					{
						m_ConsentPorInteraciones.Cambiar(num * num5, calculo);
						m_addiciones[(int)key] = Mathf.Clamp01(m_addiciones[(int)key] + num4);
						result = true;
					}
				}
			}
			return result;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloVisual calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloVisual calculo)
		{
			return 1f;
		}
	}
}
