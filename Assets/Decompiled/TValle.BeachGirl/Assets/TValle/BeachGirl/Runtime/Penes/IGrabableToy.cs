using Assets.TValle.BeachGirl.Runtime.Characteres;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Penes
{
	public interface IGrabableToy : IGrabableProp
	{
		Transform sensorBase { get; }

		float sensorBaseWorldRadius { get; }
	}
}
