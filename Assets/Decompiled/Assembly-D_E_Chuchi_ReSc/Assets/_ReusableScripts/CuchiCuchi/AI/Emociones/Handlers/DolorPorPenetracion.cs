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
	public sealed class DolorPorPenetracion : CalculoDeEstimuloPorPenetracionRecibidaComplete
	{
		[Serializable]
		[Obsolete("ahora esta en otra clase", true)]
		public class ConfigDeMinValores
		{
			public float profundiadMinimaDeVag = 0.03f;

			public float anchuraMinimaDeVag = 0.005f;

			public float profundiadMinimaDeAnus;

			public float anchuraMinimaDeAnus;

			public float profundiadMinimaDeBoca = 0.065f;

			public float anchuraMinimaDeBoca = 0.035f;
		}

		public bool aplicarModsDeIntervalosVsEmocion = true;

		private Personalidad m_personalidad;

		private Arousal m_arousalV2;

		private Placer m_placerV2;

		[Obsolete("ahora esta en otra clase", true)]
		[SerializeField]
		private ConfigDeMinValores m_ConfigDeMinValores = new ConfigDeMinValores();

		private List<IModDeInterDeGenCoitalPenVel> m_modificadoresDeIntervaloPenVel = new List<IModDeInterDeGenCoitalPenVel>();

		[Obsolete("reemplazado por internals y hard  points", true)]
		private List<IModDeInterDeGenCoitalProfundidad> m_modificadoresDeIntervaloProfundiad = new List<IModDeInterDeGenCoitalProfundidad>();

		private List<IModDeInterDeGenCoitalAnchura> m_modificadoresDeIntervaloAnchura = new List<IModDeInterDeGenCoitalAnchura>();

		private IHolesRangosClamp m_IHolesRangosClamp_PorDesgaste;

		private ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio;

		private IPhyscisIntervalosDeProfundidadAbove m_IPhyscisIntervalosDeProfundidad;

		protected override PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana => PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor;

		protected override DatosDeUmbralSinIntervalo datosDeUmbralProfundidad_Vaginal => m_emocionesDeOwner.mapas.umbralData.dolor_Penetracion.porProfundidadVaginalV2;

		protected override RangeValueV2 intervaloProfundidad_Vaginal => m_IPhyscisIntervalosDeProfundidad.vag;

		protected override DatosDeUmbralSinIntervalo datosDeUmbralProfundidad_Anal => m_emocionesDeOwner.mapas.umbralData.dolor_Penetracion.porProfundidadAnalV2;

		protected override RangeValueV2 intervaloProfundidad_Anal => m_IPhyscisIntervalosDeProfundidad.anus;

		protected override DatosDeUmbralSinIntervalo datosDeUmbralProfundidad_Facial => m_emocionesDeOwner.mapas.umbralData.dolor_Penetracion.porPenetracionFacialProfundidadV2;

		protected override RangeValueV2 intervaloProfundidad_Facial => m_IPhyscisIntervalosDeProfundidad.facial;

		protected override RangeValueV2 intervaloProfundidad_VaginalSinHardPoints => m_IPhyscisIntervalosDeProfundidad.vagUnLimited;

		protected override RangeValueV2 intervaloProfundidad_AnalSinHardPoints => m_IPhyscisIntervalosDeProfundidad.anusUnLimited;

		protected override RangeValueV2 intervaloProfundidad_FacialSinHardPoints => m_IPhyscisIntervalosDeProfundidad.facialUnLimited;

		protected override DatosDeUmbral datosDeUmbralAnchura_Vaginal => m_emocionesDeOwner.mapas.umbralData.dolor_Penetracion.porAnchuraVaginal;

		protected override DatosDeUmbral datosDeUmbralAnchura_Anal => m_emocionesDeOwner.mapas.umbralData.dolor_Penetracion.porAnchuraAnal;

		protected override DatosDeUmbral datosDeUmbralAnchura_Facial => m_emocionesDeOwner.mapas.umbralData.dolor_Penetracion.porPenetracionFacialAnchura;

		protected override DatosDeUmbral datosDeUmbralApertura => m_emocionesDeOwner.mapas.umbralData.dolor_Penetracion.porPenetracionApertura;

		protected override DatosDeUmbral datosDeUmbralMovimiento => m_emocionesDeOwner.mapas.umbralData.dolor_Penetracion.porPenetracionMovimiento;

		protected override DatosDeUmbral datosDeUmbralPenetracion => m_emocionesDeOwner.mapas.umbralData.dolor_Penetracion.porPenetracion;

		protected override PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo => m_emocionesDeOwner.mapas.gruposDePartesEstimulantes.seinsibilidad;

		protected override PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo => m_emocionesDeOwner.mapas.gruposDePartesHumanas.seinsibilidad;

		protected override FloatPorGrupoDicc maxEmocionValuePorGrupo => null;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento_Velocidad => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.sensibilidad.porPenetracionVelAperMov.incremento;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion_Velocidad => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.sensibilidad.porPenetracionVelAperMov.expancion;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento_Apertura => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.sensibilidad.porPenetracionVelAperMov.incremento;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion_Apertura => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.sensibilidad.porPenetracionVelAperMov.expancion;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento_Movimiento => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.sensibilidad.porPenetracionVelAperMov.incremento;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion_Movimiento => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.sensibilidad.porPenetracionVelAperMov.expancion;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento_Anchura => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.sensibilidad.porPenetracionAnchura.incremento;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion_Anchura => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.sensibilidad.porPenetracionAnchura.expancion;

		protected override FloatPorGrupoDicc parteEstimulada_EmocionGeneradaModPorGrupo => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.seinsibilidadEstimulados;

		protected override FloatPorGrupoDicc parteEstimulante_EmocionGeneradaModPorGrupo => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.seinsibilidadEstimulantes;

		protected override float bufferParaGenerarEstimuloPorAnchura => TiempoDeResistenciaDeHoleAtributos();

		protected override float bufferParaGenerarEstimuloPorProfundidad => TiempoDeResistenciaDeHoleAtributos();

		protected override float bufferParaGenerarEstimuloPorPenetracion => TiempoDeResistenciaDeHoleAtributos();

		[Obsolete("ahora esta en otra clase", true)]
		public ConfigDeMinValores configDeMinValores => m_ConfigDeMinValores;

		protected override ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion modificablesDeIntervalos => m_modificablesDeInteraccio;

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		private float TiempoDeResistenciaDeHoleAtributos()
		{
			float num = m_arousalV2.value.mod + 1f;
			float t = MathfExtension.InverseLerpConMedio(0f, 0.3333333f, 1f, m_personalidad.optimismo);
			t = MathfExtension.LerpConMedio(0f, 1f, 4.8f, t);
			return t * num;
		}

		protected override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is Dolor;
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IHolesRangosClamp_PorDesgaste = this.GetComponentEnRoot<IHolesRangosClamp>();
			if (m_IHolesRangosClamp_PorDesgaste == null)
			{
				throw new ArgumentNullException("m_IHolesRangosClamp", "m_IHolesRangosClamp null reference.");
			}
			m_IPhyscisIntervalosDeProfundidad = this.GetComponentEnRoot<IPhyscisIntervalosDeProfundidadAbove>();
			if (m_IPhyscisIntervalosDeProfundidad == null)
			{
				throw new ArgumentNullException("m_IPhyscisIntervalosDeProfundidad", "m_IPhyscisIntervalosDeProfundidad null reference.");
			}
			m_arousalV2 = m_emocionesDeOwner.GetComponentInChildren<Arousal>();
			if (m_arousalV2 == null)
			{
				throw new ArgumentNullException("m_arousal", "m_arousal null reference.");
			}
			m_placerV2 = m_emocionesDeOwner.GetComponentInChildren<Placer>();
			if (m_placerV2 == null)
			{
				throw new ArgumentNullException("Placer", "Placer null reference.");
			}
			m_personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
			}
			m_modificablesDeInteraccio = base.emo.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_emocionesDeOwner.GetComponentsInChildren(m_modificadoresDeIntervaloPenVel);
			m_emocionesDeOwner.GetComponentsInChildren(m_modificadoresDeIntervaloAnchura);
		}

		protected override void OnPostUmbralCalculoAnchura(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada)
		{
		}

		protected override void OnPostUmbralCalculoApertura(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada)
		{
		}

		protected override void OnPostUmbralCalculoMovimiento(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada)
		{
		}

		protected override void OnPostUmbralCalculoPenetracion(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada)
		{
		}

		protected override void OnPostUmbralCalculoProfundidad(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada)
		{
		}

		protected override void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, GrupoQueCompartenValores estimulante, EstimuloPenetrante estimulo, ref float maxEmotionValue)
		{
		}

		protected override void OnPreUmbralCalculoApertura(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambioSuavizado, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada)
		{
			if (aplicarModsDeIntervalosVsEmocion)
			{
				MapaDeEmociones.ModificadoresDeIntervalosSegunEmocion.ModificadoresSegunPlacerArousal porPenetracionApertura = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.dolor.porPenetracionApertura;
				intervalo = porPenetracionApertura.vsArousal.Modificar(intervalo, m_arousalV2, 1f);
				intervalo = porPenetracionApertura.vsPlacer.Modificar(intervalo, m_placerV2, 1f);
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
					m_modificadoresDeIntervaloPenVel[i].StackIfGreater(m_Emo.reaccion, penetracion.tipo, ref intervalo);
				}
			}
		}

		protected override void OnPreUmbralCalculoMovimiento(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambioSuavizado, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada)
		{
			if (aplicarModsDeIntervalosVsEmocion)
			{
				MapaDeEmociones.ModificadoresDeIntervalosSegunEmocion.ModificadoresSegunPlacerArousal porPenetracionMovimiento = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.dolor.porPenetracionMovimiento;
				intervalo = porPenetracionMovimiento.vsArousal.Modificar(intervalo, m_arousalV2, 1f);
				intervalo = porPenetracionMovimiento.vsPlacer.Modificar(intervalo, m_placerV2, 1f);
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
					m_modificadoresDeIntervaloPenVel[i].StackIfGreater(m_Emo.reaccion, penetracion.tipo, ref intervalo);
				}
			}
		}

		protected override void OnPreUmbralCalculoPenetracion(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambioSuavizado, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			if (aplicarModsDeIntervalosVsEmocion)
			{
				if (!emocionesValoresMods.loaded)
				{
					emocionesValoresMods = m_emocionesDeOwner.ObtenerModsFemeninos();
				}
				MapaDeEmociones.ModificadoresDeIntervalosSegunEmocion.ModificadoresSegunPlacerArousal porPenetracion = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.dolor.porPenetracion;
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
					m_modificadoresDeIntervaloPenVel[i].StackIfGreater(m_Emo.reaccion, penetracion.tipo, ref intervalo);
				}
				float max;
				float min;
				switch (penetracion.tipo)
				{
				case FemalePenetracionTipo.vag:
					max = Mathf.Clamp(intervalo.max, m_IHolesRangosClamp_PorDesgaste.vag.motion.min * 0.1f, m_IHolesRangosClamp_PorDesgaste.vag.motion.max * 0.1f);
					min = Mathf.Clamp(intervalo.min, m_IHolesRangosClamp_PorDesgaste.vag.motion.min, m_IHolesRangosClamp_PorDesgaste.vag.motion.max);
					break;
				case FemalePenetracionTipo.anus:
					max = Mathf.Clamp(intervalo.max, m_IHolesRangosClamp_PorDesgaste.anus.motion.min * 0.1f, m_IHolesRangosClamp_PorDesgaste.anus.motion.max * 0.1f);
					min = Mathf.Clamp(intervalo.min, m_IHolesRangosClamp_PorDesgaste.anus.motion.min, m_IHolesRangosClamp_PorDesgaste.anus.motion.max);
					break;
				case FemalePenetracionTipo.facial:
					max = Mathf.Clamp(intervalo.max, m_IHolesRangosClamp_PorDesgaste.garganta.motion.min * 0.1f, m_IHolesRangosClamp_PorDesgaste.garganta.motion.max * 0.1f);
					min = Mathf.Clamp(intervalo.min, m_IHolesRangosClamp_PorDesgaste.garganta.motion.min, m_IHolesRangosClamp_PorDesgaste.garganta.motion.max);
					break;
				default:
					throw new ArgumentOutOfRangeException(base.tipo.ToString());
				}
				intervalo = RangeValueV2.TryNew(min, max);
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
			intervalo = RangeValueV2.TryNew(rangeValueV.min, rangeValueV.max, 0.05f);
		}

		protected override void OnPreUmbralCalculoProfundidad_ModificarIntervalo(FemalePenetracionTipo tipo, ref RangeValueV2 intervalo, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			_ = aplicarModsDeIntervalosVsEmocion;
		}

		protected override void OnPreUmbralCalculoProfundidad(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada)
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
			switch (penetracion.tipo)
			{
			case FemalePenetracionTipo.anus:
				estimulacionGenerada.moded *= m_IPhyscisIntervalosDeProfundidad.anusWeight;
				break;
			case FemalePenetracionTipo.vag:
				estimulacionGenerada.moded *= m_IPhyscisIntervalosDeProfundidad.vagWeight;
				break;
			case FemalePenetracionTipo.facial:
				estimulacionGenerada.moded *= m_IPhyscisIntervalosDeProfundidad.facialWeight;
				break;
			default:
				throw new ArgumentOutOfRangeException(penetracion.tipo.ToString());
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
				MapaDeEmociones.ModificadoresDeIntervalosSegunEmocion.ModificadoresSegunPlacerArousal porPenetracionAnchura = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.dolor.porPenetracionAnchura;
				float num = 1f;
				intervalo = porPenetracionAnchura.vsArousal.Modificar(intervalo, emocionesValoresMods.arousal * num);
				intervalo = porPenetracionAnchura.vsPlacer.Modificar(intervalo, emocionesValoresMods.humanasValues.placer * num);
				for (int i = 0; i < m_modificadoresDeIntervaloAnchura.Count; i++)
				{
					m_modificadoresDeIntervaloAnchura[i].StackIfGreater(m_Emo.reaccion, tipo, ref intervalo);
				}
				float max;
				float min;
				switch (tipo)
				{
				case FemalePenetracionTipo.vag:
					max = Mathf.Clamp(intervalo.max, m_IHolesRangosClamp_PorDesgaste.vag.anchura.min * 0.1f, m_IHolesRangosClamp_PorDesgaste.vag.anchura.max * 0.1f);
					min = Mathf.Clamp(intervalo.min, m_IHolesRangosClamp_PorDesgaste.vag.anchura.min, m_IHolesRangosClamp_PorDesgaste.vag.anchura.max);
					break;
				case FemalePenetracionTipo.anus:
					max = Mathf.Clamp(intervalo.max, m_IHolesRangosClamp_PorDesgaste.anus.anchura.min * 0.1f, m_IHolesRangosClamp_PorDesgaste.anus.anchura.max * 0.1f);
					min = Mathf.Clamp(intervalo.min, m_IHolesRangosClamp_PorDesgaste.anus.anchura.min, m_IHolesRangosClamp_PorDesgaste.anus.anchura.max);
					break;
				case FemalePenetracionTipo.facial:
					max = Mathf.Clamp(intervalo.max, m_IHolesRangosClamp_PorDesgaste.garganta.anchura.min * 0.1f, m_IHolesRangosClamp_PorDesgaste.garganta.anchura.max * 0.1f);
					min = Mathf.Clamp(intervalo.min, m_IHolesRangosClamp_PorDesgaste.garganta.anchura.min, m_IHolesRangosClamp_PorDesgaste.garganta.anchura.max);
					break;
				default:
					throw new ArgumentOutOfRangeException(tipo.ToString());
				}
				intervalo = RangeValueV2.TryNew(min, max);
			}
		}

		protected override void OnPreUmbralCalculoAnchura(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada)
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
