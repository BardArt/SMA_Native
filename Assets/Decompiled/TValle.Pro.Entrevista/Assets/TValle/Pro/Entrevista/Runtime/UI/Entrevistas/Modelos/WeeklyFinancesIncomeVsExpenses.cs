using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	[Panel(tipo = TipoDePanel.panel1by1)]
	public class WeeklyFinancesIncomeVsExpenses
	{
		[Modelo]
		[ParentPanelTarget(index = 0)]
		public IncomeOrExpenses income = new IncomeOrExpenses();

		[Modelo]
		[ParentPanelTarget(index = 1)]
		public IncomeOrExpenses expenses = new IncomeOrExpenses();
	}
}
