using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Modales.Abstracts;
using Assets._ReusableScripts.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.TValle.IU.Runtime.Drawing
{
	public class GenericUserPanelOnMainCanvas : GenericUserPanelBase, IModalWindow
	{
		private static ModificableDeBool m_algunPanelMostrandose = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		[SerializeField]
		private ModificadorDeBool m_EstaMostrandoseModificador;

		[SerializeField]
		private bool m_furtivo;

		public static bool algunPanelEnMainCanvas => m_algunPanelMostrandose.Or(valor: false);

		public override Transform target => MainCanvas.main.transform;

		public event Action<IModalWindow> showingStateChanged;

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_EstaMostrandoseModificador = m_algunPanelMostrandose.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_EstaMostrandoseModificador?.TryRemoverDeOwner();
		}

		protected override void Binding()
		{
			if (!Singleton<MainCanvas>.IsInScene)
			{
				throw new ArgumentNullException("MainCanvas", "MainCanvas null reference.");
			}
		}

		protected override void Binded()
		{
			PointerHandlerBroadcaster componentNotNull = base.panel.transform.GetComponentNotNull<PointerHandlerBroadcaster>();
			componentNotNull.AddListiner((IPointerEnterHandler)this);
			componentNotNull.AddListiner((IPointerExitHandler)this);
		}

		protected override void Clearing()
		{
			PointerHandlerBroadcaster componentNotNull = base.panel.transform.GetComponentNotNull<PointerHandlerBroadcaster>();
			componentNotNull.RemoveListiner((IPointerEnterHandler)this);
			componentNotNull.RemoveListiner((IPointerExitHandler)this);
		}

		protected override void Cleared()
		{
		}

		protected override void Showed()
		{
			m_EstaMostrandoseModificador.valor.valor = !m_furtivo;
			base.Showed();
			this.showingStateChanged?.Invoke(this);
		}

		protected override void Hided()
		{
			m_EstaMostrandoseModificador.valor.valor = false;
			base.Hided();
			this.showingStateChanged?.Invoke(this);
		}
	}
}
