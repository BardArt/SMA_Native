using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime;

namespace Assets._ReusableScripts.Genetica
{
	public interface ISujeto
	{
		string name { get; }

		IReadOnlyList<IConjuntoDeGenes> conjuntos { get; }

		IReadOnlyDictionary<string, IConjuntoDeGenes> conjuntoPorNombre { get; }

		[Obsolete("reemplazado por conjuntos", true)]
		float fitnes { get; set; }

		void FixSymetria(float mod = 1f);

		void Randomizar(ISujeto source, int nivelDeSource, TipoDeRandomizadoParaSujeto tipo);

		void Decodificar(IDictionary<object, GeneItem> cadenaResultado);

		IReadOnlyDictionary<string, IReadOnlyDictionary<int, GeneItem>> Decodificar1();

		IReadOnlyDictionary<object, GeneItem> Decodificar2();

		void Codificar(IReadOnlyDictionary<object, GeneItem> cadena);

		void Destruir();

		[Obsolete("reemplazado por conjuntos", true)]
		void ResetFitnes();
	}
}
