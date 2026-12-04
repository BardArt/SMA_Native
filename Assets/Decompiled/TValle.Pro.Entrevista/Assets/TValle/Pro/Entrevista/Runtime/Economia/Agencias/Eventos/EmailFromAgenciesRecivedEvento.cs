using System;
using Assets._ReusableScripts.Memorias.JsonMemorias;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Eventos
{
	[Serializable]
	public class EmailFromAgenciesRecivedEvento : EmailRecivedEvento
	{
		public string agencyID;

		protected override void GuardarEventoAMemoria(IJsonMemoryNode eventoMem)
		{
			base.GuardarEventoAMemoria(eventoMem);
			eventoMem.AddData("agencyID", agencyID);
		}

		protected override void CargarEventoDesdeMemoria(IJsonMemoryNode eventoMem, string eventoID)
		{
			base.CargarEventoDesdeMemoria(eventoMem, eventoID);
			agencyID = eventoMem.FindData("agencyID");
		}
	}
}
