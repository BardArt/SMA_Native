using System;
using Assets.TValle.Pro.Entrevista.Runtime.Penes.Holes;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Penes;
using Assets._ReusableScripts.Globales.Updater;
using TMPro;
using TValleCustomClases;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Penes
{
	public class Thermometer : CustomUpdatedMonobehaviourBase
	{
		public const float defaultRoomTemp = 20f;

		private static float? m_currentDefaultRoomTemp;

		private GrabbableToy m_self;

		[SerializeField]
		private TextMeshPro m_tempText;

		private float m_currentTemp;

		private CoolDown m_CoolDown = new CoolDown();

		public float currentDefaultRoomTemp => m_currentDefaultRoomTemp.Value;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			if (!m_currentDefaultRoomTemp.HasValue)
			{
				m_currentDefaultRoomTemp = 20f.Random(0.1f);
			}
			m_currentTemp = currentDefaultRoomTemp;
			base.AwakeUnityEvent();
			m_self = GetComponent<GrabbableToy>();
			if (m_self == null)
			{
				throw new ArgumentNullException("m_self", "m_self null reference.");
			}
			if (m_tempText == null)
			{
				throw new ArgumentNullException("m_tempText", "m_tempText null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			if (!m_CoolDown.isOn && m_self.isStared)
			{
				m_CoolDown.ApplyNext(0.333f.Random(0.1f));
				m_currentTemp = Mathf.MoveTowards(target: (!m_self.toy.IsPenetratingHole(out var hole)) ? currentDefaultRoomTemp : hole.GetComponentNotNull<HoleTemperature>().currentTemp, current: m_currentTemp, maxDelta: 20f * Time.deltaTime.Random(0.333f));
				m_tempText.text = Mathf.Clamp(m_currentTemp, 0f, 99f).ToString("00.0");
			}
		}
	}
}
