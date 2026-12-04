using System.Collections.Generic;
using UnityEngine;

namespace Assets.TValle.BeachGirl
{
	public interface IFemaleChar : ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable
	{
		new ICharacter self { get; }

		IFemaleSkins skins { get; }

		IHole vagHole { get; }

		IHole anusHole { get; }

		IHole bocaHole { get; }

		IReadOnlyList<Collider> vagColliders { get; }

		IReadOnlyList<Collider> anusColliders { get; }

		IReadOnlyList<Collider> bocaColliders { get; }

		void IgnoreCollisions(IList<Collider> others, bool ignore = true);

		void IgnoreCollisionsAgaintsVagLabia(IList<Collider> others, bool ignore = true);

		void IgnoreCollisionsAgaintsGlutenAperture(IList<Collider> others, bool ignore = true);

		void IgnoreCollisionsAgaintsVag(IList<Collider> others, bool ignore = true);

		void IgnoreCollisionsAgaintsAnus(IList<Collider> others, bool ignore = true);

		void IgnoreCollisionsAgaintsLabios(IReadOnlyList<Collider> others, bool ignore = true);

		void IgnoreCollisionsAgaintsBoca(IList<Collider> others, bool ignore = true);
	}
}
