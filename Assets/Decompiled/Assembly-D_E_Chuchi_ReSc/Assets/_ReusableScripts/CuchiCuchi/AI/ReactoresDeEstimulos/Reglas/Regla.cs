using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas.Items;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas
{
	[Serializable]
	public class Regla : ICheckeadorDeCalculo, IEditorCheckeadorDeCalculo
	{
		public enum Tipo
		{
			and,
			or
		}

		public bool invertida;

		public Tipo tipo;

		[SerializeReference]
		public List<ReglaItem> items = new List<ReglaItem>();

		public int lastResult;

		public bool Check(ICalculoDeEstimulo calculo)
		{
			bool flag = Check(invertida, tipo, items, calculo);
			lastResult = (flag ? 1 : (-1));
			return flag;
		}

		public static bool Check(bool invertida, Tipo tipo, IReadOnlyList<ICheckeadorDeCalculo> items, ICalculoDeEstimulo calculo)
		{
			bool flag;
			if (items != null && items.Count > 0)
			{
				if (items.Count == 1)
				{
					flag = items[0]?.Check(calculo) ?? true;
				}
				else
				{
					switch (tipo)
					{
					case Tipo.and:
					{
						flag = true;
						for (int j = 0; j < items.Count; j++)
						{
							if (!(items[j]?.Check(calculo) ?? true))
							{
								flag = false;
								break;
							}
						}
						break;
					}
					case Tipo.or:
					{
						flag = false;
						for (int i = 0; i < items.Count; i++)
						{
							if (items[i]?.Check(calculo) ?? false)
							{
								flag = true;
								break;
							}
						}
						break;
					}
					default:
						throw new ArgumentOutOfRangeException(tipo.ToString());
					}
				}
			}
			else
			{
				flag = true;
			}
			if (invertida)
			{
				return !flag;
			}
			return flag;
		}

		void IEditorCheckeadorDeCalculo.BeforeChecking()
		{
			lastResult = 0;
		}
	}
}
