using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.OjosExpresion
{
	public sealed class ReactorCerrarOjosAlTocarOjos : ReacctorConExpresionDeOjos<ICalculoDeEstimuloTactil>
	{
		[Serializable]
		public class Configuracion
		{
			public float tiempoPromedioCerrados = 1.1f;

			public float tiempoModIn = 0.75f;

			public float tiempoModOut = 3f;
		}

		public Configuracion configuracion = new Configuracion();

		protected sealed override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.coolDownGeneral = 0.1f;
			baseConfig.probabilidadPorSegundo = 100f;
			baseConfig.prioridad = Prioridad.alta;
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloTactil calculo)
		{
			if (calculo.tipo != TipoDeCalculoDeEstimulo.frame)
			{
				return false;
			}
			if (ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false) == ParteDelCuerpoHumano.globosOculares)
			{
				return true;
			}
			if (calculo.estimulo.ContineParte(ParteDelCuerpoHumano.globosOculares))
			{
				return true;
			}
			if (calculo.estimulanteParte == ParteQuePuedeEstimular.semen && calculo.estimulo.ContineAlgunaDeEstasPartes(ParteDelCuerpoHumanoHelper.partesDeInteraccionRostro))
			{
				return true;
			}
			return false;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloTactil calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloTactil calculo)
		{
			return 1f;
		}

		protected override bool ReaccionarCalculoBlokeandoParaReactor(ICalculoDeEstimuloTactil calculo, out float blokearTiempo)
		{
			float num = 100f;
			float duracion = (blokearTiempo = configuracion.tiempoPromedioCerrados.Random(0.55f));
			switch (calculo.estimulo.side)
			{
			case Side.none:
			case Side.F:
			case Side.B:
				return m_OjosExpresionController.Cambiar(OjosExpresionController.Tipo.cerrar, 2147483646, duracion, ControllerPrioridadConfig.prioridad, num, configuracion.tiempoModIn, configuracion.tiempoModOut);
			case Side.L:
				m_OjosExpresionController.Cambiar(OjosExpresionController.Tipo.guiñarR, 0, duracion, ControllerPrioridadConfig.baja, (num * 0.333f).Random(0.333f), configuracion.tiempoModIn, configuracion.tiempoModOut);
				return m_OjosExpresionController.Cambiar(OjosExpresionController.Tipo.guiñarL, 2147483646, duracion, ControllerPrioridadConfig.prioridad, num, configuracion.tiempoModIn, configuracion.tiempoModOut);
			case Side.R:
				m_OjosExpresionController.Cambiar(OjosExpresionController.Tipo.guiñarL, 0, duracion, ControllerPrioridadConfig.baja, (num * 0.333f).Random(0.333f), configuracion.tiempoModIn, configuracion.tiempoModOut);
				return m_OjosExpresionController.Cambiar(OjosExpresionController.Tipo.guiñarR, 2147483646, duracion, ControllerPrioridadConfig.prioridad, num, configuracion.tiempoModIn, configuracion.tiempoModOut);
			default:
				throw new ArgumentOutOfRangeException(calculo.estimulo.side.ToString());
			}
		}
	}
}
