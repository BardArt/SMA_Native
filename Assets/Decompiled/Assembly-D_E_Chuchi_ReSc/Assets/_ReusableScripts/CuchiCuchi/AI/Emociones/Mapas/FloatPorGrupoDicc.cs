using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas
{
	[CreateAssetMenu(fileName = "FloatPorGrupoDicc", menuName = "Objetos/Emociones/FloatPorGrupoDicc")]
	public class FloatPorGrupoDicc : ValorPorGrupoDicc<FloatPorGrupoDicc.Item, float>
	{
		[Serializable]
		public class Item : GrupoValorPar<float>
		{
		}

		public float ObtenerMenorValor(float defaultValue)
		{
			Item item = ObtenerMenor();
			if (item == null)
			{
				return defaultValue;
			}
			if (item.valor <= 0f)
			{
				Debug.LogWarning(GetType().Name + " con nombre: " + base.name + " grupo: " + item.grupo.ToString() + " tiene valor zero o negativo: " + item.valor, this);
			}
			return item.valor;
		}

		public float ObtenerMayorValor(float defaultValue)
		{
			Item item = ObtenerMayor();
			if (item == null)
			{
				return defaultValue;
			}
			if (item.valor <= 0f)
			{
				Debug.LogWarning(GetType().Name + " con nombre: " + base.name + " grupo: " + item.grupo.ToString() + " tiene valor zero o negativo: " + item.valor, this);
			}
			return item.valor;
		}

		public Item ObtenerMenor()
		{
			int count = GetCount();
			Item item = null;
			for (int i = 0; i < count; i++)
			{
				Item item2 = base[i];
				if (item == null || item2.valor < item.valor)
				{
					item = item2;
				}
			}
			return item;
		}

		public Item ObtenerMayor()
		{
			int count = GetCount();
			Item item = null;
			for (int i = 0; i < count; i++)
			{
				Item item2 = base[i];
				if (item == null || item2.valor > item.valor)
				{
					item = item2;
				}
			}
			return item;
		}
	}
}
