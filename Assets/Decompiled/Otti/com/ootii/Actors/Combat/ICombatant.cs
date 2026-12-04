using System.Collections.Generic;
using UnityEngine;
using com.ootii.Actors.LifeCores;

namespace com.ootii.Actors.Combat
{
	public interface ICombatant
	{
		Transform Transform { get; }

		Vector3 CombatOrigin { get; }

		float MinMeleeReach { get; }

		float MaxMeleeReach { get; }

		Transform Target { get; set; }

		bool IsTargetLocked { get; set; }

		bool ForceActorRotation { get; set; }

		IWeaponCore PrimaryWeapon { get; set; }

		IWeaponCore SecondaryWeapon { get; set; }

		ICombatStyle CombatStyle { get; set; }

		int QueryCombatTargets(AttackStyle rStyle, List<CombatTarget> rCombatTargets);
	}
}
