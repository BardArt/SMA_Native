using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Particulas.Penes
{
	[Obsolete("las eyaculaciones no van a ser manuales")]
	[RequireComponent(typeof(ParticulasDeSemenParaPene))]
	public class ParticulasDeSemenParaPeneUserControl : CustomUpdatedMonobehaviourBase
	{
		public KeyCode key = KeyCode.P;

		private ParticulasDeSemenParaPene m_ParticulasDeSemenParaPene;

		public override int updateEvent1Index => 0;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ParticulasDeSemenParaPene = GetComponent<ParticulasDeSemenParaPene>();
		}

		public sealed override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			if (Input.GetKeyUp(key))
			{
				m_ParticulasDeSemenParaPene.Eyacular();
			}
		}
	}
}
