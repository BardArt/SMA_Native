using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using InputIcons;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.TValle.Inputs.Runtime.Globales
{
	public class SMAInputSytem : Singleton<SMAInputSytem>
	{
		public enum Inputs
		{
			None,
			Walk,
			TabMenu,
			Interact,
			AnalogueSlider,
			HoldToGrab,
			HoldToLook,
			HoldToCrouch,
			HoldToFast,
			HoldToSlow,
			HoldToSyncBodyAndHead,
			ToggleClothing,
			ToggleObjectives,
			Tool1,
			Tool2,
			Tool3,
			Tool4,
			Tool5,
			Tool6,
			Tool7,
			Tool8,
			Tool9,
			Tool10,
			ToolModeChange,
			LowerCrouch,
			RaiseCrouch,
			ToggleTransparent,
			FlyInteract,
			SelectBone,
			HoldToDisableIKs,
			SwitchToRotate,
			SwitchToMove,
			Undo,
			Redo,
			LookAround,
			Pan,
			Fly,
			FlyUp,
			FlyDown,
			FlyFaster,
			FlySlower,
			FocusCamera,
			Orbit
		}

		[SerializeField]
		private InputActionAsset m_smaAssetMap;

		private Dictionary<int, InputActionReference> m_referencesParaPlayerGeneradas = new Dictionary<int, InputActionReference>();

		private Dictionary<int, InputActionReference> m_referencesParaPlayerEnMapa = new Dictionary<int, InputActionReference>();

		private Dictionary<Inputs, InputAction> cacheDeAccionesGeneradas;

		public SMAActions controls { get; private set; }

		protected override void DoAwake()
		{
			base.DoAwake();
			controls = new SMAActions();
			controls.Enable();
			InitializeActionsGeneradas();
			InputIconsManagerSO.RegisterInputActionAssetForRebinding(controls.asset);
			InputIconsManagerSO.UpdateRegisteredInputActionAssetsForRebinding(controls.asset);
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			foreach (InputActionReference value in m_referencesParaPlayerGeneradas.Values)
			{
				UnityEngine.Object.Destroy(value);
			}
			foreach (InputActionReference value2 in m_referencesParaPlayerEnMapa.Values)
			{
				UnityEngine.Object.Destroy(value2);
			}
			m_referencesParaPlayerEnMapa.Clear();
			m_referencesParaPlayerGeneradas.Clear();
			InputIconsManagerSO.ForceCleanUp();
		}

		public InputActionReference GetReferenceDeGeneradas(Inputs inputType)
		{
			if (m_referencesParaPlayerGeneradas.TryGetValue((int)inputType, out var value))
			{
				return value;
			}
			InputAction mapActionGeneradas = GetMapActionGeneradas(inputType);
			if (mapActionGeneradas == null)
			{
				return null;
			}
			value = InputActionReference.Create(mapActionGeneradas);
			m_referencesParaPlayerGeneradas.Add((int)inputType, value);
			return value;
		}

		public InputActionReference GetReferenceDeMapa(Inputs inputType)
		{
			if (m_referencesParaPlayerEnMapa.TryGetValue((int)inputType, out var value))
			{
				return value;
			}
			InputAction inputAction = FindAction(GetMapActionGeneradas(inputType));
			if (inputAction == null)
			{
				return null;
			}
			value = InputActionReference.Create(inputAction);
			m_referencesParaPlayerEnMapa.Add((int)inputType, value);
			return value;
		}

		public InputAction FindAction(InputAction sourceAction)
		{
			return m_smaAssetMap.FindAction(sourceAction.actionMap.name + "/" + sourceAction.name);
		}

		private void InitializeActionsGeneradas()
		{
			cacheDeAccionesGeneradas = new Dictionary<Inputs, InputAction>
			{
				{
					Inputs.Walk,
					controls.Player.Walk
				},
				{
					Inputs.TabMenu,
					controls.Player.MainPanel
				},
				{
					Inputs.Interact,
					controls.Player.Interact
				},
				{
					Inputs.AnalogueSlider,
					controls.Player.AnalogueSlider
				},
				{
					Inputs.HoldToGrab,
					controls.Player.HoldToGrab
				},
				{
					Inputs.HoldToLook,
					controls.Player.HoldToLook
				},
				{
					Inputs.HoldToCrouch,
					controls.Player.HoldToCrouch
				},
				{
					Inputs.HoldToFast,
					controls.Player.HoldToFast
				},
				{
					Inputs.HoldToSlow,
					controls.Player.HoldToSlow
				},
				{
					Inputs.HoldToSyncBodyAndHead,
					controls.Player.HoldToSyncBodyAndHead
				},
				{
					Inputs.ToggleClothing,
					controls.Player.ToggleClothing
				},
				{
					Inputs.ToggleObjectives,
					controls.Player.ToggleObjectives
				},
				{
					Inputs.Tool1,
					controls.Player.Tool1
				},
				{
					Inputs.Tool2,
					controls.Player.Tool2
				},
				{
					Inputs.Tool3,
					controls.Player.Tool3
				},
				{
					Inputs.Tool4,
					controls.Player.Tool4
				},
				{
					Inputs.Tool5,
					controls.Player.Tool5
				},
				{
					Inputs.Tool6,
					controls.Player.Tool6
				},
				{
					Inputs.Tool7,
					controls.Player.Tool7
				},
				{
					Inputs.Tool8,
					controls.Player.Tool8
				},
				{
					Inputs.Tool9,
					controls.Player.Tool9
				},
				{
					Inputs.Tool10,
					controls.Player.Tool10
				},
				{
					Inputs.ToolModeChange,
					controls.Player.ToolModeChange
				},
				{
					Inputs.LowerCrouch,
					controls.Player.LowerCrouch
				},
				{
					Inputs.RaiseCrouch,
					controls.Player.RaiseCrouch
				},
				{
					Inputs.ToggleTransparent,
					controls.Player.ToggleTransparent
				},
				{
					Inputs.FlyInteract,
					controls.EditPose.Interact
				},
				{
					Inputs.SelectBone,
					controls.EditPose.SelectBone
				},
				{
					Inputs.HoldToDisableIKs,
					controls.EditPose.HoldToDisableIKs
				},
				{
					Inputs.SwitchToRotate,
					controls.EditPose.SwitchToRotate
				},
				{
					Inputs.SwitchToMove,
					controls.EditPose.SwitchToMove
				},
				{
					Inputs.Undo,
					controls.EditPose.Undo
				},
				{
					Inputs.Redo,
					controls.EditPose.Redo
				},
				{
					Inputs.LookAround,
					controls.EditPoseCam.LookAround
				},
				{
					Inputs.Pan,
					controls.EditPoseCam.Pan
				},
				{
					Inputs.Fly,
					controls.EditPoseCam.Fly
				},
				{
					Inputs.FlyFaster,
					controls.EditPoseCam.FlyFaster
				},
				{
					Inputs.FlySlower,
					controls.EditPoseCam.FlySlower
				},
				{
					Inputs.FlyUp,
					controls.EditPoseCam.FlyUp
				},
				{
					Inputs.FlyDown,
					controls.EditPoseCam.FlyDown
				},
				{
					Inputs.FocusCamera,
					controls.EditPoseCam.FocusCamera
				},
				{
					Inputs.Orbit,
					controls.EditPoseCam.Orbit
				}
			};
		}

		public InputAction GetMapActionGeneradas(Inputs inputType)
		{
			if (inputType == Inputs.None)
			{
				return null;
			}
			if (cacheDeAccionesGeneradas.TryGetValue(inputType, out var value))
			{
				return value;
			}
			throw new ArgumentOutOfRangeException("inputType", inputType, null);
		}
	}
}
