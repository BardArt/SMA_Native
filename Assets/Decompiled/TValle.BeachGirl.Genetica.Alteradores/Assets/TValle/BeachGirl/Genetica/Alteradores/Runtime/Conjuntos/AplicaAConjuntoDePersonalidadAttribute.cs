using System;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos
{
	public class AplicaAConjuntoDePersonalidadAttribute : Attribute
	{
		public string para { get; set; }

		public int weigth { get; set; } = 1;
	}
}
