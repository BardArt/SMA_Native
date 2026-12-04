using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos
{
	[Serializable]
	public abstract class PortraitsModelBase<T_PortraitItemData> : BindableModel
	{
		[SerializeField]
		protected int m_currentSelected;

		[SerializeField]
		private bool m_isSelected;

		[Ignore]
		public abstract List<T_PortraitItemData> protraitsDisponibles { get; }

		public int currentSelected
		{
			get
			{
				return m_currentSelected;
			}
			set
			{
				m_currentSelected = value;
			}
		}

		[ActivatedDelegates(para = "Start")]
		public bool isSelected
		{
			get
			{
				return m_isSelected;
			}
			set
			{
				m_isSelected = value;
				OnDirtyChanged();
			}
		}

		public event Action<PortraitsModelBase<T_PortraitItemData>> canceling;

		public event Action<PortraitsModelBase<T_PortraitItemData>> staring;

		[BotonDePanel(enabled = true)]
		[Label("Cancel", "US")]
		public void Cancel()
		{
			this.canceling?.Invoke(this);
		}

		[BotonDePanel(enabled = false)]
		[Label("Select", "US")]
		public void Start()
		{
			this.staring?.Invoke(this);
		}

		protected virtual void OnDirtyChanged()
		{
			if (base.panel == null)
			{
				Debug.LogError("Model: " + GetType().Name + " dirty state changed when it was not binded");
			}
			(base.panel?.elementoPorModelo["Start"] as IUIElementoRefreshable)?.Refresh();
		}

		protected abstract void OnBindig();

		protected override void Bindig()
		{
			base.Bindig();
			OnBindig();
		}
	}
}
