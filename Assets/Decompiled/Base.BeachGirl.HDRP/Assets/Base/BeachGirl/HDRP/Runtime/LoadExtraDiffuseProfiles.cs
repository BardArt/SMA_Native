using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Assets.Base.BeachGirl.HDRP.Runtime
{
	[RequireComponent(typeof(Volume))]
	public class LoadExtraDiffuseProfiles : CustomMonobehaviour
	{
		private Volume m_Volume;

		private DiffusionProfileList m_DiffusionProfileList;

		[ReadOnlyUI]
		[SerializeField]
		private List<DiffusionProfileSettings> m_defaultProfiles = new List<DiffusionProfileSettings>();

		[NonSerialized]
		private List<DiffusionProfileSettings> m_currentProfiles = new List<DiffusionProfileSettings>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Volume = GetComponent<Volume>();
			LoadComponent(m_Volume, ref m_DiffusionProfileList);
		}

		private void LoadComponent<TComp>(Volume volume, ref TComp componente) where TComp : VolumeComponent
		{
			if (!volume.profile.TryGet<TComp>(out componente))
			{
				Debug.LogError("No se encontro componente de volumen: " + typeof(TComp).Name, this);
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				Singleton<ExtraDiffuseProfiles>.instance.changed += Instance_changed;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<ExtraDiffuseProfiles>.IsInScene)
			{
				Singleton<ExtraDiffuseProfiles>.instance.changed -= Instance_changed;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_defaultProfiles.AddRange(m_DiffusionProfileList.diffusionProfiles.value);
			Instance_changed(Singleton<ExtraDiffuseProfiles>.instance);
			Singleton<ExtraDiffuseProfiles>.instance.changed += Instance_changed;
		}

		private void Instance_changed(ExtraDiffuseProfiles obj)
		{
			m_currentProfiles.Clear();
			m_currentProfiles.AddRange(m_defaultProfiles);
			m_currentProfiles.AddRange(obj.current);
			if (!m_currentProfiles.ScrambledAndCountEquals(m_DiffusionProfileList.diffusionProfiles.value))
			{
				m_DiffusionProfileList.diffusionProfiles.value = m_currentProfiles.ToArray();
			}
		}
	}
}
