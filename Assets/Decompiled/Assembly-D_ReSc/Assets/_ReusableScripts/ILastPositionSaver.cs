using System;
using UnityEngine;

namespace Assets._ReusableScripts
{
	[Obsolete("", true)]
	public interface ILastPositionSaver
	{
		Transform transform { get; }

		Vector3 updatePosition { get; }

		Vector3 fixedUpdatePosition { get; }
	}
}
