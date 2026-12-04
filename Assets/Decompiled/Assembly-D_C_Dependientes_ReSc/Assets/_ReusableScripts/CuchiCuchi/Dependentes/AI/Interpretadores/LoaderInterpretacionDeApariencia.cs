using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.BeachGirl.Controladores.Materiales.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Globales;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Apariencia;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores
{
	public class LoaderInterpretacionDeApariencia : AplicableCustomMonobehaviour
	{
		private ControlladorDeCabelloGpu m_ControlladorDeCabelloGpu;

		private ControlladorDeFemalePubesApariencia m_controlladorDeFemalePubesApariencia;

		private ControlladorDeFemalePiel m_ControlladorDeFemalePiel;

		private ControlladorDeFemaleMakeUp m_ControlladorDeFemaleMakeUp;

		private ControlladorDeEyeAdvanceColores m_ControlladorDeEyeAdvanceColores;

		private AlteradoresDeAparienciaFemenina m_AlteradoresDeAparienciaFemenina;

		private ControlladorDeFemaleCejasApariencia m_ControlladorDeFemaleCejasApariencia;

		[SerializeField]
		private InterpretacionCompletaDeFemale m_interpretacionDebug;

		public AlteradoresDeAparienciaFemenina alteradoresDeAparienciaFemenina => m_AlteradoresDeAparienciaFemenina;

		public ControlladorDeCabelloGpu controlladorDeCabelloGpu => m_ControlladorDeCabelloGpu;

		public ControlladorDeFemalePubesApariencia controlladorDeFemalePubesApariencia => m_controlladorDeFemalePubesApariencia;

		public ControlladorDeFemalePiel controlladorDeFemalePiel => m_ControlladorDeFemalePiel;

		public ControlladorDeFemaleMakeUp controlladorDeFemaleMakeUp => m_ControlladorDeFemaleMakeUp;

		public ControlladorDeEyeAdvanceColores controlladorDeEyeAdvanceColores => m_ControlladorDeEyeAdvanceColores;

		public ControlladorDeFemaleCejasApariencia controlladorDeFemaleCejasApariencia => m_ControlladorDeFemaleCejasApariencia;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			ICharacterRoot root = this.GetRoot();
			m_AlteradoresDeAparienciaFemenina = root.GetComponentInChildren<AlteradoresDeAparienciaFemenina>();
			if (m_AlteradoresDeAparienciaFemenina == null)
			{
				throw new ArgumentNullException("m_AlteradoresDeAparienciaFemenina", "m_AlteradoresDeAparienciaFemenina null reference.");
			}
			m_ControlladorDeCabelloGpu = root.GetComponentInChildren<ControlladorDeCabelloGpu>();
			m_controlladorDeFemalePubesApariencia = root.GetComponentInChildren<ControlladorDeFemalePubesApariencia>();
			m_ControlladorDeFemalePiel = root.GetComponentInChildren<ControlladorDeFemalePiel>();
			m_ControlladorDeFemaleMakeUp = root.GetComponentInChildren<ControlladorDeFemaleMakeUp>();
			m_ControlladorDeEyeAdvanceColores = root.GetComponentInChildren<ControlladorDeEyeAdvanceColores>();
			m_ControlladorDeFemaleCejasApariencia = root.GetComponentInChildren<ControlladorDeFemaleCejasApariencia>();
			if (m_ControlladorDeCabelloGpu == null)
			{
				throw new ArgumentNullException("m_ControlladorDeCabelloGpu", "m_ControlladorDeCabelloGpu null reference.");
			}
			if (m_controlladorDeFemalePubesApariencia == null)
			{
				throw new ArgumentNullException("m_controlladorDeFemalePubesApariencia", "m_controlladorDeFemalePubesApariencia null reference.");
			}
			if (m_ControlladorDeFemalePiel == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemalePiel", "m_ControlladorDeFemalePiel null reference.");
			}
			if (m_ControlladorDeFemaleMakeUp == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemaleMakeUp", "m_ControlladorDeFemaleMakeUp null reference.");
			}
			if (m_ControlladorDeEyeAdvanceColores == null)
			{
				throw new ArgumentNullException("m_ControlladorDeEyeAdvanceColores", "m_ControlladorDeEyeAdvanceColores null reference.");
			}
			if (m_ControlladorDeFemaleCejasApariencia == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemaleCejasApariencia", "m_ControlladorDeFemaleCejasApariencia null reference.");
			}
			m_interpretacionDebug = MapaSingleton<MapaSingletonDefaultInterpretacion>.instance.interpretacion;
		}

		public void LoadInterpretacion(ref InterpretacionCompletaDeFemale interpretacion)
		{
			if (!base.isAwaken)
			{
				throw new InvalidOperationException();
			}
			Dictionary<string, ModificadoresDeAlterador> alteradoresData = MapaSingleton<SujetoMapasFemeninosDefectoGetter>.instance.@default.aparienciaFisicaMapa.@base.ObtenerClonesDeAlteradorModificadores().ToDictionary((ModificadoresDeAlterador mod) => mod.alteradorName);
			InterpretadorDeFemales.AparienciaDataWrap aparienciaDataWrap = new InterpretadorDeFemales.AparienciaDataWrap();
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
			InterpretadorDePubicHair.InterpretarInverse(aparienciaDataWrap, InterpretadorDeFemales.DensidadDePubesAIndexDeTexturaDePubes, interpretacion.interpretacionDePubicHair, out var colorDeCabello2);
			InterpretadorDeJaw.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeJaw);
			InterpretadorDeMouth.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeMouth, out var lipstickColor);
			InterpretadorDeNose.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeNose);
			InterpretadorDeRostro.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeRostro);
			InterpretadorDeSenos.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeSenos, out var colorDePezones, 0.3f, 0.75f);
			InterpretadorDeVag.InterpretarInverse(aparienciaDataWrap, interpretacion.interpretacionDeVag);
			try
			{
				alteradoresDeAparienciaFemenina.UpdateValoresWithData(aparienciaDataWrap.alteradoresData.Values);
			}
			catch (Exception)
			{
				throw;
			}
			controlladorDeFemalePiel.colorDeFingerNails.ForceNewValue(fingerNailColor, normalizarAlpha: false);
			controlladorDeFemalePiel.colorDeToeNails.ForceNewValue(toeNailColor, normalizarAlpha: false);
			controlladorDeFemalePiel.colorDeLabios.ForceNewValue(lipstickColor, normalizarAlpha: false);
			controlladorDeFemalePiel.colorDePezones.ForceNewValue(colorDePezones, normalizarAlpha: false);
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
			controlladorDeFemalePiel.ActualizarPiel();
			controlladorDeFemalePiel.ChangeDiffuseTo(index);
			controlladorDeFemaleCejasApariencia.colorDeCejas.ForceNewValue(colorDeCejas, normalizarAlpha: false);
			controlladorDeFemaleCejasApariencia.ActualizarColorCejas();
			controlladorDeEyeAdvanceColores.colorDeOjoL.ForceNewValue(irisColor, normalizarAlpha: false);
			controlladorDeEyeAdvanceColores.colorDeOjoR.ForceNewValue(irisColor, normalizarAlpha: false);
			controlladorDeEyeAdvanceColores.ActualizarOjos();
			controlladorDeCabelloGpu.colorDeGpuHair.ForceNewValue(colorDeCabello, normalizarAlpha: false);
			controlladorDeCabelloGpu.ActualizarColorDeCabello();
			CollecionDeStylosDeCabello instance2 = Singleton<CollecionDeStylosDeCabello>.instance;
			if (styloEsLargo)
			{
				controlladorDeCabelloGpu.flagCambiarStyloAIndex = instance2.stylos.IndexOf(instance2.styloLargo);
			}
			else
			{
				controlladorDeCabelloGpu.flagCambiarStyloAIndex = instance2.stylos.IndexOf(instance2.styloCorto);
			}
			controlladorDeCabelloGpu.ActualizarStylo();
			controlladorDeFemalePubesApariencia.colorDePubes.ForceNewValue(colorDeCabello2, normalizarAlpha: false);
			controlladorDeFemalePubesApariencia.ActualizarColorPubes();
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
			controlladorDeFemaleMakeUp.ChangeTo(index2);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Load Debug Interpretacion",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			LoadInterpretacion(ref m_interpretacionDebug);
		}
	}
}
