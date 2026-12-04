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
	public class ReactorDeBarkingDeIntensidadAltaV2Tactil : ReactorDeBarkingBasicoConHandlerDeInteraccionEstimulante
	{
		public float tiempoMinimoDeSession = 2f;

		protected override bool EsCalculoEsValido(ICalculoDeInteracionEstimulante calculo)
		{
			if (m_ownerCharacterIdleable.enAutoInteraccionCoital)
			{
				return false;
			}
			if (!(calculo.producidoPor is ICalculadorDeSession calculadorDeSession))
			{
				if (debugLogConHandler)
				{
					Debug.Log("calculo No es valido: no es session", this);
				}
				return false;
			}
			if (!(calculo is ICalculoDeEstimuloTactil))
			{
				if (debugLogConHandler)
				{
					Debug.Log("calculo No es valido: calculo no es tactil", this);
				}
				return false;
			}
			if (calculo.emocion.reaccion != ReaccionHumana.dolor)
			{
				if (debugLogConHandler)
				{
					Debug.Log("calculo No es valido: no es dolor", this);
				}
				return false;
			}
			if (calculadorDeSession.duracion < tiempoMinimoDeSession)
			{
				if (debugLogConHandler)
				{
					Debug.Log("calculo No es valido: duracion muy corta", this);
				}
				return false;
			}
			if (calculo.tipo != TipoDeCalculoDeEstimulo.sesionEnCurso)
			{
				if (debugLogConHandler)
				{
					Debug.Log("calculo No es valido: no es session en curso", this);
				}
				return false;
			}
			if (calculo.estimuloBasico.tipo != DireccionDeEstimulo.recibida)
			{
				return false;
			}
			if (debugLogConHandler)
			{
				Debug.Log("calculo fue valido", this);
			}
			return true;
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
			return Random.Range(1, 3);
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
