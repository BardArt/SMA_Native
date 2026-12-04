using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Textos
{
	[Serializable]
	public abstract class SinonimosBase
	{
		[SerializeField]
		protected List<PalabraConSexo> m_items = new List<PalabraConSexo>();

		public Dictionary<string, PalabraConSexo> palabrasDeStrings;

		[NonSerialized]
		private List<PalabraConSexo> palabrasEnRuntime;

		private Dictionary<int, List<EnvolturaDeProbabilidadDePalabra>> envolturasDeMask_AnySex;

		private Dictionary<int, List<EnvolturaDeProbabilidadDePalabra>> envolturasDeMask_Masculine;

		private Dictionary<int, List<EnvolturaDeProbabilidadDePalabra>> envolturasDeMask_Femenine;

		[Obsolete("", true)]
		private bool init;

		private static List<EnvolturaDeProbabilidadDePalabra> Temp_Anteriores = new List<EnvolturaDeProbabilidadDePalabra>();

		private static List<PalabraConSexo> Temp_palabrasValidas = new List<PalabraConSexo>();

		public void Init()
		{
			palabrasDeStrings = new Dictionary<string, PalabraConSexo>(StringComparer.InvariantCultureIgnoreCase);
			if (palabrasEnRuntime == null)
			{
				palabrasEnRuntime = new List<PalabraConSexo>();
			}
			palabrasEnRuntime.AddRange(m_items);
			for (int num = palabrasEnRuntime.Count - 1; num >= 0; num--)
			{
				PalabraConSexo palabraConSexo = palabrasEnRuntime[num];
				if (palabrasDeStrings.ContainsKey(palabraConSexo.text))
				{
					palabrasEnRuntime.RemoveAt(num);
				}
				else
				{
					palabrasDeStrings.Add(palabraConSexo.text, palabraConSexo);
				}
			}
			AddEnvolturas();
		}

		private void AddEnvolturas()
		{
			envolturasDeMask_AnySex = new Dictionary<int, List<EnvolturaDeProbabilidadDePalabra>>();
			envolturasDeMask_Masculine = new Dictionary<int, List<EnvolturaDeProbabilidadDePalabra>>();
			envolturasDeMask_Femenine = new Dictionary<int, List<EnvolturaDeProbabilidadDePalabra>>();
			int num = typeof(RestriccionDeEdad).AllEnumFlagsValue() + 1;
			for (int i = 1; i < num; i++)
			{
				AddEnvoltura(envolturasDeMask_AnySex, palabrasEnRuntime, i, Sexo.noDefinido);
				AddEnvoltura(envolturasDeMask_Masculine, palabrasEnRuntime, i, Sexo.masculino);
				AddEnvoltura(envolturasDeMask_Femenine, palabrasEnRuntime, i, Sexo.femenino);
			}
		}

		private static void AddEnvoltura(Dictionary<int, List<EnvolturaDeProbabilidadDePalabra>> envolturasDeMask, List<PalabraConSexo> palabrasEnRuntime, int maskRestriccion, Sexo sexRestriction)
		{
			List<EnvolturaDeProbabilidadDePalabra> list = new List<EnvolturaDeProbabilidadDePalabra>();
			AddEnvoltura(palabrasEnRuntime, maskRestriccion, sexRestriction, list);
			envolturasDeMask.Add(maskRestriccion, list);
		}

		private static void AddEnvoltura(List<PalabraConSexo> palabrasEnRuntime, int maskRestriccion, Sexo sexRestriction, List<EnvolturaDeProbabilidadDePalabra> resultado)
		{
			try
			{
				float num = 0f;
				for (int i = 0; i < palabrasEnRuntime.Count; i++)
				{
					PalabraConSexo palabraConSexo = palabrasEnRuntime[i];
					int restriccion = (int)palabraConSexo.restriccion;
					if (((sexRestriction == Sexo.noDefinido || palabraConSexo.sexo == Sexo.noDefinido || sexRestriction == palabraConSexo.sexo) && maskRestriccion.IsAnyFlagSet(restriccion)) || restriccion == 0)
					{
						palabraConSexo.FixChance();
						num += palabraConSexo.chance;
						Temp_palabrasValidas.Add(palabraConSexo);
					}
				}
				for (int j = 0; j < Temp_palabrasValidas.Count; j++)
				{
					EnvolturaDeProbabilidadDePalabra envolturaDeProbabilidadDePalabra = new EnvolturaDeProbabilidadDePalabra(Temp_palabrasValidas[j]);
					envolturaDeProbabilidadDePalabra.Init(num, j, Temp_Anteriores);
					Temp_Anteriores.Add(envolturaDeProbabilidadDePalabra);
					resultado.Add(envolturaDeProbabilidadDePalabra);
				}
			}
			finally
			{
				Temp_Anteriores.Clear();
				Temp_palabrasValidas.Clear();
			}
		}

		public string Mutar(string str, bool primeraEsMayuscula, RestriccionDeEdad maskDeRestriccion, Sexo sexRestriction)
		{
			if (maskDeRestriccion == RestriccionDeEdad.None)
			{
				maskDeRestriccion = (RestriccionDeEdad)typeof(RestriccionDeEdad).AllEnumFlagsValue();
			}
			List<EnvolturaDeProbabilidadDePalabra> list = sexRestriction switch
			{
				Sexo.noDefinido => envolturasDeMask_AnySex[(int)maskDeRestriccion], 
				Sexo.masculino => envolturasDeMask_Masculine[(int)maskDeRestriccion], 
				Sexo.femenino => envolturasDeMask_Femenine[(int)maskDeRestriccion], 
				_ => throw new ArgumentOutOfRangeException(sexRestriction.ToString()), 
			};
			if (list.Count == 0)
			{
				return str;
			}
			Palabra palabra = InRange(UnityEngine.Random.value, inferiorInclusive: true, superiorInclusive: true, list);
			if (palabra == null)
			{
				palabra = palabrasEnRuntime[UnityEngine.Random.Range(0, palabrasEnRuntime.Count)];
			}
			if (primeraEsMayuscula)
			{
				return palabra.textPrimeraMayus;
			}
			return palabra.text;
		}

		public string Mutar(string str, bool primeraEsMayuscula, Sexo sexRestriction)
		{
			return Mutar(str, primeraEsMayuscula, RestriccionDeEdad.None, sexRestriction);
		}

		public string Mutar(string str, Sexo sexRestriction)
		{
			return Mutar(str, primeraEsMayuscula: false, sexRestriction);
		}

		private static Palabra InRange(float range, bool inferiorInclusive, bool superiorInclusive, IList<EnvolturaDeProbabilidadDePalabra> envolturas)
		{
			for (int i = 0; i < envolturas.Count; i++)
			{
				EnvolturaDeProbabilidadDePalabra envolturaDeProbabilidadDePalabra = envolturas[i];
				bool num = (inferiorInclusive && range >= envolturaDeProbabilidadDePalabra.chanceRangeInferior) || (!inferiorInclusive && range > envolturaDeProbabilidadDePalabra.chanceRangeInferior);
				bool flag = (superiorInclusive && range <= envolturaDeProbabilidadDePalabra.chanceRangeSuperior) || (!superiorInclusive && range < envolturaDeProbabilidadDePalabra.chanceRangeSuperior);
				if (num && flag)
				{
					return envolturaDeProbabilidadDePalabra.palabra;
				}
			}
			return null;
		}

		public void Add(SinonimosBase otros)
		{
			if (palabrasEnRuntime == null)
			{
				palabrasEnRuntime = new List<PalabraConSexo>();
			}
			foreach (PalabraConSexo item in otros.m_items)
			{
				palabrasEnRuntime.Add(item.Copy<PalabraConSexo>());
			}
		}
	}
}
