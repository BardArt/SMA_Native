using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Globales;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Helpers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores
{
	public class InterpretadorDeFemales : HelperDeInterpretadorBase, IFemaleCharInfo, IFemaleCharInfoPromediable
	{
		public class AparienciaDataWrap : AlteradoresDataWrap, IInterpretadorHelperConAlteradoresDeApariencia, IBodySuperficialInterpretadorHelper
		{
			public float estatura;

			public float GetWorldSpaceEstatura()
			{
				return estatura;
			}

			IReadOnlyDictionary<string, ModificadoresDeAlterador> IInterpretadorHelperConAlteradoresDeApariencia.GetPreparedAlteradoresAparienciaDicc()
			{
				return alteradoresData;
			}
		}

		public class PersonalidadDataWrap : AlteradoresDataWrap, IInterpretadorHelperConAlteradoresDePersonalidad
		{
			IReadOnlyDictionary<string, ModificadoresDeAlterador> IInterpretadorHelperConAlteradoresDePersonalidad.GetPreparedAlteradoresPersonalidadDicc()
			{
				return alteradoresData;
			}
		}

		public abstract class AlteradoresDataWrap
		{
			public Dictionary<string, ModificadoresDeAlterador> alteradoresData = new Dictionary<string, ModificadoresDeAlterador>();
		}

		[Serializable]
		private class HoleEstadisticas : IEstadisticasDeHoleInterpretadorHelper
		{
			[SerializeField]
			private RangeValueV2 m_VaginalProfundidadRangoDeSufrimiento;

			[SerializeField]
			private RangeValueV2 m_VaginalAnchuraRangoDeSufrimiento;

			[SerializeField]
			private RangeValueV2 m_OralProfundidadRangoDeSufrimiento;

			[SerializeField]
			private RangeValueV2 m_OralAnchuraRangoDeSufrimiento;

			[SerializeField]
			private RangeValueV2 m_AnalProfundidadRangoDeSufrimiento;

			[SerializeField]
			private RangeValueV2 m_AnalAnchuraRangoDeSufrimiento;

			[SerializeField]
			private float m_anusScale;

			[SerializeField]
			private float m_vagScale;

			[SerializeField]
			private float m_facialScale;

			private IEstadisticasDeHoleInterpretadorHelper.OffsetGetterHandler m_offsetGetter;

			private HelperDeInterpretadorBase m_helper;

			private void AnalAnchuraRangoDeSufrimiento(ref EmocionesFemeninasValues aceptanceMod)
			{
				RangeValueV2 analAnchuraRangoDeSufrimiento = m_helper.dolorPorPenetracion.ObtenerRangoDeAnchura_Incompleto(FemalePenetracionTipo.anus, ref aceptanceMod);
				m_AnalAnchuraRangoDeSufrimiento = analAnchuraRangoDeSufrimiento;
			}

			private void AnalProfundidadRangoDeSufrimiento(ref EmocionesFemeninasValues aceptanceMod)
			{
				RangeValueV2 rangeValueV = m_helper.dolorPorPenetracion.ObtenerRangoDeProfundidad_Incompleto(FemalePenetracionTipo.anus, ref aceptanceMod, incluirHardPoints: false);
				m_AnalProfundidadRangoDeSufrimiento = new RangeValueV2(rangeValueV.max * 1.05f, rangeValueV.max * 1.1f);
			}

			private void OralAnchuraRangoDeSufrimiento(ref EmocionesFemeninasValues aceptanceMod)
			{
				RangeValueV2 oralAnchuraRangoDeSufrimiento = m_helper.dolorPorPenetracion.ObtenerRangoDeAnchura_Incompleto(FemalePenetracionTipo.facial, ref aceptanceMod);
				m_OralAnchuraRangoDeSufrimiento = oralAnchuraRangoDeSufrimiento;
			}

			private void OralProfundidadRangoDeSufrimiento(ref EmocionesFemeninasValues aceptanceMod)
			{
				RangeValueV2 rangeValueV = m_helper.dolorPorPenetracion.ObtenerRangoDeProfundidad_Incompleto(FemalePenetracionTipo.facial, ref aceptanceMod, incluirHardPoints: false);
				m_OralProfundidadRangoDeSufrimiento = new RangeValueV2(rangeValueV.max * 1.05f, rangeValueV.max * 1.1f);
			}

			private void VaginalAnchuraRangoDeSufrimiento(ref EmocionesFemeninasValues aceptanceMod)
			{
				RangeValueV2 vaginalAnchuraRangoDeSufrimiento = m_helper.dolorPorPenetracion.ObtenerRangoDeAnchura_Incompleto(FemalePenetracionTipo.vag, ref aceptanceMod);
				m_VaginalAnchuraRangoDeSufrimiento = vaginalAnchuraRangoDeSufrimiento;
			}

			private void VaginalProfundidadRangoDeSufrimiento(ref EmocionesFemeninasValues aceptanceMod)
			{
				RangeValueV2 rangeValueV = m_helper.dolorPorPenetracion.ObtenerRangoDeProfundidad_Incompleto(FemalePenetracionTipo.vag, ref aceptanceMod, incluirHardPoints: false);
				m_VaginalProfundidadRangoDeSufrimiento = new RangeValueV2(rangeValueV.max * 1.05f, rangeValueV.max * 1.1f);
			}

			public void Init(HelperDeInterpretadorBase helper)
			{
				m_helper = helper;
				EmocionesFemeninasValues aceptanceMod = EmocionesFemeninasValues.emptyValid;
				aceptanceMod.humanasValues.placer = 0.99f;
				m_offsetGetter = (float input, RangeValueV2 rango) => UmbralBasico.Calcular(input, rango, 1f, SpotBonuses.@default, 0.5f, 1f).offsetMod;
				m_anusScale = m_helper.anus.worldScaleReal;
				m_vagScale = m_helper.vag.worldScaleReal;
				m_facialScale = m_helper.boca.worldScaleReal;
				VaginalProfundidadRangoDeSufrimiento(ref aceptanceMod);
				VaginalAnchuraRangoDeSufrimiento(ref aceptanceMod);
				AnalProfundidadRangoDeSufrimiento(ref aceptanceMod);
				AnalAnchuraRangoDeSufrimiento(ref aceptanceMod);
				OralProfundidadRangoDeSufrimiento(ref aceptanceMod);
				OralAnchuraRangoDeSufrimiento(ref aceptanceMod);
			}

			void IEstadisticasDeHoleInterpretadorHelper.VaginalProfundidadRangoDeSufrimiento(out IEstadisticasDeHoleInterpretadorHelper.OffsetGetterHandler offsetGetter, out RangeValueV2 rangoLocalCoitalPene, out float holeScale)
			{
				offsetGetter = m_offsetGetter;
				rangoLocalCoitalPene = m_VaginalProfundidadRangoDeSufrimiento;
				holeScale = m_vagScale;
			}

			void IEstadisticasDeHoleInterpretadorHelper.AnalProfundidadRangoDeSufrimiento(out IEstadisticasDeHoleInterpretadorHelper.OffsetGetterHandler offsetGetter, out RangeValueV2 rangoLocalCoitalPene, out float holeScale)
			{
				offsetGetter = m_offsetGetter;
				rangoLocalCoitalPene = m_AnalProfundidadRangoDeSufrimiento;
				holeScale = m_anusScale;
			}

			void IEstadisticasDeHoleInterpretadorHelper.OralProfundidadRangoDeSufrimiento(out IEstadisticasDeHoleInterpretadorHelper.OffsetGetterHandler offsetGetter, out RangeValueV2 rangoLocalCoitalPene, out float holeScale)
			{
				offsetGetter = m_offsetGetter;
				rangoLocalCoitalPene = m_OralProfundidadRangoDeSufrimiento;
				holeScale = m_facialScale;
			}

			void IEstadisticasDeHoleInterpretadorHelper.VaginalAnchuraRangoDeSufrimiento(out IEstadisticasDeHoleInterpretadorHelper.OffsetGetterHandler offsetGetter, out RangeValueV2 rangoLocalCoitalPene, out float holeScale)
			{
				offsetGetter = m_offsetGetter;
				rangoLocalCoitalPene = m_VaginalAnchuraRangoDeSufrimiento;
				holeScale = m_vagScale;
			}

			void IEstadisticasDeHoleInterpretadorHelper.AnalAnchuraRangoDeSufrimiento(out IEstadisticasDeHoleInterpretadorHelper.OffsetGetterHandler offsetGetter, out RangeValueV2 rangoLocalCoitalPene, out float holeScale)
			{
				offsetGetter = m_offsetGetter;
				rangoLocalCoitalPene = m_AnalAnchuraRangoDeSufrimiento;
				holeScale = m_anusScale;
			}

			void IEstadisticasDeHoleInterpretadorHelper.OralAnchuraRangoDeSufrimiento(out IEstadisticasDeHoleInterpretadorHelper.OffsetGetterHandler offsetGetter, out RangeValueV2 rangoLocalCoitalPene, out float holeScale)
			{
				offsetGetter = m_offsetGetter;
				rangoLocalCoitalPene = m_OralAnchuraRangoDeSufrimiento;
				holeScale = m_facialScale;
			}
		}

		[ReadOnlyUI]
		[SerializeField]
		private string m_nombre;

		[ReadOnlyUI]
		[SerializeField]
		private string m_apellido;

		[ReadOnlyUI]
		[SerializeField]
		private int m_age;

		[ReadOnlyUI]
		[SerializeField]
		private int m_height;

		[ReadOnlyUI]
		[SerializeField]
		private int m_chest;

		[ReadOnlyUI]
		[SerializeField]
		private string m_cup;

		[ReadOnlyUI]
		[SerializeField]
		private int m_waist;

		[ReadOnlyUI]
		[SerializeField]
		private int m_hips;

		[ReadOnlyUI]
		[SerializeField]
		private float m_oralExperienceWeight;

		[ReadOnlyUI]
		[SerializeField]
		private float m_vaginalExperienceWeight;

		[ReadOnlyUI]
		[SerializeField]
		private float m_analExperienceWeight;

		[ReadOnlyUI]
		[SerializeField]
		private float m_chestf;

		[ReadOnlyUI]
		[SerializeField]
		private float m_cupf;

		[ReadOnlyUI]
		[SerializeField]
		private float m_waistf;

		[ReadOnlyUI]
		[SerializeField]
		private float m_hipsf;

		[ReadOnlyUI]
		[SerializeField]
		private float m_breastScaleMod;

		[ReadOnlyUI]
		[SerializeField]
		private float m_glutesScaleMod;

		[Header("OJO, consents sin buff, ni contrato, ni mods")]
		[ReadOnlyUI]
		[SerializeField]
		private float m_consentlookAtPrivatesOri;

		[ReadOnlyUI]
		[SerializeField]
		private float m_consentGrabBreastOri;

		[ReadOnlyUI]
		[SerializeField]
		private float m_consentGrabAssOri;

		[ReadOnlyUI]
		[SerializeField]
		private float m_consentTouchClitOri;

		[ReadOnlyUI]
		[SerializeField]
		private float m_consentOralSexOri;

		[ReadOnlyUI]
		[SerializeField]
		private float m_consentVagSexOri;

		[ReadOnlyUI]
		[SerializeField]
		private float m_consentAnalSexOri;

		[ReadOnlyUI]
		[SerializeField]
		private float m_consentlookAtPrivates;

		[ReadOnlyUI]
		[SerializeField]
		private float m_consentGrabBreast;

		[ReadOnlyUI]
		[SerializeField]
		private float m_consentGrabAss;

		[ReadOnlyUI]
		[SerializeField]
		private float m_consentTouchClit;

		[ReadOnlyUI]
		[SerializeField]
		private float m_consentOralSex;

		[ReadOnlyUI]
		[SerializeField]
		private float m_consentVagSex;

		[ReadOnlyUI]
		[SerializeField]
		private float m_consentAnalSex;

		[Header("Interpretacion")]
		public InterpretacionCompletaDeFemale interpretacion;

		[Header("Data")]
		[SerializeField]
		private PersonalidadData m_PersonalidadData;

		[SerializeField]
		private DeseosData m_DeseosData;

		[SerializeField]
		private HairData m_HairData = new HairData();

		[SerializeField]
		private PubicHairData m_PubicHairData = new PubicHairData();

		[SerializeField]
		private BodySkinData m_BodySkinData = new BodySkinData();

		[SerializeField]
		private HoleRangesData m_HoleRangesData = new HoleRangesData();

		[SerializeField]
		private NalgasSkinRangesData m_NalgasSkinRangesData = new NalgasSkinRangesData();

		[SerializeField]
		private FacialSkinData m_FacialSkinData = new FacialSkinData();

		[SerializeField]
		private SenosSkinRangesData m_SenosSkinRangesData = new SenosSkinRangesData();

		[SerializeField]
		private RazaData m_RazaData = new RazaData();

		[ReadOnlyUI]
		[SerializeField]
		private HoleEstadisticas m_lastHoleEstadisticas;

		[SerializeField]
		private MapaSingletonDefaultInterpretacionData m_MapaSingletonDefaultInterpretacionData;

		[SerializeField]
		private MapaSingletonDefaultInterpretacion m_MapaSingletonDefaultInterpretacion;

		public string nombre => m_nombre;

		public string apellido => m_apellido;

		public int age => m_age;

		public int height => m_height;

		public int chest => m_chest;

		public string cup => m_cup;

		public int waist => m_waist;

		public int hips => m_hips;

		public float oralExperienceWeight => m_oralExperienceWeight;

		public float vaginalExperienceWeight => m_vaginalExperienceWeight;

		public float analExperienceWeight => m_analExperienceWeight;

		public float breastScaleMod => m_breastScaleMod;

		public float glutesScaleMod => m_glutesScaleMod;

		public float consentlookAtPrivatesOri => m_consentlookAtPrivatesOri;

		public float consentGrabBreastOri => m_consentGrabBreastOri;

		public float consentGrabAssOri => m_consentGrabAssOri;

		public float consentTouchClitOri => m_consentTouchClitOri;

		public float consentOralSexOri => m_consentOralSexOri;

		public float consentVagSexOri => m_consentVagSexOri;

		public float consentAnalSexOri => m_consentAnalSexOri;

		public float consentlookAtPrivates => m_consentlookAtPrivates;

		public float consentGrabBreast => m_consentGrabBreast;

		public float consentGrabAss => m_consentGrabAss;

		public float consentTouchClit => m_consentTouchClit;

		public float consentOralSex => m_consentOralSex;

		public float consentVagSex => m_consentVagSex;

		public float consentAnalSex => m_consentAnalSex;

		public void ActualizarInfo()
		{
			m_nombre = base.character.nombre;
			m_apellido = base.character.apellido;
			AparienciaDataWrap apa = new AparienciaDataWrap();
			PersonalidadDataWrap per = new PersonalidadDataWrap();
			base.alteradoresDeAparienciaFemenina.GetClonesValoresDeAlteradorModificadores(apa.alteradoresData);
			LoadData(ref apa, ref per);
			Dictionary<string, ModificadoresDeAlterador> alteradoresData = apa.alteradoresData;
			float valueOrDefault = alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Old].modificadores.GetValueOrDefault(0);
			float valueOrDefault2 = alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Young].modificadores.GetValueOrDefault(0);
			float value = valueOrDefault - valueOrDefault2;
			float t = Mathf.InverseLerp(-1f, 1f, value).InInOutOutPow(3f, 2f, 0.5f);
			float valueOrDefault3 = alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BODY_fat].modificadores.GetValueOrDefault(0);
			float t2 = (m_breastScaleMod = (alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Seno_L].modificadores.GetValueOrDefault(0) + alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Seno_R].modificadores.GetValueOrDefault(0)) / 2f);
			float valueOrDefault4 = alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Spine02].modificadores.GetValueOrDefault(0);
			float valueOrDefault5 = alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Spine01].modificadores.GetValueOrDefault(0);
			ModificadoresDeAlterador modificadoresDeAlterador = alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_R];
			ModificadoresDeAlterador modificadoresDeAlterador2 = alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_L];
			float middle = (modificadoresDeAlterador.modificadores.GetValueOrDefault(0) + modificadoresDeAlterador2.modificadores.GetValueOrDefault(0)) / 2f;
			float t3 = (modificadoresDeAlterador.modificadores.GetValueOrDefault(1) + modificadoresDeAlterador2.modificadores.GetValueOrDefault(1)) / 2f;
			float t4 = (modificadoresDeAlterador.modificadores.GetValueOrDefault(1) + modificadoresDeAlterador2.modificadores.GetValueOrDefault(2)) / 2f;
			float t5 = (modificadoresDeAlterador.modificadores.GetValueOrDefault(3) + modificadoresDeAlterador2.modificadores.GetValueOrDefault(3)) / 2f;
			float num = MathfExtension.LerpConMedio(0f, middle, 1f, t3);
			float num2 = MathfExtension.LerpConMedio(0f, middle, 1f, t4);
			float num3 = MathfExtension.LerpConMedio(0f, middle, 1f, t5);
			m_glutesScaleMod = (num + num2 + num3) / 3f;
			float t6 = (alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaSuperior_R].modificadores.GetValueOrDefault(0) + alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaSuperior_L].modificadores.GetValueOrDefault(0)) / 2f;
			float t7 = (alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PelvisLat_L].modificadores.GetValueOrDefault(0) + alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PelvisLat_R].modificadores.GetValueOrDefault(0)) / 2f;
			float t8 = (alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_PelvisLat_L].modificadores.GetValueOrDefault(0) + alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_PelvisLat_R].modificadores.GetValueOrDefault(0)) / 2f;
			float t9 = (alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_DePivotDePiernas_L].modificadores.GetValueOrDefault(0) + alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_DePivotDePiernas_R].modificadores.GetValueOrDefault(0)) / 2f;
			float num4 = MathfExtension.LerpConMedio(79f, 89f, 116f, t2) - 89f;
			float num5 = MathfExtension.LerpConMedio(86f, 89f, 90f, valueOrDefault4) - 89f;
			float num6 = MathfExtension.LerpConMedio(88f, 89f, 97f, valueOrDefault3) - 89f;
			m_chestf = 89f + num4 + num5 + num6;
			float num7 = 77f + num5 + num6;
			m_cupf = m_chestf - num7;
			float num8 = MathfExtension.LerpConMedio(53f, 59f, 62f, valueOrDefault5) - 59f;
			float num9 = MathfExtension.LerpConMedio(56f, 59f, 80f, valueOrDefault3) - 59f;
			m_waistf = 59f + num8 + num9;
			float num10 = MathfExtension.LerpConMedio(101f, 104f, 109f, num) - 104f;
			float num11 = MathfExtension.LerpConMedio(100f, 104f, 109f, num3) - 104f;
			float num12 = MathfExtension.LerpConMedio(101f, 104f, 107f, t6) - 104f;
			float num13 = MathfExtension.LerpConMedio(102f, 104f, 106f, t7) - 104f;
			float num14 = MathfExtension.LerpConMedio(103f, 104f, 106f, t8) - 104f;
			float num15 = MathfExtension.LerpConMedio(102f, 104f, 108f, t9) - 104f;
			float num16 = MathfExtension.LerpConMedio(102f, 104f, 123f, valueOrDefault3) - 104f;
			m_hipsf = 104f + num10 + num11 + num12 + num13 + num14 + num15 + num16;
			m_chestf *= base.character.escala;
			m_cupf *= base.character.escala;
			m_waistf *= base.character.escala;
			m_hipsf *= base.character.escala;
			m_cup = GetCupSize(m_cupf);
			m_chest = Mathf.RoundToInt(m_chestf);
			m_waist = Mathf.RoundToInt(m_waistf);
			m_hips = Mathf.RoundToInt(m_hipsf);
			m_age = Mathf.RoundToInt(MathfExtension.LerpConMedio(19f, 24f, 33f, t));
			m_height = Mathf.RoundToInt(base.character.estatura * 100f);
			m_oralExperienceWeight = float.NegativeInfinity;
			m_vaginalExperienceWeight = alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Controller_VagDesgaste].modificadores.GetValueOrDefault(0);
			m_analExperienceWeight = alteradoresData[DiccionarioDeNombresDeAlteradoresFemeninos.Controller_AnusDesgaste].modificadores.GetValueOrDefault(0);
			if (Application.isEditor)
			{
				EmocionesFemeninasValues emocionesValoresMods = EmocionesFemeninasValues.emptyValid;
				m_consentlookAtPrivates = (ConsentNecesario.ParaConJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.senos, ParteQuePuedeEstimular.ojos, ref emocionesValoresMods, base.personalidad) + ConsentNecesario.ParaConJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.nalgas, ParteQuePuedeEstimular.ojos, ref emocionesValoresMods, base.personalidad) + ConsentNecesario.ParaConJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.labiosVaginales, ParteQuePuedeEstimular.ojos, ref emocionesValoresMods, base.personalidad)) / 3f;
				m_consentGrabBreast = ConsentNecesario.ParaConJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.senos, ParteQuePuedeEstimular.manos, ref emocionesValoresMods, base.personalidad);
				m_consentGrabAss = ConsentNecesario.ParaConJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.nalgas, ParteQuePuedeEstimular.manos, ref emocionesValoresMods, base.personalidad);
				m_consentTouchClit = ConsentNecesario.ParaConJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.clitoris, ParteQuePuedeEstimular.manos, ref emocionesValoresMods, base.personalidad);
				m_consentOralSex = ConsentNecesario.ParaConJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.pene, ref emocionesValoresMods, base.personalidad);
				m_consentVagSex = ConsentNecesario.ParaConJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.pene, ref emocionesValoresMods, base.personalidad);
				m_consentAnalSex = ConsentNecesario.ParaConJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.pene, ref emocionesValoresMods, base.personalidad);
				m_consentlookAtPrivatesOri = (ConsentNecesario.ParaSinJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.senos, ParteQuePuedeEstimular.ojos, ref emocionesValoresMods, base.personalidad) + ConsentNecesario.ParaSinJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.nalgas, ParteQuePuedeEstimular.ojos, ref emocionesValoresMods, base.personalidad) + ConsentNecesario.ParaSinJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.labiosVaginales, ParteQuePuedeEstimular.ojos, ref emocionesValoresMods, base.personalidad)) / 3f;
				m_consentGrabBreastOri = ConsentNecesario.ParaSinJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.senos, ParteQuePuedeEstimular.manos, ref emocionesValoresMods, base.personalidad);
				m_consentGrabAssOri = ConsentNecesario.ParaSinJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.nalgas, ParteQuePuedeEstimular.manos, ref emocionesValoresMods, base.personalidad);
				m_consentTouchClitOri = ConsentNecesario.ParaSinJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.clitoris, ParteQuePuedeEstimular.manos, ref emocionesValoresMods, base.personalidad);
				m_consentOralSexOri = ConsentNecesario.ParaSinJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.pene, ref emocionesValoresMods, base.personalidad);
				m_consentVagSexOri = ConsentNecesario.ParaSinJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.pene, ref emocionesValoresMods, base.personalidad);
				m_consentAnalSexOri = ConsentNecesario.ParaSinJerarquia(ConsentNecesario.Contextos.None, base.consentNecesario, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.pene, ref emocionesValoresMods, base.personalidad);
			}
		}

		private string GetCupSize(float bustSize)
		{
			float num = bustSize / 2.54f;
			if (num < 1f)
			{
				return "AA";
			}
			if (num < 2f)
			{
				return "A";
			}
			if (num < 3f)
			{
				return "B";
			}
			if (num < 4f)
			{
				return "C";
			}
			if (num < 5f)
			{
				return "D";
			}
			if (num < 6f)
			{
				return "E";
			}
			if (num < 7f)
			{
				return "F";
			}
			if (num < 8f)
			{
				return "G";
			}
			if (num < 9f)
			{
				return "H";
			}
			if (num < 10f)
			{
				return "I";
			}
			if (num < 11f)
			{
				return "J";
			}
			if (num < 12f)
			{
				return "K";
			}
			if (num < 13f)
			{
				return "L";
			}
			if (num < 14f)
			{
				return "M";
			}
			if (num < 15f)
			{
				return "N";
			}
			if (num < 16f)
			{
				return "O";
			}
			if (num < 17f)
			{
				return "P";
			}
			if (num < 18f)
			{
				return "Q";
			}
			if (num < 18f)
			{
				return "R";
			}
			return "too big to have cup size!";
		}

		private static void LoadData(HelperDeInterpretadorBase helper, AparienciaDataWrap apariencia, PersonalidadDataWrap personalidad, PersonalidadData m_PersonalidadData, DeseosData m_DeseosData, HairData m_HairData, PubicHairData m_PubicHairData, BodySkinData m_BodySkinData, HoleRangesData m_HoleRangesData, NalgasSkinRangesData m_NalgasSkinRangesData, FacialSkinData m_FacialSkinData, SenosSkinRangesData m_SenosSkinRangesData, RazaData m_RazaData, HoleEstadisticas m_HoleEstadisticas)
		{
			m_PersonalidadData.Generate(helper);
			m_DeseosData.Generate(helper);
			m_HairData.Generate(helper);
			m_PubicHairData.Generate(helper);
			m_BodySkinData.Generate(helper);
			m_HoleRangesData.Generate(helper);
			m_NalgasSkinRangesData.Generate(helper);
			m_FacialSkinData.Generate(helper);
			m_SenosSkinRangesData.Generate(helper);
			m_RazaData.Generate(helper);
		}

		public void Interpretar()
		{
			AparienciaDataWrap aparienciaDataWrap = new AparienciaDataWrap();
			PersonalidadDataWrap personalidadDataWrap = new PersonalidadDataWrap();
			aparienciaDataWrap.estatura = base.character.estatura;
			base.alteradoresDeAparienciaFemenina.GetClonesValoresDeAlteradorModificadores(aparienciaDataWrap.alteradoresData);
			base.alteradoresDePersonalidadFemenina.GetClonesValoresDeAlteradorModificadores(personalidadDataWrap.alteradoresData);
			m_lastHoleEstadisticas = new HoleEstadisticas();
			m_lastHoleEstadisticas.Init(this);
			LoadData(this, aparienciaDataWrap, personalidadDataWrap, m_PersonalidadData, m_DeseosData, m_HairData, m_PubicHairData, m_BodySkinData, m_HoleRangesData, m_NalgasSkinRangesData, m_FacialSkinData, m_SenosSkinRangesData, m_RazaData, m_lastHoleEstadisticas);
			MapaSingletonDefaultInterpretacionData instance = MapaSingleton<MapaSingletonDefaultInterpretacionData>.instance;
			interpretacion.interpretacionDePersonalidad = InterpretadorDePersonalidad.Interpretar(personalidadDataWrap, m_PersonalidadData, m_PersonalidadData);
			interpretacion.interpretacionDeGustos = InterpretadorDeGustos.Interpretar(personalidadDataWrap, m_PersonalidadData, instance.deseosData, m_DeseosData);
			interpretacion.interpretacionDeAnus = InterpretadorDeAnus.Interpretar(aparienciaDataWrap, m_lastHoleEstadisticas, instance.holeRangesData, m_HoleRangesData);
			interpretacion.interpretacionDeAss = InterpretadorDeAss.Interpretar(aparienciaDataWrap, instance.nalgasSkinRangesData, m_NalgasSkinRangesData);
			interpretacion.interpretacionDeBodySkin = InterpretadorDeBodySkin.Interpretar(aparienciaDataWrap, instance.bodySkinData, m_BodySkinData, m_BodySkinData);
			interpretacion.interpretacionDeBodySuperficial = InterpretadorDeBodySuperficial.Interpretar(aparienciaDataWrap);
			interpretacion.interpretacionDeCheeks = InterpretadorDeCheeks.Interpretar(aparienciaDataWrap);
			interpretacion.interpretacionDeEyebrows = InterpretadorDeEyebrows.Interpretar(aparienciaDataWrap, m_FacialSkinData);
			interpretacion.interpretacionDeEyes = InterpretadorDeEyes.Interpretar(aparienciaDataWrap, m_FacialSkinData);
			interpretacion.interpretacionDeFacialSkin = InterpretadorDeFacialSkin.Interpretar(aparienciaDataWrap, instance.facialSkinData, m_FacialSkinData, m_FacialSkinData);
			interpretacion.interpretacionDeHair = InterpretadorDeHair.Interpretar(aparienciaDataWrap, m_HairData);
			interpretacion.interpretacionDePubicHair = InterpretadorDePubicHair.Interpretar(aparienciaDataWrap, m_PubicHairData);
			interpretacion.interpretacionDeJaw = InterpretadorDeJaw.Interpretar(aparienciaDataWrap);
			interpretacion.interpretacionDeMouth = InterpretadorDeMouth.Interpretar(aparienciaDataWrap, m_lastHoleEstadisticas, instance.holeRangesData, m_HoleRangesData, m_FacialSkinData);
			interpretacion.interpretacionDeNose = InterpretadorDeNose.Interpretar(aparienciaDataWrap);
			interpretacion.interpretacionDeRostro = InterpretadorDeRostro.Interpretar(aparienciaDataWrap);
			interpretacion.interpretacionDeSenos = InterpretadorDeSenos.Interpretar(aparienciaDataWrap, instance.senosSkinRangesData, m_SenosSkinRangesData, m_SenosSkinRangesData);
			interpretacion.interpretacionDeVag = InterpretadorDeVag.Interpretar(aparienciaDataWrap, m_lastHoleEstadisticas, instance.holeRangesData, m_HoleRangesData);
			interpretacion.interpretacionDeRaza = InterpretadorDeRaza.Interpretar(m_RazaData);
		}

		public void LoadData(ref AparienciaDataWrap apa, ref PersonalidadDataWrap per)
		{
			if (apa == null)
			{
				apa = new AparienciaDataWrap();
			}
			if (per == null)
			{
				per = new PersonalidadDataWrap();
			}
			LoadData(this, apa, per, m_PersonalidadData, m_DeseosData, m_HairData, m_PubicHairData, m_BodySkinData, m_HoleRangesData, m_NalgasSkinRangesData, m_FacialSkinData, m_SenosSkinRangesData, m_RazaData, m_lastHoleEstadisticas);
		}

		public void InverseInterpretar()
		{
			Dictionary<string, ModificadoresDeAlterador> alteradoresData = MapaSingleton<SujetoMapasFemeninosDefectoGetter>.instance.@default.aparienciaFisicaMapa.@base.ObtenerClonesDeAlteradorModificadores().ToDictionary((ModificadoresDeAlterador mod) => mod.alteradorName);
			AparienciaDataWrap aparienciaDataWrap = new AparienciaDataWrap();
			aparienciaDataWrap.alteradoresData = alteradoresData;
			InterpretadorDeAnus.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeAnus);
			InterpretadorDeAss.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeAss);
			InterpretadorDeBodySkin.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeBodySkin, out var fingerNailColor, out var toeNailColor, out var tanLinesWeigth, out var uniformityWeigth);
			InterpretadorDeBodySuperficial.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeBodySuperficial);
			InterpretadorDeCheeks.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeCheeks);
			InterpretadorDeEyebrows.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeEyebrows, out var colorDeCejas);
			InterpretadorDeEyes.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeEyes, out var irisColor);
			InterpretadorDeFacialSkin.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeFacialSkin, out var cheeksMakeUpWeigth, out var eyesShadowMakeUpWeigth);
			InterpretadorDeHair.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeHair, out var styloEsLargo, out var colorDeCabello);
			InterpretadorDePubicHair.InterpretarInverse(aparienciaDataWrap, DensidadDePubesAIndexDeTexturaDePubes, interpretacion.interpretacionDePubicHair, out var colorDeCabello2);
			InterpretadorDeJaw.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeJaw);
			InterpretadorDeMouth.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeMouth, out var lipstickColor);
			InterpretadorDeNose.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeNose);
			InterpretadorDeRostro.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeRostro);
			InterpretadorDeSenos.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeSenos, out var colorDePezones, 0.3f, 0.75f);
			InterpretadorDeVag.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeVag);
			base.alteradoresDeAparienciaFemenina.UpdateValoresWithData(aparienciaDataWrap.alteradoresData.Values);
			base.controlladorDeFemalePiel.colorDeFingerNails.ForceNewValue(fingerNailColor, normalizarAlpha: false);
			base.controlladorDeFemalePiel.colorDeToeNails.ForceNewValue(toeNailColor, normalizarAlpha: false);
			base.controlladorDeFemalePiel.colorDeLabios.ForceNewValue(lipstickColor, normalizarAlpha: false);
			base.controlladorDeFemalePiel.colorDePezones.ForceNewValue(colorDePezones, normalizarAlpha: false);
			ConjuntosDeMaterialesDeFemalePiel instance = Singleton<ConjuntosDeMaterialesDeFemalePiel>.instance;
			int index = -1;
			float num = float.MaxValue;
			for (int num2 = 0; num2 < instance.conjuntos.Count; num2++)
			{
				MapaDeConjuntosDeMaterialesDePielFemeninos.Conjunto conjunto = instance.conjuntos[num2];
				float num3 = Mathf.Abs(conjunto.tanWeigth - tanLinesWeigth) + Mathf.Abs(1f - conjunto.qualityWeigth * 0.75f + conjunto.varWeigth * 0.25f - uniformityWeigth);
				if (num3 < num)
				{
					index = num2;
					num = num3;
				}
			}
			base.controlladorDeFemalePiel.ActualizarPiel();
			base.controlladorDeFemalePiel.ChangeDiffuseTo(index);
			base.ControlladorDeFemaleCejasApariencia.colorDeCejas.ForceNewValue(colorDeCejas, normalizarAlpha: false);
			base.ControlladorDeFemaleCejasApariencia.ActualizarColorCejas();
			base.controlladorDeEyeAdvanceColores.colorDeOjoL.ForceNewValue(irisColor, normalizarAlpha: false);
			base.controlladorDeEyeAdvanceColores.colorDeOjoR.ForceNewValue(irisColor, normalizarAlpha: false);
			base.controlladorDeEyeAdvanceColores.ActualizarOjos();
			base.controlladorDeCabelloGpu.colorDeGpuHair.ForceNewValue(colorDeCabello, normalizarAlpha: false);
			base.controlladorDeCabelloGpu.ActualizarColorDeCabello();
			CollecionDeStylosDeCabello instance2 = Singleton<CollecionDeStylosDeCabello>.instance;
			if (styloEsLargo)
			{
				base.controlladorDeCabelloGpu.flagCambiarStyloAIndex = instance2.stylos.IndexOf(instance2.styloLargo);
			}
			else
			{
				base.controlladorDeCabelloGpu.flagCambiarStyloAIndex = instance2.stylos.IndexOf(instance2.styloCorto);
			}
			base.controlladorDeCabelloGpu.ActualizarStylo();
			base.controlladorDeFemalePubesApariencia.colorDePubes.ForceNewValue(colorDeCabello2, normalizarAlpha: false);
			base.controlladorDeFemalePubesApariencia.ActualizarColorPubes();
			MapaSingletonDeFemaleMakeUp instance3 = MapaSingleton<MapaSingletonDeFemaleMakeUp>.instance;
			int index2 = -1;
			float num4 = float.MaxValue;
			for (int num5 = 0; num5 < instance3.makeUps.Count; num5++)
			{
				MapaSingletonDeFemaleMakeUp.MakeUpItem makeUpItem = instance3.makeUps[num5];
				float num6 = Mathf.Abs(makeUpItem.cheeksWeigth - cheeksMakeUpWeigth) + Mathf.Abs(makeUpItem.eyeShadowWeigth - eyesShadowMakeUpWeigth);
				if (num6 < num4)
				{
					index2 = num5;
					num4 = num6;
				}
			}
			base.controlladorDeFemaleMakeUp.ChangeTo(index2);
		}

		public static int DensidadDePubesAIndexDeTexturaDePubes(float density)
		{
			IReadOnlyList<MapaSingletonDeFemalePubesTextures.Conjunto> conjuntos = MapaSingleton<MapaSingletonDeFemalePubesTextures>.instance.conjuntos;
			for (int i = 0; i < conjuntos.Count; i++)
			{
				MapaSingletonDeFemalePubesTextures.Conjunto conjunto = conjuntos[i];
				if (Mathf.Abs(density - conjunto.densidadSubjetiva) < 0.1f)
				{
					return i;
				}
			}
			if (density < 0.4f)
			{
				return conjuntos.IndexOf(MapaSingleton<MapaSingletonDeFemalePubesTextures>.instance.menosDenso);
			}
			if (density > 0.6f)
			{
				return conjuntos.IndexOf(MapaSingleton<MapaSingletonDeFemalePubesTextures>.instance.masDenso);
			}
			return conjuntos.IndexOf(MapaSingleton<MapaSingletonDeFemalePubesTextures>.instance.intermedioDenso);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			if (m_MapaSingletonDefaultInterpretacionData == null || m_MapaSingletonDefaultInterpretacion == null)
			{
				return null;
			}
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Interpretar a Mapa"
			};
		}

		protected override void OnAplicar2()
		{
			if (!(m_MapaSingletonDefaultInterpretacionData == null) && !(m_MapaSingletonDefaultInterpretacion == null))
			{
				AparienciaDataWrap aparienciaDataWrap = new AparienciaDataWrap();
				PersonalidadDataWrap personalidadDataWrap = new PersonalidadDataWrap();
				aparienciaDataWrap.estatura = base.character.estatura;
				base.alteradoresDeAparienciaFemenina.GetValoresDeAlteradorModificadores(aparienciaDataWrap.alteradoresData);
				base.alteradoresDePersonalidadFemenina.GetValoresDeAlteradorModificadores(personalidadDataWrap.alteradoresData);
				m_lastHoleEstadisticas = new HoleEstadisticas();
				m_lastHoleEstadisticas.Init(this);
				LoadData(this, aparienciaDataWrap, personalidadDataWrap, m_MapaSingletonDefaultInterpretacionData.personalidadData, m_MapaSingletonDefaultInterpretacionData.deseosData, m_MapaSingletonDefaultInterpretacionData.hairData, m_MapaSingletonDefaultInterpretacionData.pubicHairData, m_MapaSingletonDefaultInterpretacionData.bodySkinData, m_MapaSingletonDefaultInterpretacionData.holeRangesData, m_MapaSingletonDefaultInterpretacionData.nalgasSkinRangesData, m_MapaSingletonDefaultInterpretacionData.facialSkinData, m_MapaSingletonDefaultInterpretacionData.senosSkinRangesData, m_MapaSingletonDefaultInterpretacionData.razaData, m_lastHoleEstadisticas);
				TValleEditorTools.SetDirty(m_MapaSingletonDefaultInterpretacionData);
				Interpretar();
				m_MapaSingletonDefaultInterpretacion.interpretacion = interpretacion;
				TValleEditorTools.SetDirty(m_MapaSingletonDefaultInterpretacion);
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Interpretar"
			};
		}

		protected override void OnAplicar3()
		{
			Interpretar();
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Inverse Interpretar"
			};
		}

		protected override void OnAplicar4()
		{
			InverseInterpretar();
		}

		protected override CustomMonobehaviourBotonConfig Boton5()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Print face Interpretation c#"
			};
		}

		protected override void OnAplicar5()
		{
			StringBuilder stringBuilder = new StringBuilder();
			PrintInterpretacion("ReplaceMe", stringBuilder, "interpretacionDeRostro", interpretacion.interpretacionDeRostro);
			stringBuilder.Clear();
			PrintInterpretacion("ReplaceMe", stringBuilder, "interpretacionDeEyebrows", interpretacion.interpretacionDeEyebrows);
			stringBuilder.Clear();
			PrintInterpretacion("ReplaceMe", stringBuilder, "interpretacionDeEyes", interpretacion.interpretacionDeEyes);
			stringBuilder.Clear();
			PrintInterpretacion("ReplaceMe", stringBuilder, "interpretacionDeCheeks", interpretacion.interpretacionDeCheeks);
			stringBuilder.Clear();
			PrintInterpretacion("ReplaceMe", stringBuilder, "interpretacionDeNose", interpretacion.interpretacionDeNose);
			stringBuilder.Clear();
			PrintInterpretacion("ReplaceMe", stringBuilder, "interpretacionDeMouth", interpretacion.interpretacionDeMouth);
			stringBuilder.Clear();
		}

		private static void PrintInterpretacion(string varName, StringBuilder b, string interpretacionName, object interpretacion)
		{
			PropertyInfo[] properties = interpretacion.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.PropertyType.IsEnum)
				{
					b.Append(varName);
					b.Append('.');
					b.Append(interpretacionName);
					b.Append('.');
					b.Append(propertyInfo.Name);
					b.Append(' ');
					b.Append('=');
					b.Append(' ');
					b.Append(propertyInfo.PropertyType.Name);
					b.Append('.');
					b.Append(propertyInfo.GetValue(interpretacion).ToString());
					b.Append(';');
					b.Append('\n');
				}
			}
			MonoBehaviour.print(b.ToString());
		}
	}
}
