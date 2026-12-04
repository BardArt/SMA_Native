using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public abstract class CalculoDeEstimuloPorPenetracionRecibidaAdvance : CalculoDeEstimuloPorPenetracionRecibida
	{
		private const int apertureIndex = 2;

		private const int movimientoIndex = 3;

		[NonSerialized]
		private bool generarPorMovimientoDEPRECATED;

		[Header("Advance")]
		public bool generarPorApertura = true;

		protected abstract DatosDeUmbral datosDeUmbralApertura { get; }

		protected abstract DatosDeUmbral datosDeUmbralMovimiento { get; }

		protected abstract FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento_Movimiento { get; }

		protected abstract FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion_Movimiento { get; }

		protected abstract FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento_Apertura { get; }

		protected abstract FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion_Apertura { get; }

		protected override bool PoblarConData(GrupoQueCompartenValores grupoDeParte, GrupoQueCompartenValores grupoDeParteEstimulante, float deltaTime, PenetracionesByMainInFrame.Penetracion penetracion, CalculoDeEstimuloPorPenetracionHoleResultado resultado)
		{
			bool num = base.PoblarConData(grupoDeParte, grupoDeParteEstimulante, deltaTime, penetracion, resultado);
			bool flag = false;
			bool flag2 = false;
			if (generarPorApertura)
			{
				flag = PoblarAperturaData(grupoDeParte, grupoDeParteEstimulante, deltaTime, penetracion, ref resultado.data.apertura, out var _, datosDeUmbralApertura);
			}
			return num || flag || flag2;
		}

		protected override float CalcularSubResultado(GrupoQueCompartenValores grupoDeParte, GrupoQueCompartenValores grupoDeParteEstimulante, CalculoDeEstimuloPorPenetracionHoleResultado d)
		{
			return base.CalcularSubResultado(grupoDeParte, grupoDeParteEstimulante, d) + CalcularDeEstado(grupoDeParte, grupoDeParteEstimulante, ref d.data.apertura) + CalcularDeEstado(grupoDeParte, grupoDeParteEstimulante, ref d.data.movimiento);
		}

		public void SimularApertura(ParteQuePuedeEstimular estimulante, FemalePenetracionTipo tipo, float deltaTime, out RangeValueV2 intervalo, out UmbralBasico.Estado minGenerado, out UmbralBasico.Estado maxGenerado)
		{
			bool debugPrint = config.debugPrint;
			if (!config.debugPrintSimulated)
			{
				config.debugPrint = false;
			}
			ParteDelCuerpoHumano parte = tipo switch
			{
				FemalePenetracionTipo.anus => ParteDelCuerpoHumano.ano, 
				FemalePenetracionTipo.vag => ParteDelCuerpoHumano.vag, 
				FemalePenetracionTipo.facial => ParteDelCuerpoHumano.bocaInterno, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
			GrupoQueCompartenValores grupoQueCompartenValores = GrupoQueCompartenValores.f;
			GrupoQueCompartenValores grupoQueCompartenValores2 = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				grupoQueCompartenValores = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
			}
			if ((bool)mapaDeParteEstimulanteGrupo)
			{
				grupoQueCompartenValores2 = mapaDeParteEstimulanteGrupo.GetGrupoDeParte(estimulante);
			}
			PenetracionesByMainInFrame.Penetracion penetracion = new PenetracionesByMainInFrame.Penetracion(esSimulacionInstance: true);
			penetracion.tipo = tipo;
			EstimuloPenetrante estimuloPenetrante = new EstimuloPenetrante();
			penetracion.SetEstimuloInstance(estimuloPenetrante, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante.AddParteEstimulada(parte);
			estimuloPenetrante.velocidadDeCambios = new PenetrationInfoLocal
			{
				aperturaLocal = 1f
			};
			UmbralBasico.Estado estado = default(UmbralBasico.Estado);
			estimuloPenetrante.tipo = DireccionDeEstimulo.recibida;
			estimuloPenetrante.tipoDeEstimulo = TipoDeEstimulo.coital;
			estimuloPenetrante.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante.tipoDeEstimuloCoital = estimulante.ObtenerTipoDeEstimuloCoital();
			PoblarAperturaData(grupoQueCompartenValores, grupoQueCompartenValores2, deltaTime, penetracion, ref estado, out intervalo, datosDeUmbralApertura, suavizar: false);
			EstimuloPenetrante estimuloPenetrante2 = new EstimuloPenetrante();
			penetracion.SetEstimuloInstance(estimuloPenetrante2, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante2.AddParteEstimulada(parte);
			estimuloPenetrante2.velocidadDeCambios = new PenetrationInfoLocal
			{
				aperturaLocal = intervalo.min + 1E-05f
			};
			estimuloPenetrante2.tipo = DireccionDeEstimulo.recibida;
			estimuloPenetrante2.tipoDeEstimulo = TipoDeEstimulo.coital;
			estimuloPenetrante2.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante2.tipoDeEstimuloCoital = estimulante.ObtenerTipoDeEstimuloCoital();
			minGenerado = default(UmbralBasico.Estado);
			PoblarAperturaData(grupoQueCompartenValores, grupoQueCompartenValores2, deltaTime, penetracion, ref minGenerado, out var _, datosDeUmbralApertura, suavizar: false);
			AplicarModificadoresDeGeneracion(ref minGenerado, grupoQueCompartenValores, grupoQueCompartenValores2);
			EstimuloPenetrante estimuloPenetrante3 = new EstimuloPenetrante();
			penetracion.SetEstimuloInstance(estimuloPenetrante3, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante3.AddParteEstimulada(parte);
			estimuloPenetrante3.velocidadDeCambios = new PenetrationInfoLocal
			{
				aperturaLocal = Mathf.Lerp(intervalo.min, intervalo.max, datosDeUmbralApertura.promedioMod)
			};
			estimuloPenetrante3.tipo = DireccionDeEstimulo.recibida;
			estimuloPenetrante3.tipoDeEstimulo = TipoDeEstimulo.coital;
			estimuloPenetrante3.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante3.tipoDeEstimuloCoital = estimulante.ObtenerTipoDeEstimuloCoital();
			maxGenerado = default(UmbralBasico.Estado);
			PoblarAperturaData(grupoQueCompartenValores, grupoQueCompartenValores2, deltaTime, penetracion, ref maxGenerado, out var _, datosDeUmbralApertura, suavizar: false);
			AplicarModificadoresDeGeneracion(ref maxGenerado, grupoQueCompartenValores, grupoQueCompartenValores2);
			config.debugPrint = debugPrint;
		}

		public void SimularMovimiento(ParteQuePuedeEstimular estimulante, FemalePenetracionTipo tipo, float deltaTime, out RangeValueV2 intervalo, out UmbralBasico.Estado minGenerado, out UmbralBasico.Estado maxGenerado)
		{
			bool debugPrint = config.debugPrint;
			if (!config.debugPrintSimulated)
			{
				config.debugPrint = false;
			}
			ParteDelCuerpoHumano parte = tipo switch
			{
				FemalePenetracionTipo.anus => ParteDelCuerpoHumano.ano, 
				FemalePenetracionTipo.vag => ParteDelCuerpoHumano.vag, 
				FemalePenetracionTipo.facial => ParteDelCuerpoHumano.bocaInterno, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
			GrupoQueCompartenValores grupoQueCompartenValores = GrupoQueCompartenValores.f;
			GrupoQueCompartenValores grupoQueCompartenValores2 = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				grupoQueCompartenValores = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
			}
			if ((bool)mapaDeParteEstimulanteGrupo)
			{
				grupoQueCompartenValores2 = mapaDeParteEstimulanteGrupo.GetGrupoDeParte(estimulante);
			}
			PenetracionesByMainInFrame.Penetracion penetracion = new PenetracionesByMainInFrame.Penetracion(esSimulacionInstance: true);
			penetracion.tipo = tipo;
			EstimuloPenetrante estimuloPenetrante = new EstimuloPenetrante();
			penetracion.SetEstimuloInstance(estimuloPenetrante, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante.AddParteEstimulada(parte);
			estimuloPenetrante.velocidadDeCambios = new PenetrationInfoLocal
			{
				centroDePuntosLocal = 1f
			};
			estimuloPenetrante.tipo = DireccionDeEstimulo.recibida;
			estimuloPenetrante.tipoDeEstimulo = TipoDeEstimulo.coital;
			estimuloPenetrante.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante.tipoDeEstimuloCoital = estimulante.ObtenerTipoDeEstimuloCoital();
			UmbralBasico.Estado estado = default(UmbralBasico.Estado);
			PoblarMovimientoData(grupoQueCompartenValores, grupoQueCompartenValores2, deltaTime, penetracion, ref estado, out intervalo, datosDeUmbralMovimiento, suavizar: false);
			EstimuloPenetrante estimuloPenetrante2 = new EstimuloPenetrante();
			penetracion.SetEstimuloInstance(estimuloPenetrante2, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante2.AddParteEstimulada(parte);
			estimuloPenetrante2.velocidadDeCambios = new PenetrationInfoLocal
			{
				centroDePuntosLocal = intervalo.min + 1E-05f
			};
			estimuloPenetrante2.tipo = DireccionDeEstimulo.recibida;
			estimuloPenetrante2.tipoDeEstimulo = TipoDeEstimulo.coital;
			estimuloPenetrante2.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante2.tipoDeEstimuloCoital = estimulante.ObtenerTipoDeEstimuloCoital();
			minGenerado = default(UmbralBasico.Estado);
			PoblarMovimientoData(grupoQueCompartenValores, grupoQueCompartenValores2, deltaTime, penetracion, ref minGenerado, out var _, datosDeUmbralMovimiento, suavizar: false);
			AplicarModificadoresDeGeneracion(ref minGenerado, grupoQueCompartenValores, grupoQueCompartenValores2);
			EstimuloPenetrante estimuloPenetrante3 = new EstimuloPenetrante();
			penetracion.SetEstimuloInstance(estimuloPenetrante3, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante3.AddParteEstimulada(parte);
			estimuloPenetrante3.velocidadDeCambios = new PenetrationInfoLocal
			{
				centroDePuntosLocal = Mathf.Lerp(intervalo.min, intervalo.max, datosDeUmbralMovimiento.promedioMod)
			};
			estimuloPenetrante3.tipo = DireccionDeEstimulo.recibida;
			estimuloPenetrante3.tipoDeEstimulo = TipoDeEstimulo.coital;
			estimuloPenetrante3.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante3.tipoDeEstimuloCoital = estimulante.ObtenerTipoDeEstimuloCoital();
			maxGenerado = default(UmbralBasico.Estado);
			PoblarMovimientoData(grupoQueCompartenValores, grupoQueCompartenValores2, deltaTime, penetracion, ref maxGenerado, out var _, datosDeUmbralMovimiento, suavizar: false);
			AplicarModificadoresDeGeneracion(ref maxGenerado, grupoQueCompartenValores, grupoQueCompartenValores2);
			config.debugPrint = debugPrint;
		}

		private bool PoblarAperturaData(GrupoQueCompartenValores estimuladoGrupo, GrupoQueCompartenValores estimulanteGrupo, float deltaTime, PenetracionesByMainInFrame.Penetracion penetracion, ref UmbralBasico.Estado resultado, out RangeValueV2 intervalo, DatosDeUmbral datos, bool suavizar = true)
		{
			float num = penetracion.estimulo.velocidadDeCambios.aperturaLocal;
			if (num < 0f)
			{
				num = 0f;
			}
			if (datos == null)
			{
				throw new ArgumentNullException("datos", "datos null reference.");
			}
			ParteQuePuedeEstimular estimulanteParte = penetracion.estimulanteParte;
			float cambioSuavizado;
			if (suavizar)
			{
				SmoothFloatsV2 semiSmoothDeId = GetSemiSmoothDeId((int)estimulanteParte * 2 * (int)(penetracion.tipo + 1));
				semiSmoothDeId.Add(num);
				cambioSuavizado = semiSmoothDeId.suavizado;
			}
			else
			{
				cambioSuavizado = num;
			}
			intervalo = datos.intervaloDeGeneracion;
			ValorModificable estimulacionGenerada = datos.estimulacionQueGenera;
			if (aplicarModsDeIntervalos)
			{
				if ((bool)modsDeIntervaloPorGrupoEstimulado_Incremento_Apertura)
				{
					intervalo.Increase(modsDeIntervaloPorGrupoEstimulado_Incremento_Apertura[estimuladoGrupo].valor);
				}
				if ((bool)modsDeIntervaloPorGrupoEstimulado_Expancion_Apertura)
				{
					intervalo.Expandir(modsDeIntervaloPorGrupoEstimulado_Expancion_Apertura[estimuladoGrupo].valor);
				}
			}
			OnPreUmbralCalculoApertura(penetracion, ref cambioSuavizado, ref intervalo, ref estimulacionGenerada);
			try
			{
				resultado = UmbralBasico.Calcular(cambioSuavizado, deltaTime, UmbralBasico.TipoDeCambio.porSegundo, intervalo, estimulacionGenerada.total, datos.spotBonuses, datos.promedioMod, datos.modPorEncima, datos.modPorDebajo);
			}
			catch (Exception)
			{
				Debug.LogWarning("Error calculando UmbralBasico de penetracion apertura  de emocion " + m_Emo.GetType().Name);
				throw;
			}
			float estimulacionGenerada2 = resultado.estimulacionGeneradaEnFrame;
			OnPostUmbralCalculoApertura(penetracion, ref estimulacionGenerada2);
			resultado.SetEstimulacionGeneradaEnFrame(estimulacionGenerada2);
			resultado.SetEstimulacionGeneradaTotal(estimulacionGenerada2);
			if (config.debugPrint && config.debugPrintPenetracion && (!config.debugPrintSoloGenerada || (config.debugPrintSoloGenerada && estimulacionGenerada2 > 0f)))
			{
				MonoBehaviour.print("vel:" + num.ToString("0.0000") + " su:" + cambioSuavizado.ToString("0.0000") + " min:" + intervalo.min.ToString("0.0000") + " max:" + intervalo.max.ToString("0.0000") + " " + resultado.PrintStr());
			}
			return resultado.estimulacionGeneradaEnFrame > 0f;
		}

		private bool PoblarMovimientoData(GrupoQueCompartenValores estimuladoGrupo, GrupoQueCompartenValores estimulanteGrupo, float deltaTime, PenetracionesByMainInFrame.Penetracion penetracion, ref UmbralBasico.Estado resultado, out RangeValueV2 intervalo, DatosDeUmbral datos, bool suavizar = true)
		{
			float num = penetracion.estimulo.velocidadDeCambios.centroDePuntosLocal;
			if (num < 0f)
			{
				num = 0f;
			}
			if (datos == null)
			{
				throw new ArgumentNullException("datos", "datos null reference.");
			}
			ParteQuePuedeEstimular estimulanteParte = penetracion.estimulanteParte;
			float cambioSuavizado;
			if (suavizar)
			{
				SmoothFloatsV2 semiSmoothDeId = GetSemiSmoothDeId((int)estimulanteParte * 3 * (int)(penetracion.tipo + 1));
				semiSmoothDeId.Add(num);
				cambioSuavizado = semiSmoothDeId.suavizado;
			}
			else
			{
				cambioSuavizado = num;
			}
			intervalo = datos.intervaloDeGeneracion;
			ValorModificable estimulacionGenerada = datos.estimulacionQueGenera;
			if (aplicarModsDeIntervalos)
			{
				if ((bool)modsDeIntervaloPorGrupoEstimulado_Incremento_Movimiento)
				{
					intervalo.Increase(modsDeIntervaloPorGrupoEstimulado_Incremento_Movimiento[estimuladoGrupo].valor);
				}
				if ((bool)modsDeIntervaloPorGrupoEstimulado_Expancion_Movimiento)
				{
					intervalo.Expandir(modsDeIntervaloPorGrupoEstimulado_Expancion_Movimiento[estimuladoGrupo].valor);
				}
			}
			OnPreUmbralCalculoMovimiento(penetracion, ref cambioSuavizado, ref intervalo, ref estimulacionGenerada);
			try
			{
				resultado = UmbralBasico.Calcular(cambioSuavizado, deltaTime, UmbralBasico.TipoDeCambio.porSegundo, intervalo, estimulacionGenerada.total, datos.spotBonuses, datos.promedioMod, datos.modPorEncima, datos.modPorDebajo);
			}
			catch (Exception)
			{
				Debug.LogWarning("Error calculando UmbralBasico de penetracion movimiento  de emocion " + m_Emo.GetType().Name);
				throw;
			}
			float estimulacionGenerada2 = resultado.estimulacionGeneradaEnFrame;
			OnPostUmbralCalculoMovimiento(penetracion, ref estimulacionGenerada2);
			resultado.SetEstimulacionGeneradaEnFrame(estimulacionGenerada2);
			resultado.SetEstimulacionGeneradaTotal(estimulacionGenerada2);
			if (config.debugPrint && config.debugPrintPenetracion && (!config.debugPrintSoloGenerada || (config.debugPrintSoloGenerada && estimulacionGenerada2 > 0f)))
			{
				MonoBehaviour.print("vel:" + num.ToString("0.0000") + " su:" + cambioSuavizado.ToString("0.0000") + " min:" + intervalo.min.ToString("0.0000") + " max:" + intervalo.max.ToString("0.0000") + " " + resultado.PrintStr());
			}
			return resultado.estimulacionGeneradaEnFrame > 0f;
		}

		protected abstract void OnPreUmbralCalculoApertura(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambioSuavizado, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada);

		protected abstract void OnPostUmbralCalculoApertura(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada);

		protected abstract void OnPreUmbralCalculoMovimiento(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambioSuavizado, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada);

		protected abstract void OnPostUmbralCalculoMovimiento(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada);
	}
}
