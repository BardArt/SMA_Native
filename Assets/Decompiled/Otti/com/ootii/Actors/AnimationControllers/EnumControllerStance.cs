namespace com.ootii.Actors.AnimationControllers
{
	public class EnumControllerStance
	{
		public const int TRAVERSAL = 0;

		public const int COMBAT_MELEE = 1;

		public const int COMBAT_RANGED = 2;

		public const int SWIMMING = 3;

		public const int STEALTH = 4;

		public const int SNEAK = 4;

		public const int CLIMB_CROUCH = 5;

		public const int CLIMB_LADDER = 6;

		public const int CLIMB_WALL = 7;

		public const int SPELL_CASTING = 8;

		public const int CHANNELING = 9;

		public const int COMBAT_RANGED_LONGBOW = 10;

		public const int COMBAT_MELEE_SWORD_SHIELD = 11;

		public const int LEVITATION = 12;

		public const int FLIGHT = 13;

		public const int UNCONCIOUS = 14;

		public const int COMBAT_SHOOTING = 15;

		public static string[] Names = new string[15]
		{
			"Traversal", "Combat-Melee", "Combat-Ranged", "Swimming", "Stealth", "Climb-Crouch", "Climb-Ladder", "Climb-Wall", "Spell Casting", "Channeling",
			"Combat-Ranged (longbow)", "Combat-Melee (sword and shield)", "Levitation", "Flight", "Unconcious"
		};
	}
}
