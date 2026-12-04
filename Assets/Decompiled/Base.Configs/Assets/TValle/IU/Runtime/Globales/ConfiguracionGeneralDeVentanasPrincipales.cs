using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Globales
{
	public class ConfiguracionGeneralDeVentanasPrincipales : Singleton<ConfiguracionGeneralDeVentanasPrincipales>
	{
		[SerializeField]
		private ModificableDeBool m_canShowConfigPanel = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private ModificableDeBool m_canShowGameOverPanel = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private ModificableDeBool m_canShowConfirmationPanel = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		public ModificableDeBool canShowConfigPanel => m_canShowConfigPanel;

		public ModificableDeBool canShowGameOverPanel => m_canShowGameOverPanel;

		public ModificableDeBool canShowConfirmationPanel => m_canShowConfirmationPanel;
	}
}
