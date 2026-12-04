using System;
using UnityEngine;

namespace Assets._ReusableScripts.Globales.Clases
{
	[Serializable]
	[Obsolete("", true)]
	public sealed class InputProxyVirtuales : InputProxyGrupo
	{
		public const string goFaster = "GoFaster";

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

		public bool fire3 => Released("Fire3", defaultValue: false);

		public bool togglingPenis => Released("Toggle Penis", defaultValue: false);

		public float wheelAxis => GetAxis("Mouse ScrollWheel", emulatedWheelAxis, isMouse: true);

		public float wheelAxisRaw => GetAxisRaw("Mouse ScrollWheel", emulatedWheelAxis, isMouse: true);

		public bool goingDown => IsHeldDown("GoDown", emulatedGoingDown);

		public bool goingFaster => IsHeldDown("GoFaster", emulatedGoingFaster);

		public bool goingSlower => IsHeldDown("GoSlower", emulatedGoingSlower);

		public bool canceled => Released("Cancel", emulatedCanceled);

		public bool acepted
		{
			get
			{
				if (!Released(KeyCode.Return, "Submit", emulatedAcepted))
				{
					return Released("Jump", emulatedAcepted);
				}
				return true;
			}
		}

		public bool aceptedIgnorandoJump => Released(KeyCode.Return, "Submit", emulatedAcepted);

		public bool tab => Released("TAB", defaultValue: false);

		public bool showObjectives => Released("ObjectivesToggle", defaultValue: false);

		public float MouseXAxis => GetAxis("Mouse X", emulatedMouseXAxis, isMouse: true);

		public float MouseYAxis => GetAxis("Mouse Y", emulatedMouseYAxis, isMouse: true);

		public float xAxis => GetAxis("Horizontal", emulatedXAxis, isMouse: false);

		public float yAxis => GetAxis("Vertical", emulatedYAxis, isMouse: false);

		public bool facingPointOfView => IsHeldDown("FacePointOfView", emulatedFacingPointOfView);

		public bool moveCameraUpwards => IsHeldDown("MoveCameraUpwards", defaultValue: false);

		public bool moveCameraDownwards => IsHeldDown("MoveCameraDownwards", defaultValue: false);

		public bool focusCamera => IsHeldDown("FocusCamera", defaultValue: false);

		public bool trasparentToggle => Released("TransparentToggle", defaultValue: false);

		public bool tooled1 => Released("Tool1", emulatedTooled1);

		public bool tooled2 => Released("Tool2", emulatedTooled2);

		public bool tooled3 => Released("Tool3", emulatedTooled3);

		public bool tooled4 => Released("Tool4", defaultValue: false);

		public bool tooled7 => Released("Tool7", defaultValue: false);

		public bool tooled9 => Released("Tool9", emulatedTooled9);

		public bool tooled10 => Released("Tool10", emulatedTooled10);

		public bool crouchDown => IsHeldDown("CrouchDown", emulatedCrouchDown);

		public bool riseUp => IsHeldDown("RiseUp", emulatedRiseUp);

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
