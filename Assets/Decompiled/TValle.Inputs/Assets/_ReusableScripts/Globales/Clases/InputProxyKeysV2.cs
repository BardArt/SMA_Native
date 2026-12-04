using System;
using Assets.TValle.Inputs;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets._ReusableScripts.Globales.Clases
{
	[Serializable]
	public sealed class InputProxyKeysV2 : InputProxyGrupoV2
	{
		public bool LiberadaLegacy(KeyCode key)
		{
			Debug.LogError("Usando Systema viejo, con key: " + key);
			if (key >= KeyCode.Mouse0 && key <= KeyCode.Mouse6)
			{
				Mouse current = Mouse.current;
				if (current == null)
				{
					return false;
				}
				return key switch
				{
					KeyCode.Mouse0 => current.leftButton.wasReleasedThisFrame, 
					KeyCode.Mouse1 => current.rightButton.wasReleasedThisFrame, 
					KeyCode.Mouse2 => current.middleButton.wasReleasedThisFrame, 
					KeyCode.Mouse3 => current.forwardButton.wasReleasedThisFrame, 
					KeyCode.Mouse4 => current.backButton.wasReleasedThisFrame, 
					_ => false, 
				};
			}
			return Liberada(key.ToKey());
		}

		public bool UndidaPrimerFrameLegacy(KeyCode key)
		{
			Debug.LogError("Usando Systema viejo, con key: " + key);
			if (key >= KeyCode.Mouse0 && key <= KeyCode.Mouse6)
			{
				Mouse current = Mouse.current;
				if (current == null)
				{
					return false;
				}
				return key switch
				{
					KeyCode.Mouse0 => current.leftButton.wasPressedThisFrame, 
					KeyCode.Mouse1 => current.rightButton.wasPressedThisFrame, 
					KeyCode.Mouse2 => current.middleButton.wasPressedThisFrame, 
					KeyCode.Mouse3 => current.forwardButton.wasPressedThisFrame, 
					KeyCode.Mouse4 => current.backButton.wasPressedThisFrame, 
					_ => false, 
				};
			}
			return UndidaPrimerFrame(key.ToKey());
		}

		public bool SostenidaLegacy(KeyCode key)
		{
			Debug.LogError("Usando Systema viejo, con key: " + key);
			if (key >= KeyCode.Mouse0 && key <= KeyCode.Mouse6)
			{
				Mouse current = Mouse.current;
				if (current == null)
				{
					return false;
				}
				return key switch
				{
					KeyCode.Mouse0 => current.leftButton.isPressed, 
					KeyCode.Mouse1 => current.rightButton.isPressed, 
					KeyCode.Mouse2 => current.middleButton.isPressed, 
					KeyCode.Mouse3 => current.forwardButton.isPressed, 
					KeyCode.Mouse4 => current.backButton.isPressed, 
					_ => false, 
				};
			}
			return Sostenida(key.ToKey());
		}

		public bool Liberada(Key key)
		{
			return Keyboard.current[key].wasReleasedThisFrame;
		}

		public bool UndidaPrimerFrame(Key key)
		{
			return Keyboard.current[key].wasPressedThisFrame;
		}

		public bool Sostenida(Key key)
		{
			return Keyboard.current[key].isPressed;
		}
	}
}
