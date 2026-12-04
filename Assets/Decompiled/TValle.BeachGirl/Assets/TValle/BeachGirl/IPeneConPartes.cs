using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi;

namespace Assets.TValle.BeachGirl
{
	public interface IPeneConPartes : IPene, IPertenecibleDeCharacter, IComponentStartable, IPeneSimple
	{
		[Obsolete("Las partes tienen anchos diferentes", true)]
		float worldPartLength { get; }

		float worldTipPartLength { get; }

		float worldTipPartWidth { get; }

		IEnumerable<PenisPart> enumerator { get; }

		IReadOnlyList<PenisPart> partesEnOrden { get; }

		PenisPart puntaParte { get; }

		event IPenePenetratingHandler entered;

		event IPenePenetratingHandler stayed;

		event IPenePenetratingHandler exited;
	}
}
