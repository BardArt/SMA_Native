using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Clases;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.UserControllers
{
	[RequireComponent(typeof(PelvisMovementController))]
	public sealed class PelvisMovementMouseUserController : UserController
	{
		public delegate void UserWorldPositionCalculedHandler(ref Vector3 userWorldPositiob, PelvisMovementMouseUserController sender);

		private static readonly Vector2 screenCenter = new Vector2(0.5f, 0.5f);

		[SerializeField]
		private bool m_forzarActivado;

		[NonSerialized]
		private bool m_usarDificultad = true;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_firstFrameActive = true;

		[SerializeField]
		private float m_sensibilidadParaMouseVertical = 0.01777778f;

		[SerializeField]
		private float m_sensibilidadParaMouseHorizantal = 0.01f;

		[SerializeField]
		private float m_SetDefaultMousePositionMod = 1f;

		private ModificableDeBool m_activadoOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		private PelvisMovementController m_controller;

		[SerializeReference]
		private EmulatedMousePosition m_MousePosition;

		public bool debugDraw;

		private IIKUpdater m_IIKUpdater;

		private Matrix4x4 m_AfterIKLayerZeroPelvisMatrix;

		private Matrix4x4 m_AfterIKLayerZeroPelvisMatrixNoScale;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update2;

		public bool activo
		{
			get
			{
				if (m_activadoOR.Or(m_forzarActivado))
				{
					return base.enabled;
				}
				return false;
			}
		}

		public ModificableDeBool activadoOR => m_activadoOR;

		public event UserWorldPositionCalculedHandler userWorldPositionCalculed;

		protected override void AwakeUnityEvent()
		{
			m_IIKUpdater = this.GetComponentEnCharacter<IIKUpdater>();
			if (m_IIKUpdater == null)
			{
				throw new ArgumentNullException("iKBeforePhysicsV2", "iKBeforePhysicsV2 null reference.");
			}
			m_MousePosition = new EmulatedMousePosition(0f, 1f, -1f, 1f);
			base.AwakeUnityEvent();
			m_controller = GetComponent<PelvisMovementController>();
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_IIKUpdater.onSingleIKUpdatedPass1 += M_IIKUpdater_passed;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_IIKUpdater != null)
			{
				m_IIKUpdater.onSingleIKUpdatedPass1 -= M_IIKUpdater_passed;
			}
			m_MousePosition.SetToInitial(screenCenter);
			m_firstFrameActive = true;
		}

		private void M_IIKUpdater_passed(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (IKEventData.layer == 0 && IKEventData.esUltimoDeLayer && PassEventData.esUltimo)
			{
				Transform transform = m_controller.character.bones.pelvis.transform;
				Vector3 position = transform.position;
				Quaternion q = transform.rotation * m_controller.character.bones.pelvis.offSetToForward;
				_ = transform.lossyScale;
				m_AfterIKLayerZeroPelvisMatrix = Matrix4x4.TRS(position, q, transform.lossyScale);
				m_AfterIKLayerZeroPelvisMatrixNoScale = Matrix4x4.TRS(position, q, Vector3.one);
			}
		}

		public override void OnUpdateEvent1()
		{
			if (!activo)
			{
				m_firstFrameActive = true;
				m_MousePosition.SetToInitial(screenCenter);
			}
			else
			{
				if (!Singleton<PlayerInputProxy>.instance.fire1.heldDown)
				{
					return;
				}
				Camera camera = Singleton<CurrentMainChar>.instance.camara?.camara;
				if (camera == null)
				{
					return;
				}
				InputProxyVirtualesV2 toolMovement = Singleton<PlayerInputProxy>.instance.toolMovement;
				if (!toolMovement.goingDown && toolMovement.wheelAxis == 0f)
				{
					float z = Vector3.Distance(m_controller.character.bones.pelvis.posicionFinal, m_controller.character.bones.head.posicionFinal);
					if (m_firstFrameActive)
					{
						Vector3 position = m_AfterIKLayerZeroPelvisMatrix.MultiplyPoint3x4(m_controller.currentLocalTarget);
						Vector3 vector = camera.WorldToViewportPoint(position);
						float num = vector.x - screenCenter.x;
						float num2 = vector.y - screenCenter.y;
						m_MousePosition.Forzar(new Vector2(screenCenter.x + num * m_SetDefaultMousePositionMod, screenCenter.y + num2 * m_SetDefaultMousePositionMod));
						m_firstFrameActive = false;
					}
					m_MousePosition.Update(toolMovement, m_sensibilidadParaMouseHorizantal, m_sensibilidadParaMouseVertical, 1f);
					Vector2 viewportPosition = m_MousePosition.viewportPosition;
					Vector3 userWorldPositiob = camera.ViewportToWorldPoint(new Vector3(viewportPosition.x, viewportPosition.y, z));
					_ = debugDraw;
					this.userWorldPositionCalculed?.Invoke(ref userWorldPositiob, this);
					Vector3 vector2 = m_AfterIKLayerZeroPelvisMatrixNoScale.inverse.MultiplyPoint3x4(userWorldPositiob);
					Vector3 point = ((!m_usarDificultad) ? vector2 : m_controller.ModificarConDificultad(vector2));
					Vector3 position2 = m_AfterIKLayerZeroPelvisMatrixNoScale.MultiplyPoint3x4(point);
					_ = debugDraw;
					Vector3 vector3 = camera.WorldToViewportPoint(position2);
					m_MousePosition.Forzar(new Vector2(vector3.x, vector3.y));
					Vector2 viewportPosition2 = m_MousePosition.viewportPosition;
					Vector3 point2 = camera.ViewportToWorldPoint(new Vector3(viewportPosition2.x, viewportPosition2.y, z));
					_ = debugDraw;
					Vector3 pelvisLocalPosition = m_AfterIKLayerZeroPelvisMatrixNoScale.inverse.MultiplyPoint3x4(point2);
					pelvisLocalPosition.y = m_controller.currentLocalTarget.y;
					m_controller.ControlForze(pelvisLocalPosition);
				}
			}
		}
	}
}
