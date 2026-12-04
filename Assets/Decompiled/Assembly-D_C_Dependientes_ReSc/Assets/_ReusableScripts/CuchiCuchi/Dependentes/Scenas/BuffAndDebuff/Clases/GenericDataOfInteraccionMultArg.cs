using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class GenericDataOfInteraccionMultArg : IDataOfInteraccionMultArg
	{
		public TipoDeEstimulo[] tipos;

		public DireccionDeEstimulo direccion;

		public ParteQuePuedeEstimular[] estiulantes;

		public ParteDelCuerpoHumano[] estimuladas;

		TipoDeEstimulo[] IDataOfInteraccionMultArg.tipos
		{
			get
			{
				return tipos;
			}
			set
			{
				tipos = value;
			}
		}

		DireccionDeEstimulo IDataOfInteraccionMultArg.direccion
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

		ParteQuePuedeEstimular[] IDataOfInteraccionMultArg.estiulantes
		{
			get
			{
				return estiulantes;
			}
			set
			{
				estiulantes = value;
			}
		}

		ParteDelCuerpoHumano[] IDataOfInteraccionMultArg.estimuladas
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
