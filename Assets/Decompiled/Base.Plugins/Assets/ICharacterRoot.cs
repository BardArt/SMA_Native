using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public interface ICharacterRoot : IComponentStartable, IComponentAwakeable
	{
		Transform transform { get; }

		Animator bodyAnimator { get; }

		T GetComponentInChildren<T>();

		T GetComponentInParent<T>();

		T GetComponentInParent<T>(bool includeInactive);

		T GetComponentInChildren<T>(bool includeInactive);

		T GetComponentEnRoot<T>();

		T GetComponent<T>();

		T GetComponentNotNull<T>() where T : Component;

		void GetComponentsInChildren<T>(List<T> results);

		void GetComponentsInChildren<T>(bool includeInactive, List<T> result);

		T[] GetComponentsInChildren<T>(bool includeInactive);

		Coroutine StartCoroutine(IEnumerator routine);
	}
}
