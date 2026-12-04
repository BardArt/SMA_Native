using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing
{
	public abstract class PanelBaseSingleModel : PanelBase
	{
		[SerializeReference]
		protected object m_model;

		public void InstantiateModel<TModel>() where TModel : class, new()
		{
			m_model = new TModel();
		}

		public void SetModel(object Model)
		{
			m_model = Model;
		}

		protected override object ObtenerModeloAUsar(bool esParaDibujar)
		{
			return m_model;
		}
	}
	public abstract class PanelBaseSingleModel<TModel> : PanelBase where TModel : class, new()
	{
		[SerializeField]
		protected TModel m_model = new TModel();

		protected override object ObtenerModeloAUsar(bool esParaDibujar)
		{
			return m_model;
		}
	}
}
