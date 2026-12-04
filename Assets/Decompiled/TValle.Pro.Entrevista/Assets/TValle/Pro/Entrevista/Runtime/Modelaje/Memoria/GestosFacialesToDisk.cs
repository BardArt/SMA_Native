using System;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos;

namespace Assets.TValle.Pro.Entrevista.Runtime.Modelaje.Memoria
{
	[Serializable]
	public class GestosFacialesToDisk
	{
		public string name;

		public int serialVersionMateriales;

		public GestosFacialesShapesToEdit gestos = new GestosFacialesShapesToEdit();
	}
}
