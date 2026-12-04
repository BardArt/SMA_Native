using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas
{
	[CreateAssetMenu(fileName = "PartesEstimulantePorGrupo", menuName = "Objetos/Emociones/PartesEstimulantePorGrupo")]
	public class PartesEstimulantePorGrupo : ValorPorGrupoDicc<PartesEstimulantePorGrupo.Item, PartesEstimulantePorGrupo.Partes>
	{
		[Serializable]
		public class Item : GrupoValorPar<Partes>
		{
		}

		[Serializable]
		public class Partes
		{
			[CoolArrayItem]
			public List<ParteQuePuedeEstimular> partes = new List<ParteQuePuedeEstimular>();

			public HashSet<int> partesSet;
		}

		[NonSerialized]
		private DiccionaryEnum<ParteQuePuedeEstimular, GrupoQueCompartenValores> m_grupoDeParteHumana;

		public GrupoQueCompartenValores GetGrupoDeParte(ParteQuePuedeEstimular parte)
		{
			if (parte == ParteQuePuedeEstimular.None)
			{
				return GrupoQueCompartenValores.f;
			}
			if (m_grupoDeParteHumana != null && Application.isPlaying && m_grupoDeParteHumana.TryGetValue(parte, out var value))
			{
				return value;
			}
			int count = GetCount();
			for (int i = 0; i < count; i++)
			{
				Item item = base[i];
				if (Application.isPlaying)
				{
					if (item.valor.partesSet.Contains((int)parte))
					{
						return item.grupo;
					}
				}
				else if (item.valor.partes.Contains(parte))
				{
					return item.grupo;
				}
			}
			return GrupoQueCompartenValores.f;
		}

		public void SetGrupoDeParte(ParteQuePuedeEstimular parte, GrupoQueCompartenValores grupoEnum)
		{
			if (!Application.isPlaying)
			{
				throw new NotSupportedException();
			}
			int count = GetCount();
			for (int i = 0; i < count; i++)
			{
				Item item = base[i];
				if (item.valor.partesSet.Contains((int)parte))
				{
					item.valor.partesSet.Remove((int)parte);
					item.valor.partes.Remove(parte);
				}
			}
			Item item2 = base[grupoEnum];
			item2.valor.partes.Add(parte);
			item2.valor.partesSet.Add((int)parte);
			if (m_grupoDeParteHumana != null)
			{
				if (m_grupoDeParteHumana.ContainsKey(parte))
				{
					m_grupoDeParteHumana[parte] = grupoEnum;
				}
				else
				{
					m_grupoDeParteHumana.Add(parte, grupoEnum);
				}
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				text = "Rectificar y Añadir no presentes a F."
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			List<Item> list = ObtenerGrupos().ToList();
			list.ForEach(RemoverRepetidoHandler);
			list.Colisionar(RemoverRepetidoHandler2);
			foreach (ParteQuePuedeEstimular item in typeof(ParteQuePuedeEstimular).GetEnumValoresObject())
			{
				bool flag = false;
				using (IEnumerator<KeyValuePair<int, Item>> enumerator2 = GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.Value.valor.partes.Contains(item))
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					base.f.valor.partes.Add(item);
				}
			}
		}

		private void RemoverRepetidoHandler(Item aa)
		{
			aa.valor.partes = aa.valor.partes.Distinct().ToList();
		}

		private void RemoverRepetidoHandler2(Item aa, Item bb)
		{
			bb.valor.partes.RemoveAll((ParteQuePuedeEstimular p) => aa.valor.partes.Contains(p));
		}

		protected override void OnDiccIniciado()
		{
			base.OnDiccIniciado();
			if (!Application.isPlaying)
			{
				return;
			}
			m_grupoDeParteHumana = new DiccionaryEnum<ParteQuePuedeEstimular, GrupoQueCompartenValores>((ParteQuePuedeEstimular p) => (int)p);
			using IEnumerator<KeyValuePair<int, Item>> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				Item value = enumerator.Current.Value;
				Partes valor = value.valor;
				if (valor.partesSet == null)
				{
					valor.partesSet = new HashSet<int>();
				}
				else
				{
					valor.partesSet.Clear();
				}
				for (int num = 0; num < valor.partes.Count; num++)
				{
					m_grupoDeParteHumana.Add(valor.partes[num], value.grupo);
					valor.partesSet.Add((int)valor.partes[num]);
				}
			}
		}
	}
}
