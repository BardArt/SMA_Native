using System.Collections.Generic;
using UnityEngine;

namespace Assets.TValle.BeachGirl
{
	public interface IPeneSimple : IPertenecibleDeCharacter, IComponentStartable
	{
		Transform root { get; }

		bool isPenetrating { get; }

		float worldScale { get; }

		float worldMaxWidth { get; }

		void GetColliders(List<Collider> todosResult);

		IPenetrable TryGetPenetratingObject();
	}
}
