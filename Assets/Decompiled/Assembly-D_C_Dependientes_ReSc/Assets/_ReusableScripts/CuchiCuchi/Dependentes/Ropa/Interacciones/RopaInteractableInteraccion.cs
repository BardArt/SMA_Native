using System;
using System.Collections;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ropa.Interacciones
{
	[RequireComponent(typeof(Interaccion))]
	public class RopaInteractableInteraccion : CustomMonobehaviour
	{
		[Serializable]
		public class Config
		{
			public float velocity = 1f;
		}

		[SerializeField]
		private Transform m_copier;

		[SerializeField]
		[ReadOnlyUI]
		private float m_w;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_worldPosition;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_worldNormal;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_worldUp;

		[SerializeField]
		[ReadOnlyUI]
		private GuiaDeRopaInteractable m_currentGuia;

		public Config config = new Config();

		private Interaccion m_Interaccion;

		private CoroutineCapsule m_FollowCoroutine;

		public float w => m_w;

		public Vector3 worldPosition => m_worldPosition;

		public Vector3 worldNormal => m_worldNormal;

		public Vector3 worldUp => m_worldUp;

		public GuiaDeRopaInteractable currentGuia => m_currentGuia;

		public Interaccion interaccion => m_Interaccion;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_copier == null)
			{
				throw new ArgumentNullException("m_copier", "m_copier null reference.");
			}
			m_Interaccion = GetComponent<Interaccion>();
			m_FollowCoroutine = new CoroutineCapsule(this, new CoroutineCapsuleConfig
			{
				autoRestart = false,
				autoStart = false
			});
		}

		private IEnumerator DoFollowRutine()
		{
			float modPorDistancia = 1f;
			while (m_currentGuia != null)
			{
				float num = Mathf.Lerp(1f, 0.05f, Mathf.InverseLerp(0.666f, 1f, m_w).InPow(2f));
				m_w = Mathf.MoveTowards(m_w, 1f, Time.deltaTime * config.velocity * num * modPorDistancia);
				m_currentGuia.SimularPosicion(m_w, out var totalDistance, out m_worldPosition, out m_worldNormal, out m_worldUp);
				totalDistance *= m_currentGuia.character.escala;
				modPorDistancia = Mathf.Lerp(1f, 2f, Mathf.InverseLerp(0.05f, 0.15f, totalDistance).InPow(3f));
				ActualizarCopier();
				yield return null;
			}
		}

		public void ActualizarCopier()
		{
			m_copier.position = m_worldPosition;
			m_copier.rotation = Quaternion.LookRotation(m_worldNormal, m_worldUp);
		}

		public void FollowStartPose(GuiaDeRopaInteractable guia)
		{
			m_worldPosition = guia.start.position;
			m_worldNormal = guia.start.forward;
			m_worldUp = guia.start.up;
			ActualizarCopier();
		}

		public void StartFollowing(GuiaDeRopaInteractable guia)
		{
			if (m_currentGuia != null)
			{
				StopFollowing();
			}
			m_currentGuia = guia;
			m_worldPosition = m_currentGuia.start.position;
			m_worldNormal = m_currentGuia.start.forward;
			m_worldUp = m_currentGuia.start.up;
			ActualizarCopier();
			m_FollowCoroutine.Start(DoFollowRutine());
		}

		public void StopFollowing()
		{
			m_FollowCoroutine.Stop();
			m_w = 0f;
			m_currentGuia = null;
		}
	}
}
