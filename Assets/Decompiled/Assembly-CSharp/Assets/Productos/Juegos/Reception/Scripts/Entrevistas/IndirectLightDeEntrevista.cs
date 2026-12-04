using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	[RequireComponent(typeof(Volume))]
	public sealed class IndirectLightDeEntrevista : CustomUpdatedMonobehaviourBase
	{
		private Volume m_volume;

		private IndirectLightingController m_IndirectLightingController;

		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultDiffuseValue;

		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultReflectionValue;

		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultReflectionPlanarValue;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.beforeAnimationConstraints;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_volume = GetComponent<Volume>();
			LoadComponent(m_volume, ref m_IndirectLightingController);
			m_defaultDiffuseValue = m_IndirectLightingController.indirectDiffuseLightingMultiplier.value;
			m_defaultReflectionValue = m_IndirectLightingController.reflectionLightingMultiplier.value;
			m_defaultReflectionPlanarValue = m_IndirectLightingController.reflectionProbeIntensityMultiplier.value;
		}

		private void LoadComponent<TComp>(Volume volume, ref TComp componente) where TComp : VolumeComponent
		{
			if (!volume.profile.TryGet<TComp>(out componente))
			{
				Debug.LogError("No se encontro componente de volumen: " + typeof(TComp).Name, this);
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_IndirectLightingController.indirectDiffuseLightingMultiplier.value = m_defaultDiffuseValue;
			m_IndirectLightingController.reflectionLightingMultiplier.value = m_defaultReflectionValue;
			m_IndirectLightingController.reflectionProbeIntensityMultiplier.value = m_defaultReflectionPlanarValue;
		}

		public override void OnUpdateEvent1()
		{
			if (!m_IndirectLightingController.indirectDiffuseLightingMultiplier.overrideState)
			{
				m_IndirectLightingController.indirectDiffuseLightingMultiplier.overrideState = true;
			}
			if (!m_IndirectLightingController.reflectionLightingMultiplier.overrideState)
			{
				m_IndirectLightingController.reflectionLightingMultiplier.overrideState = true;
			}
			if (!m_IndirectLightingController.reflectionProbeIntensityMultiplier.overrideState)
			{
				m_IndirectLightingController.reflectionProbeIntensityMultiplier.overrideState = true;
			}
			if (Singleton<ActividadesManager>.instance.current?.usesCustomLightingByUser == true)
			{
				float sunIntensity = Singleton<ConfiguracionDeLucesDeScena>.instance.current.sunIntensity;
				m_IndirectLightingController.indirectDiffuseLightingMultiplier.value = m_defaultDiffuseValue * sunIntensity;
				m_IndirectLightingController.reflectionLightingMultiplier.value = 1f;
				m_IndirectLightingController.reflectionProbeIntensityMultiplier.value = ((sunIntensity <= 1f) ? (m_defaultReflectionPlanarValue * Mathf.Lerp(1f, sunIntensity, 0.95f)) : (m_defaultReflectionPlanarValue * Mathf.Lerp(1f, sunIntensity, 0.05f)));
			}
			else
			{
				m_IndirectLightingController.indirectDiffuseLightingMultiplier.value = m_defaultDiffuseValue;
				m_IndirectLightingController.reflectionLightingMultiplier.value = m_defaultReflectionValue;
				m_IndirectLightingController.reflectionProbeIntensityMultiplier.value = m_defaultReflectionPlanarValue;
			}
		}
	}
}
