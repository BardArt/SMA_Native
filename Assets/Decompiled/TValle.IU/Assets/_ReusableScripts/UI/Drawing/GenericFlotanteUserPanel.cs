using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing
{
	public class GenericFlotanteUserPanel : GenericUserPanelBase
	{
		[SerializeField]
		[ReadOnlyUI]
		private Canvas m_canvas;

		public bool dontChangeCanvasConfig;

		public bool enableCanvasOnShow;

		public bool disableCanvasOnHide;

		public override Transform target => m_canvas.transform;

		protected override void Binding()
		{
			m_canvas = GetComponentInChildren<Canvas>(includeInactive: true);
			if (m_canvas == null)
			{
				Debug.LogError(base.name + " requiere un canvas en hijos", this);
			}
			else if (!dontChangeCanvasConfig)
			{
				m_canvas.renderMode = RenderMode.WorldSpace;
				m_canvas.worldCamera = Camera.main;
			}
		}

		protected override void Binded()
		{
			target.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = 5;
			});
		}

		protected override void Showed()
		{
			base.Showed();
			if (enableCanvasOnShow)
			{
				m_canvas.gameObject.SetActive(value: true);
			}
		}

		protected override void Hided()
		{
			base.Hided();
			if (disableCanvasOnHide)
			{
				m_canvas.gameObject.SetActive(value: false);
			}
		}

		protected override void Clearing()
		{
		}

		protected override void Cleared()
		{
		}
	}
}
