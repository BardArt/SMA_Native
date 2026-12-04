using System.Collections.Generic;
using Assets.Base.Joints;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Sexual
{
	public interface IFemaleHole : IHole, IPenetrable, IComponentStartable, IPhysicsHole
	{
		Character characterOwner { get; }

		IFemaleChar femaleChar { get; }

		void ObtenerHolesCollidersDelCharExcluyendo(List<Collider> result, IHole hole);
	}
}
