using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.TValle.BeachGirl
{
	public interface IPene : IPertenecibleDeCharacter, IComponentStartable, IPeneSimple
	{
		float timeTryingToOpenHoleMod { get; }

		bool isDestroyed { get; }

		Renderer mainRenderer { get; }

		bool isActiveAndEnabled { get; }

		bool isVisible { get; }

		float totalMass { get; }

		GameObject peneObjeto { get; }

		string name { get; }

		[Obsolete("", true)]
		float erection { get; }

		float currentRealErectionValue { get; }

		bool hidden { get; }

		Vector3 rootDefaultForwardWorldDirection { get; }

		Transform tipPhysics { get; }

		Transform parteBase { get; }

		Transform partePunta { get; }

		Transform lookAtTarget { get; }

		int countDePartes { get; }

		float worldLength { get; }

		float worldMaxWidthOrTipLength { get; }

		float worldLengthFromUnderSkin { get; }

		float penetratingWorldLength { get; }

		float penetratingLengthMod { get; }

		IHole TryGetPenetratingHole();

		void ShrinkToRoot();

		void GetColliders(List<Collider> todosResult, List<Collider> puntasResult);

		bool EsPuntaOrLastPart(Collider collider);

		Vector3 ProyectTo(Vector3 worldPoint, out IPeneParte proyectedToParte);

		void GetPuntaStartTipWorldPositions(float lengthBonusAPuntaMod, out Vector3 startWorldPosition, out Vector3 tipWorldPosition, out Vector3 tipForward);

		int PuntaPenetration(Vector3 worldPoint, float lengthBonusAPuntaMod, out Vector3 tipEndWorldPosition, out Vector3 tipStartWorldPosition, out Vector3 proyectedWorldPoint, out float t, out IPeneParte puntaParte);
	}
}
