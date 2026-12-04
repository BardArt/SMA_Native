using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Panel(width = 920, height = 640, posX = -130, tipo = TipoDePanel.panel1by1)]
	[Modelo]
	[UnTittle]
	public class EntrevistaStartCampaing : BindableModel
	{
		[ParentPanelTarget(index = 0)]
		[Modelo]
		public EntrevistaStartCampaingProfile profile = new EntrevistaStartCampaingProfile();

		[ParentPanelTarget(index = 1)]
		[Modelo]
		public EntrevistaStartCampaingInfo info = new EntrevistaStartCampaingInfo();

		[Ignore]
		[SerializeField]
		private bool m_isDirty;

		[Ignore]
		[SerializeField]
		private bool m_isValid;

		public event Action onStart;

		public event Action onCancel;

		[Label("Cancel", "US")]
		[BotonDePanel]
		public void Cancel()
		{
			this.onCancel?.Invoke();
		}

		[Label("Launch Campaign", "US")]
		[BotonDePanel]
		public void Start()
		{
			if (!IsValid())
			{
				throw new InvalidOperationException();
			}
			this.onStart?.Invoke();
			m_isDirty = false;
		}

		[ModelValueChangedListener(escucharTodosLosElementosAnteriores = true)]
		protected virtual void OnModelChanged(IUIElementoConValor elemento)
		{
			m_isDirty = true;
			m_isValid = IsValid();
			OnDirtyChanged();
		}

		private void OnDirtyChanged()
		{
			(base.panel?.elementoPorModelo["Start"] as IUIElementoRefreshable)?.Refresh();
		}

		public bool IsValid()
		{
			if (!info.profesionals && !info.amateur && !info.allPublic)
			{
				return false;
			}
			if (string.IsNullOrWhiteSpace(profile.profile.item1))
			{
				return false;
			}
			if (info.currentMoney < info.costMoney)
			{
				return false;
			}
			return true;
		}

		[ActivatedDelegates(para = "Start")]
		private bool CanStart()
		{
			if (m_isDirty)
			{
				return m_isValid;
			}
			return false;
		}

		protected override void Binded(IUIPanel to)
		{
			base.Binded(to);
			IUIElemento iUIElemento = to.elementoPorModelo["info"];
			info.Binded((IUIPanel)iUIElemento);
		}

		protected override void Cleared()
		{
			base.Cleared();
			profile.Cleared();
		}
	}
}
