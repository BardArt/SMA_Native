using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Inputs.Runtime.Globales;
using Battlehub.RTCommon;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Base.Bones.Gizmos.Runtime.UI
{
	public class BoneMuscleUI : CustomMonobehaviour
	{
		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode MoveKey = KeyCode.W;

		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode RotateKey = KeyCode.E;

		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode ScaleKey = KeyCode.R;

		[SerializeField]
		private Button m_undoButton;

		[SerializeField]
		private Button m_redoButton;

		[SerializeField]
		private Toggle m_positionToggle;

		[SerializeField]
		private Toggle m_rotationToggle;

		[SerializeField]
		private Slider m_pinSlider;

		[SerializeField]
		private Slider m_springSlider;

		[SerializeField]
		private Slider m_damperSlider;

		[SerializeField]
		private Toggle m_puedeApoyarseToggle;

		[SerializeField]
		private Toggle m_puedeInteractuarToggle;

		[SerializeField]
		private Toggle m_puedeReaccionarToggle;

		[SerializeField]
		private Button m_aplicarMuscleConfigButton;

		[NonSerialized]
		[Obsolete("ya se actualiza automaticamente", true)]
		private Button m_aplicarEffectorConfigButton;

		[SerializeField]
		private Button m_closeButton;

		private IRTE m_editor;

		[ReadOnlyUI]
		[SerializeField]
		private GizmoDeBone m_currentSelection;

		protected SMAActions m_actions;

		public SMAActions.EditPoseActions acciones => m_actions.EditPose;

		public event Action<BoneMuscleUI> onClosePressed;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_actions = Singleton<SMAInputSytem>.instance.controls;
			m_editor = IOC.Resolve<IRTE>();
			m_editor.Tools.Current = RuntimeTool.Rotate;
			m_editor.Tools.PivotMode = RuntimePivotMode.Center;
			m_editor.Tools.PivotRotation = RuntimePivotRotation.Local;
			m_editor.Selection.SelectionChanged += Selection_SelectionChanged;
			m_editor.Tools.ToolChanged += OnToolChanged;
			m_editor.Tools.PivotModeChanged += OnPivotModeChanged;
			m_editor.Tools.PivotRotationChanged += OnPivotRotationChanged;
			m_editor.Undo.UndoCompleted += UpdateUndoRedoButtons;
			m_editor.Undo.RedoCompleted += UpdateUndoRedoButtons;
			m_editor.Undo.StateChanged += UpdateUndoRedoButtons;
			SubscribeUIEvents();
			UpdateUndoRedoButtons();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_editor != null)
			{
				m_editor.Selection.SelectionChanged -= Selection_SelectionChanged;
				m_editor.Tools.ToolChanged -= OnToolChanged;
				m_editor.Tools.PivotModeChanged -= OnPivotModeChanged;
				m_editor.Tools.PivotRotationChanged -= OnPivotRotationChanged;
				m_editor.Undo.UndoCompleted -= UpdateUndoRedoButtons;
				m_editor.Undo.RedoCompleted -= UpdateUndoRedoButtons;
				m_editor.Undo.StateChanged -= UpdateUndoRedoButtons;
			}
		}

		private void UpdateUndoRedoButtons()
		{
			if ((bool)m_undoButton)
			{
				m_undoButton.interactable = m_editor.Undo.CanUndo;
			}
			if ((bool)m_redoButton)
			{
				m_redoButton.interactable = m_editor.Undo.CanRedo;
			}
		}

		protected virtual void SubscribeUIEvents()
		{
			if ((bool)m_undoButton)
			{
				m_undoButton.onClick.AddListener(OnUndoClick);
			}
			if ((bool)m_redoButton)
			{
				m_redoButton.onClick.AddListener(OnRedoClick);
			}
			if ((bool)m_positionToggle)
			{
				m_positionToggle.onValueChanged.AddListener(OnPositionToggle);
			}
			if ((bool)m_rotationToggle)
			{
				m_rotationToggle.onValueChanged.AddListener(OnRotationToggle);
			}
			if ((bool)m_puedeApoyarseToggle)
			{
				m_puedeApoyarseToggle.onValueChanged.AddListener(OnPuedeApoyarseToggle);
			}
			if ((bool)m_puedeInteractuarToggle)
			{
				m_puedeInteractuarToggle.onValueChanged.AddListener(OnPuedeInteractuarToggle);
			}
			if ((bool)m_puedeReaccionarToggle)
			{
				m_puedeReaccionarToggle.onValueChanged.AddListener(OnPuedeReaccionarToggle);
			}
			if ((bool)m_pinSlider)
			{
				m_pinSlider.onValueChanged.AddListener(OnPinSlider);
			}
			if ((bool)m_springSlider)
			{
				m_springSlider.onValueChanged.AddListener(OnSpringSlider);
			}
			if ((bool)m_damperSlider)
			{
				m_damperSlider.onValueChanged.AddListener(OnDamperSlider);
			}
			if ((bool)m_aplicarMuscleConfigButton)
			{
				m_aplicarMuscleConfigButton.onClick.AddListener(OnAplicarMuscleButton);
			}
			if ((bool)m_closeButton)
			{
				m_closeButton.onClick.AddListener(OnCloseButton);
			}
		}

		protected virtual void UnsubscribeUIEvents()
		{
			if ((bool)m_undoButton)
			{
				m_undoButton.onClick.RemoveListener(OnUndoClick);
			}
			if ((bool)m_redoButton)
			{
				m_redoButton.onClick.RemoveListener(OnRedoClick);
			}
			if ((bool)m_positionToggle)
			{
				m_positionToggle.onValueChanged.RemoveListener(OnPositionToggle);
			}
			if ((bool)m_rotationToggle)
			{
				m_rotationToggle.onValueChanged.RemoveListener(OnRotationToggle);
			}
			if ((bool)m_puedeApoyarseToggle)
			{
				m_puedeApoyarseToggle.onValueChanged.RemoveListener(OnPuedeApoyarseToggle);
			}
			if ((bool)m_puedeInteractuarToggle)
			{
				m_puedeInteractuarToggle.onValueChanged.RemoveListener(OnPuedeInteractuarToggle);
			}
			if ((bool)m_puedeReaccionarToggle)
			{
				m_puedeReaccionarToggle.onValueChanged.RemoveListener(OnPuedeReaccionarToggle);
			}
			if ((bool)m_pinSlider)
			{
				m_pinSlider.onValueChanged.RemoveListener(OnPinSlider);
			}
			if ((bool)m_springSlider)
			{
				m_springSlider.onValueChanged.RemoveListener(OnSpringSlider);
			}
			if ((bool)m_damperSlider)
			{
				m_damperSlider.onValueChanged.RemoveListener(OnDamperSlider);
			}
			if ((bool)m_aplicarMuscleConfigButton)
			{
				m_aplicarMuscleConfigButton.onClick.RemoveListener(OnAplicarMuscleButton);
			}
			if ((bool)m_closeButton)
			{
				m_closeButton.onClick.RemoveListener(OnCloseButton);
			}
		}

		private void OnToolChanged()
		{
			UnsubscribeUIEvents();
			switch (m_editor.Tools.Current)
			{
			case RuntimeTool.Move:
				if (m_positionToggle != null)
				{
					m_positionToggle.isOn = true;
				}
				break;
			case RuntimeTool.Rotate:
				if (m_rotationToggle != null)
				{
					m_rotationToggle.isOn = true;
				}
				break;
			case RuntimeTool.None:
				if (m_positionToggle != null)
				{
					m_positionToggle.isOn = false;
				}
				if (m_rotationToggle != null)
				{
					m_rotationToggle.isOn = false;
				}
				break;
			}
			SubscribeUIEvents();
		}

		private void OnPositionToggle(bool value)
		{
			m_editor.Tools.Current = RuntimeTool.Move;
		}

		private void OnRotationToggle(bool value)
		{
			m_editor.Tools.Current = RuntimeTool.Rotate;
		}

		private void OnPuedeApoyarseToggle(bool value)
		{
			AplicarEffectorConfig();
		}

		private void OnPuedeInteractuarToggle(bool value)
		{
			AplicarEffectorConfig();
		}

		private void OnPuedeReaccionarToggle(bool value)
		{
			AplicarEffectorConfig();
		}

		private void AplicarEffectorConfig()
		{
			if (!(m_currentSelection == null))
			{
				m_currentSelection.boneMuscleConfig.puedeApoyarse = m_puedeApoyarseToggle.isOn;
				m_currentSelection.boneMuscleConfig.puedeInteractuar = m_puedeInteractuarToggle.isOn;
				m_currentSelection.boneMuscleConfig.puedeReaccionar = m_puedeReaccionarToggle.isOn;
				m_currentSelection.OnActualizarEffectorConfig();
			}
		}

		private void OnAplicarEffectorButton()
		{
			throw new InvalidOperationException("quitar este boton que ya no serve");
		}

		private void OnPinSlider(float value)
		{
		}

		private void OnSpringSlider(float value)
		{
		}

		private void OnDamperSlider(float value)
		{
		}

		private void OnAplicarMuscleButton()
		{
			if (!(m_currentSelection == null))
			{
				m_currentSelection.boneMuscleConfig.musclePin = m_pinSlider.value;
				m_currentSelection.boneMuscleConfig.muscleSpring = m_springSlider.value;
				m_currentSelection.boneMuscleConfig.muscleDamper = m_damperSlider.value;
				m_currentSelection.OnActualizarMuscleConfig();
			}
		}

		private void OnCloseButton()
		{
			this.onClosePressed?.Invoke(this);
		}

		private void OnPivotModeChanged()
		{
			UnsubscribeUIEvents();
			m_editor.Tools.PivotMode = RuntimePivotMode.Center;
			SubscribeUIEvents();
		}

		private void OnPivotRotationChanged()
		{
			UnsubscribeUIEvents();
			m_editor.Tools.PivotRotation = RuntimePivotRotation.Local;
			SubscribeUIEvents();
		}

		private void Selection_SelectionChanged(UnityEngine.Object[] unselectedObjects)
		{
			m_currentSelection = null;
			m_currentSelection = m_editor.Selection?.activeGameObject?.GetComponent<GizmoDeBone>();
			if (m_currentSelection == null)
			{
				UnsubscribeUIEvents();
				m_puedeApoyarseToggle.isOn = false;
				m_puedeInteractuarToggle.isOn = false;
				m_puedeReaccionarToggle.isOn = false;
				m_pinSlider.value = 1f;
				m_springSlider.value = 1f;
				m_damperSlider.value = 1f;
				SubscribeUIEvents();
				return;
			}
			UnsubscribeUIEvents();
			if (m_currentSelection.boneMuscleConfig.esEffector)
			{
				ChangeInteractableEffectorPanel(interactable: true);
				Toggle puedeReaccionarToggle = m_puedeReaccionarToggle;
				Toggle puedeInteractuarToggle = m_puedeInteractuarToggle;
				bool flag = (m_puedeApoyarseToggle.interactable = true);
				bool interactable = (puedeInteractuarToggle.interactable = flag);
				puedeReaccionarToggle.interactable = interactable;
				m_puedeApoyarseToggle.isOn = m_currentSelection.boneMuscleConfig.puedeApoyarse;
				m_puedeInteractuarToggle.isOn = m_currentSelection.boneMuscleConfig.puedeInteractuar;
				m_puedeReaccionarToggle.isOn = m_currentSelection.boneMuscleConfig.puedeReaccionar;
			}
			else
			{
				Toggle puedeReaccionarToggle2 = m_puedeReaccionarToggle;
				Toggle puedeInteractuarToggle2 = m_puedeInteractuarToggle;
				bool flag = (m_puedeApoyarseToggle.interactable = false);
				bool interactable = (puedeInteractuarToggle2.interactable = flag);
				puedeReaccionarToggle2.interactable = interactable;
				m_puedeApoyarseToggle.isOn = false;
				m_puedeInteractuarToggle.isOn = false;
				m_puedeReaccionarToggle.isOn = false;
				ChangeInteractableEffectorPanel(interactable: false);
			}
			if (m_currentSelection.boneMuscleConfig.esMusculo)
			{
				ChangeInteractableMusclePanel(interactable: true);
				m_pinSlider.value = m_currentSelection.boneMuscleConfig.musclePin;
				m_springSlider.value = m_currentSelection.boneMuscleConfig.muscleSpring;
				m_damperSlider.value = m_currentSelection.boneMuscleConfig.muscleDamper;
			}
			else
			{
				Slider pinSlider = m_pinSlider;
				Slider springSlider = m_springSlider;
				float num = (m_damperSlider.value = 0f);
				float value = (springSlider.value = num);
				pinSlider.value = value;
				ChangeInteractableMusclePanel(interactable: false);
			}
			m_positionToggle.interactable = m_currentSelection.boneMuscleConfig.puedeMover;
			m_rotationToggle.interactable = m_currentSelection.boneMuscleConfig.puedeRotar;
			SubscribeUIEvents();
			FixToolDisponibilidad();
		}

		private void FixToolDisponibilidad()
		{
			if (!m_currentSelection.boneMuscleConfig.puedeMover && m_positionToggle.isOn)
			{
				m_rotationToggle.isOn = true;
			}
			if (!m_currentSelection.boneMuscleConfig.puedeRotar && m_rotationToggle.isOn)
			{
				m_positionToggle.isOn = true;
			}
		}

		private void ChangeInteractableMusclePanel(bool interactable)
		{
			Slider pinSlider = m_pinSlider;
			Slider springSlider = m_springSlider;
			Slider damperSlider = m_damperSlider;
			bool flag = (m_aplicarMuscleConfigButton.interactable = interactable);
			bool flag3 = (damperSlider.interactable = flag);
			bool interactable2 = (springSlider.interactable = flag3);
			pinSlider.interactable = interactable2;
		}

		private void ChangeInteractableEffectorPanel(bool interactable)
		{
			Toggle puedeReaccionarToggle = m_puedeReaccionarToggle;
			Toggle puedeInteractuarToggle = m_puedeInteractuarToggle;
			bool flag = (m_puedeApoyarseToggle.interactable = interactable);
			bool interactable2 = (puedeInteractuarToggle.interactable = flag);
			puedeReaccionarToggle.interactable = interactable2;
		}

		private void OnUndoClick()
		{
			m_editor.Undo.Undo();
		}

		private void OnRedoClick()
		{
			m_editor.Undo.Redo();
		}

		private void Update()
		{
			if (m_editor.Tools.ActiveTool != null || m_editor.IsInputFieldActive || m_currentSelection == null)
			{
				return;
			}
			bool flag = m_editor.ActiveWindow != null && m_editor.ActiveWindow.WindowType == RuntimeWindowType.Game;
			if (!(m_editor.Tools.IsViewing || flag))
			{
				if (m_currentSelection.boneMuscleConfig.puedeRotar && RotateAction())
				{
					m_editor.Tools.Current = RuntimeTool.Rotate;
				}
				else if (m_currentSelection.boneMuscleConfig.puedeMover && MoveAction())
				{
					m_editor.Tools.Current = RuntimeTool.Move;
				}
			}
		}

		protected virtual bool MoveAction()
		{
			return acciones.SwitchToMove.WasPressedThisFrame();
		}

		protected virtual bool RotateAction()
		{
			return acciones.SwitchToRotate.WasPressedThisFrame();
		}

		protected virtual bool ScaleAction()
		{
			return acciones.SwitchToScale_hidden.WasPressedThisFrame();
		}
	}
}
