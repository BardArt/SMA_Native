using UnityEngine;

namespace com.ootii.Actors.Combat
{
	public interface ICombatStyle
	{
		string Name { get; set; }

		int Form { get; set; }

		string InventorySlotID { get; set; }

		float Delay { get; set; }

		bool IsInterruptible { get; set; }

		int Effects { get; set; }

		Vector3 Forward { get; set; }

		float HorizontalFOA { get; set; }

		float VerticalFOA { get; set; }

		float MinRange { get; set; }

		float MaxRange { get; set; }

		float DamageModifier { get; set; }
	}
}
