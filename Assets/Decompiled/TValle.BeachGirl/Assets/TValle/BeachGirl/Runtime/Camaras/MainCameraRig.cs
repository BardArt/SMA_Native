using Assets.Base.CustomMonoBehaviours.Runtime;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Camaras
{
	[RequireComponent(typeof(CamaraAtable))]
	public class MainCameraRig : InstantiatedSingleton<MainCameraRig>
	{
		private CamaraAtable m_CamaraAtable;

		public CamaraAtable camaraAtable => m_CamaraAtable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_CamaraAtable = GetComponent<CamaraAtable>();
		}
	}
}
