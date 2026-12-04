using System;
using System.Collections.Generic;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public sealed class PlacerPorPenetraciones : CalculoDeEstimuloPorPenetracionRecibidaComplete
	{
		public bool aplicarModsDeIntervalosVsEmocion = true;

		private List<IModDeInterDeGenCoitalPenVel> m_modificadoresDeIntervaloPenVel = new List<IModDeInterDeGenCoitalPenVel>();

		[Obsolete("reemplazado por internals y hard  points", true)]
		private List<IModDeInterDeGenCoitalProfundidad> m_modificadoresDeIntervaloProfundiad = new List<IModDeInterDeGenCoitalProfundidad>();

		private List<IModDeInterDeGenCoitalAnchura> m_modificadoresDeIntervaloAnchura = new List<IModDeInterDeGenCoitalAnchura>();

		private ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio;

		private Arousal m_arousalV2;

		private IHolesRangosClamp m_IHolesRangosClamp_PorDesgaste;

		private IPhyscisIntervalosDeProfundidadMiddle m_IPhyscisIntervalosDeProfundidad;

		protected override PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana => PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor;

		protected sealed override DatosDeUmbral datosDeUmbralApertura => m_emocionesDeOwner.mapas.umbralData.placer_Penetracion.porPenetracionApertura;

		protected sealed override DatosDeUmbral datosDeUmbralMovimiento => m_emocionesDeOwner.mapas.umbralData.placer_Penetracion.porPenetracionMovimiento;

		protected sealed override DatosDeUmbral datosDeUmbralPenetracion => m_emocionesDeOwner.mapas.umbralData.placer_Penetracion.porPenetracion;

		protected override DatosDeUmbralSinIntervalo datosDeUmbralProfundidad_Vaginal => m_emocionesDeOwner.mapas.umbralData.placer_Penetracion.porProfundidadVaginalV2;

		protected override RangeValueV2 intervaloProfundidad_Vaginal => m_IPhyscisIntervalosDeProfundidad.vag;

		protected override DatosDeUmbralSinIntervalo datosDeUmbralProfundidad_Anal => m_emocionesDeOwner.mapas.umbralData.placer_Penetracion.porProfundidadAnalV2;

		protected override RangeValueV2 intervaloProfundidad_Anal => m_IPhyscisIntervalosDeProfundidad.anus;

		protected override DatosDeUmbralSinIntervalo datosDeUmbralProfundidad_Facial => m_emocionesDeOwner.mapas.umbralData.placer_Penetracion.porPenetracionFacialProfundidadV2;

		protected override RangeValueV2 intervaloProfundidad_Facial => m_IPhyscisIntervalosDeProfundidad.facial;

		protected override RangeValueV2 intervaloProfundidad_VaginalSinHardPoints => m_IPhyscisIntervalosDeProfundidad.vagUnLimited;

		protected override RangeValueV2 intervaloProfundidad_AnalSinHardPoints => m_IPhyscisIntervalosDeProfundidad.anusUnLimited;

		protected override RangeValueV2 intervaloProfundidad_FacialSinHardPoints => m_IPhyscisIntervalosDeProfundidad.facialUnLimited;

		protected override DatosDeUmbral datosDeUmbralAnchura_Vaginal => m_emocionesDeOwner.mapas.umbralData.placer_Penetracion.porAnchuraVaginal;

		protected override DatosDeUmbral datosDeUmbralAnchura_Anal => m_emocionesDeOwner.mapas.umbralData.placer_Penetracion.porAnchuraAnal;

		protected override DatosDeUmbral datosDeUmbralAnchura_Facial => m_emocionesDeOwner.mapas.umbralData.placer_Penetracion.porPenetracionFacialAnchura;

		protected override float bufferParaGenerarEstimuloPorAnchura => 0f;

		protected override float bufferParaGenerarEstimuloPorProfundidad => 0f;

		protected override float bufferParaGenerarEstimuloPorPenetracion => 0f;

		protected sealed override PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo => m_emocionesDeOwner.mapas.gruposDePartesHumanas.erogeno;

		protected sealed override PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo => m_emocionesDeOwner.mapas.gruposDePartesEstimulantes.erogeno;

		protected sealed override FloatPorGrupoDicc maxEmocionValuePorGrupo => m_emocionesDeOwner.mapas.maxEmocionValuePorGrupo.placer;

		protected sealed override FloatPorGrupoDicc parteEstimulante_EmocionGeneradaModPorGrupo => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.erogenoEstimulantes;

		protected sealed override FloatPorGrupoDicc parteEstimulada_EmocionGeneradaModPorGrupo => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.erogenoEstimulados;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento_Velocidad => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.erogeno.porPenetracionVelAperMov.incremento;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion_Velocidad => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.erogeno.porPenetracionVelAperMov.expancion;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento_Apertura => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.erogeno.porPenetracionVelAperMov.incremento;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion_Apertura => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.erogeno.porPenetracionVelAperMov.expancion;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento_Movimiento => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.erogeno.porPenetracionVelAperMov.incremento;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion_Movimiento => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.erogeno.porPenetracionVelAperMov.expancion;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento_Anchura => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.erogeno.porPenetracionAnchura.incremento;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion_Anchura => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.erogeno.porPenetracionAnchura.expancion;

		protected override ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion modificablesDeIntervalos => m_modificablesDeInteraccio;

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		protected override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is Placer;
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IHolesRangosClamp_PorDesgaste = this.GetComponentEnRoot<IHolesRangosClamp>();
			if (m_IHolesRangosClamp_PorDesgaste == null)
			{
				throw new ArgumentNullException("m_IHolesRangosClamp", "m_IHolesRangosClamp null reference.");
			}
			m_IPhyscisIntervalosDeProfundidad = this.GetComponentEnRoot<IPhyscisIntervalosDeProfundidadMiddle>();
			if (m_IPhyscisIntervalosDeProfundidad == null)
			{
				throw new ArgumentNullException("m_IPhyscisIntervalosDeProfundidad", "m_IPhyscisIntervalosDeProfundidad null reference.");
			}
			m_arousalV2 = m_emocionesDeOwner.GetComponentInChildren<Arousal>();
			if (m_arousalV2 == null)
			{
				throw new ArgumentNullException("m_arousal", "m_arousal null reference.");
			}
			m_modificablesDeInteraccio = base.emo.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_emocionesDeOwner.GetComponentsInChildren(m_modificadoresDeIntervaloPenVel);
			m_emocionesDeOwner.GetComponentsInChildren(m_modificadoresDeIntervaloAnchura);
		}

		protected sealed override void OnPostUmbralCalculoApertura(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada)
		{
		}

		protected sealed override void OnPostUmbralCalculoMovimiento(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada)
		{
		}

		protected sealed override void OnPostUmbralCalculoPenetracion(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada)
		{
		}

		protected sealed override void OnPostUmbralCalculoProfundidad(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada)
		{
		}

		protected sealed override void OnPostUmbralCalculoAnchura(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada)
		{
		}

		protected sealed override void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, GrupoQueCompartenValores estimulante, EstimuloPenetrante estimulo, ref float maxEmotionValue)
		{
			FloatPorGrupoDicc placerModificacionAlArousalMaximo = m_emocionesDeOwner.mapas.maxEmocionValuePorGrupo.placerModificacionAlArousalMaximo;
			if (!(placerModificacionAlArousalMaximo == null))
			{
				float valor = placerModificacionAlArousalMaximo[grupoEstimulado].valor;
				maxEmotionValue = Mathf.Lerp(maxEmotionValue, maxEmotionValue * valor, m_arousalV2.value.mod);
			}
		}

		protected sealed override void OnPreUmbralCalculoApertura(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambioSuavizado, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada)
		{
			if (aplicarModsDeIntervalosVsEmocion)
			{
				Emocion emocion = m_Emo;
				MapaDeEmociones.ModificadoresDeIntervalosSegunEmocion.ModificadoresSegunPlacerArousal porPenetracionApertura = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.placer.porPenetracionApertura;
				intervalo = porPenetracionApertura.vsArousal.Modificar(intervalo, m_arousalV2, 1f);
				intervalo = porPenetracionApertura.vsPlacer.Modificar(intervalo, emocion, 1f);
				ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesMix modificador = m_modificablesDeInteraccio.GetModificador(penetracion.estimulo, penetracion.tipo.ParseAParteDelCuerpoHumano(), penetracion.estimulanteParte);
				ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced advanced = modificador.advanced;
				if (advanced != null)
				{
					estimulacionGenerada.moded *= advanced.gainModificable.ModificarValor(1f);
					intervalo.Expandir(advanced.interExpandModificable.ModificarValor(1f));
					intervalo.Increase(advanced.interPositionMinMaxModificable.ModificarValor(1f));
					intervalo.IncreaseMinAndKeepLenght(advanced.interPositionMinModificable.ModificarValor(1f));
					intervalo.IncreaseMaxAndKeepLenght(advanced.interPositionMaxModificable.ModificarValor(1f));
				}
				ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesTradicional tradicional = modificador.tradicional;
				if (tradicional != null)
				{
					estimulacionGenerada.moded *= tradicional.gainModificable.ModificarValor(1f);
					intervalo.Expandir(tradicional.interExpandModificable.ModificarValor(1f));
					intervalo.Increase(tradicional.interPositionMinMaxModificable.ModificarValor(1f));
					intervalo.IncreaseMinAndKeepLenght(tradicional.interPositionMinModificable.ModificarValor(1f));
					intervalo.IncreaseMaxAndKeepLenght(tradicional.interPositionMaxModificable.ModificarValor(1f));
				}
				for (int i = 0; i < m_modificadoresDeIntervaloPenVel.Count; i++)
				{
					m_modificadoresDeIntervaloPenVel[i].Max(m_Emo.reaccion, penetracion.tipo, ref intervalo);
				}
			}
		}

		protected sealed override void OnPreUmbralCalculoMovimiento(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambioSuavizado, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada)
		{
			if (aplicarModsDeIntervalosVsEmocion)
			{
				Emocion emocion = m_Emo;
				MapaDeEmociones.ModificadoresDeIntervalosSegunEmocion.ModificadoresSegunPlacerArousal porPenetracionMovimiento = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.placer.porPenetracionMovimiento;
				intervalo = porPenetracionMovimiento.vsArousal.Modificar(intervalo, m_arousalV2, 1f);
				intervalo = porPenetracionMovimiento.vsPlacer.Modificar(intervalo, emocion, 1f);
				ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesMix modificador = m_modificablesDeInteraccio.GetModificador(penetracion.estimulo, penetracion.tipo.ParseAParteDelCuerpoHumano(), penetracion.estimulanteParte);
				ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced advanced = modificador.advanced;
				if (advanced != null)
				{
					estimulacionGenerada.moded *= advanced.gainModificable.ModificarValor(1f);
					intervalo.Expandir(advanced.interExpandModificable.ModificarValor(1f));
					intervalo.Increase(advanced.interPositionMinMaxModificable.ModificarValor(1f));
					intervalo.IncreaseMinAndKeepLenght(advanced.interPositionMinModificable.ModificarValor(1f));
					intervalo.IncreaseMaxAndKeepLenght(advanced.interPositionMaxModificable.ModificarValor(1f));
				}
				ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesTradicional tradicional = modificador.tradicional;
				if (tradicional != null)
				{
					estimulacionGenerada.moded *= tradicional.gainModificable.ModificarValor(1f);
					intervalo.Expandir(tradicional.interExpandModificable.ModificarValor(1f));
					intervalo.Increase(tradicional.interPositionMinMaxModificable.ModificarValor(1f));
					intervalo.IncreaseMinAndKeepLenght(tradicional.interPositionMinModificable.ModificarValor(1f));
					intervalo.IncreaseMaxAndKeepLenght(tradicional.interPositionMaxModificable.ModificarValor(1f));
				}
				for (int i = 0; i < m_modificadoresDeIntervaloPenVel.Count; i++)
				{
					m_modificadoresDeIntervaloPenVel[i].Max(m_Emo.reaccion, penetracion.tipo, ref intervalo);
				}
			}
		}

		protected sealed override void OnPreUmbralCalculoPenetracion(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambioSuavizado, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			if (aplicarModsDeIntervalosVsEmocion)
			{
				if (!emocionesValoresMods.loaded)
				{
					emocionesValoresMods = m_emocionesDeOwner.ObtenerModsFemeninos();
				}
				MapaDeEmociones.ModificadoresDeIntervalosSegunEmocion.ModificadoresSegunPlacerArousal porPenetracion = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.placer.porPenetracion;
				intervalo = porPenetracion.vsArousal.Modificar(intervalo, emocionesValoresMods.arousal);
				intervalo = porPenetracion.vsPlacer.Modificar(intervalo, emocionesValoresMods.humanasValues.placer);
				ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesMix modificador = m_modificablesDeInteraccio.GetModificador(penetracion.estimulo, penetracion.tipo.ParseAParteDelCuerpoHumano(), penetracion.estimulanteParte);
				ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced advanced = modificador.advanced;
				if (advanced != null)
				{
					estimulacionGenerada.moded *= advanced.gainModificable.ModificarValor(1f);
					intervalo.Expandir(advanced.interExpandModificable.ModificarValor(1f));
					intervalo.Increase(advanced.interPositionMinMaxModificable.ModificarValor(1f));
					intervalo.IncreaseMinAndKeepLenght(advanced.interPositionMinModificable.ModificarValor(1f));
					intervalo.IncreaseMaxAndKeepLenght(advanced.interPositionMaxModificable.ModificarValor(1f));
				}
				ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesTradicional tradicional = modificador.tradicional;
				if (tradicional != null)
				{
					estimulacionGenerada.moded *= tradicional.gainModificable.ModificarValor(1f);
					intervalo.Expandir(tradicional.interExpandModificable.ModificarValor(1f));
					intervalo.Increase(tradicional.interPositionMinMaxModificable.ModificarValor(1f));
					intervalo.IncreaseMinAndKeepLenght(tradicional.interPositionMinModificable.ModificarValor(1f));
					intervalo.IncreaseMaxAndKeepLenght(tradicional.interPositionMaxModificable.ModificarValor(1f));
				}
				for (int i = 0; i < m_modificadoresDeIntervaloPenVel.Count; i++)
				{
					m_modificadoresDeIntervaloPenVel[i].Max(m_Emo.reaccion, penetracion.tipo, ref intervalo);
				}
				float max;
				float min;
				switch (penetracion.tipo)
				{
				case FemalePenetracionTipo.vag:
					max = Mathf.Clamp(intervalo.max, m_IHolesRangosClamp_PorDesgaste.vag.motion.min, m_IHolesRangosClamp_PorDesgaste.vag.motion.max);
					min = Mathf.Clamp(intervalo.min, 0f, max);
					break;
				case FemalePenetracionTipo.anus:
					max = Mathf.Clamp(intervalo.max, m_IHolesRangosClamp_PorDesgaste.anus.motion.min, m_IHolesRangosClamp_PorDesgaste.anus.motion.max);
					min = Mathf.Clamp(intervalo.min, 0f, max);
					break;
				case FemalePenetracionTipo.facial:
					max = Mathf.Clamp(intervalo.max, m_IHolesRangosClamp_PorDesgaste.garganta.motion.min, m_IHolesRangosClamp_PorDesgaste.garganta.motion.max);
					min = Mathf.Clamp(intervalo.min, 0f, max);
					break;
				default:
					throw new ArgumentOutOfRangeException(base.tipo.ToString());
				}
				intervalo = RangeValueV2.TryNew(min, max, 0.01f);
			}
		}

		protected override void ClampRangoDeProfundidadSegunInternals(ref RangeValueV2 intervalo, FemalePenetracionTipo tipo, bool incluirHardPoints)
		{
			RangeValueV2 rangeValueV = tipo switch
			{
				FemalePenetracionTipo.anus => incluirHardPoints ? intervaloProfundidad_Anal : intervaloProfundidad_AnalSinHardPoints, 
				FemalePenetracionTipo.vag => incluirHardPoints ? intervaloProfundidad_Vaginal : intervaloProfundidad_VaginalSinHardPoints, 
				FemalePenetracionTipo.facial => incluirHardPoints ? intervaloProfundidad_Facial : intervaloProfundidad_FacialSinHardPoints, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
			intervalo = RangeValueV2.TryNew_MaxFixed(rangeValueV.min, rangeValueV.max, 0.05f);
		}

		protected sealed override void OnPreUmbralCalculoProfundidad_ModificarIntervalo(FemalePenetracionTipo tipo, ref RangeValueV2 intervalo, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			_ = aplicarModsDeIntervalosVsEmocion;
		}

		protected sealed override void OnPreUmbralCalculoProfundidad(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambioSuavizado, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada)
		{
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvanced = m_modificablesDeInteraccio.GetModificadorAdvanced(penetracion.estimulo, penetracion.tipo.ParseAParteDelCuerpoHumano(), penetracion.estimulanteParte, esGolpe: false, SensitiveFemaleHoleType.bottom);
			if (modificadorAdvanced != null)
			{
				estimulacionGenerada.moded *= modificadorAdvanced.gainModificable.ModificarValor(1f);
				intervalo.Expandir(modificadorAdvanced.interExpandModificable.ModificarValor(1f));
				intervalo.Increase(modificadorAdvanced.interPositionMinMaxModificable.ModificarValor(1f));
				intervalo.IncreaseMinAndKeepLenght(modificadorAdvanced.interPositionMinModificable.ModificarValor(1f));
				intervalo.IncreaseMaxAndKeepLenght(modificadorAdvanced.interPositionMaxModificable.ModificarValor(1f));
			}
		}

		protected sealed override void OnPreUmbralCalculoAnchura_ModificarIntervalo(FemalePenetracionTipo tipo, ref RangeValueV2 intervalo, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			if (aplicarModsDeIntervalosVsEmocion)
			{
				if (!emocionesValoresMods.loaded)
				{
					emocionesValoresMods = m_emocionesDeOwner.ObtenerModsFemeninos();
				}
				MapaDeEmociones.ModificadoresDeIntervalosSegunEmocion.ModificadoresSegunPlacerArousal porPenetracionAnchura = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.placer.porPenetracionAnchura;
				intervalo = porPenetracionAnchura.vsArousal.Modificar(intervalo, emocionesValoresMods.arousal);
				intervalo = porPenetracionAnchura.vsPlacer.Modificar(intervalo, emocionesValoresMods.humanasValues.placer);
				for (int i = 0; i < m_modificadoresDeIntervaloAnchura.Count; i++)
				{
					m_modificadoresDeIntervaloAnchura[i].Max(m_Emo.reaccion, tipo, ref intervalo);
				}
				float max;
				float min;
				switch (tipo)
				{
				case FemalePenetracionTipo.vag:
					max = Mathf.Clamp(intervalo.max, m_IHolesRangosClamp_PorDesgaste.vag.anchura.min, m_IHolesRangosClamp_PorDesgaste.vag.anchura.max);
					min = Mathf.Clamp(intervalo.min, 0f, max);
					break;
				case FemalePenetracionTipo.anus:
					max = Mathf.Clamp(intervalo.max, m_IHolesRangosClamp_PorDesgaste.anus.anchura.min, m_IHolesRangosClamp_PorDesgaste.anus.anchura.max);
					min = Mathf.Clamp(intervalo.min, 0f, max);
					break;
				case FemalePenetracionTipo.facial:
					max = Mathf.Clamp(intervalo.max, m_IHolesRangosClamp_PorDesgaste.garganta.anchura.min, m_IHolesRangosClamp_PorDesgaste.garganta.anchura.max);
					min = Mathf.Clamp(intervalo.min, 0f, max);
					break;
				default:
					throw new ArgumentOutOfRangeException(tipo.ToString());
				}
				intervalo = RangeValueV2.TryNew(min, max, 0.01f);
			}
		}

		protected sealed override void OnPreUmbralCalculoAnchura(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada)
		{
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvanced = m_modificablesDeInteraccio.GetModificadorAdvanced(penetracion.estimulo, penetracion.tipo.ParseAParteDelCuerpoHumano(), penetracion.estimulanteParte, esGolpe: false, SensitiveFemaleHoleType.walls);
			if (modificadorAdvanced != null)
			{
				estimulacionGenerada.moded *= modificadorAdvanced.gainModificable.ModificarValor(1f);
				intervalo.Expandir(modificadorAdvanced.interExpandModificable.ModificarValor(1f));
				intervalo.Increase(modificadorAdvanced.interPositionMinMaxModificable.ModificarValor(1f));
				intervalo.IncreaseMinAndKeepLenght(modificadorAdvanced.interPositionMinModificable.ModificarValor(1f));
				intervalo.IncreaseMaxAndKeepLenght(modificadorAdvanced.interPositionMaxModificable.ModificarValor(1f));
			}
		}
	}
}
