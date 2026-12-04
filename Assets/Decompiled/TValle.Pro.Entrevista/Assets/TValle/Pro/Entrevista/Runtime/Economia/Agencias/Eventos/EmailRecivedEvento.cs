using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.Tiempo;
using Assets._ReusableScripts.UI;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Eventos
{
	[Serializable]
	public abstract class EmailRecivedEvento : EventoUnicoNoVolatil
	{
		[TextArea(5, 10)]
		public string msg;

		[NonSerialized]
		[Obsolete("reeemplazado por instanciador y serialized type", true)]
		public int tipoDeEmail;

		protected override void NoVolatilStared()
		{
			base.NoVolatilStared();
			if (!m_wasStarted)
			{
				Singleton<MainCanvas>.instance.MostrartMsg("Inbox...", "There is a new message in your inbox.", 2f, waitInFront: true, null, 15f);
			}
		}

		protected override void GuardarEventoAMemoria(IJsonMemoryNode eventoMem)
		{
			base.GuardarEventoAMemoria(eventoMem);
			eventoMem.AddData("msg", msg);
		}

		protected override void CargarEventoDesdeMemoria(IJsonMemoryNode eventoMem, string eventoID)
		{
			base.CargarEventoDesdeMemoria(eventoMem, eventoID);
			msg = eventoMem.FindData("msg");
		}
	}
}
