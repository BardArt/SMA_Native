using System;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public sealed class EstetoscopioPiel : PiezaDeRopaBase
	{
		[Serializable]
		public class EstadoConfig
		{
			public Vector3 angleOffSet;

			public Vector3 offset;
		}

		[Serializable]
		public struct TransformEstado
		{
			public Vector3 position;

			public Quaternion rotation;
		}

		[Serializable]
		public class CurvasConfig
		{
			public AnimationCurve toNeckCentro;

			public AnimationCurve toEarsCentro;

			public AnimationCurve toNeckOrejeras;

			public AnimationCurve toEarsOrejeras;
		}

		public enum Estado
		{
			toNeck,
			toEars
		}

		public float timeToChangeState = 0.9f;

		public float timeToChangeStateOrejeras = 0.9f;

		public float initialScale = 0.75f;

		public float orejerasApertureMod = 1.25f;

		public Estado estado;

		public CurvasConfig curvasConfig = new CurvasConfig();

		public EstadoConfig neckEstadoConfig = new EstadoConfig
		{
			angleOffSet = new Vector3(218f, 0f, 0f),
			offset = new Vector3(0f, 0.058f, -0.04f)
		};

		public EstadoConfig headEstadoConfig = new EstadoConfig
		{
			angleOffSet = new Vector3(235f, 0f, 0f),
			offset = new Vector3(0f, 0f, 0f)
		};

		private Estado m_lastEstado;

		private TransformEstado m_CurrentLocalSourceDeEstetoscopio;

		private TransformEstado m_CurrentLocalTargetDeEstetoscopio;

		private Vector3 m_CurrentLocalSourceDeOrejeraL;

		private Vector3 m_CurrentLocalTargetDeOrejeraL;

		private Vector3 m_CurrentLocalSourceDeOrejeraR;

		private Vector3 m_CurrentLocalTargetDeOrejeraR;

		[SerializeField]
		private Transform estetoscopioRoot;

		[SerializeField]
		private Transform centroDeOregerasBone;

		[SerializeField]
		private BoneHijo orejeraL;

		[SerializeField]
		private BoneHijo orejeraR;

		private AnimatorCharacter m_currentUser;

		private DatosDeNeck m_currentUserNeckDatos;

		private DatosDeBoneBase m_currentUserChestDatos;

		private DatosDeBoneBase m_currentUserHeadDatos;

		private Vector3 m_targetLastLossyScale;

		public bool flagInstantMovement;

		private float m_lastStartTime;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_estetoscopioEnPosicionFinal;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_orejerasEnPosicionFinal;

		public bool enPosicionFinal
		{
			get
			{
				if (m_estetoscopioEnPosicionFinal)
				{
					return m_orejerasEnPosicionFinal;
				}
				return false;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (estetoscopioRoot == null)
			{
				throw new ArgumentNullException("estetoscopioRoot", "estetoscopioRoot null reference.");
			}
			if (centroDeOregerasBone == null)
			{
				throw new ArgumentNullException("centroDeOregerasBone", "centroDeOregerasBone null reference.");
			}
		}

		protected override void Added(ArmatureSkins owner)
		{
			base.Added(owner);
			m_currentUser = owner.GetComponentEnRoot<AnimatorCharacter>();
			if (m_currentUser == null)
			{
				throw new ArgumentNullException("@m_currentUser", "m_currentUserchar null reference.");
			}
			m_currentUserNeckDatos = m_currentUser.bones.neck;
			m_currentUserChestDatos = m_currentUser.bones.chest;
			m_currentUserHeadDatos = m_currentUser.bones.head;
			m_lastEstado = Estado.toNeck;
			flagInstantMovement = true;
			SetToNeck();
		}

		protected override void Removed(ArmatureSkins owner)
		{
			base.Removed(owner);
			m_targetLastLossyScale = Vector3.zero;
			m_currentUser = null;
			m_currentUserNeckDatos = null;
			m_currentUserHeadDatos = null;
			m_currentUserChestDatos = null;
			m_estetoscopioEnPosicionFinal = (m_orejerasEnPosicionFinal = false);
		}

		public void SetToEars()
		{
			Vector3 localEarFormHeadL = m_currentUser.localEarFormHeadL;
			Vector3 localEarFormHeadR = m_currentUser.localEarFormHeadR;
			Vector3 position = (localEarFormHeadL + localEarFormHeadR) / 2f;
			DatosDeBoneBase currentUserHeadDatos = m_currentUserHeadDatos;
			centroDeOregerasBone.InverseTransformPoint(centroDeOregerasBone.position);
			Quaternion quaternion = ObtenerRotationGlobalOnHead();
			Vector3 position2 = currentUserHeadDatos.transform.TransformPoint(position);
			m_CurrentLocalSourceDeEstetoscopio.position = currentUserHeadDatos.transform.InverseTransformPoint(centroDeOregerasBone.position);
			m_CurrentLocalSourceDeEstetoscopio.rotation = Quaternion.Inverse(currentUserHeadDatos.transform.rotation) * centroDeOregerasBone.rotation;
			m_CurrentLocalTargetDeEstetoscopio.position = currentUserHeadDatos.transform.InverseTransformPoint(position2);
			m_CurrentLocalTargetDeEstetoscopio.rotation = Quaternion.Inverse(currentUserHeadDatos.transform.rotation) * quaternion;
			m_CurrentLocalSourceDeOrejeraL = centroDeOregerasBone.InverseTransformPoint(orejeraL.transform.position);
			m_CurrentLocalSourceDeOrejeraR = centroDeOregerasBone.InverseTransformPoint(orejeraR.transform.position);
			Vector3 a = currentUserHeadDatos.transform.TransformPoint(localEarFormHeadL);
			Vector3 b = currentUserHeadDatos.transform.TransformPoint(localEarFormHeadR);
			float num = Vector3.Distance(a, b) * 0.5f * orejerasApertureMod;
			float num2 = Vector3.Distance(orejeraL.transform.position, centroDeOregerasBone.position);
			float num3 = Vector3.Distance(orejeraR.transform.position, centroDeOregerasBone.position);
			m_CurrentLocalTargetDeOrejeraL = centroDeOregerasBone.InverseTransformPoint(orejeraL.transform.TransformPoint(-orejeraL.rootBone.boneLocalForward * (num - num2)));
			m_CurrentLocalTargetDeOrejeraR = centroDeOregerasBone.InverseTransformPoint(orejeraR.transform.TransformPoint(-orejeraR.rootBone.boneLocalForward * (num - num3)));
		}

		private Quaternion ObtenerRotationGlobalOnHead()
		{
			return Quaternion.LookRotation(Math3d.ProjectVectorOnPlane(m_currentUserChestDatos.currentUp, m_currentUserHeadDatos.currentForward), m_currentUserHeadDatos.currentUp) * Quaternion.Euler(headEstadoConfig.angleOffSet);
		}

		private Quaternion ObtenerRotationLocalOnHead()
		{
			return Quaternion.Inverse(m_currentUserHeadDatos.transform.rotation) * ObtenerRotationGlobalOnHead();
		}

		public void SetToNeck()
		{
			DatosDeNeck currentUserNeckDatos = m_currentUserNeckDatos;
			Matrix4x4 identity = Matrix4x4.identity;
			Quaternion initialCurrentWorldRotationDesdeChest = currentUserNeckDatos.initialCurrentWorldRotationDesdeChest;
			identity.SetTRS(currentUserNeckDatos.initialCurrentWorldPositionDesdeChest, initialCurrentWorldRotationDesdeChest, currentUserNeckDatos.transform.lossyScale);
			Vector3 position = identity.MultiplyPoint3x4(neckEstadoConfig.offset);
			initialCurrentWorldRotationDesdeChest *= Quaternion.Euler(neckEstadoConfig.angleOffSet);
			m_CurrentLocalSourceDeEstetoscopio.position = m_currentUserChestDatos.transform.InverseTransformPoint(centroDeOregerasBone.position);
			m_CurrentLocalSourceDeEstetoscopio.rotation = Quaternion.Inverse(m_currentUserChestDatos.transform.rotation) * centroDeOregerasBone.rotation;
			m_CurrentLocalTargetDeEstetoscopio.position = m_currentUserChestDatos.transform.InverseTransformPoint(position);
			m_CurrentLocalTargetDeEstetoscopio.rotation = Quaternion.Inverse(m_currentUserChestDatos.transform.rotation) * initialCurrentWorldRotationDesdeChest;
			m_CurrentLocalSourceDeOrejeraL = centroDeOregerasBone.InverseTransformPoint(orejeraL.transform.position);
			m_CurrentLocalSourceDeOrejeraR = centroDeOregerasBone.InverseTransformPoint(orejeraR.transform.position);
			m_CurrentLocalTargetDeOrejeraL = centroDeOregerasBone.InverseTransformPoint(orejeraL.transform.parent.TransformPoint(orejeraL.initialLocalPosition));
			m_CurrentLocalTargetDeOrejeraR = centroDeOregerasBone.InverseTransformPoint(orejeraL.transform.parent.TransformPoint(orejeraR.initialLocalPosition));
		}

		private float AnimationCurveLargo(AnimationCurve curve)
		{
			return curve[curve.length - 1].time;
		}

		private void UpdateRoot()
		{
			AnimationCurve animationCurve;
			AnimationCurve animationCurve2;
			DatosDeBoneBase datosDeBoneBase;
			switch (estado)
			{
			case Estado.toNeck:
				animationCurve = curvasConfig.toNeckCentro;
				animationCurve2 = curvasConfig.toNeckOrejeras;
				datosDeBoneBase = m_currentUserChestDatos;
				break;
			case Estado.toEars:
				animationCurve = curvasConfig.toEarsCentro;
				animationCurve2 = curvasConfig.toEarsOrejeras;
				datosDeBoneBase = m_currentUserHeadDatos;
				m_CurrentLocalTargetDeEstetoscopio.rotation = ObtenerRotationLocalOnHead();
				break;
			default:
				throw new ArgumentOutOfRangeException(estado.ToString());
			}
			if (animationCurve.length <= 1)
			{
				throw new NotSupportedException();
			}
			if (animationCurve2.length <= 1)
			{
				throw new NotSupportedException();
			}
			if (flagInstantMovement || m_estetoscopioEnPosicionFinal)
			{
				centroDeOregerasBone.position = datosDeBoneBase.transform.TransformPoint(m_CurrentLocalTargetDeEstetoscopio.position);
				centroDeOregerasBone.rotation = datosDeBoneBase.transform.rotation * m_CurrentLocalTargetDeEstetoscopio.rotation;
				m_estetoscopioEnPosicionFinal = true;
			}
			else
			{
				float value = Mathf.Abs(Time.time - m_lastStartTime);
				float num = Mathf.InverseLerp(0f, timeToChangeState, value);
				float time = Mathf.Lerp(0f, AnimationCurveLargo(animationCurve), num);
				time = animationCurve.Evaluate(time);
				Vector3 position = Vector3.LerpUnclamped(m_CurrentLocalSourceDeEstetoscopio.position, m_CurrentLocalTargetDeEstetoscopio.position, time);
				Quaternion quaternion = Quaternion.LerpUnclamped(m_CurrentLocalSourceDeEstetoscopio.rotation, m_CurrentLocalTargetDeEstetoscopio.rotation, time);
				centroDeOregerasBone.position = datosDeBoneBase.transform.TransformPoint(position);
				centroDeOregerasBone.rotation = datosDeBoneBase.transform.rotation * quaternion;
				if (num >= 1f)
				{
					m_estetoscopioEnPosicionFinal = true;
				}
			}
			Vector3 lossyScale = datosDeBoneBase.transform.lossyScale;
			if (m_targetLastLossyScale != lossyScale)
			{
				m_targetLastLossyScale = lossyScale;
				centroDeOregerasBone.localScale = Vector3.Scale(lossyScale, Vector3.one * initialScale);
			}
			if (flagInstantMovement || m_orejerasEnPosicionFinal)
			{
				orejeraL.transform.position = centroDeOregerasBone.TransformPoint(m_CurrentLocalTargetDeOrejeraL);
				orejeraR.transform.position = centroDeOregerasBone.TransformPoint(m_CurrentLocalTargetDeOrejeraR);
				m_orejerasEnPosicionFinal = true;
			}
			else
			{
				float value2 = Mathf.Abs(Time.time - m_lastStartTime);
				float num2 = Mathf.InverseLerp(0f, timeToChangeStateOrejeras, value2);
				float time2 = Mathf.Lerp(0f, AnimationCurveLargo(animationCurve2), num2);
				time2 = animationCurve2.Evaluate(time2);
				Vector3 position2 = Vector3.LerpUnclamped(m_CurrentLocalSourceDeOrejeraL, m_CurrentLocalTargetDeOrejeraL, time2);
				Vector3 position3 = Vector3.LerpUnclamped(m_CurrentLocalSourceDeOrejeraR, m_CurrentLocalTargetDeOrejeraR, time2);
				orejeraL.transform.position = centroDeOregerasBone.TransformPoint(position2);
				orejeraR.transform.position = centroDeOregerasBone.TransformPoint(position3);
				if (num2 >= 1f)
				{
					m_orejerasEnPosicionFinal = true;
				}
			}
			flagInstantMovement = false;
		}

		public void ActualizarEstado()
		{
			if (base.skinIsAdded && estado != m_lastEstado)
			{
				m_estetoscopioEnPosicionFinal = (m_orejerasEnPosicionFinal = false);
				m_lastStartTime = Time.time;
				m_lastEstado = estado;
				switch (estado)
				{
				case Estado.toNeck:
					SetToNeck();
					break;
				case Estado.toEars:
					SetToEars();
					break;
				default:
					throw new ArgumentOutOfRangeException(estado.ToString());
				}
			}
		}

		public void ActualizarTransforms()
		{
			if (base.skinIsAdded)
			{
				UpdateRoot();
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Set ToNeck",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			m_lastEstado = (estado = Estado.toNeck);
			flagInstantMovement = true;
			SetToNeck();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Set ToEars",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			m_lastEstado = (estado = Estado.toEars);
			flagInstantMovement = true;
			SetToEars();
		}
	}
}
