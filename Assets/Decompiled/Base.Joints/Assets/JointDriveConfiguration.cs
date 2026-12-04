using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public class JointDriveConfiguration : ICloneable
	{
		[Tooltip("cuando porcentaje de masa va a afectar el valor final")]
		[Range(0f, 1f)]
		public float massMod = 1f;

		[Tooltip("cuando porcentaje de masa va a afectar el valor final")]
		public float addedMassMod = 1f;

		public float spring;

		public float damper;

		public float maximumForce = 3.402823E+38f;

		public float addingSpringToDamperPercent;

		private const float SPRING_MAX_SAFE = 50000000f;

		private const float DAMPER_MAX_SAFE = 1000000f;

		public JointDriveConfiguration()
		{
		}

		public JointDriveConfiguration(float spring, float damper)
		{
			this.spring = spring;
			this.damper = damper;
		}

		public JointDriveConfiguration(float spring)
		{
			this.spring = spring;
		}

		public JointDrive ObtenerDrive(float mass, float addedMass)
		{
			if (spring >= 50000000f)
			{
				spring = 50000000f;
			}
			if (damper >= 1000000f)
			{
				damper = 1000000f;
			}
			float num = mass * spring;
			float num2 = mass * damper;
			if (num >= 50000000f)
			{
				num = 50000000f;
			}
			if (num2 >= 1000000f)
			{
				num2 = 1000000f;
			}
			mass += addedMass * addedMassMod;
			JointDrive result = default(JointDrive);
			result.positionSpring = Mathf.Lerp(spring, num, massMod);
			result.positionDamper = Mathf.Lerp(damper, num2, massMod) + result.positionSpring * (addingSpringToDamperPercent / 100f);
			result.maximumForce = 3.402823E+38f;
			return result;
		}

		public JointDrive ObtenerDrive(float mass, float mod, float addedMass)
		{
			if (spring >= 50000000f)
			{
				spring = 50000000f;
			}
			if (damper >= 1000000f)
			{
				damper = 1000000f;
			}
			float num = mass * spring;
			float num2 = mass * damper;
			if (num >= 50000000f)
			{
				num = 50000000f;
			}
			if (num2 >= 1000000f)
			{
				num2 = 1000000f;
			}
			mass += addedMass * addedMassMod;
			JointDrive result = default(JointDrive);
			result.positionSpring = Mathf.Lerp(spring, num, massMod) * mod;
			result.positionDamper = (Mathf.Lerp(damper, num2, massMod) + result.positionSpring * (addingSpringToDamperPercent / 100f)) * mod;
			result.maximumForce = 3.402823E+38f;
			return result;
		}

		public JointDrive ObtenerDrive(float mass, float modSpring, float modDamper, float addedMass)
		{
			if (spring >= 50000000f)
			{
				spring = 50000000f;
			}
			if (damper >= 1000000f)
			{
				damper = 1000000f;
			}
			float num = mass * spring;
			float num2 = mass * damper;
			if (num >= 50000000f)
			{
				num = 50000000f;
			}
			if (num2 >= 1000000f)
			{
				num2 = 1000000f;
			}
			mass += addedMass * addedMassMod;
			JointDrive result = default(JointDrive);
			result.positionSpring = Mathf.Lerp(spring, num, massMod) * modSpring;
			result.positionDamper = (Mathf.Lerp(damper, num2, massMod) + result.positionSpring * (addingSpringToDamperPercent / 100f)) * modDamper;
			result.maximumForce = 3.402823E+38f;
			return result;
		}

		public void CopyFrom(JointDriveConfiguration other)
		{
			massMod = other.massMod;
			addedMassMod = other.addedMassMod;
			spring = other.spring;
			damper = other.damper;
			maximumForce = other.maximumForce;
			addingSpringToDamperPercent = other.addingSpringToDamperPercent;
		}

		public void Modificar(float mod)
		{
			spring *= mod;
			damper *= mod;
		}

		public JointDriveConfiguration ModificarClone(float mod)
		{
			JointDriveConfiguration obj = (JointDriveConfiguration)MemberwiseClone();
			obj.spring *= mod;
			obj.damper *= mod;
			return obj;
		}

		public object Clone()
		{
			return CopiaClonada();
		}

		public JointDriveConfiguration CopiaClonada()
		{
			return (JointDriveConfiguration)MemberwiseClone();
		}
	}
}
