using System;
using System.Collections.Generic;

namespace Assets
{
	public class ParteDelCuerpoHumanoPrioridadesOnlyFixed : IParteDelCuerpoHumanoPrioridades
	{
		private static ParteDelCuerpoHumanoPrioridadesOnlyFixed m_instanceMasulina;

		private static ParteDelCuerpoHumanoPrioridadesOnlyFixed m_instanceFemenina;

		public static ParteDelCuerpoHumanoPrioridadesOnlyFixed instanceMasulina
		{
			get
			{
				if (m_instanceMasulina == null)
				{
					m_instanceMasulina = new ParteDelCuerpoHumanoPrioridadesOnlyFixed();
					m_instanceMasulina.para = Sexo.masculino;
				}
				return m_instanceMasulina;
			}
		}

		public static ParteDelCuerpoHumanoPrioridadesOnlyFixed instanceFemenina
		{
			get
			{
				if (m_instanceFemenina == null)
				{
					m_instanceFemenina = new ParteDelCuerpoHumanoPrioridadesOnlyFixed();
					m_instanceFemenina.para = Sexo.femenino;
				}
				return m_instanceFemenina;
			}
		}

		public Sexo para { get; set; }

		public IParteDelCuerpoHumanoPrioridadesContexto ObtenerContexto(PrioridadDeParteDelCuerpoHumanoContexto contexto)
		{
			return para switch
			{
				Sexo.masculino => ParteDelCuerpoHumanoPrioridadesFixed.instanceMasulina, 
				Sexo.femenino => ParteDelCuerpoHumanoPrioridadesFixed.instanceFemenina, 
				_ => throw new ArgumentOutOfRangeException(para.ToString()), 
			};
		}

		public ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return (para switch
			{
				Sexo.masculino => ParteDelCuerpoHumanoPrioridadesFixed.instanceMasulina, 
				Sexo.femenino => ParteDelCuerpoHumanoPrioridadesFixed.instanceFemenina, 
				_ => throw new ArgumentOutOfRangeException(para.ToString()), 
			}).ObtenerLaDeMayorPrioridadCoital(list);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return (para switch
			{
				Sexo.masculino => ParteDelCuerpoHumanoPrioridadesFixed.instanceMasulina, 
				Sexo.femenino => ParteDelCuerpoHumanoPrioridadesFixed.instanceFemenina, 
				_ => throw new ArgumentOutOfRangeException(para.ToString()), 
			}).ObtenerLaDeMayorPrioridadTactil(list);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return (para switch
			{
				Sexo.masculino => ParteDelCuerpoHumanoPrioridadesFixed.instanceMasulina, 
				Sexo.femenino => ParteDelCuerpoHumanoPrioridadesFixed.instanceFemenina, 
				_ => throw new ArgumentOutOfRangeException(para.ToString()), 
			}).ObtenerLaDeMayorPrioridadVisual(list);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return (para switch
			{
				Sexo.masculino => ParteDelCuerpoHumanoPrioridadesFixed.instanceMasulina, 
				Sexo.femenino => ParteDelCuerpoHumanoPrioridadesFixed.instanceFemenina, 
				_ => throw new ArgumentOutOfRangeException(para.ToString()), 
			}).ObtenerLaDeMenorPrioridadCoital(list);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return (para switch
			{
				Sexo.masculino => ParteDelCuerpoHumanoPrioridadesFixed.instanceMasulina, 
				Sexo.femenino => ParteDelCuerpoHumanoPrioridadesFixed.instanceFemenina, 
				_ => throw new ArgumentOutOfRangeException(para.ToString()), 
			}).ObtenerLaDeMenorPrioridadTactil(list);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return (para switch
			{
				Sexo.masculino => ParteDelCuerpoHumanoPrioridadesFixed.instanceMasulina, 
				Sexo.femenino => ParteDelCuerpoHumanoPrioridadesFixed.instanceFemenina, 
				_ => throw new ArgumentOutOfRangeException(para.ToString()), 
			}).ObtenerLaDeMenorPrioridadVisual(list);
		}

		public float PrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto contexto, ParteDelCuerpoHumano parte)
		{
			return (para switch
			{
				Sexo.masculino => ParteDelCuerpoHumanoPrioridadesFixed.instanceMasulina, 
				Sexo.femenino => ParteDelCuerpoHumanoPrioridadesFixed.instanceFemenina, 
				_ => throw new ArgumentOutOfRangeException(para.ToString()), 
			}).PrioridadCoital(parte);
		}

		public float PrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto contexto, ParteDelCuerpoHumano parte)
		{
			return (para switch
			{
				Sexo.masculino => ParteDelCuerpoHumanoPrioridadesFixed.instanceMasulina, 
				Sexo.femenino => ParteDelCuerpoHumanoPrioridadesFixed.instanceFemenina, 
				_ => throw new ArgumentOutOfRangeException(para.ToString()), 
			}).PrioridadTactil(parte);
		}

		public float PrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto contexto, ParteDelCuerpoHumano parte)
		{
			return (para switch
			{
				Sexo.masculino => ParteDelCuerpoHumanoPrioridadesFixed.instanceMasulina, 
				Sexo.femenino => ParteDelCuerpoHumanoPrioridadesFixed.instanceFemenina, 
				_ => throw new ArgumentOutOfRangeException(para.ToString()), 
			}).PrioridadVisual(parte);
		}

		public void UpdatePrioridades()
		{
		}
	}
}
