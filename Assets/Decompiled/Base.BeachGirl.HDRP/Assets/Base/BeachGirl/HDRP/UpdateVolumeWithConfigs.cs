using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Assets.Base.BeachGirl.HDRP
{
	[RequireComponent(typeof(Volume))]
	public class UpdateVolumeWithConfigs : CustomMonobehaviour
	{
		private Volume m_Volume;

		private ScreenSpaceAmbientOcclusion m_AmbientOcclusion;

		private Tonemapping m_Tonemapping;

		private Bloom m_Bloom;

		private MotionBlur m_MotionBlur;

		private ShadowsMidtonesHighlights m_ShadowsMidtonesHighlights;

		private LiftGammaGain m_LiftGammaGain;

		private DepthOfField m_DepthOfField;

		private FilmGrain m_FilmGrain;

		private Fog m_Fog;

		private Dictionary<Type, bool> m_defaultActiveValueDeCompinente = new Dictionary<Type, bool>();

		[SerializeField]
		private float AO_radiusV2 = 0.0333f;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_Volume = GetComponent<Volume>();
			LoadComponent(m_Volume, ref m_AmbientOcclusion);
			LoadComponent(m_Volume, ref m_Tonemapping);
			LoadComponent(m_Volume, ref m_Bloom);
			LoadComponent(m_Volume, ref m_MotionBlur);
			LoadComponent(m_Volume, ref m_ShadowsMidtonesHighlights);
			LoadComponent(m_Volume, ref m_LiftGammaGain);
			LoadComponent(m_Volume, ref m_DepthOfField);
			LoadComponent(m_Volume, ref m_FilmGrain);
			LoadComponent(m_Volume, ref m_Fog);
			UpdateVolumeConfig();
		}

		private void LoadComponent<TComp>(Volume volume, ref TComp componente) where TComp : VolumeComponent
		{
			if (!volume.profile.TryGet<TComp>(out componente))
			{
				Debug.LogError("No se encontro componente de volumen: " + typeof(TComp).Name, this);
			}
			m_defaultActiveValueDeCompinente.Add(typeof(TComp), componente.active);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Singleton<ConfiguracionGeneralDeGraficos>.instance.onSettedByUser += Instance_onSettedByUser;
			if (base.isStared)
			{
				UpdateVolumeConfig();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<ConfiguracionGeneralDeGraficos>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeGraficos>.instance.onSettedByUser -= Instance_onSettedByUser;
			}
		}

		private void Instance_onSettedByUser(ConfiguracionGeneralDeGraficos obj)
		{
			if (base.isStared)
			{
				UpdateVolumeConfig();
			}
		}

		private void Update()
		{
			if (AO_radiusV2 < 0.25f)
			{
				m_AmbientOcclusion.radius.min = AO_radiusV2;
			}
			m_AmbientOcclusion.radius.value = AO_radiusV2;
		}

		public void UpdateVolumeConfig()
		{
			ConfiguracionGeneralDeGraficos.UserData current = Singleton<ConfiguracionGeneralDeGraficos>.instance.current;
			if ((bool)m_Fog)
			{
				m_Fog.active = true;
				BoolParameter boolParameter = m_Fog.enabled;
				bool overrideState = (m_Fog.enableVolumetricFog.overrideState = true);
				boolParameter.overrideState = overrideState;
				BoolParameter boolParameter2 = m_Fog.enabled;
				overrideState = (m_Fog.enableVolumetricFog.value = current.volumetricFog);
				boolParameter2.value = overrideState;
			}
			m_AmbientOcclusion.active = m_defaultActiveValueDeCompinente[m_AmbientOcclusion.GetType()] && current.ambientOcclusion;
			m_Bloom.active = m_defaultActiveValueDeCompinente[m_Bloom.GetType()] && current.bloom;
			m_DepthOfField.active = m_defaultActiveValueDeCompinente[m_DepthOfField.GetType()] && current.depthOfField;
			m_MotionBlur.active = m_defaultActiveValueDeCompinente[m_MotionBlur.GetType()] && current.motionBlur;
			m_Tonemapping.active = m_defaultActiveValueDeCompinente[m_Tonemapping.GetType()] && current.clorCorrection;
			m_ShadowsMidtonesHighlights.active = m_defaultActiveValueDeCompinente[m_ShadowsMidtonesHighlights.GetType()] && current.clorCorrection;
			m_LiftGammaGain.active = m_defaultActiveValueDeCompinente[m_LiftGammaGain.GetType()] && current.clorCorrection;
			m_FilmGrain.active = m_defaultActiveValueDeCompinente[m_FilmGrain.GetType()] && current.filmGrain;
		}
	}
}
