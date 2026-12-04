using Assets.TValle.BeachGirl.Runtime.Characteres;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Props
{
	public class DummyGrabbableProp : CustomMonobehaviour, IGrabableProp
	{
		public GrabbablePropEstado estado => GrabbablePropEstado.Grabbed;

		public Transform physcisRoot => base.transform;

		public Transform skeletonRoot => base.transform;

		public float worldLength => 1f;

		public GameObject notGrabedPhysics => base.gameObject;

		public void Drop()
		{
		}
	}
}
