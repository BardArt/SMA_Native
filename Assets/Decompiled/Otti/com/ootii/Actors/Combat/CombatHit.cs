using UnityEngine;

namespace com.ootii.Actors.Combat
{
	public struct CombatHit
	{
		public static CombatHit EMPTY;

		public Collider Collider;

		public Vector3 Point;

		public Vector3 Normal;

		public float Distance;

		public Vector3 Vector;

		public float Index;

		public override bool Equals(object rOther)
		{
			return base.Equals(rOther);
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public static bool operator ==(CombatHit c1, CombatHit c2)
		{
			return c1.Equals(c2);
		}

		public static bool operator !=(CombatHit c1, CombatHit c2)
		{
			return !c1.Equals(c2);
		}
	}
}
