using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.TValle.Inputs.Runtime
{
	[RequireComponent(typeof(EventTrigger))]
	[RequireComponent(typeof(MouseWheelCalibration))]
	public class ActiveMouseWheelCalibrationOnMouseOver : MonoBehaviour
	{
		private MouseWheelCalibration m_MouseWheelCalibration;

		private EventTrigger m_EventTrigger;

		public RectTransform target;

		private void Awake()
		{
			m_EventTrigger = GetComponent<EventTrigger>();
			m_MouseWheelCalibration = GetComponent<MouseWheelCalibration>();
			m_MouseWheelCalibration.canUpdate = false;
		}

		private void OnEnable()
		{
			EventTrigger.Entry entry = new EventTrigger.Entry();
			entry.callback = new EventTrigger.TriggerEvent();
			entry.callback.AddListener(OnEnter);
			entry.eventID = EventTriggerType.PointerEnter;
			EventTrigger.Entry entry2 = new EventTrigger.Entry();
			entry2.callback = new EventTrigger.TriggerEvent();
			entry2.callback.AddListener(OnExit);
			entry2.eventID = EventTriggerType.PointerExit;
			if (m_EventTrigger.triggers == null)
			{
				m_EventTrigger.triggers = new List<EventTrigger.Entry>();
			}
			m_EventTrigger.triggers.Add(entry);
			m_EventTrigger.triggers.Add(entry2);
		}

		private void OnDisable()
		{
		}

		private void OnEnter(BaseEventData data)
		{
			m_MouseWheelCalibration.canUpdate = true;
		}

		private void OnExit(BaseEventData data)
		{
			m_MouseWheelCalibration.canUpdate = false;
		}
	}
}
