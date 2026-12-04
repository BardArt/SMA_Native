using System;
using UnityEngine;

namespace Assets.FinalIk
{
	public class LookAtIKTargets : CustomMonobehaviour
	{
		[Serializable]
		public class Targets
		{
			[SerializeField]
			private LookAtTargetWieghtPar m_master = new LookAtTargetWieghtPar();

			[SerializeField]
			private LookAtTargetWieghtPar m_slot1 = new LookAtTargetWieghtPar();

			[SerializeField]
			private LookAtTargetWieghtPar m_slot2 = new LookAtTargetWieghtPar();

			[SerializeField]
			private LookAtTargetWieghtPar m_slot3 = new LookAtTargetWieghtPar();

			[SerializeField]
			private LookAtTargetWieghtPar m_slot4 = new LookAtTargetWieghtPar();

			public LookAtTargetWieghtPar master => m_master;

			public LookAtTargetWieghtPar slot1 => m_slot1;

			public LookAtTargetWieghtPar slot2 => m_slot2;

			public LookAtTargetWieghtPar slot3 => m_slot3;

			public LookAtTargetWieghtPar slot4 => m_slot4;

			public LookAtTargetWieghtPar ObtenerSlot(int index)
			{
				if (index < 0)
				{
					return null;
				}
				if (index > 4)
				{
					return null;
				}
				return index switch
				{
					0 => m_master, 
					1 => m_slot1, 
					2 => m_slot2, 
					3 => m_slot3, 
					4 => m_slot4, 
					_ => throw new ArgumentOutOfRangeException(index.ToString()), 
				};
			}
		}

		[SerializeField]
		private Targets m_primarios = new Targets();

		[SerializeField]
		private Targets m_segundarios = new Targets();

		private LookAtTargetWieghtParCollection m_primariosColleccion = new LookAtTargetWieghtParCollection();

		private LookAtTargetWieghtParCollection m_segundariosColleccion = new LookAtTargetWieghtParCollection();

		public LookAtTargetWieghtParCollection primariosCollection => m_primariosColleccion;

		public LookAtTargetWieghtParCollection segundariosCollection => m_segundariosColleccion;

		public Targets primarios => m_primarios;

		public Targets segundarios => m_segundarios;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_primariosColleccion.master = m_primarios.master;
			m_primariosColleccion.Add(m_primarios.slot1);
			m_primariosColleccion.Add(m_primarios.slot2);
			m_primariosColleccion.Add(m_primarios.slot3);
			m_primariosColleccion.Add(m_primarios.slot4);
			m_segundariosColleccion.master = m_segundarios.master;
			m_segundariosColleccion.Add(m_segundarios.slot1);
			m_segundariosColleccion.Add(m_segundarios.slot2);
			m_segundariosColleccion.Add(m_segundarios.slot3);
			m_segundariosColleccion.Add(m_segundarios.slot4);
		}
	}
}
