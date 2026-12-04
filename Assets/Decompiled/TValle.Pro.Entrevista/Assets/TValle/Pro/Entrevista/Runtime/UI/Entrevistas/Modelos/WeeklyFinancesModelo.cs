using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Weekly Finances", "US")]
	[Panel(width = 1150, height = 700)]
	public class WeeklyFinancesModelo
	{
		[TittleLabel]
		[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
		[LayoutDynamicUI(height = 30)]
		public LabelData2 toPayLabel = new LabelData2();

		[TittleLabel]
		[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
		[LayoutDynamicUI(height = 30)]
		public LabelData2 rentExpense = new LabelData2();

		[TittleLabel]
		[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
		[LayoutDynamicUI(height = 30)]
		public LabelData2 talentSalaries = new LabelData2();

		[TittleLabel]
		[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
		[LayoutDynamicUI(height = 30)]
		public LabelData2 totalLabel = new LabelData2();

		[Modelo]
		public WeeklyFinancesIncomeVsExpenses incomeVsExpenses = new WeeklyFinancesIncomeVsExpenses();

		public event Action onPayClick;

		public event Action onUpgradeOfficeClick;

		[Label("Upgrade Office", "US")]
		[BotonDePanel]
		public void Upgrade()
		{
			this.onUpgradeOfficeClick?.Invoke();
		}

		[Label("Pay", "US")]
		[BotonDePanel]
		public void Pay()
		{
			this.onPayClick?.Invoke();
		}
	}
}
