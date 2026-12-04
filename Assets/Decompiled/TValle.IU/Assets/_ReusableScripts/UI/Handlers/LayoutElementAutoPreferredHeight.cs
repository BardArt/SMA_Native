using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Handlers
{
	public class LayoutElementAutoPreferredHeight : AplicableCustomMonobehaviour
	{
		[SerializeField]
		private LayoutElement m_target;

		[SerializeField]
		private Transform m_itemsHolder;

		private static List<LayoutElement> m_childrenTEMP = new List<LayoutElement>();

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_itemsHolder == null)
			{
				throw new ArgumentNullException("m_itemsHolder", "m_itemsHolder null reference.");
			}
			if (m_target == null)
			{
				throw new ArgumentNullException("m_target", "m_target null reference.");
			}
			Actualizar();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				Actualizar();
			}
		}

		private void OnTransformChildrenChanged()
		{
			if (base.isStared)
			{
				Actualizar();
			}
		}

		public void Actualizar()
		{
			try
			{
				HorizontalOrVerticalLayoutGroup component = m_itemsHolder.GetComponent<HorizontalOrVerticalLayoutGroup>();
				float valueOrDefault = (component?.spacing).GetValueOrDefault();
				int valueOrDefault2 = (component?.padding?.top).GetValueOrDefault();
				int valueOrDefault3 = (component?.padding?.bottom).GetValueOrDefault();
				m_itemsHolder.GetComponentsInChildren(includeInactive: false, m_childrenTEMP);
				float num = valueOrDefault2 + valueOrDefault3;
				for (int i = 0; i < m_childrenTEMP.Count; i++)
				{
					LayoutElement layoutElement = m_childrenTEMP[i];
					if (!(layoutElement.transform == m_itemsHolder))
					{
						float preferredHeight = layoutElement.preferredHeight;
						num += preferredHeight;
						num += valueOrDefault;
					}
				}
				m_target.preferredHeight = num;
			}
			finally
			{
				m_childrenTEMP.Clear();
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Actualizar",
				playTimeVisible = false
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			if (!(m_itemsHolder == null) && !(m_target == null))
			{
				Actualizar();
			}
		}
	}
}
