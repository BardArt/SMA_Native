using System.Collections;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Interactables.Penetradores
{
	public class RecorridoLinearDePenetradorVirtual : RecorridoLinearDePenetradorBase
	{
		[ReadOnlyUI]
		[SerializeField]
		protected Penis m_Penis;

		public Vector3 localForward = Vector3.forward;

		public float timeToChange = 0.25f;

		public float ignorarEreccionWeigth = 1f;

		[ReadOnlyUI]
		[SerializeField]
		protected Vector3 m_currentLocalForward;

		private AnimatorCharacter m_character;

		private Vector3 currentVelocity;

		public override Penetrador penetrador => m_Penis;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_PuntosGuiasRecorridoLinear.updatingCurvas += M_PuntosGuiasRecorridoLinear_updatingCurvas;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_PuntosGuiasRecorridoLinear != null)
			{
				m_PuntosGuiasRecorridoLinear.updatingCurvas -= M_PuntosGuiasRecorridoLinear_updatingCurvas;
			}
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			m_Penis = null;
			while (m_Penis == null)
			{
				yield return null;
				m_Penis = this.GetComponentEnRoot<Penis>();
			}
			m_character = m_Penis.GetRootOwner() as AnimatorCharacter;
			m_PuntosGuiasRecorridoLinear.puntos = m_Penis.partesEnOrden.Select((PenisPart p) => p.physicBone.transform.CloneTransform()).ToList();
			m_PuntosGuiasRecorridoLinear.puntos.Add(m_Penis.tipPhysics.CloneTransform());
			m_PuntosGuiasRecorridoLinear.puntos.ForEach(delegate(Transform p)
			{
				p.parent = base.transform;
			});
		}

		private void M_PuntosGuiasRecorridoLinear_updatingCurvas()
		{
			Transform puntoBaseTransform = m_Penis.penisLinearChain.puntoBaseTransform;
			Quaternion rotation = m_Penis.skinSurfaceTransform.rotation * m_character.armatureOrientationOffSet;
			base.transform.SetPositionAndRotation(puntoBaseTransform.position, rotation);
			m_currentLocalForward = Vector3.SmoothDamp(m_currentLocalForward, localForward, ref currentVelocity, timeToChange);
			Vector3 normalized = base.transform.TransformDirection(m_currentLocalForward).normalized;
			float num = Mathf.Lerp(m_Penis.worldScale, m_Penis.worldScaleIgnorandoEreccion, ignorarEreccionWeigth);
			Quaternion rotation2 = Quaternion.LookRotation(normalized, base.transform.up);
			for (int i = 0; i < m_PuntosGuiasRecorridoLinear.puntos.Count; i++)
			{
				Transform obj = m_PuntosGuiasRecorridoLinear.puntos[i];
				bool flag = i.IsLastIndex(m_PuntosGuiasRecorridoLinear.puntos.Count);
				obj.SetPositionAndRotation(base.transform.position + normalized * (0.02f * num * ((float)i + (flag ? 1f : 0f))), rotation2);
			}
		}
	}
}
