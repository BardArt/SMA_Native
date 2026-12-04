using System;
using Assets._ReusableScripts.CuchiCuchi;
using InterfaceFields;
using UnityEngine;

namespace Assets
{
	public sealed class CurrentMainChar : CurrentMainCharacter<CurrentMainChar, MainChar>
	{
		public interface ICamera
		{
			AnchorMode anchorMode { get; set; }

			Camera camara { get; }

			Transform cameraTransform { get; }

			void UpdateCamera();

			void Ver(Vector3 point);

			void ForzarVista(Vector3 point);

			void DejarDeForzarVista();
		}

		public enum AnchorMode
		{
			animatorRootMotion,
			interactedRootMotion
		}

		[ConstraintType(typeof(ICamera), true)]
		[SerializeField]
		private UnityEngine.Object m_Camera;

		public ICamera camara
		{
			get
			{
				if (m_Camera == null)
				{
					return null;
				}
				return m_Camera as ICamera;
			}
		}

		public void SetCamera(ICamera camara)
		{
			if (camara == null)
			{
				throw new ArgumentNullException("camara", "camara null reference.");
			}
			m_Camera = camara as UnityEngine.Object;
		}

		public void ClearCamera()
		{
			m_Camera = null;
		}
	}
}
