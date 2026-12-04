using System;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;

namespace Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts
{
	public abstract class BindableModel : IModeloBindableOnUIPanel
	{
		private IUIPanel m_panel;

		public IUIPanel panel => m_panel;

		public event Action<BindableModel> bindig;

		public event Action<BindableModel, IUIPanel> binded;

		protected virtual void Bindig()
		{
		}

		protected virtual void Binded(IUIPanel to)
		{
		}

		protected virtual void Clearing()
		{
		}

		protected virtual void Cleared()
		{
		}

		void IModeloBindableOnUIPanel.Bindig()
		{
			Bindig();
			this.bindig?.Invoke(this);
		}

		void IModeloBindableOnUIPanel.Binded(IUIPanel to)
		{
			m_panel = to;
			Binded(to);
			this.binded?.Invoke(this, m_panel);
		}

		void IModeloBindableOnUIPanel.Clearing()
		{
			Clearing();
			m_panel = null;
		}

		void IModeloBindableOnUIPanel.Cleared()
		{
			Cleared();
		}
	}
}
