using System;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers
{
	public class ManipulablePorManipulador : CustomMonobehaviour, IPuppetManipulable
	{
		private Character m_self;

		[SerializeField]
		[ReadOnlyUI]
		private ManipuladorDeCustomPoseBones m_by;

		public Character self => m_self;

		public ManipuladorDeCustomPoseBones by => m_by;

		public bool siendoManipulado
		{
			get
			{
				if (m_by != null && m_by.manipulando)
				{
					return m_by.manipulandoDataA == this;
				}
				return false;
			}
		}

		IPuppetManipulator IPuppetManipulable.by => by;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_self = this.GetComponentEnRoot<Character>();
			if (m_self == null)
			{
				throw new ArgumentNullException("m_self", "m_self null reference.");
			}
		}

		public void SetAsManipulated(ManipuladorDeCustomPoseBones by)
		{
			if (m_by != null)
			{
				throw new InvalidOperationException();
			}
			m_by = by;
		}

		public void ClearAsManipulated()
		{
			m_by = null;
		}
	}
}
