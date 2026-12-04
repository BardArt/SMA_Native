using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class GenericDataOfInteractionArg : IDataOfInteractionArg
	{
		public TipoDeEstimulo tipo;

		public DireccionDeEstimulo direccion;

		public ParteQuePuedeEstimular estiulante;

		public ParteDelCuerpoHumano[] estimuladas;

		TipoDeEstimulo IDataOfInteractionArg.tipo
		{
			get
			{
				return tipo;
			}
			set
			{
				tipo = value;
			}
		}

		DireccionDeEstimulo IDataOfInteractionArg.direccion
		{
			get
			{
				return direccion;
			}
			set
			{
				direccion = value;
			}
		}

		ParteQuePuedeEstimular IDataOfInteractionArg.estiulante
		{
			get
			{
				return estiulante;
			}
			set
			{
				estiulante = value;
			}
		}

		ParteDelCuerpoHumano[] IDataOfInteractionArg.estimuladas
		{
			get
			{
				return estimuladas;
			}
			set
			{
				estimuladas = value;
			}
		}
	}
}
