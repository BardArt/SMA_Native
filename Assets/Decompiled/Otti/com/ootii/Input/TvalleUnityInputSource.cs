using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Inputs.Runtime.Globales;
using Assets._ReusableScripts;
using UnityEngine;

namespace com.ootii.Input
{
	public class TvalleUnityInputSource : MonoBehaviour, IInputSource
	{
		public float emulatedXMovement;

		public float emulatedYMovement;

		public bool emulatedIsGoingFaster;

		public float ViewXMod = 1f;

		public float ViewYMod = 1f;

		private bool m_isEnabled = true;

		private bool m_IsMovementEnabled = true;

		private bool m_IsViewEnabled = true;

		public bool IsEnabled
		{
			get
			{
				return m_isEnabled;
			}
			set
			{
				m_isEnabled = value;
			}
		}

		public bool IsMovementEnabled
		{
			get
			{
				return m_IsMovementEnabled;
			}
			set
			{
				m_IsMovementEnabled = value;
			}
		}

		public virtual bool IsViewEnabled
		{
			get
			{
				return m_IsViewEnabled;
			}
			set
			{
				m_IsViewEnabled = value;
			}
		}

		public bool IsViewingActivated
		{
			get
			{
				if (!m_isEnabled || !m_IsViewEnabled)
				{
					return false;
				}
				return Singleton<SMAInputSytem>.instance.controls.Player.HoldToLook.IsPressed();
			}
		}

		public float InputFromCameraAngle
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float InputFromAvatarAngle
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float MovementX
		{
			get
			{
				float num = emulatedXMovement;
				if (!m_isEnabled || !m_IsMovementEnabled)
				{
					return num;
				}
				float x = Singleton<SMAInputSytem>.instance.controls.Player.Walk.ReadValue<Vector2>().x;
				if (x > 0f)
				{
					num += 1f;
					num = Mathf.Clamp(num, -1f, 1f);
				}
				else if (x < 0f)
				{
					num -= 1f;
					num = Mathf.Clamp(num, -1f, 1f);
				}
				return num;
			}
		}

		public float MovementY
		{
			get
			{
				float num = emulatedYMovement;
				if (!m_isEnabled || !m_IsMovementEnabled)
				{
					return num;
				}
				float y = Singleton<SMAInputSytem>.instance.controls.Player.Walk.ReadValue<Vector2>().y;
				if (y > 0f)
				{
					num += 1f;
					num = Mathf.Clamp(num, -1f, 1f);
				}
				else if (y < 0f)
				{
					num -= 1f;
					num = Mathf.Clamp(num, -1f, 1f);
				}
				return num;
			}
		}

		public virtual bool IsGoingFaster
		{
			get
			{
				bool flag = emulatedIsGoingFaster;
				if (!m_isEnabled || !m_IsMovementEnabled)
				{
					return flag;
				}
				try
				{
					return flag || Singleton<SMAInputSytem>.instance.controls.Player.HoldToFast.IsPressed();
				}
				catch
				{
					return false;
				}
			}
		}

		public float MovementSqr
		{
			get
			{
				if (!m_isEnabled || !m_IsMovementEnabled)
				{
					return 0f;
				}
				float movementX = MovementX;
				float movementY = MovementY;
				return movementX * movementX + movementY * movementY;
			}
		}

		public float ViewX
		{
			get
			{
				if (!m_isEnabled || !m_IsViewEnabled)
				{
					return 0f;
				}
				return Singleton<SMAInputSytem>.instance.controls.Player.Look.ReadValue<Vector2>().x * 0.05f * ViewXMod;
			}
		}

		public float ViewY
		{
			get
			{
				if (!m_isEnabled || !m_IsViewEnabled)
				{
					return 0f;
				}
				return Singleton<SMAInputSytem>.instance.controls.Player.Look.ReadValue<Vector2>().y * 0.05f * ViewYMod;
			}
		}

		public float GetValue(int rKey)
		{
			throw new NotImplementedException("obsoleto");
		}

		public float GetValue(string rAction)
		{
			throw new NotImplementedException("obsoleto");
		}

		public bool IsJustPressed(KeyCode rKey)
		{
			return Singleton<PlayerInputProxy>.instance.keysMovement.UndidaPrimerFrameLegacy(rKey);
		}

		public bool IsJustPressed(int rKey)
		{
			throw new NotImplementedException("obsoleto");
		}

		public bool IsJustPressed(string rAction)
		{
			throw new NotImplementedException("obsoleto");
		}

		public bool IsJustReleased(KeyCode rKey)
		{
			return Singleton<PlayerInputProxy>.instance.keysMovement.LiberadaLegacy(rKey);
		}

		public bool IsJustReleased(int rKey)
		{
			throw new NotImplementedException("obsoleto");
		}

		public bool IsJustReleased(string rAction)
		{
			throw new NotImplementedException("obsoleto");
		}

		public bool IsPressed(KeyCode rKey)
		{
			return Singleton<PlayerInputProxy>.instance.keysMovement.SostenidaLegacy(rKey);
		}

		public bool IsPressed(int rKey)
		{
			throw new NotImplementedException("obsoleto");
		}

		public bool IsPressed(string rAction)
		{
			return false;
		}

		public bool IsReleased(KeyCode rKey)
		{
			return !IsPressed(rKey);
		}

		public bool IsReleased(int rKey)
		{
			throw new NotImplementedException("obsoleto");
		}

		public bool IsReleased(string rAction)
		{
			throw new NotImplementedException("obsoleto");
		}
	}
}
