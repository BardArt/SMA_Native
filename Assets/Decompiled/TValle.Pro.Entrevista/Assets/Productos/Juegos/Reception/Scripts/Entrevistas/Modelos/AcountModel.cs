using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	[Panel(tipo = TipoDePanel.nestedContainer)]
	public class AcountModel
	{
		[Modelo]
		public AvailableModelSlots availableModelSlots = new AvailableModelSlots();

		[Modelo]
		public BalanceModel balance = new BalanceModel();

		[Modelo]
		public TransactionsModel transactions = new TransactionsModel();
	}
}
