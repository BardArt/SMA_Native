using System;
using Assets.Base.BeachGirl.Controladores.Materiales.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques.Modificadores;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Sonido.Modificadores
{
	[RequireComponent(typeof(ISonidoBlending))]
	public class ModificadorDeBlendWeightPorBrilloDeParteFemale : ModificadorDeTouchingBlendingSound
	{
		[Serializable]
		public class Config
		{
			public float brilloToMinWeight;

			public float brilloToMaxWeight = 1f;

			public float minWeight;

			public float maxWeight = 1f;

			public float outPower = 1f;

			public float inPower = 1f;
		}

		private ControlladorDeFemalePielBrillo m_controllador;

		private bool m_controlladorExiste;

		public bool overrideValores;

		public ControlladorDeFemalePielBrillo.Weights overrideMods;

		public Config config = new Config();

		[SerializeField]
		private float m_lastMod;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_controllador = this.GetComponentEnRoot<ControlladorDeFemalePielBrillo>();
			m_controlladorExiste = m_controllador != null;
		}

		protected override void OnRegistrandoExtraData(EstimuloTactil toque, SonidoProductor other, SonidoBlendingExtraData extraData, object sender)
		{
			ControlladorDeFemalePielBrillo.Weights weights = ((!overrideValores && m_controlladorExiste) ? m_controllador.weights : overrideMods);
			float currentValue;
			switch (toque.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed))
			{
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.lengua:
				currentValue = 1f;
				break;
			case ParteDelCuerpoHumano.labios:
				currentValue = weights.labios;
				break;
			case ParteDelCuerpoHumano.pezones:
				currentValue = weights.pezones;
				break;
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.vag:
				currentValue = weights.vag;
				break;
			case ParteDelCuerpoHumano.ano:
				currentValue = weights.anus;
				break;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.orejas:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				currentValue = weights.body;
				break;
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
				currentValue = weights.head;
				break;
			default:
				throw new ArgumentOutOfRangeException(toque.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).ToString());
			}
			m_lastMod = ModificadorDeTouchingSound.Lerp(config.brilloToMinWeight, config.brilloToMaxWeight, config.minWeight, config.maxWeight, config.outPower, config.inPower, currentValue);
			extraData.SetValue(m_lastMod);
		}
	}
}
