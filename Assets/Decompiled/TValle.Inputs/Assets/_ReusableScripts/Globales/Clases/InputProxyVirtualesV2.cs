using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets._ReusableScripts.Globales.Clases
{
	[Serializable]
	public sealed class InputProxyVirtualesV2 : InputProxyGrupoV2
	{
		public float emulatedWheelAxis;

		public bool emulatedGoingDown;

		public bool emulatedGoingFaster;

		public bool emulatedGoingSlower;

		public bool emulatedFacingPointOfView;

		public bool emulatedCanceled;

		public bool emulatedAcepted;

		public float emulatedMouseXAxis;

		public float emulatedMouseYAxis;

		public float emulatedXAxis;

		public float emulatedYAxis;

		public bool emulatedTooled1;

		public bool emulatedTooled2;

		public bool emulatedTooled3;

		public bool emulatedTooled9;

		public bool emulatedTooled10;

		public bool emulatedCrouchDown;

		public bool emulatedRiseUp;

		public bool fire3 => m_actions.Player.ToolModeChange.WasReleasedThisFrame();

		public bool togglingPenis
		{
			get
			{
				if (!base.activo)
				{
					return false;
				}
				return m_actions.Player.ToggleClothing.WasReleasedThisFrame();
			}
		}

		public float wheelAxis
		{
			get
			{
				if (!base.activo)
				{
					return emulatedWheelAxis;
				}
				InputAction wheelAction = m_actions.Player.AnalogueSlider;
				InputControl control = wheelAction.activeControl;
				bool normalizedScroll = control?.device is Mouse mouse
					&& control.parent == mouse.scroll
					&& InputSystem.settings.scrollDeltaBehavior == InputSettings.ScrollDeltaBehavior.UniformAcrossAllPlatforms;
				return emulatedWheelAxis + wheelAction.ReadValue<float>() * (normalizedScroll ? 0.1f : 0.1f / 120f);
			}
		}

		public bool goingDown
		{
			get
			{
				if (!base.activo)
				{
					return emulatedGoingDown;
				}
				if (!emulatedGoingDown)
				{
					return m_actions.Player.HoldToCrouch.IsPressed();
				}
				return true;
			}
		}

		public bool goingFaster
		{
			get
			{
				if (!base.activo)
				{
					return emulatedGoingFaster;
				}
				if (!emulatedGoingFaster)
				{
					return m_actions.Player.HoldToFast.IsPressed();
				}
				return true;
			}
		}

		public bool goingSlower
		{
			get
			{
				if (!base.activo)
				{
					return emulatedGoingSlower;
				}
				if (!emulatedGoingSlower)
				{
					return m_actions.Player.HoldToSlow.IsPressed();
				}
				return true;
			}
		}

		public bool canceled
		{
			get
			{
				if (!base.activo)
				{
					return emulatedCanceled;
				}
				if (!emulatedCanceled)
				{
					return m_actions.UI.Cancel.WasReleasedThisFrame();
				}
				return true;
			}
		}

		public bool acepted
		{
			get
			{
				if (!base.activo)
				{
					return emulatedAcepted;
				}
				if (!aceptedIgnorandoJump && !emulatedAcepted)
				{
					return m_actions.UI.Submit2.WasReleasedThisFrame();
				}
				return true;
			}
		}

		public bool aceptedIgnorandoJump
		{
			get
			{
				if (!base.activo)
				{
					return emulatedAcepted;
				}
				if (!emulatedAcepted)
				{
					return m_actions.UI.Submit.WasReleasedThisFrame();
				}
				return true;
			}
		}

		public bool tab
		{
			get
			{
				if (!base.activo)
				{
					return false;
				}
				return m_actions.Player.MainPanel.WasReleasedThisFrame();
			}
		}

		public bool showObjectives
		{
			get
			{
				if (!base.activo)
				{
					return false;
				}
				return m_actions.Player.ToggleObjectives.WasReleasedThisFrame();
			}
		}

		public float MouseXAxis
		{
			get
			{
				if (!base.activo)
				{
					return emulatedMouseXAxis;
				}
				float num = m_actions.Player.Look.ReadValue<Vector2>().x * 0.05f;
				return emulatedMouseXAxis + (m_mouseConfigInstance.cursorJustEntered ? 0f : num);
			}
		}

		public float MouseYAxis
		{
			get
			{
				if (!base.activo)
				{
					return emulatedMouseYAxis;
				}
				float num = m_actions.Player.Look.ReadValue<Vector2>().y * 0.05f;
				return emulatedMouseYAxis + (m_mouseConfigInstance.cursorJustEntered ? 0f : num);
			}
		}

		public float xAxis
		{
			get
			{
				if (!base.activo)
				{
					return emulatedXAxis;
				}
				float x = m_actions.Player.Walk.ReadValue<Vector2>().x;
				return emulatedXAxis + x;
			}
		}

		public float yAxis
		{
			get
			{
				if (!base.activo)
				{
					return emulatedYAxis;
				}
				float y = m_actions.Player.Walk.ReadValue<Vector2>().y;
				return emulatedYAxis + y;
			}
		}

		public bool facingPointOfView
		{
			get
			{
				if (!base.activo)
				{
					return emulatedFacingPointOfView;
				}
				if (!emulatedFacingPointOfView)
				{
					return m_actions.Player.HoldToSyncBodyAndHead.IsPressed();
				}
				return true;
			}
		}

		public bool trasparentToggle
		{
			get
			{
				if (!base.activo)
				{
					return false;
				}
				return m_actions.Player.ToggleTransparent.WasReleasedThisFrame();
			}
		}

		public bool tooled1
		{
			get
			{
				if (!base.activo)
				{
					return emulatedTooled1;
				}
				if (!emulatedTooled1)
				{
					return m_actions.Player.Tool1.WasReleasedThisFrame();
				}
				return true;
			}
		}

		public bool tooled2
		{
			get
			{
				if (!base.activo)
				{
					return emulatedTooled2;
				}
				if (!emulatedTooled2)
				{
					return m_actions.Player.Tool2.WasReleasedThisFrame();
				}
				return true;
			}
		}

		public bool tooled3
		{
			get
			{
				if (!base.activo)
				{
					return emulatedTooled3;
				}
				if (!emulatedTooled3)
				{
					return m_actions.Player.Tool3.WasReleasedThisFrame();
				}
				return true;
			}
		}

		public bool tooled4
		{
			get
			{
				if (!base.activo)
				{
					return false;
				}
				return m_actions.Player.Tool4.WasReleasedThisFrame();
			}
		}

		public bool tooled7
		{
			get
			{
				if (!base.activo)
				{
					return false;
				}
				return m_actions.Player.Tool7.WasReleasedThisFrame();
			}
		}

		public bool tooled9
		{
			get
			{
				if (!base.activo)
				{
					return emulatedTooled9;
				}
				if (!emulatedTooled9)
				{
					return m_actions.Player.Tool9.WasReleasedThisFrame();
				}
				return true;
			}
		}

		public bool tooled10
		{
			get
			{
				if (!base.activo)
				{
					return emulatedTooled10;
				}
				if (!emulatedTooled10)
				{
					return m_actions.Player.Tool10.WasReleasedThisFrame();
				}
				return true;
			}
		}

		public bool crouchDown
		{
			get
			{
				if (!base.activo)
				{
					return emulatedCrouchDown;
				}
				if (!emulatedCrouchDown)
				{
					return m_actions.Player.LowerCrouch.IsPressed();
				}
				return true;
			}
		}

		public bool riseUp
		{
			get
			{
				if (!base.activo)
				{
					return emulatedRiseUp;
				}
				if (!emulatedRiseUp)
				{
					return m_actions.Player.RaiseCrouch.IsPressed();
				}
				return true;
			}
		}

		public bool moveCameraUpwards
		{
			get
			{
				if (!base.activo)
				{
					return false;
				}
				return m_actions.EditPoseCam.FlyUp.IsPressed();
			}
		}

		public bool moveCameraDownwards
		{
			get
			{
				if (!base.activo)
				{
					return false;
				}
				return m_actions.EditPoseCam.FlyDown.IsPressed();
			}
		}

		public bool focusCamera
		{
			get
			{
				if (!base.activo)
				{
					return false;
				}
				return m_actions.EditPoseCam.FocusCamera.WasReleasedThisFrame();
			}
		}

		public bool isTraslating
		{
			get
			{
				if (xAxis == 0f)
				{
					return yAxis != 0f;
				}
				return true;
			}
		}
	}
}
