using UnityEngine;

namespace TValleCustomClases
{
	public static class CollisionExt
	{
		public const float CollisionDamageModificador = 0.0025919955f;

		public static void DrawCollision(this Collision col)
		{
			for (int i = 0; i < col.contactCount; i++)
			{
				ContactPoint contact = col.GetContact(i);
				Debug.DrawRay(contact.point, contact.normal * 3f, Color.blue, 10f, depthTest: false);
				Debug.DrawRay(contact.point, col.relativeVelocity.normalized * 3f, Color.red, 10f, depthTest: false);
			}
		}

		private static float correctAngle(float angle, float limit = 90f)
		{
			if (angle < 0f)
			{
				angle *= -1f;
			}
			float num = limit + limit;
			if (angle >= num)
			{
				return 0f;
			}
			if (angle > limit)
			{
				return num - angle;
			}
			return angle;
		}

		private static float KineticEnergy(float mass, float SqeVelocity)
		{
			return 0.5f * mass * SqeVelocity;
		}

		private static double KineticEnergyDoublePrecision(float mass, float SqeVelocity)
		{
			return 0.5 * (double)mass * (double)SqeVelocity;
		}

		private static double getOtherEnergyOnCollision(Collision col, Vector3 myVelocityOnCollision)
		{
			if (col.rigidbody == null)
			{
				return 0.0;
			}
			Vector3 vector = col.relativeVelocity + myVelocityOnCollision;
			return KineticEnergyDoublePrecision(col.rigidbody.mass, vector.sqrMagnitude);
		}

		private static double getOtherEnergyAfterCollision(Collision col)
		{
			if (col.rigidbody == null)
			{
				return 0.0;
			}
			return KineticEnergyDoublePrecision(col.rigidbody.mass, col.rigidbody.linearVelocity.sqrMagnitude);
		}

		public static bool AreContatctsBug(this Collision col)
		{
			return col.contactCount == 0;
		}

		public static bool AreContactsBug(this Collision col, out Vector3 firstPoint)
		{
			bool num = col.AreContatctsBug();
			if (num)
			{
				firstPoint = default(Vector3);
				return num;
			}
			firstPoint = col.GetContact(0).point;
			return num;
		}

		public static void CollisionEnergyStats(this Collision col, Rigidbody myRigidbody, Vector3 myVelocityOnCollision, out double TotalEnergyOnCollision, out double TotalEnergyLostAfterCollision, out double DamageMod, bool isDebugging = false)
		{
			double num = KineticEnergyDoublePrecision(myRigidbody.mass, myVelocityOnCollision.sqrMagnitude);
			double otherEnergyOnCollision = getOtherEnergyOnCollision(col, myVelocityOnCollision);
			double num2 = KineticEnergyDoublePrecision(myRigidbody.mass, myRigidbody.linearVelocity.sqrMagnitude);
			double otherEnergyAfterCollision = getOtherEnergyAfterCollision(col);
			TotalEnergyOnCollision = num + otherEnergyOnCollision;
			double num3 = num2 + otherEnergyAfterCollision;
			TotalEnergyLostAfterCollision = TotalEnergyOnCollision - num3;
			if (TotalEnergyLostAfterCollision < 0.0)
			{
				TotalEnergyLostAfterCollision = 0.0;
			}
			DamageMod = TotalEnergyLostAfterCollision / TotalEnergyOnCollision;
			if (isDebugging)
			{
				Debug.Log(" total energy on collision " + TotalEnergyOnCollision + " total energy after collision " + num3 + " energy lost " + TotalEnergyLostAfterCollision + " mod " + DamageMod);
			}
		}

		public static float EnergyChangeAfterCollision(this Collision col, Rigidbody myRigidbody, Vector3 myVelocityOnCollision)
		{
			float num = KineticEnergy(myRigidbody.mass, myVelocityOnCollision.sqrMagnitude);
			float num2 = KineticEnergy(myRigidbody.mass, myRigidbody.linearVelocity.sqrMagnitude);
			float num3 = num - num2;
			if (num3 < 0f)
			{
				num3 = Mathf.Abs(num3);
			}
			return num3;
		}

		public static float GetCollisionAngleFast(this Collision col)
		{
			if (col.AreContatctsBug())
			{
				return 0f;
			}
			return correctAngle(Vector3.Angle(col.GetContact(0).normal, col.relativeVelocity));
		}

		public static float GetCollisionAngle(this Collision col)
		{
			if (col.AreContatctsBug())
			{
				return 0f;
			}
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < col.contactCount; i++)
			{
				zero += col.GetContact(i).normal;
			}
			zero /= (float)col.contactCount;
			return correctAngle(Vector3.Angle(zero, col.relativeVelocity));
		}

		public static float GetCollisionBounceFast(this Collision col)
		{
			if (col.AreContatctsBug())
			{
				return 0f;
			}
			ContactPoint contact = col.GetContact(0);
			PhysicsMaterial sharedMaterial = contact.thisCollider.sharedMaterial;
			PhysicsMaterial sharedMaterial2 = contact.otherCollider.sharedMaterial;
			if (sharedMaterial == null)
			{
				return 0f;
			}
			float bounciness = sharedMaterial.bounciness;
			float num = ((!(sharedMaterial2 == null)) ? sharedMaterial2.bounciness : 0f);
			float num2 = 0f;
			switch (sharedMaterial.bounceCombine)
			{
			case PhysicsMaterialCombine.Average:
				num2 += (bounciness + num) / 2f;
				break;
			case PhysicsMaterialCombine.Maximum:
				num2 += Mathf.Max(bounciness, num);
				break;
			case PhysicsMaterialCombine.Minimum:
				num2 += Mathf.Min(bounciness, num);
				break;
			case PhysicsMaterialCombine.Multiply:
				num2 += bounciness * num;
				break;
			}
			return Mathf.Clamp(num2, 0f, 1f);
		}

		public static float GetCollisionBounce(this Collision col)
		{
			if (col.AreContatctsBug())
			{
				return 0f;
			}
			float num = 0f;
			for (int i = 0; i < col.contactCount; i++)
			{
				ContactPoint contact = col.GetContact(i);
				PhysicsMaterial sharedMaterial = contact.thisCollider.sharedMaterial;
				PhysicsMaterial sharedMaterial2 = contact.otherCollider.sharedMaterial;
				if (!(sharedMaterial == null) && !(sharedMaterial2 == null))
				{
					switch (sharedMaterial.bounceCombine)
					{
					case PhysicsMaterialCombine.Average:
						num += (sharedMaterial.bounciness + sharedMaterial2.bounciness) / 2f;
						break;
					case PhysicsMaterialCombine.Maximum:
						num += Mathf.Max(sharedMaterial.bounciness, sharedMaterial2.bounciness);
						break;
					case PhysicsMaterialCombine.Minimum:
						num += Mathf.Min(sharedMaterial.bounciness, sharedMaterial2.bounciness);
						break;
					case PhysicsMaterialCombine.Multiply:
						num += sharedMaterial.bounciness * sharedMaterial2.bounciness;
						break;
					}
				}
			}
			float num2 = num / (float)col.contactCount;
			if (float.IsNaN(num2))
			{
				Debug.LogWarning("damage is NaN");
			}
			return num2;
		}

		public static double GetPhysicsDamage(this Collision collision, Rigidbody myRigidbody, Vector3 myVelocityOnCollision, bool isDebugging = false)
		{
			collision.CollisionEnergyStats(myRigidbody, myVelocityOnCollision, out var TotalEnergyOnCollision, out var _, out var DamageMod, isDebugging);
			return TotalEnergyOnCollision * DamageMod * 0.002591995522379875;
		}
	}
}
