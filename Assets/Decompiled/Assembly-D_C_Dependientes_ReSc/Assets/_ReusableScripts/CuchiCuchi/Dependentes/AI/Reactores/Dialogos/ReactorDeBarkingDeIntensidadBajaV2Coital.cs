using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos.Abstract;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos.Clases;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Globales;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos
{
	public class ReactorDeBarkingDeIntensidadBajaV2Coital : ReactorDeBarkingBasicoConHandlerDeInteraccionEstimulante
	{
		public float tiempoMinimoDeSession = 4f;

		protected override bool EsCalculoEsValido(ICalculoDeInteracionEstimulante calculo)
		{
			if (m_ownerCharacterIdleable.enAutoInteraccionCoital)
			{
				return false;
			}
			if (calculo.emocion.reaccion != ReaccionHumana.decepcion)
			{
				return false;
			}
			ICalculoDeEstimuloCoitalHoleVeloz calculoDeEstimuloCoitalHoleVeloz = calculo as ICalculoDeEstimuloCoitalHoleVeloz;
			ICalculadorDeSession calculadorDeSession = calculo.producidoPor as ICalculadorDeSession;
			if (calculoDeEstimuloCoitalHoleVeloz == null || calculadorDeSession == null)
			{
				return false;
			}
			if (calculo.tipo != TipoDeCalculoDeEstimulo.sesionEnCurso)
			{
				return false;
			}
			if (calculo.estimuloBasico.tipo != DireccionDeEstimulo.recibida)
			{
				return false;
			}
			calculoDeEstimuloCoitalHoleVeloz.GetEstadoVelocidadReference(out var velocidad);
			if (velocidad.estimulacionGeneradaTotal <= 0f)
			{
				return false;
			}
			return calculadorDeSession.duracion >= tiempoMinimoDeSession;
		}

		protected override void LoadDialogosHandler(out object productor, List<DialogoInfo> resultado, ICalculoDeEstimulo calculo, Localizacion cultura, object lastProductor, ReactorDeBarkingHandler handler)
		{
			productor = null;
			if (Singleton<DialogosDePersonalidadDeIntesidad>.IsInScene)
			{
				productor = Singleton<DialogosDePersonalidadDeIntesidad>.instance;
				Singleton<DialogosDePersonalidadDeIntesidad>.instance.Obtener(resultado, handler.personalidad.currentPersonalidad.personalidad.rasgos, cultura, calculo, handler.last);
			}
		}

		protected override int ObtenerIntensidad(ICalculoDeEstimuloConEstado calculoConEstado)
		{
			return Random.Range(1, 3) * -1;
		}

		protected override int ObtenerDuracionMod(ICalculoDeInteracionEstimulante calculoConEstado)
		{
			return 1;
		}

		protected override void OnCalculoReaccionado(ICalculoDeInteracionEstimulante calculoReaccionado, bool reaccionadoResultado)
		{
		}
	}
}
