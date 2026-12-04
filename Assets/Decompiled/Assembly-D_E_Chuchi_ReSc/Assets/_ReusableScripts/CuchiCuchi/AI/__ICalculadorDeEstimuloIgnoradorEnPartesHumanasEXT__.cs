using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public static class __ICalculadorDeEstimuloIgnoradorEnPartesHumanasEXT__
	{
		public static void IgnorarPartesHumanas(this ICalculadorDeEstimuloIgnoradorEnPartesHumanas ignorador, IList<ParteDelCuerpoHumano> partes, bool ignorar)
		{
			for (int i = 0; i < partes.Count; i++)
			{
				ignorador.IgnorarParteHumana(partes[i], ignorar);
			}
		}
	}
}
