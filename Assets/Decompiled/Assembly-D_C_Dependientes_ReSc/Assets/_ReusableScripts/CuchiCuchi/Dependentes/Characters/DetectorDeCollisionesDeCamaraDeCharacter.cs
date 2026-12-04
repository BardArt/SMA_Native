using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	public class DetectorDeCollisionesDeCamaraDeCharacter : CustomUpdatedMonobehaviourBase
	{
		public bool activado = true;

		[ReadOnlyUI]
		[SerializeField]
		private Camera m_lastCamera;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_cameraTransform;

		[ReadOnlyUI]
		[SerializeField]
		private SphereCollider m_cameraTrigger;

		[SerializeField]
		private float m_cameraTriggerRadius;

		private TriggerEventsBroadCaster m_BroadCaster;

		private IPuppetChar m_char;

		private ICharacterControllerChar m_CCchar;

		[SerializeField]
		private SerializableHashSetList<Collider> m_lastFixedCollisionsColliders = new SerializableHashSetList<Collider>();

		public Vector3 direccionDeEscapeCalculada;

		public float cameraScaleCalculada;

		public int iteraciones = 4;

		public bool debugDraw;

		private static HashSet<HitSkinBasica> m_hittedHitSkins = new HashSet<HitSkinBasica>();

		private bool m_wasInsideHitSkin;

		public sealed override int updateEvent1Index => 19;

		public sealed override int updateEvent2Index => 8;

		public IPuppetChar puppetChar => m_char;

		public SphereCollider cameraTrigger => m_cameraTrigger;

		public float defaultCameraTriggerRadius => m_cameraTriggerRadius;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_CCchar = this.GetComponentEnCharacter<ICharacterControllerChar>();
			m_char = this.GetComponentEnCharacter<IPuppetChar>();
			if (m_char == null)
			{
				throw new ArgumentNullException("m_char", "m_char null reference.");
			}
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_wasInsideHitSkin = false;
			if (!quitting)
			{
				ClearCamera();
			}
			m_lastFixedCollisionsColliders.Clear();
		}

		private void SetCamera(Transform cameraTrans)
		{
			m_cameraTransform = cameraTrans;
			m_lastCamera = cameraTrans.GetComponentInChildren<Camera>();
			if (m_lastCamera == null)
			{
				throw new ArgumentNullException("m_lastCamera", "m_lastCamera null reference.");
			}
			Rigidbody componentInChildren = m_lastCamera.GetComponentInChildren<Rigidbody>();
			m_cameraTrigger = componentInChildren.GetComponentInChildren<SphereCollider>();
			if (m_cameraTrigger == null)
			{
				throw new ArgumentNullException("m_cameraTrigger", "m_cameraTrigger null reference.");
			}
			m_cameraTriggerRadius = m_cameraTrigger.radius;
			m_BroadCaster = m_cameraTrigger.GetComponentNotNull<TriggerEventsBroadCaster>();
			m_BroadCaster.IgnoreColliders(m_char.puppetColliders, ignore: true);
			if (m_CCchar != null)
			{
				m_CCchar.UpdateActorControllerColliders();
				m_BroadCaster.IgnoreColliders(m_CCchar.characterControllerColliders, ignore: true);
			}
			m_BroadCaster.onTriggerEnter += M_BroadCaster_onTriggerAny;
			m_BroadCaster.onTriggerStay += M_BroadCaster_onTriggerAny;
		}

		private void ClearCamera()
		{
			m_cameraTransform = null;
			m_lastCamera = null;
			m_cameraTrigger = null;
			if ((bool)m_BroadCaster)
			{
				m_BroadCaster.onTriggerEnter -= M_BroadCaster_onTriggerAny;
				m_BroadCaster.onTriggerStay -= M_BroadCaster_onTriggerAny;
				m_BroadCaster.IgnoreColliders(m_char.puppetColliders, ignore: false);
				if (m_CCchar != null)
				{
					m_CCchar.UpdateActorControllerColliders();
					m_BroadCaster.IgnoreColliders(m_CCchar.characterControllerColliders, ignore: false);
				}
			}
			m_BroadCaster = null;
		}

		private void UpdateCameraReference()
		{
			if (m_char.self.cameraAtadaTransform == null)
			{
				if (!(m_lastCamera == null))
				{
					ClearCamera();
				}
			}
			else if (m_char.self.cameraAtadaTransform != m_cameraTransform)
			{
				ClearCamera();
				SetCamera(m_char.self.cameraAtadaTransform);
			}
		}

		public sealed override void OnUpdateEvent1()
		{
			m_lastFixedCollisionsColliders.Clear();
		}

		public sealed override void OnUpdateEvent2()
		{
			UpdateCameraReference();
			if (m_lastCamera == null)
			{
				direccionDeEscapeCalculada = Vector3.zero;
				return;
			}
			direccionDeEscapeCalculada = CalcularDireccionDeEscape(m_lastFixedCollisionsColliders, m_lastFixedCollisionsColliders.Count, m_hittedHitSkins);
			Transform transform = m_lastCamera.transform;
			Vector3 worldPoint = transform.position + transform.forward * 0.0025f;
			bool flag = false;
			try
			{
				foreach (HitSkinBasica hittedHitSkin in m_hittedHitSkins)
				{
					flag = hittedHitSkin.PointIsInside(worldPoint);
					if (flag)
					{
						break;
					}
				}
			}
			finally
			{
				m_hittedHitSkins.Clear();
			}
			if (flag != m_wasInsideHitSkin)
			{
				m_wasInsideHitSkin = flag;
				if (CameraFade.CanFade())
				{
					if (flag)
					{
						CameraFade.FadeOutMain(0.333f);
					}
					else
					{
						CameraFade.FadeInMain(1f);
					}
				}
			}
			_ = debugDraw;
		}

		private Vector3 CalcularDireccionDeEscape(IList<Collider> others, int length, HashSet<HitSkinBasica> hittedHitSkins)
		{
			cameraScaleCalculada = cameraTrigger.transform.localScale.Escala();
			if (!activado)
			{
				return Vector3.zero;
			}
			int num = Mathf.Min(iteraciones, length);
			if (num <= 0)
			{
				return Vector3.zero;
			}
			length = Mathf.Min(others.Count, length);
			Vector3 position = m_cameraTransform.position;
			Quaternion rotation = m_cameraTransform.rotation;
			for (int i = 0; i < num; i++)
			{
				if (i > 0)
				{
					others.Shuffle(length);
				}
				for (int j = 0; j < length; j++)
				{
					Collider collider = others[j];
					if (collider == null)
					{
						continue;
					}
					if (i == 0)
					{
						HitSkinBasica hitSkinBasica = collider.attachedRigidbody?.GetComponent<HitSkinBasica>();
						if (hitSkinBasica != null)
						{
							hittedHitSkins.Add(hitSkinBasica);
						}
					}
					if (Physics.ComputePenetration(m_cameraTrigger, position, rotation, collider, collider.transform.position, collider.transform.rotation, out var direction, out var distance))
					{
						position += direction * distance;
					}
				}
			}
			return position - m_cameraTransform.position;
		}

		private void M_BroadCaster_onTriggerAny(Collider obj)
		{
			if (!m_char.puppetColliders.Contains(obj) && !m_char.ObjetoEsMiPene(obj) && !m_char.ObjetoEsMiDedo(obj) && !m_char.ObjetoEsMiMano(obj))
			{
				m_lastFixedCollisionsColliders.Add(obj);
			}
		}
	}
}
