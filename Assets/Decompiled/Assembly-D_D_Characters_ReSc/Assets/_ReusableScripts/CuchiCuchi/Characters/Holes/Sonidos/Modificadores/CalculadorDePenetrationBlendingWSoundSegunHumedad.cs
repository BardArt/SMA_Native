using System;
using Assets.Base.BeachGirl.Controladores.Materiales.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.Holes.Sonidos;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos.Modificadores
{
	public class CalculadorDePenetrationBlendingWSoundSegunHumedad : CalculadorDePenetrationSoundBlendingW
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

		public bool overrideValores;

		public ControlladorDeFemalePielBrillo.Weights overrideMods;

		public Config config = new Config();

		private ControlladorDeFemalePielBrillo m_controllador;

		private bool m_controlladorExiste;

		[SerializeField]
		private float m_lastMod;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_controllador = this.GetComponentEnRoot<ControlladorDeFemalePielBrillo>();
			m_controlladorExiste = m_controllador != null;
		}

		protected override void OnCalculandoBlendingWeight(SonidoBlendingExtraData data, SonidoProductor productor, ReporductorDeSonidosConstantesDeHolePenetracion sender)
		{
			if (data != null)
			{
				ControlladorDeFemalePielBrillo.Weights weights = ((!overrideValores && m_controlladorExiste) ? m_controllador.weights : overrideMods);
				m_lastMod = ModificadorDeTouchingSound.Lerp(currentValue: base.parte switch
				{
					ParteDelCuerpoHumano.ano => weights.anus, 
					ParteDelCuerpoHumano.vag => weights.vag, 
					_ => throw new ArgumentOutOfRangeException(base.parte.ToString()), 
				}, valueToMin: config.brilloToMinWeight, valueToMax: config.brilloToMaxWeight, min: config.minWeight, max: config.maxWeight, outPower: config.outPower, inPower: config.inPower);
				data.SetValue(m_lastMod);
			}
		}
	}
}
