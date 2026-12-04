using Assets.Base.CustomMonoBehaviours.Runtime;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Camaras
{
	[RequireComponent(typeof(Camera))]
	public class MainInternalsXRayCamera : InstantiatedSingleton<MainInternalsXRayCamera>
	{
		[SerializeField]
		private LayerMask m_onlyVaginaMask;

		[SerializeField]
		private LayerMask m_onlyAnalMask;

		[SerializeField]
		private LayerMask m_AllMask;

		private Camera m_Camera;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Camera = GetComponent<Camera>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			base.gameObject.SetActive(value: false);
		}

		public void OnlyVag()
		{
			m_Camera.cullingMask = m_onlyVaginaMask;
		}

		public void OnlyAnus()
		{
			m_Camera.cullingMask = m_onlyAnalMask;
		}

		public void All()
		{
			m_Camera.cullingMask = m_AllMask;
		}
	}
}
