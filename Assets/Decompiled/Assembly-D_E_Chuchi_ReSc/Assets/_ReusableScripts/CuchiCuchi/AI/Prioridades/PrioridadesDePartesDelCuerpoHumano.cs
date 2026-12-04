using System;
using System.Collections.Generic;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Prioridades
{
	public class PrioridadesDePartesDelCuerpoHumano : CustomMonobehaviour, IParteDelCuerpoHumanoPrioridades
	{
		[ConstraintType(typeof(IParteDelCuerpoHumanoPrioridadesContexto), true)]
		[SerializeField]
		private UnityEngine.Object m_erogeno;

		[ConstraintType(typeof(IParteDelCuerpoHumanoPrioridadesContexto), true)]
		[SerializeField]
		private UnityEngine.Object m_sensible;

		[ConstraintType(typeof(IParteDelCuerpoHumanoPrioridadesContexto), true)]
		[SerializeField]
		private UnityEngine.Object m_privado;

		private IParteDelCuerpoHumanoPrioridadesContexto erogeno => m_erogeno as IParteDelCuerpoHumanoPrioridadesContexto;

		private IParteDelCuerpoHumanoPrioridadesContexto sensible => m_sensible as IParteDelCuerpoHumanoPrioridadesContexto;

		private IParteDelCuerpoHumanoPrioridadesContexto privado => m_privado as IParteDelCuerpoHumanoPrioridadesContexto;

		public Sexo para { get; set; }

		public static ParteDelCuerpoHumano ObtenerLaDeMenorPrioridad(IReadOnlyList<ParteDelCuerpoHumano> list, IReadOnlyDictionary<int, float> prioridades)
		{
			ParteDelCuerpoHumano parteDelCuerpoHumano = list[0];
			float num = prioridades[(int)parteDelCuerpoHumano];
			int count = list.Count;
			for (int i = 1; i < count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano2 = list[i];
				float num2 = prioridades[(int)parteDelCuerpoHumano2];
				if (num2 < num)
				{
					num = num2;
					parteDelCuerpoHumano = parteDelCuerpoHumano2;
				}
			}
			return parteDelCuerpoHumano;
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMayorPrioridad(IReadOnlyList<ParteDelCuerpoHumano> list, IReadOnlyDictionary<int, float> prioridades)
		{
			ParteDelCuerpoHumano parteDelCuerpoHumano = list[0];
			float num = prioridades[(int)parteDelCuerpoHumano];
			int count = list.Count;
			for (int i = 1; i < count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano2 = list[i];
				float num2 = prioridades[(int)parteDelCuerpoHumano2];
				if (num2 > num)
				{
					num = num2;
					parteDelCuerpoHumano = parteDelCuerpoHumano2;
				}
			}
			return parteDelCuerpoHumano;
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMenorPrioridad(IReadOnlyList<ParteDelCuerpoHumano> list, Func<ParteDelCuerpoHumano, float> prioridadGetter)
		{
			ParteDelCuerpoHumano parteDelCuerpoHumano = list[0];
			float num = prioridadGetter(parteDelCuerpoHumano);
			int count = list.Count;
			for (int i = 1; i < count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano2 = list[i];
				float num2 = prioridadGetter(parteDelCuerpoHumano2);
				if (num2 < num)
				{
					num = num2;
					parteDelCuerpoHumano = parteDelCuerpoHumano2;
				}
			}
			return parteDelCuerpoHumano;
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMayorPrioridad(IReadOnlyList<ParteDelCuerpoHumano> list, Func<ParteDelCuerpoHumano, float> prioridadGetter)
		{
			ParteDelCuerpoHumano parteDelCuerpoHumano = list[0];
			float num = prioridadGetter(parteDelCuerpoHumano);
			int count = list.Count;
			for (int i = 1; i < count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano2 = list[i];
				float num2 = prioridadGetter(parteDelCuerpoHumano2);
				if (num2 > num)
				{
					num = num2;
					parteDelCuerpoHumano = parteDelCuerpoHumano2;
				}
			}
			return parteDelCuerpoHumano;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (erogeno == null)
			{
				throw new ArgumentNullException("erogeno", "erogeno null reference.");
			}
			if (sensible == null)
			{
				throw new ArgumentNullException("sensible", "sensible null reference.");
			}
			if (privado == null)
			{
				throw new ArgumentNullException("privado", "privado null reference.");
			}
			para = this.GetComponentEnRoot<Character>().sexo;
		}

		public void UpdatePrioridades()
		{
			erogeno.UpdatePrioridades();
			sensible.UpdatePrioridades();
			privado.UpdatePrioridades();
		}

		public IParteDelCuerpoHumanoPrioridadesContexto ObtenerContexto(PrioridadDeParteDelCuerpoHumanoContexto contexto)
		{
			return contexto switch
			{
				PrioridadDeParteDelCuerpoHumanoContexto.@fixed => para switch
				{
					Sexo.masculino => ParteDelCuerpoHumanoPrioridadesFixed.instanceMasulina, 
					Sexo.femenino => ParteDelCuerpoHumanoPrioridadesFixed.instanceFemenina, 
					_ => throw new ArgumentOutOfRangeException(para.ToString()), 
				}, 
				PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor => erogeno, 
				PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor => sensible, 
				PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor => privado, 
				_ => throw new ArgumentOutOfRangeException(contexto.ToString()), 
			};
		}

		public ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return ObtenerContexto(contexto).ObtenerLaDeMayorPrioridadVisual(list);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return ObtenerContexto(contexto).ObtenerLaDeMenorPrioridadVisual(list);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return ObtenerContexto(contexto).ObtenerLaDeMayorPrioridadTactil(list);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return ObtenerContexto(contexto).ObtenerLaDeMenorPrioridadTactil(list);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return ObtenerContexto(contexto).ObtenerLaDeMayorPrioridadCoital(list);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list = null)
		{
			return ObtenerContexto(contexto).ObtenerLaDeMenorPrioridadCoital(list);
		}

		public float PrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto contexto, ParteDelCuerpoHumano parte)
		{
			return ObtenerContexto(contexto).PrioridadVisual(parte);
		}

		public float PrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto contexto, ParteDelCuerpoHumano parte)
		{
			return ObtenerContexto(contexto).PrioridadTactil(parte);
		}

		public float PrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto contexto, ParteDelCuerpoHumano parte)
		{
			return ObtenerContexto(contexto).PrioridadCoital(parte);
		}
	}
}
