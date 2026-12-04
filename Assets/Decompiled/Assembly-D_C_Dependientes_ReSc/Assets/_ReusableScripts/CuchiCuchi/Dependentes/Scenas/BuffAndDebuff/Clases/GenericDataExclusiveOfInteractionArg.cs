using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class GenericDataExclusiveOfInteractionArg : IDataExlusiveOfInteractionArg, IDataOfInteractionArg
	{
		public float weight;

		public GenericDataOfInteractionArg data = new GenericDataOfInteractionArg();

		float IDataExlusiveOfInteractionArg.weight
		{
			get
			{
				return weight;
			}
			set
			{
				weight = value;
			}
		}

		public TipoDeEstimulo tipo
		{
			get
			{
				return data.tipo;
			}
			set
			{
				data.tipo = value;
			}
		}

		public DireccionDeEstimulo direccion
		{
			get
			{
				return data.direccion;
			}
			set
			{
				data.direccion = value;
			}
		}

		public ParteQuePuedeEstimular estiulante
		{
			get
			{
				return data.estiulante;
			}
			set
			{
				data.estiulante = value;
			}
		}

		public ParteDelCuerpoHumano[] estimuladas
		{
			get
			{
				return data.estimuladas;
			}
			set
			{
				data.estimuladas = value;
			}
		}
	}
}
