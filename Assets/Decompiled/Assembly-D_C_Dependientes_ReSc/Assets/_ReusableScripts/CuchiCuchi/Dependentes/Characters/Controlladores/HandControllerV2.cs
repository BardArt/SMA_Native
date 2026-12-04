using System;
using System.Collections;
using System.Linq;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones.MaleInteractions;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores
{
	public class HandControllerV2 : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Limites
		{
			public Limite None = new Limite
			{
				defaultDepth = 0.25f,
				maxDepth = 0.25f
			};

			public Limite massage = new Limite
			{
				defaultDepth = 0.3f,
				maxDepth = 0.3f
			};

			public Limite finger = new Limite
			{
				defaultDepth = 0.26f,
				maxDepth = 0.3f
			};

			public Limite phoneCam = new Limite
			{
				defaultDepth = 0.2f,
				maxDepth = 0.1f
			};

			public Limite camera = new Limite
			{
				defaultDepth = 0.15f,
				maxDepth = 0.0001f
			};
		}

		[Serializable]
		public class InitialViewPositions
		{
			public Vector2 None = new Vector2
			{
				x = 0.63f,
				y = 0.25f
			};

			public Vector2 massage = new Vector2
			{
				x = 0.63f,
				y = 0.25f
			};

			public Vector2 finger = new Vector2
			{
				x = 0.63f,
				y = 0.25f
			};

			public Vector2 phoneCam = new Vector2
			{
				x = 0.63f,
				y = 0f
			};

			public Vector2 camera = new Vector2
			{
				x = 1.1f,
				y = 0.2f
			};
		}

		[Serializable]
		public class Limite
		{
			public float defaultDepth = 0.5f;

			public float maxDepth = 0.5f;
		}

		public Side side;

		public HandTipoDePose tipoDePose = HandTipoDePose.massage;

		[SerializeField]
		private Quaternion m_defOffsetMassage;

		[SerializeField]
		private Quaternion m_defOffsetFinger;

		[SerializeField]
		private Quaternion m_defOffsetPhoneCam;

		[SerializeField]
		private Quaternion m_defOffsetCamera;

		[SerializeField]
		private Quaternion m_defOffsetGrab;

		private Transform m_head;

		private Character m_Character;

		private FingerPhyscisController m_FingerPhyscisController;

		private HandCameraControllerV2 m_handCameraController;

		public Limites limites = new Limites();

		public InitialViewPositions initialViewPositions = new InitialViewPositions();

		[SerializeField]
		private Vector3 m_handForward = Vector3.up;

		[SerializeField]
		private Vector3 m_handUp = -Vector3.right;

		private Quaternion m_RotationMatrix;

		private InteraccionesBasicasDeMale m_InteraccionesBasicasDeMale;

		private InteraccionDeCharacter m_massage;

		private InteraccionDeCharacter m_finger;

		private InteraccionDeCharacter m_phoneCam;

		private InteraccionDeCharacter m_camera;

		private InteraccionDeCharacter m_grab;

		private MaleHandInteractionTarget m_massage_R_Target;

		private MaleHandInteractionTarget m_finger_R_Target;

		private MaleHandInteractionTarget m_phoneCam_R_Target;

		private MaleHandInteractionTarget m_camera_Target;

		private MaleHandInteractionTarget m_grab_R_Target;

		[Obsolete("", true)]
		private MaleHandInteractionTarget m_pick_R_Target;

		[SerializeField]
		[Obsolete("", true)]
		private Quaternion m_defOffsetPick;

		[Obsolete("", true)]
		private InteraccionDeCharacter m_pick;

		public bool flagForzeNewHandRotationMode;

		private IHandActivador m_activador;

		public bool usarRotationMetodoViejo
		{
			get
			{
				if (Singleton<ConfiguracionGeneralDeInputs>.instance.useLegacyHandRotationMode)
				{
					return !flagForzeNewHandRotationMode;
				}
				return false;
			}
		}

		public Transform currentPose => GetCurrentPose();

		public Transform currentPoseIndex => GetCurrentPoseIndex();

		public Quaternion currentDefOffset => GetCurrentDefOffset();

		public bool handEstaSiendoUsada => GetCurrentInteraction().instancia.ejecutandose;

		public float weigth
		{
			get
			{
				if (!handEstaSiendoUsada)
				{
					return 0f;
				}
				return GetCurrentInteraction().instancia.currentEstado.estados[0].timerWeigth;
			}
		}

		public HandCameraControllerV2 handCameraController => m_handCameraController;

		public FingerPhyscisController fingerPhyscisController => m_FingerPhyscisController;

		public bool isMovingHand
		{
			get
			{
				if (m_handCameraController.handWasMoved)
				{
					return base.enabled;
				}
				return false;
			}
		}

		public Character character => m_Character;

		public Quaternion armatureOrientationOffSet => m_Character.armatureOrientationOffSet;

		public Quaternion skeletonRotationFix => m_RotationMatrix;

		public IHandActivador activador => m_activador;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_RotationMatrix = Quaternion.LookRotation(m_handForward, m_handUp);
			m_Character = GetComponentInParent<Character>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			m_InteraccionesBasicasDeMale = m_Character.GetComponentInChildren<InteraccionesBasicasDeMale>();
			if (m_InteraccionesBasicasDeMale == null)
			{
				throw new ArgumentNullException("m_InteraccionesBasicasDeMale", "m_InteraccionesBasicasDeMale null reference.");
			}
			if (!m_InteraccionesBasicasDeMale.isAwaken)
			{
				m_InteraccionesBasicasDeMale.ManualAwake();
			}
			m_activador = GetComponentInParent<IHandActivador>();
			if (m_activador == null)
			{
				throw new ArgumentNullException("m_activador", "m_activador null reference.");
			}
			m_handCameraController = this.GetComponentNotNull<HandCameraControllerV2>();
			m_massage = m_InteraccionesBasicasDeMale.Obtener(InteraccionesBasicasDeMale.InteraccionSegundariaName.massage_R);
			m_finger = m_InteraccionesBasicasDeMale.Obtener(InteraccionesBasicasDeMale.InteraccionSegundariaName.finger_R);
			m_phoneCam = m_InteraccionesBasicasDeMale.Obtener(InteraccionesBasicasDeMale.InteraccionSegundariaName.phone_Cam);
			m_camera = m_InteraccionesBasicasDeMale.Obtener(InteraccionesBasicasDeMale.InteraccionSegundariaName.camera);
			m_grab = m_InteraccionesBasicasDeMale.Obtener(InteraccionesBasicasDeMale.InteraccionSegundariaName.grab_R);
			m_massage_R_Target = m_massage.instancia.GetComponentsInChildren<MaleHandInteractionTarget>().FirstOrDefault(delegate(MaleHandInteractionTarget inte)
			{
				if (!inte.isAwaken)
				{
					inte.ManualAwake();
				}
				return inte.interactionTarget.effectorType == FullBodyBipedEffector.RightHand;
			});
			m_finger_R_Target = m_finger.instancia.GetComponentsInChildren<MaleHandInteractionTarget>().FirstOrDefault(delegate(MaleHandInteractionTarget inte)
			{
				if (!inte.isAwaken)
				{
					inte.ManualAwake();
				}
				return inte.interactionTarget.effectorType == FullBodyBipedEffector.RightHand;
			});
			m_phoneCam_R_Target = m_phoneCam.instancia.GetComponentsInChildren<MaleHandInteractionTarget>().FirstOrDefault(delegate(MaleHandInteractionTarget inte)
			{
				if (!inte.isAwaken)
				{
					inte.ManualAwake();
				}
				return inte.interactionTarget.effectorType == FullBodyBipedEffector.RightHand;
			});
			m_camera_Target = m_camera.instancia.GetComponentsInChildren<MaleHandInteractionTarget>().FirstOrDefault(delegate(MaleHandInteractionTarget inte)
			{
				if (!inte.isAwaken)
				{
					inte.ManualAwake();
				}
				return inte.interactionTarget.effectorType == FullBodyBipedEffector.RightHand;
			});
			m_grab_R_Target = m_grab.instancia.GetComponentsInChildren<MaleHandInteractionTarget>().FirstOrDefault(delegate(MaleHandInteractionTarget inte)
			{
				if (!inte.isAwaken)
				{
					inte.ManualAwake();
				}
				return inte.interactionTarget.effectorType == FullBodyBipedEffector.RightHand;
			});
			m_head = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.Head);
			m_defOffsetMassage = Quaternion.Inverse(m_head.rotation) * m_massage_R_Target.transform.rotation;
			m_defOffsetFinger = Quaternion.Inverse(m_head.rotation) * m_finger_R_Target.transform.rotation;
			m_defOffsetPhoneCam = Quaternion.Inverse(m_head.rotation) * m_phoneCam_R_Target.transform.rotation;
			m_defOffsetCamera = Quaternion.Inverse(m_head.rotation) * m_camera_Target.transform.rotation;
			m_defOffsetGrab = Quaternion.Inverse(m_head.rotation) * m_grab_R_Target.transform.rotation;
			SetYieldStart();
		}

		public Vector2 GetCurrentInitialViewPosition()
		{
			switch (tipoDePose)
			{
			case HandTipoDePose.None:
				return initialViewPositions.None;
			case HandTipoDePose.massage:
			case HandTipoDePose.grab:
				return initialViewPositions.massage;
			case HandTipoDePose.finger:
				return initialViewPositions.finger;
			case HandTipoDePose.phoneCam:
				return initialViewPositions.phoneCam;
			case HandTipoDePose.camera:
				return initialViewPositions.camera;
			default:
				throw new ArgumentOutOfRangeException(tipoDePose.ToString());
			}
		}

		public void GetCurrentInteractionDepths(out float minDepth, out float defDepth, out float maxDepth)
		{
			switch (tipoDePose)
			{
			case HandTipoDePose.None:
				defDepth = limites.None.defaultDepth;
				maxDepth = limites.None.maxDepth;
				break;
			case HandTipoDePose.massage:
			case HandTipoDePose.grab:
				defDepth = limites.massage.defaultDepth;
				maxDepth = limites.massage.maxDepth;
				break;
			case HandTipoDePose.finger:
				defDepth = limites.finger.defaultDepth;
				maxDepth = limites.finger.maxDepth;
				break;
			case HandTipoDePose.phoneCam:
				defDepth = limites.phoneCam.defaultDepth;
				maxDepth = limites.phoneCam.maxDepth;
				break;
			case HandTipoDePose.camera:
				defDepth = limites.camera.defaultDepth;
				maxDepth = limites.camera.maxDepth;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipoDePose.ToString());
			}
			maxDepth *= m_Character.escala;
			defDepth *= m_Character.escala;
			minDepth = 0f - defDepth;
		}

		private InteraccionDeCharacter GetCurrentInteraction()
		{
			return tipoDePose switch
			{
				HandTipoDePose.massage => m_massage, 
				HandTipoDePose.finger => m_finger, 
				HandTipoDePose.phoneCam => m_phoneCam, 
				HandTipoDePose.camera => m_camera, 
				HandTipoDePose.grab => m_grab, 
				_ => throw new ArgumentOutOfRangeException(tipoDePose.ToString()), 
			};
		}

		private Transform GetCurrentPose()
		{
			switch (tipoDePose)
			{
			case HandTipoDePose.massage:
				if (!(m_massage_R_Target != null))
				{
					return null;
				}
				return m_massage_R_Target.transform;
			case HandTipoDePose.finger:
				if (!(m_finger_R_Target != null))
				{
					return null;
				}
				return m_finger_R_Target.transform;
			case HandTipoDePose.phoneCam:
				if (!(m_phoneCam_R_Target != null))
				{
					return null;
				}
				return m_phoneCam_R_Target.transform;
			case HandTipoDePose.camera:
				if (!(m_camera_Target != null))
				{
					return null;
				}
				return m_camera_Target.transform;
			case HandTipoDePose.grab:
				if (!(m_grab_R_Target != null))
				{
					return null;
				}
				return m_grab_R_Target.transform;
			default:
				throw new ArgumentOutOfRangeException(tipoDePose.ToString());
			}
		}

		private Transform GetCurrentPoseIndex()
		{
			switch (tipoDePose)
			{
			case HandTipoDePose.massage:
				if (!(m_massage_R_Target != null))
				{
					return null;
				}
				return m_massage_R_Target.proximalIndex;
			case HandTipoDePose.finger:
				if (!(m_massage_R_Target != null))
				{
					return null;
				}
				return m_finger_R_Target.proximalIndex;
			case HandTipoDePose.phoneCam:
				if (!(m_massage_R_Target != null))
				{
					return null;
				}
				return m_phoneCam_R_Target.proximalIndex;
			case HandTipoDePose.camera:
				if (!(m_massage_R_Target != null))
				{
					return null;
				}
				return m_camera_Target.proximalIndex;
			default:
				throw new ArgumentOutOfRangeException(tipoDePose.ToString());
			}
		}

		private Quaternion GetCurrentDefOffset()
		{
			return tipoDePose switch
			{
				HandTipoDePose.massage => m_defOffsetMassage, 
				HandTipoDePose.finger => m_defOffsetFinger, 
				HandTipoDePose.phoneCam => m_defOffsetPhoneCam, 
				HandTipoDePose.camera => m_defOffsetCamera, 
				HandTipoDePose.grab => m_defOffsetGrab, 
				_ => throw new ArgumentOutOfRangeException(tipoDePose.ToString()), 
			};
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_handCameraController.activado = (m_handCameraController.puedeMoverHand = true);
			if (base.isStared)
			{
				currentPose.SetPositionAndRotation(m_handCameraController.hand.position, m_handCameraController.hand.rotation);
				GetCurrentInteraction().instancia.Ejecutar(int.MaxValue, -1f, ControllerPrioridadConfig.interrumpir, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_handCameraController.activado = (m_handCameraController.puedeMoverHand = false);
			GetCurrentInteraction().instancia.Detener();
			flagForzeNewHandRotationMode = false;
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			do
			{
				yield return null;
				m_FingerPhyscisController = this.GetComponentEnRoot<FingerPhyscisController>(includeInactive: true);
			}
			while (m_FingerPhyscisController == null);
			m_handCameraController.Init(side);
		}

		public void SetViewPortContainer(IViewPortPositionContainer viewPortPositionContainer)
		{
			m_handCameraController.viewPortPositionContainer = viewPortPositionContainer;
		}

		public void SetDepthContainer(IDepthPositionContainer depthPositionContainer)
		{
			m_handCameraController.depthPositionContainer = depthPositionContainer;
		}

		public void ResetRotationOffset()
		{
			m_handCameraController.fixingRotationOffSet = Quaternion.identity;
			m_handCameraController.userRotationOffSet = Quaternion.identity;
			m_handCameraController.fixingPositionOffSet = Vector3.zero;
		}

		public void SetRotationOffset(Quaternion offsetAngles)
		{
			m_handCameraController.userRotationOffSet = offsetAngles;
		}
	}
}
