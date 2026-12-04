using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Battlehub.RTCommon
{
	public class RTEUIRaycaster : MonoBehaviour, IUIRaycaster
	{
		[SerializeField]
		private BaseRaycaster m_raycaster;

		private IInput m_input;

		private IRTE m_editor;

		public Camera eventCamera => m_raycaster.eventCamera;

		private void Awake()
		{
			m_editor = IOC.Resolve<IRTE>();
			m_input = m_editor.Input;
			if (m_raycaster == null)
			{
				m_raycaster = base.gameObject.GetComponent<BaseRaycaster>();
				if (m_raycaster == null)
				{
					GraphicRaycaster graphicRaycaster = base.gameObject.AddComponent<GraphicRaycaster>();
					graphicRaycaster.blockingObjects = GraphicRaycaster.BlockingObjects.None;
					m_raycaster = graphicRaycaster;
				}
			}
		}

		public void Raycast(List<RaycastResult> results)
		{
			PointerEventData pointerEventData = new PointerEventData(m_editor.EventSystem);
			pointerEventData.position = m_input.GetPointerXY(0);
			m_raycaster.Raycast(pointerEventData, results);
		}

		public void Raycast(PointerEventData eventData, List<RaycastResult> results)
		{
			eventData.position = m_input.GetPointerXY(0);
			m_raycaster.Raycast(eventData, results);
		}
	}
}
