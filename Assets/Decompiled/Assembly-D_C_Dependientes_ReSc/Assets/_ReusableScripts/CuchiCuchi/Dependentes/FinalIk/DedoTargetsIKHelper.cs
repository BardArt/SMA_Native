using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	[Serializable]
	public class DedoTargetsIKHelper
	{
		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_offsetParaDistalFromDirectionToProximital;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_offsetParaHand;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_offsetParaProximital;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_offsetParaDistal;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_ProximitalLocalRotationFromHand;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_DistalLocalRotationFromProximal;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_ProximitalLocalPositionFromHand;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_DistalLocalPositionFromHand;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_Hand;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_Proximal;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_DistalTarget;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_HandGuia;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_ProximalGuia;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_DistalGuia;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_ProximitalCurrentLocalRotationFromHand;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_DistalCurrentLocalRotationFromProximal;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_ProximitalCurrentLocalPositionFromHand;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_DistalCurrentLocalPositionFromHand;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_ProximitalLocalRotationFromHandPoseResult;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_DistalLocalRotationFromProximalPoseResult;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_ProximitalLocalPositionFromHandPoseResult;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_DistalLocalPositionFromHandPoseResult;

		public DedoTargetsIKHelper(Transform Hand, Transform Proximal, Transform DistalTarget, Transform HandGuide, Transform DistalGuide, Transform ProximalGuide = null)
		{
			if (Hand == null)
			{
				throw new ArgumentNullException("Hand", "Hand null reference.");
			}
			if (Proximal == null)
			{
				throw new ArgumentNullException("Proximal", "Proximal null reference.");
			}
			if (DistalTarget == null)
			{
				throw new ArgumentNullException("DistalTarget", "DistalTarget null reference.");
			}
			if (HandGuide == null)
			{
				throw new ArgumentNullException("HandGuide", "HandGuide null reference.");
			}
			if (DistalGuide == null)
			{
				throw new ArgumentNullException("DistalGuide", "DistalGuide null reference.");
			}
			m_Hand = Hand;
			m_Proximal = Proximal;
			m_DistalTarget = DistalTarget;
			m_HandGuia = HandGuide;
			m_ProximalGuia = ProximalGuide;
			m_DistalGuia = DistalGuide;
			m_offsetParaHand = Quaternion.Inverse(HandGuide.rotation) * Hand.rotation;
			if (ProximalGuide != null)
			{
				m_offsetParaProximital = Quaternion.Inverse(ProximalGuide.rotation) * Proximal.rotation;
			}
			else
			{
				m_offsetParaProximital = Quaternion.identity;
			}
			m_offsetParaDistal = Quaternion.Inverse(DistalGuide.rotation) * DistalTarget.rotation;
			CalculeLocalRotationFrom(Hand, HandGuide, Proximal, ProximalGuide, m_offsetParaHand, m_offsetParaProximital, ref m_ProximitalLocalRotationFromHand);
			CalculeLocalRotationFrom(Proximal, ProximalGuide, DistalTarget, DistalGuide, m_offsetParaProximital, m_offsetParaDistal, ref m_DistalLocalRotationFromProximal);
			CalculeLocalPositionFrom(Hand, HandGuide, Proximal, ProximalGuide, m_offsetParaHand, ref m_ProximitalLocalPositionFromHand);
			CalculeLocalPositionFrom(Hand, HandGuide, DistalTarget, DistalGuide, m_offsetParaHand, ref m_DistalLocalPositionFromHand);
			Quaternion rotation = Quaternion.LookRotation(m_Proximal.position - m_DistalTarget.position, m_HandGuia.rotation * Vector3.up);
			m_offsetParaDistalFromDirectionToProximital = Quaternion.Inverse(rotation) * DistalTarget.rotation;
		}

		private static void CalculeLocalRotationFrom(Transform parent, Transform parentGuia, Transform bone, Transform guia, Quaternion parentOffset, Quaternion boneOffset, ref Quaternion resultado)
		{
			Transform parent2 = ((parentGuia == null) ? parent : parentGuia);
			Transform bone2 = ((guia == null) ? bone : guia);
			Quaternion parentOffset2 = ((parentGuia == null) ? Quaternion.identity : parentOffset);
			Quaternion boneOffset2 = ((guia == null) ? Quaternion.identity : boneOffset);
			CalculeLocalRotationFrom(parent2, bone2, parentOffset2, boneOffset2, ref resultado);
		}

		private static void CalculeLocalRotationFrom(Transform parent, Transform bone, Quaternion parentOffset, Quaternion boneOffset, ref Quaternion resultado)
		{
			Quaternion rotation = parent.rotation * parentOffset;
			resultado = Quaternion.Inverse(rotation) * (bone.rotation * boneOffset);
		}

		private static void CalculeLocalPositionFrom(Transform parent, Transform parentGuia, Transform bone, Transform guia, Quaternion parentOffset, ref Vector3 resultado)
		{
			Transform parent2 = ((parentGuia == null) ? parent : parentGuia);
			Transform bone2 = ((guia == null) ? bone : guia);
			Quaternion parentOffset2 = ((parentGuia == null) ? Quaternion.identity : parentOffset);
			CalculeLocalPositionFrom(parent2, bone2, parentOffset2, ref resultado);
		}

		private static void CalculeLocalPositionFrom(Transform parent, Transform bone, Quaternion parentOffset, ref Vector3 resultado)
		{
			Quaternion rotation = parent.rotation;
			parent.rotation = rotation * parentOffset;
			resultado = parent.InverseTransformPoint(bone.position);
			parent.rotation = rotation;
		}

		public void UpdateCurrentLocalPose()
		{
			m_ProximitalCurrentLocalPositionFromHand = m_Hand.InverseTransformPoint(m_Proximal.position);
			m_DistalCurrentLocalPositionFromHand = m_Hand.InverseTransformPoint(m_DistalTarget.position);
			m_ProximitalCurrentLocalRotationFromHand = Quaternion.Inverse(m_Hand.rotation) * m_Proximal.rotation;
			m_DistalCurrentLocalRotationFromProximal = Quaternion.Inverse(m_Proximal.rotation) * m_DistalTarget.rotation;
			m_ProximitalLocalPositionFromHandPoseResult = m_ProximitalLocalPositionFromHand;
			m_DistalLocalPositionFromHandPoseResult = m_DistalLocalPositionFromHand;
			m_ProximitalLocalRotationFromHandPoseResult = m_ProximitalLocalRotationFromHand;
			m_DistalLocalRotationFromProximalPoseResult = m_DistalLocalRotationFromProximal;
		}

		public void UpdateHandPosition()
		{
			m_Hand.SetPositionAndRotation(m_HandGuia.position, m_HandGuia.rotation * m_offsetParaHand);
		}

		public void ModificarPoseResultCasting(float characterScale, int layerMask)
		{
			float num = 0.125f * characterScale;
			Vector3 forward = m_DistalGuia.forward;
			if (Physics.Raycast(m_DistalGuia.position - forward * num * 0.8f, forward, out var hitInfo, num, layerMask, QueryTriggerInteraction.Ignore))
			{
				m_DistalLocalPositionFromHandPoseResult = m_Hand.InverseTransformPoint(hitInfo.point);
			}
		}

		public void UpdatePoseToBones(float maxDelta)
		{
			m_DistalCurrentLocalPositionFromHand = Vector3.Lerp(m_DistalCurrentLocalPositionFromHand, m_DistalLocalPositionFromHandPoseResult, maxDelta);
			m_ProximitalCurrentLocalPositionFromHand = Vector3.Lerp(m_ProximitalCurrentLocalPositionFromHand, m_ProximitalLocalPositionFromHandPoseResult, maxDelta);
			Vector3 vector = m_Hand.TransformPoint(m_ProximitalCurrentLocalPositionFromHand);
			Vector3 vector2 = m_Hand.TransformPoint(m_DistalCurrentLocalPositionFromHand);
			Quaternion rotation = Quaternion.LookRotation(vector - vector2, m_HandGuia.rotation * Vector3.up) * m_offsetParaDistalFromDirectionToProximital;
			m_DistalTarget.SetPositionAndRotation(vector2, rotation);
		}
	}
}
