using System;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas
{
	public class PanelMakeWeeklyPayments : PanelBaseSingleModel<WeeklyFinancesModelo>
	{
		public WeeklyFinancesModelo modelo => m_model;

		public event Action onPayClicked;

		public event Action onUpgradeOfficeClick;

		protected override void OnBinded()
		{
			base.OnBinded();
			m_model.onPayClick += M_model_onPayClick;
			m_model.onUpgradeOfficeClick += M_model_onUpgradeOfficeClick;
		}

		protected override void OnClearing()
		{
			base.OnClearing();
			m_model.onPayClick -= M_model_onPayClick;
			m_model.onUpgradeOfficeClick -= M_model_onUpgradeOfficeClick;
		}

		public void ClearLeaveCallBacks()
		{
			this.onPayClicked = null;
			this.onUpgradeOfficeClick = null;
		}

		private void M_model_onPayClick()
		{
			this.onPayClicked?.Invoke();
		}

		private void M_model_onUpgradeOfficeClick()
		{
			this.onUpgradeOfficeClick?.Invoke();
		}
	}
}
