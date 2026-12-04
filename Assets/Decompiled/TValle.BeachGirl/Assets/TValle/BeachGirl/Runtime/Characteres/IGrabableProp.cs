using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Characteres
{
	public interface IGrabableProp
	{
		GrabbablePropEstado estado { get; }

		Transform physcisRoot { get; }

		Transform skeletonRoot { get; }

		GameObject notGrabedPhysics { get; }

		float worldLength { get; }

		void Drop();
	}
}
