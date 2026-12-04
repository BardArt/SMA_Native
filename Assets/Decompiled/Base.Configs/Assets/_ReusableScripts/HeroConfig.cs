using System;

namespace Assets._ReusableScripts
{
	[Serializable]
	public class HeroConfig
	{
		[Serializable]
		[Obsolete("", true)]
		public enum HandState
		{
			hidden,
			showing
		}

		[Serializable]
		public enum MovementSpeed
		{
			normal,
			slow
		}

		public MovementSpeed movementSpeed = MovementSpeed.slow;

		[NonSerialized]
		[Obsolete("", true)]
		public HandState handState;
	}
}
