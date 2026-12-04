using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Calculadores.Abstracts;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Calculadores
{
	public class PlacerMalePorToques : CalculadorDeCambioDeEmocionPorEstimulo
	{
		[Serializable]
		public class SimpleConfig
		{
			public float generacion = 40f;

			public float incrementoAtMaxPlacerV2 = 4f;

			public RangeValueV2 intervaloDeGeneracionV5 = new RangeValueV2(0.01f, 0.25f);

			public float promedioModV2 = 0.66f;

			public float modPorEncima = 1f;

			public float modPorDebajo;
		}

		[SerializeField]
		private TouchesEnFrameDeMain m_toques;

		[SerializeField]
		private SimpleConfig m_SimpleConfig = new SimpleConfig();

		[SerializeField]
		private ModificableDeFloat m_intervaloExpancionModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_intervaloIncrementoModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_generacionModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_maxPlacerDePartesModificable = new ModificableDeFloat(1f);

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
			if (m_toques == null)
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
			float total = emocion.value.total;
			generadoNoLimitado = 0f;
			generadoLimitado = 0f;
			m_currentIntervalo = m_SimpleConfig.intervaloDeGeneracionV5;
			m_currentIntervalo.Expandir(m_intervaloExpancionModificable.ModificarValor(1f));
			m_currentIntervalo.Increase(m_intervaloIncrementoModificable.ModificarValor(1f));
			float generacion = m_generacionModificable.ModificarValor(m_SimpleConfig.generacion);
			float t = emocion.value.mod.InPow(2f);
			m_currentIntervalo.Increase(Mathf.Lerp(1f, m_SimpleConfig.incrementoAtMaxPlacerV2, t));
			if (m_toques.frameTouchAFemalesDeParteEstimulante.Count <= 0)
			{
				return;
			}
			float maxEmocionMod = m_maxPlacerDePartesModificable.ModificarValor(1f);
			for (int i = 0; i < ParteQuePuedeEstimularHelper.partesQPuedenEstimularPorPrioridadDESC.Count; i++)
			{
				ParteQuePuedeEstimular parteQuePuedeEstimular = ParteQuePuedeEstimularHelper.partesQPuedenEstimularPorPrioridadDESC[i];
				if (m_toques.frameTouchAFemalesDeParteEstimulante.TryGetValue((0, (int)parteQuePuedeEstimular), out (EstimuloTactil, (EstimuloTactil, int)) value))
				{
					m_generacionEnFrame += ProcesarDados(value.Item1, parteQuePuedeEstimular, m_currentIntervalo, total, ref generadoNoLimitado, ref generadoLimitado, deltaTime, generacion, maxEmocionMod);
				}
				if (m_toques.frameTouchAFemalesDeParteEstimulante.TryGetValue((1, (int)parteQuePuedeEstimular), out (EstimuloTactil, (EstimuloTactil, int)) _))
				{
					m_generacionEnFrame += ProcesarRecibidas(value.Item2.Item1, parteQuePuedeEstimular, m_currentIntervalo, total, ref generadoNoLimitado, ref generadoLimitado, deltaTime, generacion, maxEmocionMod);
				}
			}
		}

		private float ProcesarRecibidas(EstimuloTactil estimulo, ParteQuePuedeEstimular p, RangeValueV2 intervalo, float emocionValor, ref float generadoNoLimitado, ref float generadoLimitado, float deltaTime, float generacion, float maxEmocionMod)
		{
			ParteDelCuerpoHumano parte = estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed);
			float max = MaxEmocionPorParteEstimuladaRecibida(parte) * MaxEmocionModPorParteEstimulanteRecibida(p) * maxEmocionMod;
			float num = UmbralBasico.Calcular(estimulo.velocidadRelativaEmuladaMaxima, deltaTime, UmbralBasico.TipoDeCambio.porSegundo, intervalo, generacion, SpotBonuses.none, m_SimpleConfig.promedioModV2, m_SimpleConfig.modPorEncima, m_SimpleConfig.modPorDebajo).estimulacionGeneradaEnFrame * ModPorParteEstimulanteRecibida(p) * ModDeGeneracionPorParteEstimuladaRecibida(parte);
			float num2 = Mathf.Clamp(Mathf.Clamp(emocionValor + generadoLimitado + num, 0f, max) - emocionValor, 0f, num);
			generadoNoLimitado += num;
			generadoLimitado += num2;
			return num;
		}

		private float ProcesarDados(EstimuloTactil estimulo, ParteQuePuedeEstimular p, RangeValueV2 intervalo, float emocionValor, ref float generadoNoLimitado, ref float generadoLimitado, float deltaTime, float generacion, float maxEmocionMod)
		{
			ParteDelCuerpoHumano parte = estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed);
			float max = MaxEmocionPorParteEstimulanteDada(p) * MaxEmocionModPorParteEstimuladaDada(parte) * maxEmocionMod;
			float num = UmbralBasico.Calcular(estimulo.velocidadRelativaEmuladaMaxima, deltaTime, UmbralBasico.TipoDeCambio.porSegundo, intervalo, generacion, SpotBonuses.none, m_SimpleConfig.promedioModV2, m_SimpleConfig.modPorEncima, m_SimpleConfig.modPorDebajo).estimulacionGeneradaEnFrame * ModPorParteEstimulanteDada(p) * ModDeGeneracionPorParteEstimuladaDada(parte);
			float num2 = Mathf.Clamp(Mathf.Clamp(emocionValor + generadoLimitado + num, 0f, max) - emocionValor, 0f, num);
			generadoNoLimitado += num;
			generadoLimitado += num2;
			return num;
		}

		private float ModPorParteEstimulanteRecibida(ParteQuePuedeEstimular parte)
		{
			switch (parte)
			{
			case ParteQuePuedeEstimular.None:
				return 0f;
			case ParteQuePuedeEstimular.ojos:
				return 0f;
			case ParteQuePuedeEstimular.noEspecificada:
				return 0.5f;
			case ParteQuePuedeEstimular.propSexToy:
				return 0.8f;
			case ParteQuePuedeEstimular.dedo:
				return 0.9f;
			case ParteQuePuedeEstimular.manos:
				return 1f;
			case ParteQuePuedeEstimular.piernas:
				return 1.1f;
			case ParteQuePuedeEstimular.torzo:
				return 1.1f;
			case ParteQuePuedeEstimular.boca:
				return 1.2f;
			case ParteQuePuedeEstimular.pene:
			case ParteQuePuedeEstimular.lengua:
			case ParteQuePuedeEstimular.semen:
				return 1.25f;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		private float MaxEmocionPorParteEstimuladaRecibida(ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.orejas:
				return 25f;
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.pies:
				return 40f;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.hombligo:
				return 60f;
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.perineo:
				return 80f;
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.testiculos:
				return 100f;
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.pene:
				return 999f;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		private float MaxEmocionModPorParteEstimulanteRecibida(ParteQuePuedeEstimular parte)
		{
			switch (parte)
			{
			case ParteQuePuedeEstimular.None:
				return 0f;
			case ParteQuePuedeEstimular.ojos:
				return 0f;
			case ParteQuePuedeEstimular.noEspecificada:
			case ParteQuePuedeEstimular.piernas:
			case ParteQuePuedeEstimular.manos:
			case ParteQuePuedeEstimular.propSexToy:
			case ParteQuePuedeEstimular.torzo:
			case ParteQuePuedeEstimular.dedo:
				return 1f;
			case ParteQuePuedeEstimular.boca:
				return 1.1f;
			case ParteQuePuedeEstimular.pene:
			case ParteQuePuedeEstimular.lengua:
			case ParteQuePuedeEstimular.semen:
				return 1.2f;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		private float ModDeGeneracionPorParteEstimuladaRecibida(ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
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
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.orejas:
				return 0.33f;
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.piernas:
				return 0.75f;
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.pies:
				return 1f;
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.labiosVaginales:
				return 1.333f;
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return 1.666f;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		private float MaxEmocionModPorParteEstimuladaDada(ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.lengua:
				return 1.1f;
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
				return 1.25f;
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return 1.5f;
			default:
				return 1f;
			}
		}

		private float MaxEmocionPorParteEstimulanteDada(ParteQuePuedeEstimular parte)
		{
			return parte switch
			{
				ParteQuePuedeEstimular.None => 0f, 
				ParteQuePuedeEstimular.ojos => 0f, 
				ParteQuePuedeEstimular.noEspecificada => 25f, 
				ParteQuePuedeEstimular.propSexToy => 30f, 
				ParteQuePuedeEstimular.torzo => 35f, 
				ParteQuePuedeEstimular.piernas => 40f, 
				ParteQuePuedeEstimular.semen => 45f, 
				ParteQuePuedeEstimular.manos => 50f, 
				ParteQuePuedeEstimular.dedo => 55f, 
				ParteQuePuedeEstimular.boca => 60f, 
				ParteQuePuedeEstimular.lengua => 65f, 
				ParteQuePuedeEstimular.pene => 999f, 
				_ => throw new ArgumentOutOfRangeException(parte.ToString()), 
			};
		}

		private float ModPorParteEstimulanteDada(ParteQuePuedeEstimular parte)
		{
			return parte switch
			{
				ParteQuePuedeEstimular.None => 0f, 
				ParteQuePuedeEstimular.noEspecificada => 0.25f, 
				ParteQuePuedeEstimular.piernas => 0.3f, 
				ParteQuePuedeEstimular.manos => 1f, 
				ParteQuePuedeEstimular.pene => 1.25f * Mathf.Lerp(1f, Singleton<ConfiguracionGeneralDeCheats>.instance.heroPenisPlacerGainMod, base.emo.value.mod.OutPow(2f)), 
				ParteQuePuedeEstimular.propSexToy => 0.3f, 
				ParteQuePuedeEstimular.torzo => 0.35f, 
				ParteQuePuedeEstimular.lengua => 0.8f, 
				ParteQuePuedeEstimular.boca => 0.75f, 
				ParteQuePuedeEstimular.ojos => 0.001f, 
				ParteQuePuedeEstimular.semen => 0.2f, 
				ParteQuePuedeEstimular.dedo => 1.1f, 
				_ => throw new ArgumentOutOfRangeException(parte.ToString()), 
			};
		}

		private float ModDeGeneracionPorParteEstimuladaDada(ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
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
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.orejas:
				return 0.33f;
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.piernas:
				return 0.75f;
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return 1f;
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.labiosVaginales:
				return 1.333f;
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.lengua:
				return 1.666f;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}
	}
}
