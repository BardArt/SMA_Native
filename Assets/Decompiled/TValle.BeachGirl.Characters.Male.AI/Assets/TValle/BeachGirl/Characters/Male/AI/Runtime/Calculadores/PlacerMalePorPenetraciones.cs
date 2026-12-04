using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Calculadores.Abstracts;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Calculadores
{
	public class PlacerMalePorPenetraciones : CalculadorDeCambioDeEmocionPorEstimulo
	{
		[Serializable]
		public class SimpleConfig
		{
			public float generacion = 60f;

			public float incrementoAtMaxPlacerV2 = 4f;

			public RangeValueV2 intervaloDeGeneracionV5 = new RangeValueV2(0.01f, 0.25f);

			public float promedioModV2 = 0.66f;

			public float modPorEncima = 1f;

			public float modPorDebajo;
		}

		[SerializeField]
		private ModificableDeFloat m_intervaloExpancionModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_intervaloIncrementoModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_generacionModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_maxPlacerDePartesModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private PenetracionesEnFrameDeMain m_penetraciones;

		[SerializeField]
		private SimpleConfig m_SimpleConfig = new SimpleConfig();

		[SerializeField]
		[ReadOnlyUI]
		private float m_generacionEnFrame;

		[ReadOnlyUI]
		[SerializeField]
		private RangeValueV2 m_currentIntervalo;

		public override bool cambiosExisteEnFrame => m_generacionEnFrame > 0f;

		public ModificableDeFloat intervaloExpancionModificable => m_intervaloExpancionModificable;

		public ModificableDeFloat intervaloIncrementoModificable => m_intervaloIncrementoModificable;

		public ModificableDeFloat generacionModificable => m_generacionModificable;

		public ModificableDeFloat maxPlacerDePartesModificable => m_maxPlacerDePartesModificable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_penetraciones == null)
			{
				throw new ArgumentNullException("m_penetraciones", "m_penetraciones null reference.");
			}
		}

		protected override void Updating(float deltaTime)
		{
			m_generacionEnFrame = 0f;
		}

		protected override void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, float deltaTime)
		{
			Emocion emocion = base.emo;
			float total = base.emo.value.total;
			generadoNoLimitado = 0f;
			generadoLimitado = 0f;
			m_currentIntervalo = m_SimpleConfig.intervaloDeGeneracionV5;
			m_currentIntervalo.Expandir(m_intervaloExpancionModificable.ModificarValor(1f));
			m_currentIntervalo.Increase(m_intervaloIncrementoModificable.ModificarValor(1f));
			float estimulacionQueGenera = m_generacionModificable.ModificarValor(m_SimpleConfig.generacion);
			float t = emocion.value.mod.InPow(2f);
			m_currentIntervalo.Increase(Mathf.Lerp(1f, m_SimpleConfig.incrementoAtMaxPlacerV2, t));
			if (m_penetraciones.framePenetracionesDeParteEstimulante.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < ParteQuePuedeEstimularHelper.partesQPuedenPenetrarPorPrioridadDESC.Count; i++)
			{
				ParteQuePuedeEstimular parteQuePuedeEstimular = ParteQuePuedeEstimularHelper.partesQPuedenEstimularPorPrioridadDESC[i];
				if (m_penetraciones.framePenetracionesDeParteEstimulante.TryGetValue((int)parteQuePuedeEstimular, out var value))
				{
					float worldScale;
					switch (parteQuePuedeEstimular)
					{
					case ParteQuePuedeEstimular.pene:
						worldScale = m_penetraciones.maleCharacter.peneDeCharacter.worldScale;
						break;
					case ParteQuePuedeEstimular.dedo:
						worldScale = m_penetraciones.maleCharacter.dedoPeneDeCharacter.worldScale;
						break;
					case ParteQuePuedeEstimular.propSexToy:
					case ParteQuePuedeEstimular.lengua:
						throw new NotImplementedException();
					default:
						throw new ArgumentOutOfRangeException(parteQuePuedeEstimular.ToString());
					}
					float valor = MaxEmocionPorParteEstimulante(parteQuePuedeEstimular);
					valor = m_maxPlacerDePartesModificable.ModificarValor(valor);
					float num = value.holePenetrado.worldScaleReal / worldScale;
					float num2 = UmbralBasico.Calcular(value.velocidadDeCambios.aperturaLocal * num + value.velocidadDeCambios.profundidadPeneLocal * num + value.velocidadDeCambios.centroDePuntosLocal * num, deltaTime, UmbralBasico.TipoDeCambio.porSegundo, m_currentIntervalo, estimulacionQueGenera, SpotBonuses.none, m_SimpleConfig.promedioModV2, m_SimpleConfig.modPorEncima, m_SimpleConfig.modPorDebajo).estimulacionGeneradaEnFrame * ModPorParteEstimulante(parteQuePuedeEstimular) * ModPorParteEstimulada(value.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed));
					float num3 = Mathf.Clamp(Mathf.Clamp(total + generadoLimitado + num2, 0f, valor) - total, 0f, num2);
					generadoNoLimitado += num2;
					generadoLimitado += num3;
					m_generacionEnFrame += num2;
				}
			}
		}

		private float MaxEmocionPorParteEstimulante(ParteQuePuedeEstimular parte)
		{
			return parte switch
			{
				ParteQuePuedeEstimular.None => 0f, 
				ParteQuePuedeEstimular.ojos => 0f, 
				ParteQuePuedeEstimular.propSexToy => 50f, 
				ParteQuePuedeEstimular.noEspecificada => 50f, 
				ParteQuePuedeEstimular.piernas => 50f, 
				ParteQuePuedeEstimular.torzo => 50f, 
				ParteQuePuedeEstimular.semen => 50f, 
				ParteQuePuedeEstimular.manos => 50f, 
				ParteQuePuedeEstimular.dedo => 75f, 
				ParteQuePuedeEstimular.boca => 75f, 
				ParteQuePuedeEstimular.lengua => 75f, 
				ParteQuePuedeEstimular.pene => 999f, 
				_ => throw new ArgumentOutOfRangeException(parte.ToString()), 
			};
		}

		private float ModPorParteEstimulante(ParteQuePuedeEstimular parte)
		{
			switch (parte)
			{
			case ParteQuePuedeEstimular.None:
			case ParteQuePuedeEstimular.noEspecificada:
			case ParteQuePuedeEstimular.piernas:
			case ParteQuePuedeEstimular.manos:
			case ParteQuePuedeEstimular.torzo:
			case ParteQuePuedeEstimular.ojos:
			case ParteQuePuedeEstimular.semen:
				return 0f;
			case ParteQuePuedeEstimular.propSexToy:
			case ParteQuePuedeEstimular.lengua:
			case ParteQuePuedeEstimular.boca:
			case ParteQuePuedeEstimular.dedo:
				return 0.333f;
			case ParteQuePuedeEstimular.pene:
				return 1f * Mathf.Lerp(1f, Singleton<ConfiguracionGeneralDeCheats>.instance.heroPenisPlacerGainMod, base.emo.value.mod.OutPow(2f));
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		private float ModPorParteEstimulada(ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return 0f;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.orejas:
				return 0f;
			case ParteDelCuerpoHumano.bocaInterno:
				return 0.75f;
			case ParteDelCuerpoHumano.vag:
				return 1f;
			case ParteDelCuerpoHumano.ano:
				return 1.25f;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}
	}
}
