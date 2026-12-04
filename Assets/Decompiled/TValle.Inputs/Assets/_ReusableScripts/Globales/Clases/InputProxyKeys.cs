using System;
using UnityEngine;

namespace Assets._ReusableScripts.Globales.Clases
{
	[Serializable]
	[Obsolete("", true)]
	public sealed class InputProxyKeys : InputProxyGrupo
	{
		public bool Liberada(KeyCode key)
		{
			return GetKeyUp(key, defaultValue: false);
		}

		public bool UndidaPrimerFrame(KeyCode key)
		{
			return GetKeyDown(key, defaultValue: false);
		}

		public bool Sostenida(KeyCode key)
		{
			return GetKey(key, defaultValue: false);
		}
	}
}
