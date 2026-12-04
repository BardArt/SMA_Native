using System;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Calculadores.Abstracts;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Calculadores
{
	public class PlacerMalePorVistas : CalculadorDeCambioDeEmocionPorEstimulo
	{
		[Serializable]
		public class SimpleConfig
		{
			public float generacion = 8f;

			public float maxEmocion = 30f;
		}

		[SerializeField]
		private MiradasEnFrameDeMain m_vistas;

		[SerializeField]
		private SimpleConfig m_SimpleConfig = new SimpleConfig();

		[SerializeField]
		[ReadOnlyUI]
		private float m_generacionEnFrame;

		public override bool cambiosExisteEnFrame => m_generacionEnFrame > 0f;

		protected override void Updating(float deltaTime)
		{
			m_generacionEnFrame = 0f;
		}

		protected override void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, float deltaTime)
		{
			float total = base.emo.value.total;
			if (!(total > m_SimpleConfig.maxEmocion) && m_vistas.frameMiradasDeParteEstimulante.TryGetValue(256, out var value))
			{
				m_generacionEnFrame += m_SimpleConfig.generacion * ModPorParteEstimulada(value.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed));
				m_generacionEnFrame *= deltaTime;
				generadoNoLimitado = m_generacionEnFrame;
				generadoLimitado = Mathf.Clamp(Mathf.Clamp(total + generadoNoLimitado, 0f, m_SimpleConfig.maxEmocion) - total, 0f, generadoNoLimitado);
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
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.orejas:
				return 0f;
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.piernas:
				return 0f;
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.lengua:
				return 0.25f;
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
				return 1f;
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
				return 1.1f;
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
				return 1.2f;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}
	}
}
