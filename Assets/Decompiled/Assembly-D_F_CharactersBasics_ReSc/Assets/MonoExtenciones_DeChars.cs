using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets
{
	public static class MonoExtenciones_DeChars
	{
		public static T GetComponentEnCharacter<T, TChar>(this Component mono, out TChar character, bool includeInactive = false) where TChar : Character
		{
			character = mono.GetComponentInParent<TChar>();
			if (character == null)
			{
				return default(T);
			}
			return character.GetComponentInChildren<T>(includeInactive);
		}

		public static T GetComponentEnCharacter<T>(this Component mono, out Character character, bool includeInactive = false)
		{
			character = mono.GetComponentInParent<Character>();
			if (character == null)
			{
				return default(T);
			}
			return character.GetComponentInChildren<T>(includeInactive);
		}

		public static T GetComponentEnCharacter<T>(this Component mono, bool includeInactive = false)
		{
			Character character;
			return mono.GetComponentEnCharacter<T>(out character, includeInactive);
		}

		public static void GetComponentsEnCharacter<T>(this Component mono, out Character character, ref List<T> result, bool includeInactive = false)
		{
			character = mono.GetComponentInParent<Character>();
			if (character == null)
			{
				result = null;
			}
			else
			{
				character.GetComponentsInChildren(includeInactive, result);
			}
		}

		public static void GetComponentsEnCharacter<T>(this Component mono, ref List<T> result, bool includeInactive = false)
		{
			mono.GetComponentsEnCharacter(out var _, ref result, includeInactive);
		}
	}
}
