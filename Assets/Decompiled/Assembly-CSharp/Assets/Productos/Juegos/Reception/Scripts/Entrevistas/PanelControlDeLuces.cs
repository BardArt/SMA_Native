using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Globales;
using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	public class PanelControlDeLuces : PanelBaseSingleModel<EntrevistaConfigDeLucesModelo>
	{
		protected override void OnShowed()
		{
			base.OnShowed();
			EntrevistaConfigDeLucesModelo.FromCurrentConfig(m_model);
			DibujadorDynamico.instance.SetValoresAPanel(base.UIPanel, m_model, silenced: true);
			m_model.RefreshDisables();
			m_model.reseting += M_model_reseting;
			m_model.applying += M_model_applying;
			m_model.canceling += M_model_canceling;
		}

		protected override void OnHided()
		{
			base.OnHided();
			m_model.reseting -= M_model_reseting;
			m_model.applying -= M_model_applying;
			m_model.canceling -= M_model_canceling;
		}

		private void M_model_canceling(IConfigModel obj)
		{
			EntrevistaConfigDeLucesModelo.FromCurrentConfig(m_model);
			ActualizarValoresDePanel();
			if (m_model != null)
			{
				((IConfigModel)m_model).isDirty = false;
			}
			CrearYDibujar();
		}

		private void M_model_applying(IConfigModel obj)
		{
			ActualizarValoresDeModelo();
			EntrevistaConfigDeLucesModelo.SendToConfig(m_model);
			Singleton<ConfiguracionDeLucesDeScena>.instance.SaveToDisk();
			M_model_canceling(obj);
		}

		private void M_model_reseting(IConfigModel obj)
		{
			EntrevistaConfigDeLucesModelo.FromDefaultConfig(m_model);
			ActualizarValoresDePanel();
			if (m_model != null)
			{
				((IConfigModel)m_model).isDirty = true;
			}
		}
	}
}
