using System;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public abstract class CalculoDeEstimuloPorPenetracionRecibidaComplete : CalculoDeEstimuloPorPenetracionRecibidaAdvance
	{
		[Header("Complete")]
		public bool generarPorProfundidad = true;

		public bool generarPorAnchura = true;

		[SerializeField]
		private BufferedCoolDown m_BufferedCoolDownDeProfundidad = new BufferedCoolDown();

		[SerializeField]
		private BufferedCoolDown m_BufferedCoolDownDeAnchura = new BufferedCoolDown();

		protected abstract float bufferParaGenerarEstimuloPorProfundidad { get; }

		protected abstract float bufferParaGenerarEstimuloPorAnchura { get; }

		[Obsolete("", true)]
		protected DatosDeUmbral datosDeUmbralProfundidad_VagAnal { get; }

		[Obsolete("", true)]
		protected DatosDeUmbral datosDeUmbralAnchura_VagAnal { get; }

		protected abstract ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion modificablesDeIntervalos { get; }

		protected abstract DatosDeUmbralSinIntervalo datosDeUmbralProfundidad_Vaginal { get; }

		protected abstract RangeValueV2 intervaloProfundidad_Vaginal { get; }

		protected abstract RangeValueV2 intervaloProfundidad_VaginalSinHardPoints { get; }

		protected abstract DatosDeUmbral datosDeUmbralAnchura_Vaginal { get; }

		protected abstract DatosDeUmbralSinIntervalo datosDeUmbralProfundidad_Anal { get; }

		protected abstract RangeValueV2 intervaloProfundidad_Anal { get; }

		protected abstract RangeValueV2 intervaloProfundidad_AnalSinHardPoints { get; }

		protected abstract DatosDeUmbral datosDeUmbralAnchura_Anal { get; }

		protected abstract DatosDeUmbralSinIntervalo datosDeUmbralProfundidad_Facial { get; }

		protected abstract RangeValueV2 intervaloProfundidad_Facial { get; }

		protected abstract RangeValueV2 intervaloProfundidad_FacialSinHardPoints { get; }

		protected abstract DatosDeUmbral datosDeUmbralAnchura_Facial { get; }

		[Obsolete("la ai, ya no afecta la profundiad de los holes, solo es physics", true)]
		protected FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento_Profundidad { get; }

		[Obsolete("la ai, ya no afecta la profundiad de los holes, solo es physics", true)]
		protected FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion_Profundidad { get; }

		protected abstract FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento_Anchura { get; }

		protected abstract FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion_Anchura { get; }

		protected sealed override bool PoblarConData(GrupoQueCompartenValores grupoDeParte, GrupoQueCompartenValores grupoDeParteEstimulante, float deltaTime, PenetracionesByMainInFrame.Penetracion penetracion, CalculoDeEstimuloPorPenetracionHoleResultado resultado)
		{
			bool flag = base.PoblarConData(grupoDeParte, grupoDeParteEstimulante, deltaTime, penetracion, resultado);
			bool haySignal = false;
			bool haySignal2 = false;
			if (generarPorProfundidad || generarPorAnchura)
			{
				DatosDeUmbralSinIntervalo datos;
				DatosDeUmbral datos2;
				RangeValueV2 currentIntervalo;
				switch (penetracion.tipo)
				{
				case FemalePenetracionTipo.anus:
					datos = datosDeUmbralProfundidad_Anal;
					datos2 = datosDeUmbralAnchura_Anal;
					currentIntervalo = intervaloProfundidad_Anal;
					break;
				case FemalePenetracionTipo.vag:
					datos = datosDeUmbralProfundidad_Vaginal;
					datos2 = datosDeUmbralAnchura_Vaginal;
					currentIntervalo = intervaloProfundidad_Vaginal;
					break;
				case FemalePenetracionTipo.facial:
					datos = datosDeUmbralProfundidad_Facial;
					datos2 = datosDeUmbralAnchura_Facial;
					currentIntervalo = intervaloProfundidad_Facial;
					break;
				default:
					throw new ArgumentOutOfRangeException(penetracion.tipo.ToString());
				}
				EmocionesFemeninasValues emocionesValoresMods = default(EmocionesFemeninasValues);
				if (generarPorProfundidad)
				{
					haySignal = PoblarProfundidadData(grupoDeParte, deltaTime, penetracion, ref resultado.data.profundidad, out var _, datos, currentIntervalo, ref emocionesValoresMods);
					float num = bufferParaGenerarEstimuloPorProfundidad * 2f;
					if (num > 0f)
					{
						CalculoDeEstimuloEnFrame.ApplyBufferToEstimulado(ref haySignal, num, m_BufferedCoolDownDeProfundidad, ref resultado.data.profundidad);
					}
				}
				if (generarPorAnchura)
				{
					haySignal2 = PoblarAnchuraData(grupoDeParte, deltaTime, penetracion, ref resultado.data.anchura, out var _, datos2, ref emocionesValoresMods);
					float num2 = bufferParaGenerarEstimuloPorAnchura * 2f;
					if (num2 > 0f)
					{
						CalculoDeEstimuloEnFrame.ApplyBufferToEstimulado(ref haySignal2, num2, m_BufferedCoolDownDeAnchura, ref resultado.data.anchura);
					}
				}
			}
			return flag || haySignal || haySignal2;
		}

		protected sealed override float CalcularSubResultado(GrupoQueCompartenValores grupoDeParte, GrupoQueCompartenValores grupoDeParteEstimulante, CalculoDeEstimuloPorPenetracionHoleResultado d)
		{
			return base.CalcularSubResultado(grupoDeParte, grupoDeParteEstimulante, d) + CalcularDeEstado(grupoDeParte, grupoDeParteEstimulante, ref d.data.profundidad) + CalcularDeEstado(grupoDeParte, grupoDeParteEstimulante, ref d.data.anchura);
		}

		public void SimularProfundidad(ParteQuePuedeEstimular estimulante, FemalePenetracionTipo tipo, float deltaTime, out RangeValueV2 intervalo, out UmbralBasico.Estado minGenerado, out UmbralBasico.Estado maxGenerado, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			bool debugPrint = config.debugPrint;
			if (!config.debugPrintSimulated)
			{
				config.debugPrint = false;
			}
			DatosDeUmbralSinIntervalo datosDeUmbralSinIntervalo;
			ParteDelCuerpoHumano parte;
			RangeValueV2 currentIntervalo;
			switch (tipo)
			{
			case FemalePenetracionTipo.anus:
				datosDeUmbralSinIntervalo = datosDeUmbralProfundidad_Anal;
				parte = ParteDelCuerpoHumano.ano;
				currentIntervalo = intervaloProfundidad_Anal;
				break;
			case FemalePenetracionTipo.vag:
				datosDeUmbralSinIntervalo = datosDeUmbralProfundidad_Vaginal;
				parte = ParteDelCuerpoHumano.vag;
				currentIntervalo = intervaloProfundidad_Vaginal;
				break;
			case FemalePenetracionTipo.facial:
				datosDeUmbralSinIntervalo = datosDeUmbralProfundidad_Facial;
				parte = ParteDelCuerpoHumano.bocaInterno;
				currentIntervalo = intervaloProfundidad_Facial;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			GrupoQueCompartenValores grupoQueCompartenValores = GrupoQueCompartenValores.f;
			GrupoQueCompartenValores parteEstimulante = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				grupoQueCompartenValores = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
			}
			if ((bool)mapaDeParteEstimulanteGrupo)
			{
				parteEstimulante = mapaDeParteEstimulanteGrupo.GetGrupoDeParte(estimulante);
			}
			PenetracionesByMainInFrame.Penetracion penetracion = new PenetracionesByMainInFrame.Penetracion(esSimulacionInstance: true);
			penetracion.tipo = tipo;
			EstimuloPenetrante estimuloPenetrante = new EstimuloPenetrante();
			penetracion.SetEstimuloInstance(estimuloPenetrante, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante.AddParteEstimulada(parte);
			estimuloPenetrante.estadoActual = new PenetrationInfoLocal
			{
				profundidadHoleLocal = 1f,
				profundidadPeneLocal = 1f
			};
			estimuloPenetrante.tipo = DireccionDeEstimulo.recibida;
			estimuloPenetrante.tipoDeEstimulo = TipoDeEstimulo.coital;
			estimuloPenetrante.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante.tipoDeEstimuloCoital = estimulante.ObtenerTipoDeEstimuloCoital();
			UmbralBasico.Estado estado = default(UmbralBasico.Estado);
			PoblarProfundidadData(grupoQueCompartenValores, deltaTime, penetracion, ref estado, out intervalo, datosDeUmbralSinIntervalo, currentIntervalo, ref emocionesValoresMods);
			EstimuloPenetrante estimuloPenetrante2 = new EstimuloPenetrante();
			penetracion.SetEstimuloInstance(estimuloPenetrante2, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante2.AddParteEstimulada(parte);
			float num = intervalo.min + 1E-05f;
			estimuloPenetrante2.estadoActual = new PenetrationInfoLocal
			{
				profundidadHoleLocal = num,
				profundidadPeneLocal = num
			};
			estimuloPenetrante2.tipo = DireccionDeEstimulo.recibida;
			estimuloPenetrante2.tipoDeEstimulo = TipoDeEstimulo.coital;
			estimuloPenetrante2.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante2.tipoDeEstimuloCoital = estimulante.ObtenerTipoDeEstimuloCoital();
			minGenerado = default(UmbralBasico.Estado);
			PoblarProfundidadData(grupoQueCompartenValores, deltaTime, penetracion, ref minGenerado, out var _, datosDeUmbralSinIntervalo, currentIntervalo, ref emocionesValoresMods);
			AplicarModificadoresDeGeneracion(ref minGenerado, grupoQueCompartenValores, parteEstimulante);
			EstimuloPenetrante estimuloPenetrante3 = new EstimuloPenetrante();
			penetracion.SetEstimuloInstance(estimuloPenetrante3, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante3.AddParteEstimulada(parte);
			float num2 = Mathf.Lerp(intervalo.min, intervalo.max, datosDeUmbralSinIntervalo.promedioMod);
			estimuloPenetrante3.estadoActual = new PenetrationInfoLocal
			{
				profundidadHoleLocal = num2,
				profundidadPeneLocal = num2
			};
			estimuloPenetrante3.tipo = DireccionDeEstimulo.recibida;
			estimuloPenetrante3.tipoDeEstimulo = TipoDeEstimulo.coital;
			estimuloPenetrante3.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante3.tipoDeEstimuloCoital = estimulante.ObtenerTipoDeEstimuloCoital();
			maxGenerado = default(UmbralBasico.Estado);
			PoblarProfundidadData(grupoQueCompartenValores, deltaTime, penetracion, ref maxGenerado, out var _, datosDeUmbralSinIntervalo, currentIntervalo, ref emocionesValoresMods);
			AplicarModificadoresDeGeneracion(ref maxGenerado, grupoQueCompartenValores, parteEstimulante);
			config.debugPrint = debugPrint;
		}

		public void SimularAnchura(ParteQuePuedeEstimular estimulante, FemalePenetracionTipo tipo, float deltaTime, out RangeValueV2 intervalo, out UmbralBasico.Estado minGenerado, out UmbralBasico.Estado maxGenerado, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			bool debugPrint = config.debugPrint;
			if (!config.debugPrintSimulated)
			{
				config.debugPrint = false;
			}
			DatosDeUmbral datosDeUmbral;
			ParteDelCuerpoHumano parte;
			switch (tipo)
			{
			case FemalePenetracionTipo.anus:
				datosDeUmbral = datosDeUmbralAnchura_Anal;
				parte = ParteDelCuerpoHumano.ano;
				break;
			case FemalePenetracionTipo.vag:
				datosDeUmbral = datosDeUmbralAnchura_Vaginal;
				parte = ParteDelCuerpoHumano.vag;
				break;
			case FemalePenetracionTipo.facial:
				datosDeUmbral = datosDeUmbralAnchura_Facial;
				parte = ParteDelCuerpoHumano.bocaInterno;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			GrupoQueCompartenValores grupoQueCompartenValores = GrupoQueCompartenValores.f;
			GrupoQueCompartenValores parteEstimulante = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				grupoQueCompartenValores = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
			}
			if ((bool)mapaDeParteEstimulanteGrupo)
			{
				parteEstimulante = mapaDeParteEstimulanteGrupo.GetGrupoDeParte(estimulante);
			}
			PenetracionesByMainInFrame.Penetracion penetracion = new PenetracionesByMainInFrame.Penetracion(esSimulacionInstance: true);
			penetracion.tipo = tipo;
			EstimuloPenetrante estimuloPenetrante = new EstimuloPenetrante();
			penetracion.SetEstimuloInstance(estimuloPenetrante, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante.AddParteEstimulada(parte);
			estimuloPenetrante.estadoActual = new PenetrationInfoLocal
			{
				aperturaLocal = 1f
			};
			estimuloPenetrante.tipo = DireccionDeEstimulo.recibida;
			estimuloPenetrante.tipoDeEstimulo = TipoDeEstimulo.coital;
			estimuloPenetrante.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante.tipoDeEstimuloCoital = estimulante.ObtenerTipoDeEstimuloCoital();
			UmbralBasico.Estado estado = default(UmbralBasico.Estado);
			PoblarAnchuraData(grupoQueCompartenValores, deltaTime, penetracion, ref estado, out intervalo, datosDeUmbral, ref emocionesValoresMods);
			EstimuloPenetrante estimuloPenetrante2 = new EstimuloPenetrante();
			penetracion.SetEstimuloInstance(estimuloPenetrante2, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante2.AddParteEstimulada(parte);
			estimuloPenetrante2.estadoActual = new PenetrationInfoLocal
			{
				aperturaLocal = intervalo.min + 1E-05f
			};
			estimuloPenetrante2.tipo = DireccionDeEstimulo.recibida;
			estimuloPenetrante2.tipoDeEstimulo = TipoDeEstimulo.coital;
			estimuloPenetrante2.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante2.tipoDeEstimuloCoital = estimulante.ObtenerTipoDeEstimuloCoital();
			minGenerado = default(UmbralBasico.Estado);
			PoblarAnchuraData(grupoQueCompartenValores, deltaTime, penetracion, ref minGenerado, out var _, datosDeUmbral, ref emocionesValoresMods);
			AplicarModificadoresDeGeneracion(ref minGenerado, grupoQueCompartenValores, parteEstimulante);
			EstimuloPenetrante estimuloPenetrante3 = new EstimuloPenetrante();
			penetracion.SetEstimuloInstance(estimuloPenetrante3, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante3.AddParteEstimulada(parte);
			estimuloPenetrante3.estadoActual = new PenetrationInfoLocal
			{
				aperturaLocal = Mathf.Lerp(intervalo.min, intervalo.max, datosDeUmbral.promedioMod)
			};
			estimuloPenetrante3.tipo = DireccionDeEstimulo.recibida;
			estimuloPenetrante3.tipoDeEstimulo = TipoDeEstimulo.coital;
			estimuloPenetrante3.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante3.tipoDeEstimuloCoital = estimulante.ObtenerTipoDeEstimuloCoital();
			maxGenerado = default(UmbralBasico.Estado);
			PoblarAnchuraData(grupoQueCompartenValores, deltaTime, penetracion, ref maxGenerado, out var _, datosDeUmbral, ref emocionesValoresMods);
			AplicarModificadoresDeGeneracion(ref maxGenerado, grupoQueCompartenValores, parteEstimulante);
			config.debugPrint = debugPrint;
		}

		public RangeValueV2 ObtenerRangoDeProfundidad_Completo(InterationReceivedType interationReceivedType, TriggeringBodyPart fromPart, SensitiveFemaleHoleBottom toBottom, ref EmocionesFemeninasValues emocionesValoresMods, bool incluirHardPoints)
		{
			FemalePenetracionTipo femalePenetracionTipo = ((SensitiveBodyPart)toBottom).GetPart().ParseAPenetracionTipo();
			RangeValueV2 intervalo = ObtenerRangoDeProfundidad_Incompleto(femalePenetracionTipo, ref emocionesValoresMods, incluirHardPoints);
			if (modificablesDeIntervalos != null)
			{
				ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvanced = modificablesDeIntervalos.GetModificadorAdvanced(interationReceivedType, fromPart, (SensitiveBodyPart)toBottom);
				if (modificadorAdvanced != null)
				{
					intervalo.Expandir(modificadorAdvanced.interExpandModificable.ModificarValor(1f));
					intervalo.Increase(modificadorAdvanced.interPositionMinMaxModificable.ModificarValor(1f));
					intervalo.IncreaseMinAndKeepLenght(modificadorAdvanced.interPositionMinModificable.ModificarValor(1f));
					intervalo.IncreaseMaxAndKeepLenght(modificadorAdvanced.interPositionMaxModificable.ModificarValor(1f));
				}
			}
			ClampRangoDeProfundidadSegunInternals(ref intervalo, femalePenetracionTipo, incluirHardPoints);
			return intervalo;
		}

		protected abstract void ClampRangoDeProfundidadSegunInternals(ref RangeValueV2 intervalo, FemalePenetracionTipo tipo, bool incluirHardPoints);

		public RangeValueV2 ObtenerRangoDeProfundidad_Completo(ICalculoDeInteracionEstimulanteConEstado calculo, FemalePenetracionTipo tipo, ParteQuePuedeEstimular estimulante, ref EmocionesFemeninasValues emocionesValoresMods, bool incluirHardPoints)
		{
			RangeValueV2 result = ObtenerRangoDeProfundidad_Incompleto(tipo, ref emocionesValoresMods, incluirHardPoints);
			if (modificablesDeIntervalos != null)
			{
				ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvanced = modificablesDeIntervalos.GetModificadorAdvanced(calculo.estimuloBasico, tipo.ParseAParteDelCuerpoHumano(), estimulante, esGolpe: false, SensitiveFemaleHoleType.bottom);
				if (modificadorAdvanced != null)
				{
					result.Expandir(modificadorAdvanced.interExpandModificable.ModificarValor(1f));
					result.Increase(modificadorAdvanced.interPositionMinMaxModificable.ModificarValor(1f));
					result.IncreaseMinAndKeepLenght(modificadorAdvanced.interPositionMinModificable.ModificarValor(1f));
					result.IncreaseMaxAndKeepLenght(modificadorAdvanced.interPositionMaxModificable.ModificarValor(1f));
				}
			}
			return result;
		}

		public RangeValueV2 ObtenerRangoDeAnchura_Completo(InterationReceivedType interationReceivedType, TriggeringBodyPart fromPart, SensitiveFemaleHoleWalls toWalls, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			FemalePenetracionTipo femalePenetracionTipo = ((SensitiveBodyPart)toWalls).GetPart().ParseAPenetracionTipo();
			RangeValueV2 result = ObtenerRangoDeAnchura_Incompleto(femalePenetracionTipo, ref emocionesValoresMods);
			if (modificablesDeIntervalos != null)
			{
				ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvanced = modificablesDeIntervalos.GetModificadorAdvanced(interationReceivedType, fromPart, (SensitiveBodyPart)toWalls);
				if (modificadorAdvanced != null)
				{
					result.Expandir(modificadorAdvanced.interExpandModificable.ModificarValor(1f));
					result.Increase(modificadorAdvanced.interPositionMinMaxModificable.ModificarValor(1f));
					result.IncreaseMinAndKeepLenght(modificadorAdvanced.interPositionMinModificable.ModificarValor(1f));
					result.IncreaseMaxAndKeepLenght(modificadorAdvanced.interPositionMaxModificable.ModificarValor(1f));
				}
			}
			return result;
		}

		public RangeValueV2 ObtenerRangoDeAnchura_Completo(ICalculoDeInteracionEstimulanteConEstado calculo, FemalePenetracionTipo tipo, ParteQuePuedeEstimular estimulante, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			RangeValueV2 result = ObtenerRangoDeAnchura_Incompleto(tipo, ref emocionesValoresMods);
			if (modificablesDeIntervalos != null)
			{
				ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvanced = modificablesDeIntervalos.GetModificadorAdvanced(calculo.estimuloBasico, tipo.ParseAParteDelCuerpoHumano(), estimulante, esGolpe: false, SensitiveFemaleHoleType.walls);
				if (modificadorAdvanced != null)
				{
					result.Expandir(modificadorAdvanced.interExpandModificable.ModificarValor(1f));
					result.Increase(modificadorAdvanced.interPositionMinMaxModificable.ModificarValor(1f));
					result.IncreaseMinAndKeepLenght(modificadorAdvanced.interPositionMinModificable.ModificarValor(1f));
					result.IncreaseMaxAndKeepLenght(modificadorAdvanced.interPositionMaxModificable.ModificarValor(1f));
				}
			}
			return result;
		}

		public RangeValueV2 ObtenerRangoDeProfundidad_Incompleto(FemalePenetracionTipo tipo, ref EmocionesFemeninasValues emocionesValoresMods, bool incluirHardPoints)
		{
			DatosDeUmbralSinIntervalo datos;
			ParteDelCuerpoHumano parte;
			RangeValueV2 currentIntervalo;
			switch (tipo)
			{
			case FemalePenetracionTipo.anus:
				datos = datosDeUmbralProfundidad_Anal;
				parte = ParteDelCuerpoHumano.ano;
				currentIntervalo = (incluirHardPoints ? intervaloProfundidad_Anal : intervaloProfundidad_AnalSinHardPoints);
				break;
			case FemalePenetracionTipo.vag:
				datos = datosDeUmbralProfundidad_Vaginal;
				parte = ParteDelCuerpoHumano.vag;
				currentIntervalo = (incluirHardPoints ? intervaloProfundidad_Vaginal : intervaloProfundidad_VaginalSinHardPoints);
				break;
			case FemalePenetracionTipo.facial:
				datos = datosDeUmbralProfundidad_Facial;
				parte = ParteDelCuerpoHumano.bocaInterno;
				currentIntervalo = (incluirHardPoints ? intervaloProfundidad_Facial : intervaloProfundidad_FacialSinHardPoints);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			GrupoQueCompartenValores estimuladoGrupo = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				estimuladoGrupo = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
			}
			return ObtenerRangoDeProfundidad_Incompleto(tipo, estimuladoGrupo, datos, currentIntervalo, ref emocionesValoresMods);
		}

		public RangeValueV2 ObtenerRangoDeProfundidad_Incompleto(FemalePenetracionTipo tipo, GrupoQueCompartenValores estimuladoGrupo, DatosDeUmbralSinIntervalo datos, RangeValueV2 currentIntervalo, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			if (datos == null)
			{
				throw new ArgumentNullException("datos", "datos null reference.");
			}
			RangeValueV2 result = currentIntervalo;
			OnPreUmbralCalculoProfundidad_ModificarIntervalo(tipo, ref currentIntervalo, ref emocionesValoresMods);
			return result;
		}

		public RangeValueV2 ObtenerRangoDeAnchura_Incompleto(FemalePenetracionTipo tipo, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			DatosDeUmbral datos;
			ParteDelCuerpoHumano parte;
			switch (tipo)
			{
			case FemalePenetracionTipo.anus:
				datos = datosDeUmbralAnchura_Anal;
				parte = ParteDelCuerpoHumano.ano;
				break;
			case FemalePenetracionTipo.vag:
				datos = datosDeUmbralAnchura_Vaginal;
				parte = ParteDelCuerpoHumano.vag;
				break;
			case FemalePenetracionTipo.facial:
				datos = datosDeUmbralAnchura_Facial;
				parte = ParteDelCuerpoHumano.bocaInterno;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			GrupoQueCompartenValores estimuladoGrupo = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				estimuladoGrupo = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
			}
			return ObtenerRangoDeAnchura_Incompleto(tipo, estimuladoGrupo, datos, ref emocionesValoresMods);
		}

		public RangeValueV2 ObtenerRangoDeAnchura_Incompleto(FemalePenetracionTipo tipo, GrupoQueCompartenValores estimuladoGrupo, DatosDeUmbral datos, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			if (datos == null)
			{
				throw new ArgumentNullException("datos", "datos null reference.");
			}
			RangeValueV2 intervalo = datos.intervaloDeGeneracion;
			if (aplicarModsDeIntervalos)
			{
				if ((bool)modsDeIntervaloPorGrupoEstimulado_Incremento_Anchura)
				{
					intervalo.Increase(modsDeIntervaloPorGrupoEstimulado_Incremento_Anchura[estimuladoGrupo].valor);
				}
				if ((bool)modsDeIntervaloPorGrupoEstimulado_Expancion_Anchura)
				{
					intervalo.Expandir(modsDeIntervaloPorGrupoEstimulado_Expancion_Anchura[estimuladoGrupo].valor);
				}
			}
			OnPreUmbralCalculoAnchura_ModificarIntervalo(tipo, ref intervalo, ref emocionesValoresMods);
			return intervalo;
		}

		private bool PoblarProfundidadData(GrupoQueCompartenValores estimuladoGrupo, float deltaTime, PenetracionesByMainInFrame.Penetracion penetracion, ref UmbralBasico.Estado resultado, out RangeValueV2 intervalo, DatosDeUmbralSinIntervalo datos, RangeValueV2 currentIntervalo, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			if (datos == null)
			{
				throw new ArgumentNullException("datos", "datos null reference.");
			}
			float profundidadHoleLocal = penetracion.estimulo.estadoActual.profundidadHoleLocal;
			float cambio = profundidadHoleLocal;
			ValorModificable estimulacionGenerada = datos.estimulacionQueGenera;
			intervalo = ObtenerRangoDeProfundidad_Incompleto(penetracion.tipo, estimuladoGrupo, datos, currentIntervalo, ref emocionesValoresMods);
			OnPreUmbralCalculoProfundidad(penetracion, ref cambio, ref intervalo, ref estimulacionGenerada);
			try
			{
				resultado = UmbralBasico.Calcular(cambio, deltaTime, UmbralBasico.TipoDeCambio.unico, intervalo, estimulacionGenerada.total, datos.spotBonuses, datos.promedioMod, datos.modPorEncima, datos.modPorDebajo);
				resultado.SetEstimulacionGeneradaEnFrame(resultado.estimulacionGeneradaEnFrame);
				resultado.SetEstimulacionGeneradaTotal(resultado.estimulacionGeneradaEnFrame);
			}
			catch (Exception)
			{
				Debug.LogWarning("Error calculando UmbralBasico de penetracion Profundidad de emocion " + m_Emo.GetType().Name);
				throw;
			}
			float estimulacionGenerada2 = resultado.estimulacionGeneradaEnFrame;
			OnPostUmbralCalculoProfundidad(penetracion, ref estimulacionGenerada2);
			resultado.SetEstimulacionGeneradaEnFrame(estimulacionGenerada2);
			resultado.SetEstimulacionGeneradaTotal(estimulacionGenerada2);
			if (config.debugPrint && config.debugPrintProfundidad && (!config.debugPrintSoloGenerada || (config.debugPrintSoloGenerada && estimulacionGenerada2 > 0f)))
			{
				MonoBehaviour.print("Profundidad:" + profundidadHoleLocal.ToString("0.0000") + " min:" + intervalo.min.ToString("0.0000") + " max:" + intervalo.max.ToString("0.0000") + " " + resultado.PrintStr());
			}
			return estimulacionGenerada2 > 0f;
		}

		private bool PoblarAnchuraData(GrupoQueCompartenValores estimuladoGrupo, float deltaTime, PenetracionesByMainInFrame.Penetracion penetracion, ref UmbralBasico.Estado resultado, out RangeValueV2 intervalo, DatosDeUmbral datos, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			if (datos == null)
			{
				throw new ArgumentNullException("datos", "datos null reference.");
			}
			float aperturaLocal = penetracion.estimulo.estadoActual.aperturaLocal;
			float cambio = aperturaLocal;
			ValorModificable estimulacionGenerada = datos.estimulacionQueGenera;
			intervalo = ObtenerRangoDeAnchura_Incompleto(penetracion.tipo, estimuladoGrupo, datos, ref emocionesValoresMods);
			OnPreUmbralCalculoAnchura(penetracion, ref cambio, ref intervalo, ref estimulacionGenerada);
			try
			{
				resultado = UmbralBasico.Calcular(cambio, deltaTime, UmbralBasico.TipoDeCambio.unico, intervalo, estimulacionGenerada.total, datos.spotBonuses, datos.promedioMod, datos.modPorEncima, datos.modPorDebajo);
				resultado.SetEstimulacionGeneradaEnFrame(resultado.estimulacionGeneradaEnFrame);
				resultado.SetEstimulacionGeneradaTotal(resultado.estimulacionGeneradaEnFrame);
			}
			catch (Exception)
			{
				Debug.LogWarning("Error calculando UmbralBasico de penetracion Anchura de emocion " + m_Emo.GetType().Name);
				throw;
			}
			float estimulacionGenerada2 = resultado.estimulacionGeneradaEnFrame;
			OnPostUmbralCalculoAnchura(penetracion, ref estimulacionGenerada2);
			resultado.SetEstimulacionGeneradaEnFrame(estimulacionGenerada2);
			resultado.SetEstimulacionGeneradaTotal(estimulacionGenerada2);
			if (config.debugPrint && config.debugPrintAnchura && (!config.debugPrintSoloGenerada || (config.debugPrintSoloGenerada && estimulacionGenerada2 > 0f)))
			{
				MonoBehaviour.print("Anchura:" + aperturaLocal.ToString("0.0000") + " min:" + intervalo.min.ToString("0.0000") + " max:" + intervalo.max.ToString("0.0000") + " " + resultado.PrintStr());
			}
			return estimulacionGenerada2 > 0f;
		}

		protected abstract void OnPreUmbralCalculoProfundidad_ModificarIntervalo(FemalePenetracionTipo tipo, ref RangeValueV2 intervalo, ref EmocionesFemeninasValues emocionesValoresMods);

		protected abstract void OnPreUmbralCalculoAnchura_ModificarIntervalo(FemalePenetracionTipo tipo, ref RangeValueV2 intervalo, ref EmocionesFemeninasValues emocionesValoresMods);

		protected abstract void OnPreUmbralCalculoProfundidad(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada);

		protected abstract void OnPostUmbralCalculoProfundidad(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada);

		protected abstract void OnPreUmbralCalculoAnchura(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada);

		protected abstract void OnPostUmbralCalculoAnchura(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada);
	}
}
