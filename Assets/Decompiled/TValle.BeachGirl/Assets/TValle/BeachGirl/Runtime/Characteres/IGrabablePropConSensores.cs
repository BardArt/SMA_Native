using System.Collections.Generic;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Characteres
{
	public interface IGrabablePropConSensores : IGrabableProp
	{
		bool propEstaActivo { get; }

		bool linkedSensors { get; }

		IReadOnlyList<(Transform sensorTransform, float sensorWorldRadius)> sensorsData { get; }

		void UpdateSensorsData();
	}
}
