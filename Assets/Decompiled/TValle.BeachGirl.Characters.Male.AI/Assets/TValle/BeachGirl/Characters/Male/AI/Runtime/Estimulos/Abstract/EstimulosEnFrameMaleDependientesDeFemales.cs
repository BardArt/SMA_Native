using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos.Abstract
{
	public abstract class EstimulosEnFrameMaleDependientesDeFemales : EstimulosEnFrameMale
	{
		[ReadOnlyUI]
		[SerializeField]
		private List<Character> m_females = new List<Character>();

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (!Singleton<CharacteresActivos>.IsInScene)
			{
				throw new InvalidOperationException();
			}
			Instance_changed(Singleton<CharacteresActivos>.instance);
			Singleton<CharacteresActivos>.instance.changed += Instance_changed;
		}

		private void Instance_changed(CharacteresActivos obj)
		{
			m_females.Clear();
			Singleton<CharacteresActivos>.instance.Obtener(m_females, character);
			OnFemalesUpdated(m_females);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (Singleton<CharacteresActivos>.IsInScene)
			{
				Singleton<CharacteresActivos>.instance.changed -= Instance_changed;
			}
		}

		protected abstract void OnFemalesUpdated(IReadOnlyList<Character> femaleCharacters);
	}
}
