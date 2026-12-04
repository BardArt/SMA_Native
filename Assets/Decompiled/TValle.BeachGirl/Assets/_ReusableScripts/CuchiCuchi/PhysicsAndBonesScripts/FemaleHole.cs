using System;
using System.Collections.Generic;
using Assets.Base.Joints;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Sexual;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[Obsolete("", true)]
	public abstract class FemaleHole : Circular8BoneChain, IFemaleHole, IHole, IPenetrable, IComponentStartable, IPhysicsHole
	{
		private Character m_owner;

		private IFemaleChar m_FemaleChar;

		public sealed override ICharacter owner => m_owner;

		public IFemaleChar femaleChar => m_FemaleChar;

		public Character characterOwner => m_owner;

		IFemaleChar IFemaleHole.femaleChar => m_FemaleChar;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_owner = GetComponentInParent<Character>();
			m_FemaleChar = m_owner as IFemaleChar;
			if (m_FemaleChar == null)
			{
				throw new ArgumentNullException("m_FemaleChar", "m_FemaleChar null reference.");
			}
		}

		public void ObtenerHolesCollidersDelCharExcluyendo(List<Collider> result, IHole hole)
		{
			if (hole == null)
			{
				result.AddRange(m_FemaleChar.vagColliders);
				result.AddRange(m_FemaleChar.anusColliders);
				result.AddRange(m_FemaleChar.bocaColliders);
				return;
			}
			if (hole != m_FemaleChar.vagHole && m_FemaleChar.vagColliders != null)
			{
				result.AddRange(m_FemaleChar.vagColliders);
			}
			if (hole != m_FemaleChar.anusHole && m_FemaleChar.anusColliders != null)
			{
				result.AddRange(m_FemaleChar.anusColliders);
			}
			if (hole != m_FemaleChar.bocaHole && m_FemaleChar.bocaColliders != null)
			{
				result.AddRange(m_FemaleChar.bocaColliders);
			}
		}

		GameObject IHole.gameObject => base.gameObject;
	}
}
