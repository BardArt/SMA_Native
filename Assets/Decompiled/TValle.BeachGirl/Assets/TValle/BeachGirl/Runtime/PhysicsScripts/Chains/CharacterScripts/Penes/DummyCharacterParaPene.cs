using System.Collections;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets.TValle.BeachGirl.Runtime.Characteres.Props;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Penes
{
	public class DummyCharacterParaPene : DummyCharacterParaProps, ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable, IMaleCharacter, ICharacterUnico, IToyPropCharacter, IPropCharacter, IPertenecibleDeCharacter
	{
		[SerializeField]
		private Penetrador m_pene;

		public override IPene peneDeCharacter => m_pene;

		public IPene sexualProp => m_pene;

		public override float estatura => m_pene.worldLength;

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (m_pene == null)
			{
				m_pene = GetComponentInChildren<Penetrador>(includeInactive: true);
				yield return null;
			}
			yield return base.YieldStartUnityEvent();
		}

		public override bool ObjetoEsProp(Transform obj)
		{
			if (base.ObjetoEsProp(obj))
			{
				return true;
			}
			Transform puntoBaseTransform = m_pene.penisLinearChain.puntoBaseTransform;
			Transform parent = m_pene.penisLinearChain.transform;
			if (!obj.IsChildOf(parent))
			{
				return obj.IsChildOf(puntoBaseTransform);
			}
			return true;
		}

		Transform ICharacterRoot.transform => base.transform;

		T ICharacterRoot.GetComponentInChildren<T>()
		{
			return GetComponentInChildren<T>();
		}

		T ICharacterRoot.GetComponentInParent<T>()
		{
			return GetComponentInParent<T>();
		}

		T ICharacterRoot.GetComponentInParent<T>(bool includeInactive)
		{
			return GetComponentInParent<T>(includeInactive);
		}

		T ICharacterRoot.GetComponentInChildren<T>(bool includeInactive)
		{
			return GetComponentInChildren<T>(includeInactive);
		}

		T ICharacterRoot.GetComponent<T>()
		{
			return GetComponent<T>();
		}

		void ICharacterRoot.GetComponentsInChildren<T>(List<T> results)
		{
			GetComponentsInChildren(results);
		}

		void ICharacterRoot.GetComponentsInChildren<T>(bool includeInactive, List<T> result)
		{
			GetComponentsInChildren(includeInactive, result);
		}

		T[] ICharacterRoot.GetComponentsInChildren<T>(bool includeInactive)
		{
			return GetComponentsInChildren<T>(includeInactive);
		}

		Coroutine ICharacterRoot.StartCoroutine(IEnumerator routine)
		{
			return StartCoroutine(routine);
		}

		bool IComponentAwakeable.isAwaken => base.isAwaken;

		void IComponentAwakeable.ManualAwake()
		{
			ManualAwake();
		}
	}
}
