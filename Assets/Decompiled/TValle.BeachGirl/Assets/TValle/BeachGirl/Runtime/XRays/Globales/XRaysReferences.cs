using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.XRays.Globales
{
	public class XRaysReferences : Singleton<XRaysReferences>
	{
		[SerializeField]
		private GameObject m_pelvisCameraPrefab;

		[SerializeField]
		private GameObject m_bocaCameraPrefab;

		[SerializeField]
		private XRayBocaUI m_XRayBocaUI;

		[SerializeField]
		private XRayPelvisUI m_XRayPelvisUI;

		public GameObject pelvisCameraPrefab => m_pelvisCameraPrefab;

		public GameObject bocaCameraPrefab => m_bocaCameraPrefab;

		public XRayBocaUI xRayBocaUI => m_XRayBocaUI;

		public XRayPelvisUI xRayPelvisUI => m_XRayPelvisUI;

		protected override void InitData(bool esEditorTime)
		{
			base.InitData(esEditorTime);
			if (m_bocaCameraPrefab == null)
			{
				throw new ArgumentNullException("m_bocaCameraPrefab", "m_bocaCameraPrefab null reference.");
			}
			if (m_pelvisCameraPrefab == null)
			{
				throw new ArgumentNullException("m_pelvisCameraPrefab", "m_pelvisCameraPrefab null reference.");
			}
			if (m_XRayBocaUI == null)
			{
				throw new ArgumentNullException("m_XRayBocaUI", "m_XRayBocaUI null reference.");
			}
			if (m_XRayPelvisUI == null)
			{
				throw new ArgumentNullException("m_XRayPelvisUI", "m_XRayPelvisUI null reference.");
			}
		}
	}
}
