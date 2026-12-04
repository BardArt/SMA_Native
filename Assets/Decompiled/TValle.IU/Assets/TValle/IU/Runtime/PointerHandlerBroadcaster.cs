using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.TValle.IU.Runtime
{
	public class PointerHandlerBroadcaster : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		[SerializeField]
		[ReadOnlyUI]
		private bool m_inside;

		[SerializeField]
		[ReadOnlyUI]
		private List<IPointerEnterHandler> m_EnterListiners = new List<IPointerEnterHandler>();

		[SerializeField]
		[ReadOnlyUI]
		private List<IPointerExitHandler> m_ExitListiners = new List<IPointerExitHandler>();

		public bool inside => m_inside;

		public void AddListiner(IPointerEnterHandler listiner)
		{
			m_EnterListiners.Add(listiner);
		}

		public void AddListiner(IPointerExitHandler listiner)
		{
			m_ExitListiners.Add(listiner);
		}

		public void RemoveListiner(IPointerEnterHandler listiner)
		{
			m_EnterListiners.Remove(listiner);
		}

		public void RemoveListiner(IPointerExitHandler listiner)
		{
			m_ExitListiners.Remove(listiner);
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			m_inside = true;
			for (int i = 0; i < m_EnterListiners.Count; i++)
			{
				m_EnterListiners[i]?.OnPointerEnter(eventData);
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			m_inside = false;
			for (int i = 0; i < m_ExitListiners.Count; i++)
			{
				m_ExitListiners[i]?.OnPointerExit(eventData);
			}
		}
	}
}
