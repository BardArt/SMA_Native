using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Characteres
{
	[RequireComponent(typeof(SimpleCharacter))]
	[RequireComponent(typeof(Camera))]
	public class SimpleCharacterMainCamera : CustomMonobehaviour, CurrentMainChar.ICamera
	{
		private Camera m_SimpleCharacter;

		private Camera m_Camera;

		public Camera camara => m_Camera;

		public Transform cameraTransform => m_Camera.transform;

		public CurrentMainChar.AnchorMode anchorMode
		{
			get
			{
				return CurrentMainChar.AnchorMode.animatorRootMotion;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SimpleCharacter = GetComponent<Camera>();
			m_Camera = GetComponent<Camera>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Singleton<CurrentMainChar>.instance.SetCamera(this);
		}

		public void DejarDeForzarVista()
		{
		}

		public void ForzarVista(Vector3 point)
		{
			base.transform.LookAt(point);
		}

		public void UpdateCamera()
		{
		}

		public void Ver(Vector3 point)
		{
			base.transform.LookAt(point);
		}
	}
}
