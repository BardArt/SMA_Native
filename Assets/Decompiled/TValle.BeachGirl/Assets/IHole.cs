using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using UnityEngine;

namespace Assets
{
	public interface IHole : IPenetrable, IComponentStartable
	{
		IHoleInternals internals { get; }

		bool tieneInternals { get; }

		GameObject gameObject { get; }

		ICharacter owner { get; }

		[Obsolete("dividido en dos, visual(hole) y real(internals)", true)]
		float worldScale { get; }

		float worldHoleScale { get; }

		float worldScaleReal { get; }

		bool isPenetrated { get; }

		Transform fondoPhysics { get; }

		[Obsolete("era virtual, ahora se usa uno real: fondoPhysics", true)]
		Transform fondo { get; }

		Transform entrada { get; }

		Vector3 worldOutHole { get; }

		Vector3 worldOutHoleDirection { get; }

		Vector3 worldUpHoleDirection { get; }

		float anchuraHoleLocalActual { get; }

		float profundidadHoleLocalActual { get; }

		float anchuraInternalsLocalActual { get; }

		float profundidadInternalsLocalActual { get; }

		float maxProfundidadPhysicsLocal { get; }

		bool maximaProfundidadPhysicsAlcanzada { get; }

		float profundidadPhysicsUnClampWeigth { get; }

		float defaultAnchuraPhysicsLocal { get; }

		[Obsolete("controlado por internals", true)]
		float maxProfundidadVirtualLocal { get; }

		float maxAnchuraVirtualLocal { get; }

		[Obsolete("controlado por internals", true)]
		bool maximaProfundidadVirtualAlcanzada { get; }

		bool maximaAnchuraVirtualAlcanzada { get; }

		[Obsolete("controlado por internals", true)]
		float profundidadVirtualUnClampWeigth { get; }

		float anchuraVirtualUnClampWeigth { get; }

		IReadOnlyDictionary<string, HoleVirtualHardPoint> hardPoints { get; }

		IReadOnlyList<HoleVirtualHardPoint> hardPointsList { get; }

		bool IsPenetratedBy(Collider other);

		IPene PenetradoPor();

		IPene Cercano();

		void GetWallColliders(List<Collider> result);

		bool CercaDeHardPoints();
	}
}
