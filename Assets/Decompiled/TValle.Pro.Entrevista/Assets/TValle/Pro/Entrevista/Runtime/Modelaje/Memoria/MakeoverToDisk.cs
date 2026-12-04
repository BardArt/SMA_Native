using System;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos;

namespace Assets.TValle.Pro.Entrevista.Runtime.Modelaje.Memoria
{
	[Serializable]
	public class MakeoverToDisk
	{
		public string name;

		public int serialVersionMateriales;

		public MakeoverToEdit makeover = new MakeoverToEdit();
	}
}
