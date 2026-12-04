using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	[RequireComponent(typeof(Interaccion))]
	public class InteraccionCheckers : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		private Transform m_checkersRoot;

		public Transform checkersRoot => m_checkersRoot;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_checkersRoot == null)
			{
				throw new ArgumentNullException("checkersRoot", "checkersRoot null reference.");
			}
		}
	}
}
