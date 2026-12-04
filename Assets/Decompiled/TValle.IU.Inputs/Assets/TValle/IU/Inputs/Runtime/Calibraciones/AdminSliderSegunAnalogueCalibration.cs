using System;
using Assets.TValle.Inputs.Runtime.Abstract;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Inputs.Runtime.Calibraciones
{
	[RequireComponent(typeof(AnalogueCalibration))]
	public class AdminSliderSegunAnalogueCalibration : MonoBehaviour
	{
		public Slider slider;

		public Slider positive;

		public Slider negative;

		private AnalogueCalibration m_AnalogueCalibration;

		private void Awake()
		{
			m_AnalogueCalibration = GetComponent<AnalogueCalibration>();
			if (slider == null)
			{
				throw new ArgumentNullException("slider", "slider null reference.");
			}
		}

		private void LateUpdate()
		{
			slider.value = m_AnalogueCalibration.weight;
			if (m_AnalogueCalibration.CanUpdate() && m_AnalogueCalibration.wasUpdated)
			{
				positive.value = Mathf.InverseLerp(0f, 1.5f, m_AnalogueCalibration.AnalogueEditorSesitivity * m_AnalogueCalibration.sensibilidadPositiva);
				negative.value = Mathf.InverseLerp(0f, 1.5f, m_AnalogueCalibration.AnalogueEditorSesitivity * m_AnalogueCalibration.sensibilidadNegativa);
			}
		}
	}
}
