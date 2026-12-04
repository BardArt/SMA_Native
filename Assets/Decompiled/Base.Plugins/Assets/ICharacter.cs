using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public interface ICharacter : ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable
	{
		ICharacter master { get; }

		Sexo sexo { get; }

		string nombreCompleto { get; }

		string nombre { get; }

		string apellido { get; }

		bool isAlive { get; }

		float escala { get; }

		float estatura { get; }

		float defaultEstatura { get; }

		float defaultHandWidth { get; }

		float defaultHandHeight { get; }

		Vector3 worldHeadPosition { get; }

		Vector3 worldFirstPersonViewPoint { get; }

		Transform animatorRootMotionTransform { get; }

		Transform rootBoneTransform { get; }

		Transform hips { get; }

		Transform trasnformParaComunicarse { get; }

		Vector3 posicion { get; }

		Quaternion rotacion { get; }

		bool loaded { get; }

		bool memoryApareienciaFisicaLoaded { get; }

		bool apareienciaFisicaLoaded { get; }

		Vector3 centerOfMassVelocity { get; }

		Vector3 centerOfMassPosition { get; }

		Quaternion centerOfMassRotation { get; }

		Vector3 centerOfMassUpDirection { get; }

		Vector3 centerOfMassForwardDirection { get; }

		Vector3 centerOfMassRightDirection { get; }

		event Action<ICharacter> loadingApareienciaFisica;

		event Action<ICharacter> onLoadApareienciaFisica;

		event Action<ICharacter> loadedApareienciaFisica;

		event Action<ICharacter> memoryLoadingApareienciaFisica;

		event Action<ICharacter> memoryOnLoadApareienciaFisica;

		event Action<ICharacter> memoryLoadedApareienciaFisica;

		bool ObjetoEsProp(Transform obj);

		bool ObjetoMePertenece(Transform obj);

		bool ObjetoEsMiPierna(Collider obj);

		bool ObjetoEsMiPierna(Rigidbody obj);

		bool ObjetoEsMiPierna(Transform obj);

		bool ObjetoEsMiTorzo(Collider obj);

		bool ObjetoEsMiTorzo(Rigidbody obj);

		bool ObjetoEsMiTorzo(Transform obj);

		bool ObjetoEsMiPene(Collider obj);

		bool ObjetoEsMiPene(Rigidbody obj);

		bool ObjetoEsMiPene(Transform obj);

		bool ObjetoEsMiPene(Component obj);

		bool ObjetoEsMiMano(Collider obj);

		bool ObjetoEsMiMano(Rigidbody obj);

		bool ObjetoEsMiMano(Transform obj);

		bool ObjetoEsMiDedo(Collider obj);

		bool ObjetoEsMiDedo(Rigidbody obj);

		bool ObjetoEsMiDedo(Transform obj);

		bool ObjetoEsMiDedo(Component obj);

		bool ObjetoEsMiAnteBrazo(Transform obj);

		void IgnorarCollosionesConManos(IReadOnlyList<Collider> others, bool ignore);

		void IgnorarCollosionesConManos(IList<Collider> others, bool ignore);

		void IgnorarCollosionesConManos(Collider other, bool ignore);

		void IgnorarCollosionesConMano(IReadOnlyList<Collider> others, Side side, bool ignore);

		void IgnorarCollosionesConMano(IList<Collider> others, Side side, bool ignore);

		void IgnorarCollosionesConMano(Collider other, Side side, bool ignore);
	}
}
