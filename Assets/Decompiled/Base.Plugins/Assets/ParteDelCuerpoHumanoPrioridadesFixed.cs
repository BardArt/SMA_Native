using System.Collections.Generic;

namespace Assets
{
	public class ParteDelCuerpoHumanoPrioridadesFixed : IParteDelCuerpoHumanoPrioridadesContexto
	{
		private static ParteDelCuerpoHumanoPrioridadesFixed m_instanceMasulina;

		private static ParteDelCuerpoHumanoPrioridadesFixed m_instanceFemenina;

		public static ParteDelCuerpoHumanoPrioridadesFixed instanceMasulina
		{
			get
			{
				if (m_instanceMasulina == null)
				{
					m_instanceMasulina = new ParteDelCuerpoHumanoPrioridadesFixed();
					m_instanceMasulina.para = Sexo.masculino;
				}
				return m_instanceMasulina;
			}
		}

		public static ParteDelCuerpoHumanoPrioridadesFixed instanceFemenina
		{
			get
			{
				if (m_instanceFemenina == null)
				{
					m_instanceFemenina = new ParteDelCuerpoHumanoPrioridadesFixed();
					m_instanceFemenina.para = Sexo.femenino;
				}
				return m_instanceFemenina;
			}
		}

		public PrioridadDeParteDelCuerpoHumanoContexto contexto => PrioridadDeParteDelCuerpoHumanoContexto.@fixed;

		public Sexo para { get; set; }

		public ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadCoital(IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return list.ObtenerLaDeMayorPrioridadCoitalFixed(para);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadTactil(IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return list.ObtenerLaDeMayorPrioridadTactilFixed(para);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadVisual(IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return list.ObtenerLaDeMayorPrioridadVisualFixed(para);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadCoital(IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return list.ObtenerLaDeMenorPrioridadCoitalFixed(para);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadTactil(IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return list.ObtenerLaDeMenorPrioridadTactilFixed(para);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadVisual(IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return list.ObtenerLaDeMenorPrioridadVisualFixed(para);
		}

		public float PrioridadCoital(ParteDelCuerpoHumano parte)
		{
			return parte.PrioridadCoitalFixed(para);
		}

		public float PrioridadTactil(ParteDelCuerpoHumano parte)
		{
			return parte.PrioridadTactilFixed(para);
		}

		public float PrioridadVisual(ParteDelCuerpoHumano parte)
		{
			return parte.PrioridadVisualFixed(para);
		}

		public void UpdatePrioridades()
		{
		}
	}
}
