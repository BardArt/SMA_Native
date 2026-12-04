using System;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts
{
	public abstract class ConfigModel : BindableModel, IConfigModel
	{
		[ReadOnlyUI]
		[SerializeField]
		private bool m_isdirty;

		[ActivatedDelegates(para = "Cancel")]
		[ActivatedDelegates(para = "Apply")]
		public bool isDirty
		{
			get
			{
				return m_isdirty;
			}
			set
			{
				m_isdirty = value;
				OnDirtyChanged();
			}
		}

		public event Action<IConfigModel> reseting;

		public event Action<IConfigModel> canceling;

		public event Action<IConfigModel> applying;

		[BotonDePanel(enabled = false)]
		[Label("Apply", "US")]
		public void Apply()
		{
			this.applying?.Invoke(this);
		}

		[BotonDePanel(enabled = false)]
		[Label("Cancel", "US")]
		public void Cancel()
		{
			this.canceling?.Invoke(this);
		}

		[Label("Reset", "US")]
		[BotonDePanel]
		public void Reset()
		{
			this.reseting?.Invoke(this);
		}

		[ModelValueChangedListener(escucharTodosLosElementosAnteriores = true)]
		protected virtual void OnModelChanged(IUIElementoConValor elemento)
		{
			if (base.panel == null)
			{
				Debug.LogError("Model: " + GetType().Name + " was changed when it was not binded", elemento as UnityEngine.Object);
			}
			isDirty = true;
		}

		protected virtual void OnDirtyChanged()
		{
			if (base.panel == null)
			{
				Debug.LogError("Model: " + GetType().Name + " dirty state changed when it was not binded");
			}
			IUIElemento iUIElemento = base.panel?.elementoPorModelo["Apply"];
			IUIElemento obj = base.panel?.elementoPorModelo["Cancel"];
			(iUIElemento as IUIElementoRefreshable)?.Refresh();
			(obj as IUIElementoRefreshable)?.Refresh();
		}
	}
}
