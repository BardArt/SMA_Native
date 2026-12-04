using System;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Puppet.Clases.Configuraciones
{
	[Serializable]
	public struct MusclePinChangeSegunDistanceOffsets : IConfiguracionParaTarget<MusclePinChangeSegunDistanceOffsets>
	{
		public bool activated;

		[Range(0f, 0.75f)]
		public float distanceToMaxPinChange;

		[Range(0f, 1f)]
		public float maxPin;

		public float distanceInPower;

		public static MusclePinChangeSegunDistanceOffsets defaultActivado => new MusclePinChangeSegunDistanceOffsets
		{
			activated = true,
			maxPin = 1f,
			distanceToMaxPinChange = 0.35f,
			distanceInPower = 2f
		};

		public static MusclePinChangeSegunDistanceOffsets defaultDesactivado => new MusclePinChangeSegunDistanceOffsets
		{
			activated = false,
			maxPin = 1f,
			distanceToMaxPinChange = 0.35f,
			distanceInPower = 2f
		};

		public static MusclePinChangeSegunDistanceOffsets softActivado => new MusclePinChangeSegunDistanceOffsets
		{
			activated = true,
			maxPin = 1f,
			distanceToMaxPinChange = 0.35f,
			distanceInPower = 3f
		};

		public static MusclePinChangeSegunDistanceOffsets softDesactivado => new MusclePinChangeSegunDistanceOffsets
		{
			activated = false,
			maxPin = 1f,
			distanceToMaxPinChange = 0.35f,
			distanceInPower = 3f
		};

		public void Aplicar(ref MusclePinChangeSegunDistanceOffsets target)
		{
			target.activated = activated;
			target.maxPin = maxPin;
			target.distanceToMaxPinChange = distanceToMaxPinChange;
			target.distanceInPower = distanceInPower;
		}

		public bool Validar()
		{
			if (maxPin < 0f || maxPin > 1f)
			{
				return false;
			}
			if (distanceInPower < 0f)
			{
				return false;
			}
			if (distanceToMaxPinChange < 0f)
			{
				return false;
			}
			return true;
		}
	}
}
