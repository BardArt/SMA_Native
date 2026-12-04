using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.OjosExpresion
{
	public sealed class ReactorCerrarOjosOnGolpe : ReacctorConExpresionDeOjos<ICalculoDeEstimulo>
	{
		[Serializable]
		public class Configuracion
		{
			public float tiempoPromedioCerrados = 0.7f;

			public float tiempoModIn = 0.75f;

			public float tiempoModOut = 2f;
		}

		public Configuracion configuracion = new Configuracion();

		protected sealed override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.coolDownGeneral = 0.1f;
			baseConfig.probabilidadPorSegundo = 100f;
			baseConfig.prioridad = Prioridad.extraAlta;
		}

		protected sealed override bool CalculoEsValido(ICalculoDeEstimulo calculo)
		{
			if (calculo.tipo == TipoDeCalculoDeEstimulo.frame)
			{
				return calculo.tag == "golpe";
			}
			return false;
		}

		protected sealed override float CoolDownModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}

		protected override bool ReaccionarCalculoBlokeandoParaReactor(ICalculoDeEstimulo calculo, out float blokearTiempo)
		{
			float num = 100f.Random(0.6f);
			float duracion = (blokearTiempo = configuracion.tiempoPromedioCerrados.Random(0.75f)) * Mathf.InverseLerp(0f, 100f, num).InPow(5f);
			return m_OjosExpresionController.Cambiar(OjosExpresionController.Tipo.cerrar, int.MaxValue, duracion, ControllerPrioridadConfig.prioridad, num, configuracion.tiempoModIn, configuracion.tiempoModOut);
		}
	}
}
