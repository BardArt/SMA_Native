using UnityEngine;

namespace com.ootii.Actors.Combat
{
	public struct CombatTarget
	{
		public static CombatTarget EMPTY;

		public Vector3 SeekOrigin;

		public ICombatant Combatant;

		public Collider Collider;

		public Vector3 ClosestPoint;

		public float Distance;

		public Vector3 Direction;

		public float HorizontalAngle;

		public float VerticalAngle;

		public override bool Equals(object rOther)
		{
			return base.Equals(rOther);
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public static bool operator ==(CombatTarget c1, CombatTarget c2)
		{
			return c1.Equals(c2);
		}

		public static bool operator !=(CombatTarget c1, CombatTarget c2)
		{
			return !c1.Equals(c2);
		}
	}
}
