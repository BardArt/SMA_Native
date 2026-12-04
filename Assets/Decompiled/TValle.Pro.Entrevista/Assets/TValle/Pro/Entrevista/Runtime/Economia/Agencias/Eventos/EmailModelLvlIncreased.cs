using System;
using Assets._ReusableScripts.Memorias.JsonMemorias;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Eventos
{
	[Serializable]
	public class EmailModelLvlIncreased : EmailRecivedEvento
	{
		public string jobID;

		public string modelID;

		public int lvl;

		protected override void GuardarEventoAMemoria(IJsonMemoryNode eventoMem)
		{
			base.GuardarEventoAMemoria(eventoMem);
			eventoMem.AddData("jobID", jobID);
			eventoMem.AddData("modelID", modelID);
			eventoMem.AddData("lvl", lvl);
		}

		protected override void CargarEventoDesdeMemoria(IJsonMemoryNode eventoMem, string eventoID)
		{
			base.CargarEventoDesdeMemoria(eventoMem, eventoID);
			jobID = eventoMem.FindData("jobID");
			modelID = eventoMem.FindData("modelID");
			lvl = eventoMem.FindDataInt("lvl", 0);
		}
	}
}
