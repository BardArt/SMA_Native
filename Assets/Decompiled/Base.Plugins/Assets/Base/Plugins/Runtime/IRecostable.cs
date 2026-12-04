using System;
using UnityEngine;

namespace Assets.Base.Plugins.Runtime
{
	public interface IRecostable
	{
		[Obsolete("usar root")]
		object transform { get; }

		Transform pivot { get; }

		float worldAltura { get; }

		Vector3 idleRootWorldPositon { get; }

		Vector3 edgeGroundWorldPositon { get; }

		Quaternion worldRotation { get; }

		Vector3 worldForward { get; }

		Vector3 worldUp { get; }

		Vector3 gotoWorldPositon { get; }

		float gotoWorldRadius { get; }

		Vector3 superficieWorldPositon { get; }

		Vector3 edgeWorldPositon { get; }

		Vector3 groundWorldPositon { get; }

		bool usaDinamicOffset { get; }

		Vector3 dinamicOffset { get; }

		void UpdateGoto(ICharacter sentador);

		bool IsOnGotoPosition(ICharacter sentador, float radiusMod = 1.5f);
	}
}
