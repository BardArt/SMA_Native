using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.Miscellaneous.UI
{
	[RequireComponent(typeof(Graphic))]
	public class GraphicAlphaLerp : CustomUpdatedMonobehaviour
	{
		private Graphic m_Graphic;

		public float timeToFadeIn = 4f;

		public bool applyToChildren;

		private float? startTime;

		private List<Graphic> m_children = new List<Graphic>();

		private float disminucionEnSeg => 1f / timeToFadeIn;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Graphic = GetComponent<Graphic>();
			if (applyToChildren)
			{
				GetComponentsInChildren(m_children);
				m_children.RemoveAll((Graphic g) => g == m_Graphic);
			}
			reset();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (!quitting)
			{
				reset();
			}
		}

		private void reset()
		{
			Color color = m_Graphic.color;
			color.a = 0f;
			m_Graphic.color = color;
			foreach (Graphic child in m_children)
			{
				Color color2 = child.color;
				color2.a = 0f;
				child.color = color2;
			}
			startTime = null;
		}

		public override void OnUpdateEvent1()
		{
			Color color = m_Graphic.color;
			if (color.a == 1f)
			{
				return;
			}
			if (!startTime.HasValue)
			{
				startTime = Time.time;
			}
			float t = (Time.time - startTime.Value) / timeToFadeIn;
			float a = (color.a = Mathf.SmoothStep(0f, 1f, t));
			m_Graphic.color = color;
			foreach (Graphic child in m_children)
			{
				Color color2 = child.color;
				color2.a = a;
				child.color = color2;
			}
		}
	}
}
