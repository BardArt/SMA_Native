using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class SMAActions : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
{
	public struct PlayerActions
	{
		private SMAActions m_Wrapper;

		public InputAction Look => m_Wrapper.m_Player_Look;

		public InputAction Walk => m_Wrapper.m_Player_Walk;

		public InputAction MainPanel => m_Wrapper.m_Player_MainPanel;

		public InputAction Interact => m_Wrapper.m_Player_Interact;

		public InputAction AnalogueSlider => m_Wrapper.m_Player_AnalogueSlider;

		public InputAction HoldToGrab => m_Wrapper.m_Player_HoldToGrab;

		public InputAction HoldToLook => m_Wrapper.m_Player_HoldToLook;

		public InputAction HoldToCrouch => m_Wrapper.m_Player_HoldToCrouch;

		public InputAction HoldToFast => m_Wrapper.m_Player_HoldToFast;

		public InputAction HoldToSlow => m_Wrapper.m_Player_HoldToSlow;

		public InputAction HoldToSyncBodyAndHead => m_Wrapper.m_Player_HoldToSyncBodyAndHead;

		public InputAction ToggleClothing => m_Wrapper.m_Player_ToggleClothing;

		public InputAction ToggleObjectives => m_Wrapper.m_Player_ToggleObjectives;

		public InputAction Tool1 => m_Wrapper.m_Player_Tool1;

		public InputAction Tool2 => m_Wrapper.m_Player_Tool2;

		public InputAction Tool3 => m_Wrapper.m_Player_Tool3;

		public InputAction Tool4 => m_Wrapper.m_Player_Tool4;

		public InputAction Tool5 => m_Wrapper.m_Player_Tool5;

		public InputAction Tool6 => m_Wrapper.m_Player_Tool6;

		public InputAction Tool7 => m_Wrapper.m_Player_Tool7;

		public InputAction Tool8 => m_Wrapper.m_Player_Tool8;

		public InputAction Tool9 => m_Wrapper.m_Player_Tool9;

		public InputAction Tool10 => m_Wrapper.m_Player_Tool10;

		public InputAction ToolModeChange => m_Wrapper.m_Player_ToolModeChange;

		public InputAction LowerCrouch => m_Wrapper.m_Player_LowerCrouch;

		public InputAction RaiseCrouch => m_Wrapper.m_Player_RaiseCrouch;

		public InputAction ToggleTransparent => m_Wrapper.m_Player_ToggleTransparent;

		public bool enabled => Get().enabled;

		public PlayerActions(SMAActions wrapper)
		{
			m_Wrapper = wrapper;
		}

		public InputActionMap Get()
		{
			return m_Wrapper.m_Player;
		}

		public void Enable()
		{
			Get().Enable();
		}

		public void Disable()
		{
			Get().Disable();
		}

		public static implicit operator InputActionMap(PlayerActions set)
		{
			return set.Get();
		}

		public void AddCallbacks(IPlayerActions instance)
		{
			if (instance != null && !m_Wrapper.m_PlayerActionsCallbackInterfaces.Contains(instance))
			{
				m_Wrapper.m_PlayerActionsCallbackInterfaces.Add(instance);
				Look.started += instance.OnLook;
				Look.performed += instance.OnLook;
				Look.canceled += instance.OnLook;
				Walk.started += instance.OnWalk;
				Walk.performed += instance.OnWalk;
				Walk.canceled += instance.OnWalk;
				MainPanel.started += instance.OnMainPanel;
				MainPanel.performed += instance.OnMainPanel;
				MainPanel.canceled += instance.OnMainPanel;
				Interact.started += instance.OnInteract;
				Interact.performed += instance.OnInteract;
				Interact.canceled += instance.OnInteract;
				AnalogueSlider.started += instance.OnAnalogueSlider;
				AnalogueSlider.performed += instance.OnAnalogueSlider;
				AnalogueSlider.canceled += instance.OnAnalogueSlider;
				HoldToGrab.started += instance.OnHoldToGrab;
				HoldToGrab.performed += instance.OnHoldToGrab;
				HoldToGrab.canceled += instance.OnHoldToGrab;
				HoldToLook.started += instance.OnHoldToLook;
				HoldToLook.performed += instance.OnHoldToLook;
				HoldToLook.canceled += instance.OnHoldToLook;
				HoldToCrouch.started += instance.OnHoldToCrouch;
				HoldToCrouch.performed += instance.OnHoldToCrouch;
				HoldToCrouch.canceled += instance.OnHoldToCrouch;
				HoldToFast.started += instance.OnHoldToFast;
				HoldToFast.performed += instance.OnHoldToFast;
				HoldToFast.canceled += instance.OnHoldToFast;
				HoldToSlow.started += instance.OnHoldToSlow;
				HoldToSlow.performed += instance.OnHoldToSlow;
				HoldToSlow.canceled += instance.OnHoldToSlow;
				HoldToSyncBodyAndHead.started += instance.OnHoldToSyncBodyAndHead;
				HoldToSyncBodyAndHead.performed += instance.OnHoldToSyncBodyAndHead;
				HoldToSyncBodyAndHead.canceled += instance.OnHoldToSyncBodyAndHead;
				ToggleClothing.started += instance.OnToggleClothing;
				ToggleClothing.performed += instance.OnToggleClothing;
				ToggleClothing.canceled += instance.OnToggleClothing;
				ToggleObjectives.started += instance.OnToggleObjectives;
				ToggleObjectives.performed += instance.OnToggleObjectives;
				ToggleObjectives.canceled += instance.OnToggleObjectives;
				Tool1.started += instance.OnTool1;
				Tool1.performed += instance.OnTool1;
				Tool1.canceled += instance.OnTool1;
				Tool2.started += instance.OnTool2;
				Tool2.performed += instance.OnTool2;
				Tool2.canceled += instance.OnTool2;
				Tool3.started += instance.OnTool3;
				Tool3.performed += instance.OnTool3;
				Tool3.canceled += instance.OnTool3;
				Tool4.started += instance.OnTool4;
				Tool4.performed += instance.OnTool4;
				Tool4.canceled += instance.OnTool4;
				Tool5.started += instance.OnTool5;
				Tool5.performed += instance.OnTool5;
				Tool5.canceled += instance.OnTool5;
				Tool6.started += instance.OnTool6;
				Tool6.performed += instance.OnTool6;
				Tool6.canceled += instance.OnTool6;
				Tool7.started += instance.OnTool7;
				Tool7.performed += instance.OnTool7;
				Tool7.canceled += instance.OnTool7;
				Tool8.started += instance.OnTool8;
				Tool8.performed += instance.OnTool8;
				Tool8.canceled += instance.OnTool8;
				Tool9.started += instance.OnTool9;
				Tool9.performed += instance.OnTool9;
				Tool9.canceled += instance.OnTool9;
				Tool10.started += instance.OnTool10;
				Tool10.performed += instance.OnTool10;
				Tool10.canceled += instance.OnTool10;
				ToolModeChange.started += instance.OnToolModeChange;
				ToolModeChange.performed += instance.OnToolModeChange;
				ToolModeChange.canceled += instance.OnToolModeChange;
				LowerCrouch.started += instance.OnLowerCrouch;
				LowerCrouch.performed += instance.OnLowerCrouch;
				LowerCrouch.canceled += instance.OnLowerCrouch;
				RaiseCrouch.started += instance.OnRaiseCrouch;
				RaiseCrouch.performed += instance.OnRaiseCrouch;
				RaiseCrouch.canceled += instance.OnRaiseCrouch;
				ToggleTransparent.started += instance.OnToggleTransparent;
				ToggleTransparent.performed += instance.OnToggleTransparent;
				ToggleTransparent.canceled += instance.OnToggleTransparent;
			}
		}

		private void UnregisterCallbacks(IPlayerActions instance)
		{
			Look.started -= instance.OnLook;
			Look.performed -= instance.OnLook;
			Look.canceled -= instance.OnLook;
			Walk.started -= instance.OnWalk;
			Walk.performed -= instance.OnWalk;
			Walk.canceled -= instance.OnWalk;
			MainPanel.started -= instance.OnMainPanel;
			MainPanel.performed -= instance.OnMainPanel;
			MainPanel.canceled -= instance.OnMainPanel;
			Interact.started -= instance.OnInteract;
			Interact.performed -= instance.OnInteract;
			Interact.canceled -= instance.OnInteract;
			AnalogueSlider.started -= instance.OnAnalogueSlider;
			AnalogueSlider.performed -= instance.OnAnalogueSlider;
			AnalogueSlider.canceled -= instance.OnAnalogueSlider;
			HoldToGrab.started -= instance.OnHoldToGrab;
			HoldToGrab.performed -= instance.OnHoldToGrab;
			HoldToGrab.canceled -= instance.OnHoldToGrab;
			HoldToLook.started -= instance.OnHoldToLook;
			HoldToLook.performed -= instance.OnHoldToLook;
			HoldToLook.canceled -= instance.OnHoldToLook;
			HoldToCrouch.started -= instance.OnHoldToCrouch;
			HoldToCrouch.performed -= instance.OnHoldToCrouch;
			HoldToCrouch.canceled -= instance.OnHoldToCrouch;
			HoldToFast.started -= instance.OnHoldToFast;
			HoldToFast.performed -= instance.OnHoldToFast;
			HoldToFast.canceled -= instance.OnHoldToFast;
			HoldToSlow.started -= instance.OnHoldToSlow;
			HoldToSlow.performed -= instance.OnHoldToSlow;
			HoldToSlow.canceled -= instance.OnHoldToSlow;
			HoldToSyncBodyAndHead.started -= instance.OnHoldToSyncBodyAndHead;
			HoldToSyncBodyAndHead.performed -= instance.OnHoldToSyncBodyAndHead;
			HoldToSyncBodyAndHead.canceled -= instance.OnHoldToSyncBodyAndHead;
			ToggleClothing.started -= instance.OnToggleClothing;
			ToggleClothing.performed -= instance.OnToggleClothing;
			ToggleClothing.canceled -= instance.OnToggleClothing;
			ToggleObjectives.started -= instance.OnToggleObjectives;
			ToggleObjectives.performed -= instance.OnToggleObjectives;
			ToggleObjectives.canceled -= instance.OnToggleObjectives;
			Tool1.started -= instance.OnTool1;
			Tool1.performed -= instance.OnTool1;
			Tool1.canceled -= instance.OnTool1;
			Tool2.started -= instance.OnTool2;
			Tool2.performed -= instance.OnTool2;
			Tool2.canceled -= instance.OnTool2;
			Tool3.started -= instance.OnTool3;
			Tool3.performed -= instance.OnTool3;
			Tool3.canceled -= instance.OnTool3;
			Tool4.started -= instance.OnTool4;
			Tool4.performed -= instance.OnTool4;
			Tool4.canceled -= instance.OnTool4;
			Tool5.started -= instance.OnTool5;
			Tool5.performed -= instance.OnTool5;
			Tool5.canceled -= instance.OnTool5;
			Tool6.started -= instance.OnTool6;
			Tool6.performed -= instance.OnTool6;
			Tool6.canceled -= instance.OnTool6;
			Tool7.started -= instance.OnTool7;
			Tool7.performed -= instance.OnTool7;
			Tool7.canceled -= instance.OnTool7;
			Tool8.started -= instance.OnTool8;
			Tool8.performed -= instance.OnTool8;
			Tool8.canceled -= instance.OnTool8;
			Tool9.started -= instance.OnTool9;
			Tool9.performed -= instance.OnTool9;
			Tool9.canceled -= instance.OnTool9;
			Tool10.started -= instance.OnTool10;
			Tool10.performed -= instance.OnTool10;
			Tool10.canceled -= instance.OnTool10;
			ToolModeChange.started -= instance.OnToolModeChange;
			ToolModeChange.performed -= instance.OnToolModeChange;
			ToolModeChange.canceled -= instance.OnToolModeChange;
			LowerCrouch.started -= instance.OnLowerCrouch;
			LowerCrouch.performed -= instance.OnLowerCrouch;
			LowerCrouch.canceled -= instance.OnLowerCrouch;
			RaiseCrouch.started -= instance.OnRaiseCrouch;
			RaiseCrouch.performed -= instance.OnRaiseCrouch;
			RaiseCrouch.canceled -= instance.OnRaiseCrouch;
			ToggleTransparent.started -= instance.OnToggleTransparent;
			ToggleTransparent.performed -= instance.OnToggleTransparent;
			ToggleTransparent.canceled -= instance.OnToggleTransparent;
		}

		public void RemoveCallbacks(IPlayerActions instance)
		{
			if (m_Wrapper.m_PlayerActionsCallbackInterfaces.Remove(instance))
			{
				UnregisterCallbacks(instance);
			}
		}

		public void SetCallbacks(IPlayerActions instance)
		{
			foreach (IPlayerActions playerActionsCallbackInterface in m_Wrapper.m_PlayerActionsCallbackInterfaces)
			{
				UnregisterCallbacks(playerActionsCallbackInterface);
			}
			m_Wrapper.m_PlayerActionsCallbackInterfaces.Clear();
			AddCallbacks(instance);
		}
	}

	public struct EditPoseActions
	{
		private SMAActions m_Wrapper;

		public InputAction Interact => m_Wrapper.m_EditPose_Interact;

		public InputAction SelectBone => m_Wrapper.m_EditPose_SelectBone;

		public InputAction HoldToDisableIKs => m_Wrapper.m_EditPose_HoldToDisableIKs;

		public InputAction SwitchToRotate => m_Wrapper.m_EditPose_SwitchToRotate;

		public InputAction SwitchToMove => m_Wrapper.m_EditPose_SwitchToMove;

		public InputAction SwitchToScale_hidden => m_Wrapper.m_EditPose_SwitchToScale_hidden;

		public InputAction Undo => m_Wrapper.m_EditPose_Undo;

		public InputAction Redo => m_Wrapper.m_EditPose_Redo;

		public bool enabled => Get().enabled;

		public EditPoseActions(SMAActions wrapper)
		{
			m_Wrapper = wrapper;
		}

		public InputActionMap Get()
		{
			return m_Wrapper.m_EditPose;
		}

		public void Enable()
		{
			Get().Enable();
		}

		public void Disable()
		{
			Get().Disable();
		}

		public static implicit operator InputActionMap(EditPoseActions set)
		{
			return set.Get();
		}

		public void AddCallbacks(IEditPoseActions instance)
		{
			if (instance != null && !m_Wrapper.m_EditPoseActionsCallbackInterfaces.Contains(instance))
			{
				m_Wrapper.m_EditPoseActionsCallbackInterfaces.Add(instance);
				Interact.started += instance.OnInteract;
				Interact.performed += instance.OnInteract;
				Interact.canceled += instance.OnInteract;
				SelectBone.started += instance.OnSelectBone;
				SelectBone.performed += instance.OnSelectBone;
				SelectBone.canceled += instance.OnSelectBone;
				HoldToDisableIKs.started += instance.OnHoldToDisableIKs;
				HoldToDisableIKs.performed += instance.OnHoldToDisableIKs;
				HoldToDisableIKs.canceled += instance.OnHoldToDisableIKs;
				SwitchToRotate.started += instance.OnSwitchToRotate;
				SwitchToRotate.performed += instance.OnSwitchToRotate;
				SwitchToRotate.canceled += instance.OnSwitchToRotate;
				SwitchToMove.started += instance.OnSwitchToMove;
				SwitchToMove.performed += instance.OnSwitchToMove;
				SwitchToMove.canceled += instance.OnSwitchToMove;
				SwitchToScale_hidden.started += instance.OnSwitchToScale_hidden;
				SwitchToScale_hidden.performed += instance.OnSwitchToScale_hidden;
				SwitchToScale_hidden.canceled += instance.OnSwitchToScale_hidden;
				Undo.started += instance.OnUndo;
				Undo.performed += instance.OnUndo;
				Undo.canceled += instance.OnUndo;
				Redo.started += instance.OnRedo;
				Redo.performed += instance.OnRedo;
				Redo.canceled += instance.OnRedo;
			}
		}

		private void UnregisterCallbacks(IEditPoseActions instance)
		{
			Interact.started -= instance.OnInteract;
			Interact.performed -= instance.OnInteract;
			Interact.canceled -= instance.OnInteract;
			SelectBone.started -= instance.OnSelectBone;
			SelectBone.performed -= instance.OnSelectBone;
			SelectBone.canceled -= instance.OnSelectBone;
			HoldToDisableIKs.started -= instance.OnHoldToDisableIKs;
			HoldToDisableIKs.performed -= instance.OnHoldToDisableIKs;
			HoldToDisableIKs.canceled -= instance.OnHoldToDisableIKs;
			SwitchToRotate.started -= instance.OnSwitchToRotate;
			SwitchToRotate.performed -= instance.OnSwitchToRotate;
			SwitchToRotate.canceled -= instance.OnSwitchToRotate;
			SwitchToMove.started -= instance.OnSwitchToMove;
			SwitchToMove.performed -= instance.OnSwitchToMove;
			SwitchToMove.canceled -= instance.OnSwitchToMove;
			SwitchToScale_hidden.started -= instance.OnSwitchToScale_hidden;
			SwitchToScale_hidden.performed -= instance.OnSwitchToScale_hidden;
			SwitchToScale_hidden.canceled -= instance.OnSwitchToScale_hidden;
			Undo.started -= instance.OnUndo;
			Undo.performed -= instance.OnUndo;
			Undo.canceled -= instance.OnUndo;
			Redo.started -= instance.OnRedo;
			Redo.performed -= instance.OnRedo;
			Redo.canceled -= instance.OnRedo;
		}

		public void RemoveCallbacks(IEditPoseActions instance)
		{
			if (m_Wrapper.m_EditPoseActionsCallbackInterfaces.Remove(instance))
			{
				UnregisterCallbacks(instance);
			}
		}

		public void SetCallbacks(IEditPoseActions instance)
		{
			foreach (IEditPoseActions editPoseActionsCallbackInterface in m_Wrapper.m_EditPoseActionsCallbackInterfaces)
			{
				UnregisterCallbacks(editPoseActionsCallbackInterface);
			}
			m_Wrapper.m_EditPoseActionsCallbackInterfaces.Clear();
			AddCallbacks(instance);
		}
	}

	public struct EditPoseCamActions
	{
		private SMAActions m_Wrapper;

		public InputAction Fly => m_Wrapper.m_EditPoseCam_Fly;

		public InputAction Look => m_Wrapper.m_EditPoseCam_Look;

		public InputAction Zoom => m_Wrapper.m_EditPoseCam_Zoom;

		public InputAction LookAround => m_Wrapper.m_EditPoseCam_LookAround;

		public InputAction Pan => m_Wrapper.m_EditPoseCam_Pan;

		public InputAction FlyUp => m_Wrapper.m_EditPoseCam_FlyUp;

		public InputAction FlyDown => m_Wrapper.m_EditPoseCam_FlyDown;

		public InputAction FlyFaster => m_Wrapper.m_EditPoseCam_FlyFaster;

		public InputAction FlySlower => m_Wrapper.m_EditPoseCam_FlySlower;

		public InputAction FocusCamera => m_Wrapper.m_EditPoseCam_FocusCamera;

		public InputAction Orbit => m_Wrapper.m_EditPoseCam_Orbit;

		public InputAction Snap_Hidden => m_Wrapper.m_EditPoseCam_Snap_Hidden;

		public bool enabled => Get().enabled;

		public EditPoseCamActions(SMAActions wrapper)
		{
			m_Wrapper = wrapper;
		}

		public InputActionMap Get()
		{
			return m_Wrapper.m_EditPoseCam;
		}

		public void Enable()
		{
			Get().Enable();
		}

		public void Disable()
		{
			Get().Disable();
		}

		public static implicit operator InputActionMap(EditPoseCamActions set)
		{
			return set.Get();
		}

		public void AddCallbacks(IEditPoseCamActions instance)
		{
			if (instance != null && !m_Wrapper.m_EditPoseCamActionsCallbackInterfaces.Contains(instance))
			{
				m_Wrapper.m_EditPoseCamActionsCallbackInterfaces.Add(instance);
				Fly.started += instance.OnFly;
				Fly.performed += instance.OnFly;
				Fly.canceled += instance.OnFly;
				Look.started += instance.OnLook;
				Look.performed += instance.OnLook;
				Look.canceled += instance.OnLook;
				Zoom.started += instance.OnZoom;
				Zoom.performed += instance.OnZoom;
				Zoom.canceled += instance.OnZoom;
				LookAround.started += instance.OnLookAround;
				LookAround.performed += instance.OnLookAround;
				LookAround.canceled += instance.OnLookAround;
				Pan.started += instance.OnPan;
				Pan.performed += instance.OnPan;
				Pan.canceled += instance.OnPan;
				FlyUp.started += instance.OnFlyUp;
				FlyUp.performed += instance.OnFlyUp;
				FlyUp.canceled += instance.OnFlyUp;
				FlyDown.started += instance.OnFlyDown;
				FlyDown.performed += instance.OnFlyDown;
				FlyDown.canceled += instance.OnFlyDown;
				FlyFaster.started += instance.OnFlyFaster;
				FlyFaster.performed += instance.OnFlyFaster;
				FlyFaster.canceled += instance.OnFlyFaster;
				FlySlower.started += instance.OnFlySlower;
				FlySlower.performed += instance.OnFlySlower;
				FlySlower.canceled += instance.OnFlySlower;
				FocusCamera.started += instance.OnFocusCamera;
				FocusCamera.performed += instance.OnFocusCamera;
				FocusCamera.canceled += instance.OnFocusCamera;
				Orbit.started += instance.OnOrbit;
				Orbit.performed += instance.OnOrbit;
				Orbit.canceled += instance.OnOrbit;
				Snap_Hidden.started += instance.OnSnap_Hidden;
				Snap_Hidden.performed += instance.OnSnap_Hidden;
				Snap_Hidden.canceled += instance.OnSnap_Hidden;
			}
		}

		private void UnregisterCallbacks(IEditPoseCamActions instance)
		{
			Fly.started -= instance.OnFly;
			Fly.performed -= instance.OnFly;
			Fly.canceled -= instance.OnFly;
			Look.started -= instance.OnLook;
			Look.performed -= instance.OnLook;
			Look.canceled -= instance.OnLook;
			Zoom.started -= instance.OnZoom;
			Zoom.performed -= instance.OnZoom;
			Zoom.canceled -= instance.OnZoom;
			LookAround.started -= instance.OnLookAround;
			LookAround.performed -= instance.OnLookAround;
			LookAround.canceled -= instance.OnLookAround;
			Pan.started -= instance.OnPan;
			Pan.performed -= instance.OnPan;
			Pan.canceled -= instance.OnPan;
			FlyUp.started -= instance.OnFlyUp;
			FlyUp.performed -= instance.OnFlyUp;
			FlyUp.canceled -= instance.OnFlyUp;
			FlyDown.started -= instance.OnFlyDown;
			FlyDown.performed -= instance.OnFlyDown;
			FlyDown.canceled -= instance.OnFlyDown;
			FlyFaster.started -= instance.OnFlyFaster;
			FlyFaster.performed -= instance.OnFlyFaster;
			FlyFaster.canceled -= instance.OnFlyFaster;
			FlySlower.started -= instance.OnFlySlower;
			FlySlower.performed -= instance.OnFlySlower;
			FlySlower.canceled -= instance.OnFlySlower;
			FocusCamera.started -= instance.OnFocusCamera;
			FocusCamera.performed -= instance.OnFocusCamera;
			FocusCamera.canceled -= instance.OnFocusCamera;
			Orbit.started -= instance.OnOrbit;
			Orbit.performed -= instance.OnOrbit;
			Orbit.canceled -= instance.OnOrbit;
			Snap_Hidden.started -= instance.OnSnap_Hidden;
			Snap_Hidden.performed -= instance.OnSnap_Hidden;
			Snap_Hidden.canceled -= instance.OnSnap_Hidden;
		}

		public void RemoveCallbacks(IEditPoseCamActions instance)
		{
			if (m_Wrapper.m_EditPoseCamActionsCallbackInterfaces.Remove(instance))
			{
				UnregisterCallbacks(instance);
			}
		}

		public void SetCallbacks(IEditPoseCamActions instance)
		{
			foreach (IEditPoseCamActions editPoseCamActionsCallbackInterface in m_Wrapper.m_EditPoseCamActionsCallbackInterfaces)
			{
				UnregisterCallbacks(editPoseCamActionsCallbackInterface);
			}
			m_Wrapper.m_EditPoseCamActionsCallbackInterfaces.Clear();
			AddCallbacks(instance);
		}
	}

	public struct UIActions
	{
		private SMAActions m_Wrapper;

		public InputAction Submit => m_Wrapper.m_UI_Submit;

		public InputAction Submit2 => m_Wrapper.m_UI_Submit2;

		public InputAction Cancel => m_Wrapper.m_UI_Cancel;

		public InputAction Click_hidden => m_Wrapper.m_UI_Click_hidden;

		public bool enabled => Get().enabled;

		public UIActions(SMAActions wrapper)
		{
			m_Wrapper = wrapper;
		}

		public InputActionMap Get()
		{
			return m_Wrapper.m_UI;
		}

		public void Enable()
		{
			Get().Enable();
		}

		public void Disable()
		{
			Get().Disable();
		}

		public static implicit operator InputActionMap(UIActions set)
		{
			return set.Get();
		}

		public void AddCallbacks(IUIActions instance)
		{
			if (instance != null && !m_Wrapper.m_UIActionsCallbackInterfaces.Contains(instance))
			{
				m_Wrapper.m_UIActionsCallbackInterfaces.Add(instance);
				Submit.started += instance.OnSubmit;
				Submit.performed += instance.OnSubmit;
				Submit.canceled += instance.OnSubmit;
				Submit2.started += instance.OnSubmit2;
				Submit2.performed += instance.OnSubmit2;
				Submit2.canceled += instance.OnSubmit2;
				Cancel.started += instance.OnCancel;
				Cancel.performed += instance.OnCancel;
				Cancel.canceled += instance.OnCancel;
				Click_hidden.started += instance.OnClick_hidden;
				Click_hidden.performed += instance.OnClick_hidden;
				Click_hidden.canceled += instance.OnClick_hidden;
			}
		}

		private void UnregisterCallbacks(IUIActions instance)
		{
			Submit.started -= instance.OnSubmit;
			Submit.performed -= instance.OnSubmit;
			Submit.canceled -= instance.OnSubmit;
			Submit2.started -= instance.OnSubmit2;
			Submit2.performed -= instance.OnSubmit2;
			Submit2.canceled -= instance.OnSubmit2;
			Cancel.started -= instance.OnCancel;
			Cancel.performed -= instance.OnCancel;
			Cancel.canceled -= instance.OnCancel;
			Click_hidden.started -= instance.OnClick_hidden;
			Click_hidden.performed -= instance.OnClick_hidden;
			Click_hidden.canceled -= instance.OnClick_hidden;
		}

		public void RemoveCallbacks(IUIActions instance)
		{
			if (m_Wrapper.m_UIActionsCallbackInterfaces.Remove(instance))
			{
				UnregisterCallbacks(instance);
			}
		}

		public void SetCallbacks(IUIActions instance)
		{
			foreach (IUIActions uIActionsCallbackInterface in m_Wrapper.m_UIActionsCallbackInterfaces)
			{
				UnregisterCallbacks(uIActionsCallbackInterface);
			}
			m_Wrapper.m_UIActionsCallbackInterfaces.Clear();
			AddCallbacks(instance);
		}
	}

	public struct DialogueSystemActions
	{
		private SMAActions m_Wrapper;

		public InputAction TogglePanel => m_Wrapper.m_DialogueSystem_TogglePanel;

		public InputAction FastForward => m_Wrapper.m_DialogueSystem_FastForward;

		public bool enabled => Get().enabled;

		public DialogueSystemActions(SMAActions wrapper)
		{
			m_Wrapper = wrapper;
		}

		public InputActionMap Get()
		{
			return m_Wrapper.m_DialogueSystem;
		}

		public void Enable()
		{
			Get().Enable();
		}

		public void Disable()
		{
			Get().Disable();
		}

		public static implicit operator InputActionMap(DialogueSystemActions set)
		{
			return set.Get();
		}

		public void AddCallbacks(IDialogueSystemActions instance)
		{
			if (instance != null && !m_Wrapper.m_DialogueSystemActionsCallbackInterfaces.Contains(instance))
			{
				m_Wrapper.m_DialogueSystemActionsCallbackInterfaces.Add(instance);
				TogglePanel.started += instance.OnTogglePanel;
				TogglePanel.performed += instance.OnTogglePanel;
				TogglePanel.canceled += instance.OnTogglePanel;
				FastForward.started += instance.OnFastForward;
				FastForward.performed += instance.OnFastForward;
				FastForward.canceled += instance.OnFastForward;
			}
		}

		private void UnregisterCallbacks(IDialogueSystemActions instance)
		{
			TogglePanel.started -= instance.OnTogglePanel;
			TogglePanel.performed -= instance.OnTogglePanel;
			TogglePanel.canceled -= instance.OnTogglePanel;
			FastForward.started -= instance.OnFastForward;
			FastForward.performed -= instance.OnFastForward;
			FastForward.canceled -= instance.OnFastForward;
		}

		public void RemoveCallbacks(IDialogueSystemActions instance)
		{
			if (m_Wrapper.m_DialogueSystemActionsCallbackInterfaces.Remove(instance))
			{
				UnregisterCallbacks(instance);
			}
		}

		public void SetCallbacks(IDialogueSystemActions instance)
		{
			foreach (IDialogueSystemActions dialogueSystemActionsCallbackInterface in m_Wrapper.m_DialogueSystemActionsCallbackInterfaces)
			{
				UnregisterCallbacks(dialogueSystemActionsCallbackInterface);
			}
			m_Wrapper.m_DialogueSystemActionsCallbackInterfaces.Clear();
			AddCallbacks(instance);
		}
	}

	public interface IPlayerActions
	{
		void OnLook(InputAction.CallbackContext context);

		void OnWalk(InputAction.CallbackContext context);

		void OnMainPanel(InputAction.CallbackContext context);

		void OnInteract(InputAction.CallbackContext context);

		void OnAnalogueSlider(InputAction.CallbackContext context);

		void OnHoldToGrab(InputAction.CallbackContext context);

		void OnHoldToLook(InputAction.CallbackContext context);

		void OnHoldToCrouch(InputAction.CallbackContext context);

		void OnHoldToFast(InputAction.CallbackContext context);

		void OnHoldToSlow(InputAction.CallbackContext context);

		void OnHoldToSyncBodyAndHead(InputAction.CallbackContext context);

		void OnToggleClothing(InputAction.CallbackContext context);

		void OnToggleObjectives(InputAction.CallbackContext context);

		void OnTool1(InputAction.CallbackContext context);

		void OnTool2(InputAction.CallbackContext context);

		void OnTool3(InputAction.CallbackContext context);

		void OnTool4(InputAction.CallbackContext context);

		void OnTool5(InputAction.CallbackContext context);

		void OnTool6(InputAction.CallbackContext context);

		void OnTool7(InputAction.CallbackContext context);

		void OnTool8(InputAction.CallbackContext context);

		void OnTool9(InputAction.CallbackContext context);

		void OnTool10(InputAction.CallbackContext context);

		void OnToolModeChange(InputAction.CallbackContext context);

		void OnLowerCrouch(InputAction.CallbackContext context);

		void OnRaiseCrouch(InputAction.CallbackContext context);

		void OnToggleTransparent(InputAction.CallbackContext context);
	}

	public interface IEditPoseActions
	{
		void OnInteract(InputAction.CallbackContext context);

		void OnSelectBone(InputAction.CallbackContext context);

		void OnHoldToDisableIKs(InputAction.CallbackContext context);

		void OnSwitchToRotate(InputAction.CallbackContext context);

		void OnSwitchToMove(InputAction.CallbackContext context);

		void OnSwitchToScale_hidden(InputAction.CallbackContext context);

		void OnUndo(InputAction.CallbackContext context);

		void OnRedo(InputAction.CallbackContext context);
	}

	public interface IEditPoseCamActions
	{
		void OnFly(InputAction.CallbackContext context);

		void OnLook(InputAction.CallbackContext context);

		void OnZoom(InputAction.CallbackContext context);

		void OnLookAround(InputAction.CallbackContext context);

		void OnPan(InputAction.CallbackContext context);

		void OnFlyUp(InputAction.CallbackContext context);

		void OnFlyDown(InputAction.CallbackContext context);

		void OnFlyFaster(InputAction.CallbackContext context);

		void OnFlySlower(InputAction.CallbackContext context);

		void OnFocusCamera(InputAction.CallbackContext context);

		void OnOrbit(InputAction.CallbackContext context);

		void OnSnap_Hidden(InputAction.CallbackContext context);
	}

	public interface IUIActions
	{
		void OnSubmit(InputAction.CallbackContext context);

		void OnSubmit2(InputAction.CallbackContext context);

		void OnCancel(InputAction.CallbackContext context);

		void OnClick_hidden(InputAction.CallbackContext context);
	}

	public interface IDialogueSystemActions
	{
		void OnTogglePanel(InputAction.CallbackContext context);

		void OnFastForward(InputAction.CallbackContext context);
	}

	private readonly InputActionMap m_Player;

	private List<IPlayerActions> m_PlayerActionsCallbackInterfaces = new List<IPlayerActions>();

	private readonly InputAction m_Player_Look;

	private readonly InputAction m_Player_Walk;

	private readonly InputAction m_Player_MainPanel;

	private readonly InputAction m_Player_Interact;

	private readonly InputAction m_Player_AnalogueSlider;

	private readonly InputAction m_Player_HoldToGrab;

	private readonly InputAction m_Player_HoldToLook;

	private readonly InputAction m_Player_HoldToCrouch;

	private readonly InputAction m_Player_HoldToFast;

	private readonly InputAction m_Player_HoldToSlow;

	private readonly InputAction m_Player_HoldToSyncBodyAndHead;

	private readonly InputAction m_Player_ToggleClothing;

	private readonly InputAction m_Player_ToggleObjectives;

	private readonly InputAction m_Player_Tool1;

	private readonly InputAction m_Player_Tool2;

	private readonly InputAction m_Player_Tool3;

	private readonly InputAction m_Player_Tool4;

	private readonly InputAction m_Player_Tool5;

	private readonly InputAction m_Player_Tool6;

	private readonly InputAction m_Player_Tool7;

	private readonly InputAction m_Player_Tool8;

	private readonly InputAction m_Player_Tool9;

	private readonly InputAction m_Player_Tool10;

	private readonly InputAction m_Player_ToolModeChange;

	private readonly InputAction m_Player_LowerCrouch;

	private readonly InputAction m_Player_RaiseCrouch;

	private readonly InputAction m_Player_ToggleTransparent;

	private readonly InputActionMap m_EditPose;

	private List<IEditPoseActions> m_EditPoseActionsCallbackInterfaces = new List<IEditPoseActions>();

	private readonly InputAction m_EditPose_Interact;

	private readonly InputAction m_EditPose_SelectBone;

	private readonly InputAction m_EditPose_HoldToDisableIKs;

	private readonly InputAction m_EditPose_SwitchToRotate;

	private readonly InputAction m_EditPose_SwitchToMove;

	private readonly InputAction m_EditPose_SwitchToScale_hidden;

	private readonly InputAction m_EditPose_Undo;

	private readonly InputAction m_EditPose_Redo;

	private readonly InputActionMap m_EditPoseCam;

	private List<IEditPoseCamActions> m_EditPoseCamActionsCallbackInterfaces = new List<IEditPoseCamActions>();

	private readonly InputAction m_EditPoseCam_Fly;

	private readonly InputAction m_EditPoseCam_Look;

	private readonly InputAction m_EditPoseCam_Zoom;

	private readonly InputAction m_EditPoseCam_LookAround;

	private readonly InputAction m_EditPoseCam_Pan;

	private readonly InputAction m_EditPoseCam_FlyUp;

	private readonly InputAction m_EditPoseCam_FlyDown;

	private readonly InputAction m_EditPoseCam_FlyFaster;

	private readonly InputAction m_EditPoseCam_FlySlower;

	private readonly InputAction m_EditPoseCam_FocusCamera;

	private readonly InputAction m_EditPoseCam_Orbit;

	private readonly InputAction m_EditPoseCam_Snap_Hidden;

	private readonly InputActionMap m_UI;

	private List<IUIActions> m_UIActionsCallbackInterfaces = new List<IUIActions>();

	private readonly InputAction m_UI_Submit;

	private readonly InputAction m_UI_Submit2;

	private readonly InputAction m_UI_Cancel;

	private readonly InputAction m_UI_Click_hidden;

	private readonly InputActionMap m_DialogueSystem;

	private List<IDialogueSystemActions> m_DialogueSystemActionsCallbackInterfaces = new List<IDialogueSystemActions>();

	private readonly InputAction m_DialogueSystem_TogglePanel;

	private readonly InputAction m_DialogueSystem_FastForward;

	private int m_KeyboardandMouseSchemeIndex = -1;

	public InputActionAsset asset { get; }

	public InputBinding? bindingMask
	{
		get
		{
			return asset.bindingMask;
		}
		set
		{
			asset.bindingMask = value;
		}
	}

	public ReadOnlyArray<InputDevice>? devices
	{
		get
		{
			return asset.devices;
		}
		set
		{
			asset.devices = value;
		}
	}

	public ReadOnlyArray<InputControlScheme> controlSchemes => asset.controlSchemes;

	public IEnumerable<InputBinding> bindings => asset.bindings;

	public PlayerActions Player => new PlayerActions(this);

	public EditPoseActions EditPose => new EditPoseActions(this);

	public EditPoseCamActions EditPoseCam => new EditPoseCamActions(this);

	public UIActions UI => new UIActions(this);

	public DialogueSystemActions DialogueSystem => new DialogueSystemActions(this);

	public InputControlScheme KeyboardandMouseScheme
	{
		get
		{
			if (m_KeyboardandMouseSchemeIndex == -1)
			{
				m_KeyboardandMouseSchemeIndex = asset.FindControlSchemeIndex("Keyboard and Mouse");
			}
			return asset.controlSchemes[m_KeyboardandMouseSchemeIndex];
		}
	}

	public SMAActions()
	{
		asset = InputActionAsset.FromJson("{\n    \"name\": \"SMA Actions\",\n    \"maps\": [\n        {\n            \"name\": \"Player\",\n            \"id\": \"42de3cbc-d3c7-4967-aaba-1aded80ca219\",\n            \"actions\": [\n                {\n                    \"name\": \"Look\",\n                    \"type\": \"Value\",\n                    \"id\": \"acd94953-a707-4b1f-8762-8328045dcdf6\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Walk\",\n                    \"type\": \"Value\",\n                    \"id\": \"8f336a7b-0197-4356-bd82-ac5b1dc0c4b5\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"MainPanel\",\n                    \"type\": \"Button\",\n                    \"id\": \"9ef838d5-1fac-4189-8e44-415648b5a0fd\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Interact\",\n                    \"type\": \"Button\",\n                    \"id\": \"7a4ca1aa-8b5e-4c8e-8cac-8e67686abc33\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"AnalogueSlider\",\n                    \"type\": \"Value\",\n                    \"id\": \"2d43ad36-d03c-4357-8220-5e6ab68accb6\",\n                    \"expectedControlType\": \"Axis\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"HoldToGrab\",\n                    \"type\": \"Button\",\n                    \"id\": \"54afcd8a-ee47-49c9-b27a-cdf3de4a692a\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"HoldToLook\",\n                    \"type\": \"Button\",\n                    \"id\": \"1632c8b1-e5f7-422e-b2e7-1a747ee3ccc5\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"HoldToCrouch\",\n                    \"type\": \"Button\",\n                    \"id\": \"09537fdf-e51d-4672-ad92-51c292a50a77\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"HoldToFast\",\n                    \"type\": \"Button\",\n                    \"id\": \"ad6cfb8d-f33a-41f8-bb79-5aa05a5e47e4\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"HoldToSlow\",\n                    \"type\": \"Button\",\n                    \"id\": \"7239cc2f-a66d-4e00-9f89-3609ea63ae36\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"HoldToSyncBodyAndHead\",\n                    \"type\": \"Button\",\n                    \"id\": \"c5a18394-3741-4846-bc4d-cbc8966c940d\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ToggleClothing\",\n                    \"type\": \"Button\",\n                    \"id\": \"edb76188-8ac1-4b4c-aeef-c5b35715d02d\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ToggleObjectives\",\n                    \"type\": \"Button\",\n                    \"id\": \"c6b99c14-e12b-4a4a-83c4-c99f4ea4624f\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Tool1\",\n                    \"type\": \"Button\",\n                    \"id\": \"1d927d75-91b1-477d-8594-d2bb182389d3\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Tool2\",\n                    \"type\": \"Button\",\n                    \"id\": \"f49ffcd0-2345-4a40-803b-8924daf14670\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Tool3\",\n                    \"type\": \"Button\",\n                    \"id\": \"9f524740-1524-4683-aed4-a645eb76a84a\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Tool4\",\n                    \"type\": \"Button\",\n                    \"id\": \"2ec6dbf0-e219-48ed-8cd1-791473d058c7\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Tool5\",\n                    \"type\": \"Button\",\n                    \"id\": \"a38aaefb-2c6b-4873-a5c4-7b00451df490\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Tool6\",\n                    \"type\": \"Button\",\n                    \"id\": \"52e070ef-9dd9-459a-b083-0cfd52513f9e\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Tool7\",\n                    \"type\": \"Button\",\n                    \"id\": \"fb38c629-c3b5-415c-acd3-7478cab60c53\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Tool8\",\n                    \"type\": \"Button\",\n                    \"id\": \"1f9d1bdf-a8c0-452c-a9f3-d277319bd648\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Tool9\",\n                    \"type\": \"Button\",\n                    \"id\": \"6a752fb1-a9f1-4ff9-91a7-7464c271d998\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Tool10\",\n                    \"type\": \"Button\",\n                    \"id\": \"9ad9a0f3-63b9-4851-be1e-597d3d50fc02\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ToolModeChange\",\n                    \"type\": \"Button\",\n                    \"id\": \"02a62cb6-5b0f-49d4-915b-b469b53ae594\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"LowerCrouch\",\n                    \"type\": \"Button\",\n                    \"id\": \"61afae03-dc74-404d-9890-1284034ebba8\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"RaiseCrouch\",\n                    \"type\": \"Button\",\n                    \"id\": \"01d107fe-cbc0-45a4-82bb-4697c77caf1b\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ToggleTransparent\",\n                    \"type\": \"Button\",\n                    \"id\": \"eaf90139-4fb1-4357-a2e3-924c316ee6e3\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"WASD\",\n                    \"id\": \"86888d3c-f0ca-47ac-a7d1-9d17fb2dc21a\",\n                    \"path\": \"2DVector\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Walk\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"b8473e1b-2666-4691-a5cb-2d86b07439ef\",\n                    \"path\": \"<Keyboard>/w\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Walk\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"97440584-2d53-4700-8a4a-7f4f6fbff9da\",\n                    \"path\": \"<Keyboard>/s\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Walk\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"25efa055-0b4b-4a3f-81d5-c2b02b28295e\",\n                    \"path\": \"<Keyboard>/a\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Walk\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"d3ec4123-1228-4304-bf48-09be75d8db39\",\n                    \"path\": \"<Keyboard>/d\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Walk\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"e01c8c4b-85d0-4146-bdb4-36e6f609bbff\",\n                    \"path\": \"<Keyboard>/f\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Interact\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"4596aba6-cb25-4d6d-b603-39c2121cf84d\",\n                    \"path\": \"<Keyboard>/leftCtrl\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"HoldToCrouch\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"9dc89662-fa37-499f-aaf6-6b305ea57fd8\",\n                    \"path\": \"<Keyboard>/leftShift\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"HoldToFast\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"23772efb-75cc-41d8-aa50-b6cadf0f8aee\",\n                    \"path\": \"<Keyboard>/1\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Tool1\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"39336f50-05f7-4c57-a58b-c28ce8678256\",\n                    \"path\": \"<Keyboard>/2\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Tool2\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"317d22cc-02d3-4dc1-95d3-7df45ff8baae\",\n                    \"path\": \"<Keyboard>/3\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Tool3\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"1664e840-4607-475d-bf0b-a34e7cdbe376\",\n                    \"path\": \"<Keyboard>/4\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Tool4\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"4c109951-04ab-4d00-891b-7dcbb1a6d70a\",\n                    \"path\": \"<Keyboard>/5\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Tool5\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"13c18ff0-150e-46a4-b0bb-433c0e4d4915\",\n                    \"path\": \"<Keyboard>/6\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Tool6\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"d2990d25-2507-4584-9735-b3f364028726\",\n                    \"path\": \"<Keyboard>/7\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Tool7\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"974823f2-0064-4c87-9782-7d1a038b31a8\",\n                    \"path\": \"<Keyboard>/8\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Tool8\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"4081007c-16e3-4a5b-a84c-208bd6fe31fa\",\n                    \"path\": \"<Keyboard>/9\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Tool9\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"271e9a50-faea-47e5-9539-99f75f600079\",\n                    \"path\": \"<Keyboard>/0\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Tool10\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"a5fcd623-e78f-469d-b012-50c33fd440dc\",\n                    \"path\": \"<Keyboard>/leftAlt\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"HoldToSlow\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"f41e107d-7bcf-4523-a8df-aa6678d703fe\",\n                    \"path\": \"<Keyboard>/space\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"HoldToSyncBodyAndHead\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"8aba8f36-ec2b-488a-bc98-9c1c10659400\",\n                    \"path\": \"<Mouse>/rightButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"HoldToLook\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"e2478ac9-c07e-4759-9082-961d0ec64903\",\n                    \"path\": \"<Mouse>/leftButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"HoldToGrab\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ac69d916-05df-402d-b388-c60858f50497\",\n                    \"path\": \"<Mouse>/middleButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"ToolModeChange\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"1D Axis\",\n                    \"id\": \"6afb0821-1a26-488a-b9cf-c0b065b78f63\",\n                    \"path\": \"1DAxis\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"AnalogueSlider\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"negative\",\n                    \"id\": \"dbcf729c-c110-4a67-a049-1f85b96ea06e\",\n                    \"path\": \"<Mouse>/scroll/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"AnalogueSlider\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"positive\",\n                    \"id\": \"d2d33980-cf34-4452-aa33-e51a12ccaa23\",\n                    \"path\": \"<Mouse>/scroll/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"AnalogueSlider\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"e71a7fe5-550a-4536-93b2-cc3d559ad606\",\n                    \"path\": \"<Keyboard>/tab\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"MainPanel\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"47371098-8e32-44a7-9993-4ab45b40357a\",\n                    \"path\": \"<Keyboard>/o\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"ToggleObjectives\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"5e181022-4900-4368-8ab1-f29befebd2f6\",\n                    \"path\": \"<Keyboard>/p\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"ToggleClothing\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"2616f9c2-88ae-47b7-a840-abf7b7990f3e\",\n                    \"path\": \"<Keyboard>/c\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"LowerCrouch\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"b97cc3b7-6cfd-4447-b85f-041c16ed73da\",\n                    \"path\": \"<Keyboard>/v\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"RaiseCrouch\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"c610ed11-c2f6-4d73-a32e-3975a0ba2104\",\n                    \"path\": \"<Mouse>/delta\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Look\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"4d2c9d92-5d90-4eb4-a76f-4d45f91510d2\",\n                    \"path\": \"<Keyboard>/t\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"ToggleTransparent\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                }\n            ]\n        },\n        {\n            \"name\": \"Edit Pose\",\n            \"id\": \"96869428-eca5-446d-a77c-2f7fcab5958a\",\n            \"actions\": [\n                {\n                    \"name\": \"Interact\",\n                    \"type\": \"Button\",\n                    \"id\": \"1028ea18-909e-427f-a38c-d88682d76fbc\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"SelectBone\",\n                    \"type\": \"Button\",\n                    \"id\": \"ba271fbe-d58f-4fce-b800-c08239ea7ce6\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"HoldToDisableIKs\",\n                    \"type\": \"Button\",\n                    \"id\": \"11d584f6-5b52-4f81-b587-d565f72d9d7a\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"SwitchToRotate\",\n                    \"type\": \"Button\",\n                    \"id\": \"d8fe89f8-ca87-450c-80ab-2603b63af721\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"SwitchToMove\",\n                    \"type\": \"Button\",\n                    \"id\": \"8921bebe-cbef-46fa-b177-e362860292ae\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"SwitchToScale_hidden\",\n                    \"type\": \"Button\",\n                    \"id\": \"3749ae4a-444b-4b9a-9660-cd4aa3851a1d\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Undo\",\n                    \"type\": \"Button\",\n                    \"id\": \"cd5c2d0a-7e6d-42c6-a615-83792150c814\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Redo\",\n                    \"type\": \"Button\",\n                    \"id\": \"d2486fd5-15f9-4156-bf47-58690cf83468\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"\",\n                    \"id\": \"f99c5736-aa3c-4ef3-b967-61b9c7499a0c\",\n                    \"path\": \"<Keyboard>/leftCtrl\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"HoldToDisableIKs\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"7c2ea0ed-02be-48cf-a363-152e9df87cbf\",\n                    \"path\": \"<Keyboard>/e\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"SwitchToRotate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"b3119295-cb2f-458c-9dd2-bf9943a9e18c\",\n                    \"path\": \"<Keyboard>/w\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"SwitchToMove\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"190284e5-3d5a-4e91-839b-d8a96482a2ef\",\n                    \"path\": \"<Keyboard>/z\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Undo\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"28e49838-9102-4126-b7d0-180f0e1a7b04\",\n                    \"path\": \"<Keyboard>/y\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Redo\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"5cd3ae1b-2b33-4b6d-b262-a881a00f36e2\",\n                    \"path\": \"<Mouse>/leftButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"SelectBone\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"a44f9575-a21f-45a3-8c4a-4aded7872073\",\n                    \"path\": \"<Keyboard>/f\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Interact\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"9bc373ef-a4d4-4f5a-beb4-17336dae2b87\",\n                    \"path\": \"<Keyboard>/r\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"SwitchToScale_hidden\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                }\n            ]\n        },\n        {\n            \"name\": \"Edit Pose Cam\",\n            \"id\": \"2b156c41-491c-47d5-ad4b-c8a0d38a59b9\",\n            \"actions\": [\n                {\n                    \"name\": \"Fly\",\n                    \"type\": \"Value\",\n                    \"id\": \"ea72ae4e-780f-4936-981c-6756a1d5eea0\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Look\",\n                    \"type\": \"Value\",\n                    \"id\": \"2bbba6a7-527e-42f8-b8be-f4390d6581c5\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Zoom\",\n                    \"type\": \"Value\",\n                    \"id\": \"8a6f41b7-34b0-405f-bc84-d559b3333b60\",\n                    \"expectedControlType\": \"Axis\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Look Around\",\n                    \"type\": \"Button\",\n                    \"id\": \"03c42a95-5e41-40db-8a74-c21b8ac33a13\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Pan\",\n                    \"type\": \"Button\",\n                    \"id\": \"e4e5e13e-f3ba-4de0-b233-a9dfd5bf52a9\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"FlyUp\",\n                    \"type\": \"Button\",\n                    \"id\": \"88e6e797-adcc-4dee-9ecf-926af8c1fef9\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"FlyDown\",\n                    \"type\": \"Button\",\n                    \"id\": \"a4ac0381-23ba-4412-b6cf-8cbc16b4be79\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"FlyFaster\",\n                    \"type\": \"Button\",\n                    \"id\": \"2f2c2180-5ed1-4ae0-bed3-d668a73f4572\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"FlySlower\",\n                    \"type\": \"Button\",\n                    \"id\": \"9ff5b2cf-646c-447a-9083-97ecce66f588\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"FocusCamera\",\n                    \"type\": \"Button\",\n                    \"id\": \"da367a3a-60d5-46f8-ab32-fb4107140254\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Orbit\",\n                    \"type\": \"Button\",\n                    \"id\": \"bf5c9241-d212-4d6e-92ac-344b5f7e4d57\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Snap_Hidden\",\n                    \"type\": \"Button\",\n                    \"id\": \"280c7d62-83e5-464e-87c0-408bbbff10aa\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"One Modifier\",\n                    \"id\": \"95483538-2d03-4d43-9843-977ce0458731\",\n                    \"path\": \"OneModifier\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Orbit\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"modifier\",\n                    \"id\": \"66deadb7-3a2a-4fad-84e7-65e3329347e5\",\n                    \"path\": \"<Keyboard>/space\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Orbit\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"binding\",\n                    \"id\": \"e6f1b3be-6a04-4a31-bada-07767ac0be81\",\n                    \"path\": \"<Mouse>/leftButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Orbit\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"091b1be0-8ace-4f1c-a993-1a93f5649e97\",\n                    \"path\": \"<Keyboard>/e\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"FlyUp\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"e392f4a3-2f30-4b51-8cf5-a97474df83c4\",\n                    \"path\": \"<Keyboard>/q\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"FlyDown\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"5429e85c-c089-4283-a6c8-ad2332c7b05f\",\n                    \"path\": \"<Mouse>/rightButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Look Around\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"2800294b-355b-4d59-81a3-1d94ac3cf334\",\n                    \"path\": \"<Mouse>/middleButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Pan\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"beaf894e-b0ba-4560-a2b1-152f7b3e0bca\",\n                    \"path\": \"<Keyboard>/g\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"FocusCamera\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"3b846ca2-4363-40f5-99b5-785a68f06e0c\",\n                    \"path\": \"<Mouse>/delta\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Look\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"1D Axis\",\n                    \"id\": \"8c0c2318-487d-4b68-93a5-765b5262e90e\",\n                    \"path\": \"1DAxis\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Zoom\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"negative\",\n                    \"id\": \"3edf9c92-9992-4526-b371-e3138782b240\",\n                    \"path\": \"<Mouse>/scroll/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Zoom\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"positive\",\n                    \"id\": \"8cf13662-713b-48d5-aa62-fea31c207f14\",\n                    \"path\": \"<Mouse>/scroll/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Zoom\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"054e854e-5859-422d-9961-f18d7e4e278c\",\n                    \"path\": \"<Keyboard>/rightBracket\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Snap_Hidden\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"f3f06918-d2e7-4cbe-a50d-7ecdb9ff11b1\",\n                    \"path\": \"<Keyboard>/leftShift\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"FlyFaster\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"e720cd13-82c7-45ae-8690-acd234a2bdbf\",\n                    \"path\": \"<Keyboard>/leftAlt\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"FlySlower\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"WASD\",\n                    \"id\": \"1c148266-dc22-47f7-b7cc-a0268452df36\",\n                    \"path\": \"2DVector\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Fly\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"df01bd1b-2f2a-4257-8707-d98602e06657\",\n                    \"path\": \"<Keyboard>/w\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Fly\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"34ff2ef8-6a96-4e72-a6a0-87854cd3137f\",\n                    \"path\": \"<Keyboard>/s\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Fly\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"84a6fc62-6a64-49b1-af99-053e8cc997a1\",\n                    \"path\": \"<Keyboard>/a\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Fly\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"d35929d1-5636-4e0b-9a9e-2db6b0518dac\",\n                    \"path\": \"<Keyboard>/d\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Fly\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                }\n            ]\n        },\n        {\n            \"name\": \"UI\",\n            \"id\": \"8530fa1b-97f3-4de4-8ee9-53df07d2b0f4\",\n            \"actions\": [\n                {\n                    \"name\": \"Submit\",\n                    \"type\": \"Button\",\n                    \"id\": \"c8a4090e-cbf4-4d64-af88-c5254dde2ebf\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Submit2\",\n                    \"type\": \"Button\",\n                    \"id\": \"79e7d86a-c02e-4c7c-ae0a-060f44b43555\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Cancel\",\n                    \"type\": \"Button\",\n                    \"id\": \"373e4517-4549-4287-a14f-30587c3f2f26\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Click_hidden\",\n                    \"type\": \"Button\",\n                    \"id\": \"8e603de2-4043-4c8c-af50-f612c177c114\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"\",\n                    \"id\": \"a5d758e4-3e2c-4eb1-8e08-eec57f762c46\",\n                    \"path\": \"<Keyboard>/enter\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Submit\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"6423cf14-5340-4c66-bcc5-bb50da15a067\",\n                    \"path\": \"<Keyboard>/escape\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Cancel\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ba6dc9ac-4033-4026-a87f-00eb2f3a1d22\",\n                    \"path\": \"<Keyboard>/space\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Submit2\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"2746927d-2699-4f30-baa1-bda95cb0f37f\",\n                    \"path\": \"<Mouse>/leftButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"Click_hidden\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                }\n            ]\n        },\n        {\n            \"name\": \"DialogueSystem\",\n            \"id\": \"19568913-08ed-42ae-9826-92dd30cd82b7\",\n            \"actions\": [\n                {\n                    \"name\": \"TogglePanel\",\n                    \"type\": \"Button\",\n                    \"id\": \"dfe99250-dc10-4f30-bd74-0816e5926245\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"FastForward\",\n                    \"type\": \"Button\",\n                    \"id\": \"8369a489-b7e6-4dcd-b39a-d0e3e0926868\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"\",\n                    \"id\": \"712f7153-c9b9-4caf-89cd-d2cbd40722ac\",\n                    \"path\": \"<Keyboard>/space\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"TogglePanel\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"a7071d4e-1057-417b-a45d-eac2094ba5d0\",\n                    \"path\": \"<Keyboard>/leftCtrl\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard and Mouse\",\n                    \"action\": \"FastForward\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                }\n            ]\n        }\n    ],\n    \"controlSchemes\": [\n        {\n            \"name\": \"Keyboard and Mouse\",\n            \"bindingGroup\": \"Keyboard and Mouse\",\n            \"devices\": [\n                {\n                    \"devicePath\": \"<Keyboard>\",\n                    \"isOptional\": false,\n                    \"isOR\": false\n                },\n                {\n                    \"devicePath\": \"<Mouse>\",\n                    \"isOptional\": false,\n                    \"isOR\": false\n                }\n            ]\n        }\n    ]\n}");
		m_Player = asset.FindActionMap("Player", throwIfNotFound: true);
		m_Player_Look = m_Player.FindAction("Look", throwIfNotFound: true);
		m_Player_Walk = m_Player.FindAction("Walk", throwIfNotFound: true);
		m_Player_MainPanel = m_Player.FindAction("MainPanel", throwIfNotFound: true);
		m_Player_Interact = m_Player.FindAction("Interact", throwIfNotFound: true);
		m_Player_AnalogueSlider = m_Player.FindAction("AnalogueSlider", throwIfNotFound: true);
		m_Player_HoldToGrab = m_Player.FindAction("HoldToGrab", throwIfNotFound: true);
		m_Player_HoldToLook = m_Player.FindAction("HoldToLook", throwIfNotFound: true);
		m_Player_HoldToCrouch = m_Player.FindAction("HoldToCrouch", throwIfNotFound: true);
		m_Player_HoldToFast = m_Player.FindAction("HoldToFast", throwIfNotFound: true);
		m_Player_HoldToSlow = m_Player.FindAction("HoldToSlow", throwIfNotFound: true);
		m_Player_HoldToSyncBodyAndHead = m_Player.FindAction("HoldToSyncBodyAndHead", throwIfNotFound: true);
		m_Player_ToggleClothing = m_Player.FindAction("ToggleClothing", throwIfNotFound: true);
		m_Player_ToggleObjectives = m_Player.FindAction("ToggleObjectives", throwIfNotFound: true);
		m_Player_Tool1 = m_Player.FindAction("Tool1", throwIfNotFound: true);
		m_Player_Tool2 = m_Player.FindAction("Tool2", throwIfNotFound: true);
		m_Player_Tool3 = m_Player.FindAction("Tool3", throwIfNotFound: true);
		m_Player_Tool4 = m_Player.FindAction("Tool4", throwIfNotFound: true);
		m_Player_Tool5 = m_Player.FindAction("Tool5", throwIfNotFound: true);
		m_Player_Tool6 = m_Player.FindAction("Tool6", throwIfNotFound: true);
		m_Player_Tool7 = m_Player.FindAction("Tool7", throwIfNotFound: true);
		m_Player_Tool8 = m_Player.FindAction("Tool8", throwIfNotFound: true);
		m_Player_Tool9 = m_Player.FindAction("Tool9", throwIfNotFound: true);
		m_Player_Tool10 = m_Player.FindAction("Tool10", throwIfNotFound: true);
		m_Player_ToolModeChange = m_Player.FindAction("ToolModeChange", throwIfNotFound: true);
		m_Player_LowerCrouch = m_Player.FindAction("LowerCrouch", throwIfNotFound: true);
		m_Player_RaiseCrouch = m_Player.FindAction("RaiseCrouch", throwIfNotFound: true);
		m_Player_ToggleTransparent = m_Player.FindAction("ToggleTransparent", throwIfNotFound: true);
		m_EditPose = asset.FindActionMap("Edit Pose", throwIfNotFound: true);
		m_EditPose_Interact = m_EditPose.FindAction("Interact", throwIfNotFound: true);
		m_EditPose_SelectBone = m_EditPose.FindAction("SelectBone", throwIfNotFound: true);
		m_EditPose_HoldToDisableIKs = m_EditPose.FindAction("HoldToDisableIKs", throwIfNotFound: true);
		m_EditPose_SwitchToRotate = m_EditPose.FindAction("SwitchToRotate", throwIfNotFound: true);
		m_EditPose_SwitchToMove = m_EditPose.FindAction("SwitchToMove", throwIfNotFound: true);
		m_EditPose_SwitchToScale_hidden = m_EditPose.FindAction("SwitchToScale_hidden", throwIfNotFound: true);
		m_EditPose_Undo = m_EditPose.FindAction("Undo", throwIfNotFound: true);
		m_EditPose_Redo = m_EditPose.FindAction("Redo", throwIfNotFound: true);
		m_EditPoseCam = asset.FindActionMap("Edit Pose Cam", throwIfNotFound: true);
		m_EditPoseCam_Fly = m_EditPoseCam.FindAction("Fly", throwIfNotFound: true);
		m_EditPoseCam_Look = m_EditPoseCam.FindAction("Look", throwIfNotFound: true);
		m_EditPoseCam_Zoom = m_EditPoseCam.FindAction("Zoom", throwIfNotFound: true);
		m_EditPoseCam_LookAround = m_EditPoseCam.FindAction("Look Around", throwIfNotFound: true);
		m_EditPoseCam_Pan = m_EditPoseCam.FindAction("Pan", throwIfNotFound: true);
		m_EditPoseCam_FlyUp = m_EditPoseCam.FindAction("FlyUp", throwIfNotFound: true);
		m_EditPoseCam_FlyDown = m_EditPoseCam.FindAction("FlyDown", throwIfNotFound: true);
		m_EditPoseCam_FlyFaster = m_EditPoseCam.FindAction("FlyFaster", throwIfNotFound: true);
		m_EditPoseCam_FlySlower = m_EditPoseCam.FindAction("FlySlower", throwIfNotFound: true);
		m_EditPoseCam_FocusCamera = m_EditPoseCam.FindAction("FocusCamera", throwIfNotFound: true);
		m_EditPoseCam_Orbit = m_EditPoseCam.FindAction("Orbit", throwIfNotFound: true);
		m_EditPoseCam_Snap_Hidden = m_EditPoseCam.FindAction("Snap_Hidden", throwIfNotFound: true);
		m_UI = asset.FindActionMap("UI", throwIfNotFound: true);
		m_UI_Submit = m_UI.FindAction("Submit", throwIfNotFound: true);
		m_UI_Submit2 = m_UI.FindAction("Submit2", throwIfNotFound: true);
		m_UI_Cancel = m_UI.FindAction("Cancel", throwIfNotFound: true);
		m_UI_Click_hidden = m_UI.FindAction("Click_hidden", throwIfNotFound: true);
		m_DialogueSystem = asset.FindActionMap("DialogueSystem", throwIfNotFound: true);
		m_DialogueSystem_TogglePanel = m_DialogueSystem.FindAction("TogglePanel", throwIfNotFound: true);
		m_DialogueSystem_FastForward = m_DialogueSystem.FindAction("FastForward", throwIfNotFound: true);
	}

	public void Dispose()
	{
		UnityEngine.Object.Destroy(asset);
	}

	public bool Contains(InputAction action)
	{
		return asset.Contains(action);
	}

	public IEnumerator<InputAction> GetEnumerator()
	{
		return asset.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Enable()
	{
		asset.Enable();
	}

	public void Disable()
	{
		asset.Disable();
	}

	public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
	{
		return asset.FindAction(actionNameOrId, throwIfNotFound);
	}

	public int FindBinding(InputBinding bindingMask, out InputAction action)
	{
		return asset.FindBinding(bindingMask, out action);
	}
}
