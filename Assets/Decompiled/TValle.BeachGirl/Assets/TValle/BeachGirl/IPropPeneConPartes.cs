using UnityEngine;

namespace Assets.TValle.BeachGirl
{
	public interface IPropPeneConPartes : IPeneConPartes, IPene, IPertenecibleDeCharacter, IComponentStartable, IPeneSimple
	{
		bool propEstaActivo { get; }

		Transform baseDeProp { get; }

		float worldRadiusDeBaseDeProp { get; }
	}
}
