using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.Interacciones.InteractionObjects.InteraccionObjectCallBacksComponents
{
	public class InterObjInstanciador : InteraccionObjectComienzaTerminaCallBacks
	{
		public GameObject prefab;

		public Vector3 positionLocalOffset;

		public Quaternion rotationLocalOffset;

		public Vector3 scaleLocalOffset = Vector3.one;

		public bool overrideLayer;

		private GameObject m_instance;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			comienzaTime = 0.1f;
			terminaTime = 0.9f;
		}

		protected override void OnStaring(InteractionSystem interactionSystem)
		{
			if (m_instance == null && prefab == null)
			{
				throw new ArgumentNullException("prefab", "prefab null reference.");
			}
			if (!(m_instance == null))
			{
				return;
			}
			Transform parent = GetParent();
			m_instance = UnityEngine.Object.Instantiate(prefab, parent.TransformPoint(positionLocalOffset), parent.rotation * rotationLocalOffset, parent);
			m_instance.transform.localScale = scaleLocalOffset;
			if (overrideLayer)
			{
				m_instance.transform.ExecDeepChild(delegate(Transform t)
				{
					t.gameObject.layer = parent.gameObject.layer;
				});
			}
			if (m_instance.gameObject.activeSelf)
			{
				m_instance.gameObject.SetActive(value: false);
			}
		}

		protected override void OnComienza()
		{
			m_instance.gameObject.SetActive(value: true);
		}

		protected override void OnTermina()
		{
			m_instance.gameObject.SetActive(value: false);
		}

		protected virtual Transform GetParent()
		{
			return base.transform;
		}
	}
}
