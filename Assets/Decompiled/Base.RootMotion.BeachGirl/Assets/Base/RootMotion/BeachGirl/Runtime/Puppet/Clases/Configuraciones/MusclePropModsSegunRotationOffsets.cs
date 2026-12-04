using System;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Puppet.Clases.Configuraciones
{
	[Serializable]
	public struct MusclePropModsSegunRotationOffsets : IConfiguracionParaTarget<MusclePropModsSegunRotationOffsets>
	{
		public bool activated;

		[Range(0f, 180f)]
		public float angleToMaxModChange;

		[Range(1f, 10f)]
		public float maxSpringMod;

		[Range(1f, 10f)]
		public float maxDamperMod;

		public float angleInPower;

		public static MusclePropModsSegunRotationOffsets defaultActivado => new MusclePropModsSegunRotationOffsets
		{
			activated = true,
			maxSpringMod = 2f,
			maxDamperMod = 6f,
			angleToMaxModChange = 25f,
			angleInPower = 2f
		};

		public static MusclePropModsSegunRotationOffsets defaultDesactivado => new MusclePropModsSegunRotationOffsets
		{
			activated = false,
			maxSpringMod = 2f,
			maxDamperMod = 6f,
			angleToMaxModChange = 25f,
			angleInPower = 2f
		};

		public static MusclePropModsSegunRotationOffsets softActivado => new MusclePropModsSegunRotationOffsets
		{
			activated = true,
			maxSpringMod = 2f,
			maxDamperMod = 6f,
			angleToMaxModChange = 25f,
			angleInPower = 3f
		};

		public static MusclePropModsSegunRotationOffsets softDesactivado => new MusclePropModsSegunRotationOffsets
		{
			activated = false,
			maxSpringMod = 2f,
			maxDamperMod = 6f,
			angleToMaxModChange = 25f,
			angleInPower = 3f
		};

		public void Aplicar(ref MusclePropModsSegunRotationOffsets target)
		{
			target.activated = activated;
			target.maxSpringMod = maxSpringMod;
			target.maxDamperMod = maxDamperMod;
			target.angleToMaxModChange = angleToMaxModChange;
			target.angleInPower = angleInPower;
		}

		public bool Validar()
		{
			if (maxSpringMod < 0f || maxDamperMod < 0f)
			{
				return false;
			}
			if (angleInPower < 0f)
			{
				return false;
			}
			if (angleToMaxModChange < 0f)
			{
				return false;
			}
			return true;
		}
	}
}
