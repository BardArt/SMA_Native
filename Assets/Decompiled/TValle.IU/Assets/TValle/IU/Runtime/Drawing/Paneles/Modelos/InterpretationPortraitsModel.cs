using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Plugins.Runtime.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Select a Profile...", alignment = TextAlignmentOptions.MidlineLeft, color = ColorEnum.black, fontSize = 18)]
	[Panel(tipo = TipoDePanel.scrollableDeInterpretationProfilePortraits)]
	public class InterpretationPortraitsModel : BindableModel
	{
		[AsyncDrawed]
		[InterpretationProfilePortrait]
		public List<MultipleValorElemento<string, bool>> disponibles;

		[SerializeField]
		private int m_currentSelected;

		[SerializeField]
		private bool m_isSelected;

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

		[ActivatedDelegates(para = "Load")]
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

		public event Action<InterpretationPortraitsModel> canceling;

		public event Action<InterpretationPortraitsModel> staring;

		[BotonDePanel(enabled = true)]
		[Label("Cancel", "US")]
		public void Cancel()
		{
			this.canceling?.Invoke(this);
		}

		[BotonDePanel(enabled = false)]
		[Label("Load", "US")]
		public void Load()
		{
			this.staring?.Invoke(this);
		}

		protected virtual void OnDirtyChanged()
		{
			if (base.panel == null)
			{
				Debug.LogError("Model: " + GetType().Name + " dirty state changed when it was not binded");
			}
			(base.panel?.elementoPorModelo["Load"] as IUIElementoRefreshable)?.Refresh();
		}

		protected override void Bindig()
		{
			base.Bindig();
			disponibles = (from e in ArchivosEnDisco.ExistentesPorFechaModificacion(".png", out var moved, GameFolders.Tipo.autoRatingPortraitsV2)
				select new MultipleValorElemento<string, bool>(e, Item2: false)).ToList();
			if (moved.Count <= 0)
			{
				return;
			}
			foreach (string item in moved)
			{
				Singleton<MainCanvas>.instance.MostrartMsg("It is recommended that you load and save the following profile to keep it up to date", item, 5f, waitInFront: true);
			}
		}

		[MemberValueChangedListener(member = "disponibles")]
		protected void OnOverallChanged(IUIElementoConValor elemento)
		{
			ScrollableProfilePortraitPanel scrollableProfilePortraitPanel = (ScrollableProfilePortraitPanel)base.panel;
			for (int i = 0; i < scrollableProfilePortraitPanel.portraits.Count; i++)
			{
				if (scrollableProfilePortraitPanel.portraits[i].toggle.isOn)
				{
					isSelected = true;
					m_currentSelected = i;
					return;
				}
			}
			m_currentSelected = -1;
			isSelected = false;
		}
	}
}
