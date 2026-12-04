using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.UI.Runtime.Globales;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores;
using Assets._ReusableScripts.Globales.Clases;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers
{
	[RequireComponent(typeof(HandControllerV2))]
	public sealed class HandUserController : CustomUpdatedMonobehaviourBase, IViewPortPositionContainer, IDepthPositionContainer
	{
		public bool debugDrawEmualtedPosition;

		public bool canShow = true;

		public bool canMove = true;

		public bool canRotate = true;

		public bool canMoveAway = true;

		[NonSerialized]
		[Obsolete("", true)]
		public Vector2 initialViewPosition = new Vector2(0.63f, 0.25f);

		public float sensivilidadProfundidad = 0.333f;

		public float sensivilidadRotation = 4f;

		public float sensivilidadX = 0.012f;

		public float sensivilidadY = 0.023f;

		private ControlManoPelvisSwitcher m_ControlManoPelvisSwitcher;

		private HandControllerV2 m_HandController;

		[SerializeField]
		private float m_currentProfunidadAxis;

		[SerializeField]
		private float m_smoothTimeProfunidad = 0.2f;

		[Obsolete("cada interaccion debe dar su def distance", true)]
		private float m_defDistanceFormCameraMassage = 0.33f;

		[Obsolete("cada interaccion debe dar su def distance", true)]
		private float m_defDistanceFormCameraFinger = 0.25f;

		[Obsolete("cada interaccion debe dar su max distancia", true)]
		private float m_maxDistance = 1f;

		[Obsolete("", true)]
		private float currentdistanceFormCamera;

		public float modificadorDeSensivilidadProfundidad = 1f;

		[Obsolete("", true)]
		private Vector3 m_userRotationOffset;

		[SerializeField]
		private Quaternion m_userRotationOffsetV2;

		[SerializeField]
		private float m_mouseDepth;

		[SerializeField]
		private EmulatedMousePosition m_MousePosition;

		[SerializeField]
		private EmulatedMousePosition m_MouseLookAtPosition;

		[SerializeField]
		private float m_defMouseDepth;

		[SerializeField]
		private float m_minMouseDepth;

		[SerializeField]
		private float m_maxMouseDepth;

		[SerializeField]
		private ModificableDeFloat m_modificableDeMinProfundidad = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_modificableDeMaxProfundidad = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_modificableDeSensibilidad = new ModificableDeFloat(1f);

		public override int updateEvent1Index => 0;

		public EmulatedMousePosition mousePosition => m_MousePosition;

		public ModificableDeFloat modificableDeMinProfundidad => m_modificableDeMinProfundidad;

		public ModificableDeFloat modificableDeMaxProfundidad => m_modificableDeMaxProfundidad;

		public ModificableDeFloat modificableDeSensibilidad => m_modificableDeSensibilidad;

		public float minDepth => m_minMouseDepth;

		public float maxDepth => m_maxMouseDepth;

		public float depthPosition
		{
			get
			{
				return m_mouseDepth;
			}
			set
			{
				m_mouseDepth = value;
			}
		}

		public float defaultDepth
		{
			get
			{
				return m_defMouseDepth;
			}
			set
			{
				m_defMouseDepth = value;
			}
		}

		public Vector2 viewportPosition
		{
			get
			{
				return m_MousePosition.viewportPosition;
			}
			set
			{
				m_MousePosition.viewportPosition = value;
			}
		}

		public Vector2 viewportLookAtPosition
		{
			get
			{
				return m_MouseLookAtPosition.viewportPosition;
			}
			set
			{
				m_MouseLookAtPosition.viewportPosition = value;
			}
		}

		public event HandUserControllerCanUpdate canMoveAwayDelegates;

		public event UpdatingViewportPosition updatingViewportPosition;

		public event UpdatingViewportPosition updatingViewportLookAtPosition;

		public event UpdatingViewportRotation updatingHandRotation;

		[Obsolete]
		public event UpdatingHandViewPointPosition updatingHandViewPoint;

		protected override void AwakeUnityEvent()
		{
			m_MousePosition = new EmulatedMousePosition(0.1f, 1.25f, -1f, 2f);
			m_MouseLookAtPosition = new EmulatedMousePosition(0f, 1f, 0f, 1f);
			base.AwakeUnityEvent();
			m_HandController = GetComponent<HandControllerV2>();
			m_ControlManoPelvisSwitcher = GetComponentInParent<ControlManoPelvisSwitcher>();
			if (m_HandController == null)
			{
				throw new ArgumentNullException("m_HandController", "m_HandController null reference.");
			}
			if (m_ControlManoPelvisSwitcher == null)
			{
				throw new ArgumentNullException("m_ControlManoPelvisSwitcher", "m_ControlManoPelvisSwitcher null reference.");
			}
			m_userRotationOffsetV2 = Quaternion.identity;
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!m_HandController.isStared || !m_ControlManoPelvisSwitcher.isStared)
			{
				yield return null;
			}
			m_HandController.SetViewPortContainer(this);
			m_HandController.SetDepthContainer(this);
		}

		public sealed override void OnUpdateEvent1()
		{
			if ((Singleton<MainPanelGameOptions>.IsInScene && Singleton<MainPanelGameOptions>.instance.isShowing) || !m_HandController.isStared || !m_ControlManoPelvisSwitcher.isStared)
			{
				return;
			}
			InputProxyVirtualesV2 toolActions = Singleton<PlayerInputProxy>.instance.toolActions;
			bool flag = false;
			if (canShow && (toolActions.tooled1 || toolActions.tooled2 || toolActions.tooled3 || toolActions.tooled4))
			{
				float weigth = m_HandController.weigth;
				if (weigth == 1f || weigth == 0f)
				{
					HandTipoDePose currentTipoDePose = GetCurrentTipoDePose(toolActions);
					if (currentTipoDePose == HandTipoDePose.None)
					{
						m_ControlManoPelvisSwitcher.moviendoMano = false;
					}
					else
					{
						m_HandController.tipoDePose = currentTipoDePose;
					}
					flag = true;
					m_MousePosition.SetToInitial(m_HandController.GetCurrentInitialViewPosition());
					m_MouseLookAtPosition.SetToInitial(new Vector2(0.5f, 0.5f));
					m_mouseDepth = 0f;
					m_HandController.GetCurrentInteractionDepths(out m_minMouseDepth, out m_defMouseDepth, out m_maxMouseDepth);
					m_userRotationOffsetV2 = Quaternion.identity;
					m_HandController.ResetRotationOffset();
				}
			}
			if (Singleton<ConfiguracionGeneralDeInputs>.instance.isCursorOverUIElement || THSDonaController.instance.enUso || Cursor.visible)
			{
				return;
			}
			InputProxyVirtualesV2 toolMovement = Singleton<PlayerInputProxy>.instance.toolMovement;
			float num = 1f;
			if (toolMovement.goingFaster)
			{
				num *= 2f;
			}
			if (toolMovement.goingSlower)
			{
				num /= 2f;
			}
			float wheelAxis = toolMovement.wheelAxis;
			float b = wheelAxis * Singleton<ConfiguracionGeneralDeInputs>.instance.deepMovement.Obtener(wheelAxis) * m_modificableDeSensibilidad.ModificarValor(sensivilidadProfundidad) * modificadorDeSensivilidadProfundidad * num;
			m_currentProfunidadAxis = Mathf.Lerp(m_currentProfunidadAxis, b, Time.deltaTime / m_smoothTimeProfunidad * m_HandController.character.escala * Mathf.Lerp(1f, num, 0.666f));
			if (Mathf.Abs(m_currentProfunidadAxis) < 1E-05f)
			{
				m_currentProfunidadAxis = 0f;
			}
			Vector2 emulatedMousePosition = m_MousePosition.viewportPosition;
			bool goingDown = toolMovement.goingDown;
			if (m_HandController.enabled)
			{
				if ((canMove || canMoveAway) && (!Application.isEditor || Application.isFocused) && !Singleton<PlayerInputProxy>.instance.fire2.heldDown)
				{
					UpdateMouseViewPortPosition(ref emulatedMousePosition, goingDown, num);
					if (canMoveAway && !goingDown)
					{
						bool canUpdate = true;
						this.canMoveAwayDelegates?.Invoke(ref canUpdate, ref m_currentProfunidadAxis, this);
						if (canUpdate)
						{
							m_mouseDepth += m_currentProfunidadAxis;
						}
					}
				}
				Quaternion userRotationOffsetV = m_userRotationOffsetV2;
				if (canRotate)
				{
					if (toolMovement.goingDown && toolMovement.wheelAxis == 0f)
					{
						if (m_HandController.usarRotationMetodoViejo)
						{
							m_MouseLookAtPosition.ForzarSinLimitar(new Vector2(0.5f, 0.5f));
							ConfiguracionGeneralDeInputs.Axis2D viewportRotation = Singleton<ConfiguracionGeneralDeInputs>.instance.viewportRotation;
							float num2 = viewportRotation.sensivilidadGeneral * m_modificableDeSensibilidad.ModificarValor(sensivilidadRotation) * num;
							float num3 = toolMovement.MouseXAxis * num2 * viewportRotation.sensivilidadX;
							float num4 = toolMovement.MouseYAxis * num2 * viewportRotation.sensivilidadY;
							int num5 = ((!viewportRotation.inverted) ? 1 : (-1));
							Vector3 right = Vector3.right;
							Vector3 axis;
							switch (m_HandController.tipoDePose)
							{
							case HandTipoDePose.massage:
							case HandTipoDePose.grab:
								axis = -Vector3.up;
								break;
							case HandTipoDePose.finger:
								axis = -Vector3.up;
								break;
							case HandTipoDePose.phoneCam:
							case HandTipoDePose.camera:
								axis = -Vector3.up;
								break;
							default:
								throw new ArgumentOutOfRangeException(m_HandController.tipoDePose.ToString());
							}
							m_userRotationOffsetV2 *= Quaternion.AngleAxis((0f - num4) * (float)num5, right) * Quaternion.AngleAxis((0f - num3) * (float)num5, axis);
						}
						else
						{
							m_userRotationOffsetV2 = Quaternion.identity;
							Vector2 emulatedMousePosition2 = m_MouseLookAtPosition.viewportPosition;
							UpdateMouseViewPortLookAtPosition(ref emulatedMousePosition2, goingDown, num, toolMovement);
							m_MouseLookAtPosition.ForzarSinLimitar(emulatedMousePosition2);
						}
					}
					this.updatingHandRotation?.Invoke(ref m_userRotationOffsetV2, userRotationOffsetV, this);
					m_HandController.SetRotationOffset(m_userRotationOffsetV2);
				}
			}
			if (flag || m_HandController.enabled)
			{
				m_mouseDepth = LimitarMaxMouseDepth(m_mouseDepth, m_minMouseDepth, m_maxMouseDepth);
				if (flag || m_MousePosition.viewportPosition != emulatedMousePosition)
				{
					m_MousePosition.ForzarSinLimitar(emulatedMousePosition);
				}
			}
			_ = debugDrawEmualtedPosition;
		}

		private void UpdateMouseViewPortPosition(ref Vector2 emulatedMousePosition, bool isCrouching, float modSensi)
		{
			if (canMove && !isCrouching)
			{
				float num = m_modificableDeSensibilidad.ModificarValor(sensivilidadX);
				float num2 = m_modificableDeSensibilidad.ModificarValor(sensivilidadY);
				Vector2 beforeInputsViewportPosition = emulatedMousePosition;
				m_MousePosition.UpdateMouseViewPortPositionWithInputs(ref emulatedMousePosition, Singleton<PlayerInputProxy>.instance.toolMovement, num, num2, modSensi);
				this.updatingViewportPosition?.Invoke(ref emulatedMousePosition, beforeInputsViewportPosition, this);
			}
		}

		private void UpdateMouseViewPortLookAtPosition(ref Vector2 emulatedMousePosition, bool isCrouching, float modSensi, InputProxyVirtualesV2 toolMovement)
		{
			if (canMove && isCrouching)
			{
				ConfiguracionGeneralDeInputs.Axis2D viewportRotation = Singleton<ConfiguracionGeneralDeInputs>.instance.viewportRotation;
				float num = viewportRotation.sensivilidadGeneral * viewportRotation.sensivilidadX * m_modificableDeSensibilidad.ModificarValor(sensivilidadX);
				float num2 = viewportRotation.sensivilidadGeneral * viewportRotation.sensivilidadY * m_modificableDeSensibilidad.ModificarValor(sensivilidadY);
				Vector2 beforeInputsViewportPosition = emulatedMousePosition;
				m_MouseLookAtPosition.UpdateMouseViewPortPosition(ref emulatedMousePosition, toolMovement.MouseXAxis, toolMovement.MouseYAxis, num, num2, modSensi);
				this.updatingViewportLookAtPosition?.Invoke(ref emulatedMousePosition, beforeInputsViewportPosition, this);
			}
		}

		private float LimitarMaxMouseDepth(float t, float minDistance, float maxDistance)
		{
			return Mathf.Clamp(t, m_modificableDeMinProfundidad.ModificarValor(minDistance), m_modificableDeMaxProfundidad.ModificarValor(maxDistance));
		}

		private HandTipoDePose GetCurrentTipoDePose(InputProxyVirtualesV2 inputsToolActions)
		{
			HandTipoDePose tipoDePose = m_HandController.tipoDePose;
			if ((uint)tipoDePose <= 4u || tipoDePose == HandTipoDePose.grab)
			{
				m_ControlManoPelvisSwitcher.moviendoMano = !m_ControlManoPelvisSwitcher.moviendoMano;
				if (m_ControlManoPelvisSwitcher.moviendoMano)
				{
					if (inputsToolActions.tooled1)
					{
						return HandTipoDePose.massage;
					}
					if (inputsToolActions.tooled2)
					{
						return HandTipoDePose.finger;
					}
					if (inputsToolActions.tooled3)
					{
						return HandTipoDePose.phoneCam;
					}
					if (inputsToolActions.tooled4)
					{
						return HandTipoDePose.camera;
					}
				}
				return HandTipoDePose.None;
			}
			throw new ArgumentOutOfRangeException(m_HandController.tipoDePose.ToString());
		}
	}
}
