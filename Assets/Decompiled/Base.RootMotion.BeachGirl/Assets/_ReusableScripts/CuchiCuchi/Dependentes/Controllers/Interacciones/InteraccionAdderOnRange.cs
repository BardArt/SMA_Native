using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	[RequireComponent(typeof(EmulatedSphereTrigger))]
	public class InteraccionAdderOnRange : InteraccionAdderOnRangeBase<IInteraccionesDeCharacter>
	{
		[Header("Interaccion")]
		[SerializeField]
		private string m_ID;

		[SerializeField]
		private Interaccion m_Interaccion;

		public int ID
		{
			get
			{
				if (m_ID == null)
				{
					return 0;
				}
				return m_ID.GetHashCode();
			}
		}

		public string stringID => m_ID;

		public Interaccion toAdd => m_Interaccion;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_Interaccion == null)
			{
				throw new ArgumentNullException("m_Interaccion", "m_Interaccion null reference.");
			}
			if (string.IsNullOrWhiteSpace(m_ID))
			{
				throw new ArgumentNullException("m_ID", "m_ID null reference.");
			}
		}

		protected override void Add(IInteraccionesDeCharacter interaccionesDeCharacter)
		{
			int iD = ID;
			if (interaccionesDeCharacter != null && !interaccionesDeCharacter.Contiene(iD))
			{
				interaccionesDeCharacter.TryAddInteraction(iD, m_Interaccion);
			}
		}

		protected override void Remove(IInteraccionesDeCharacter interaccionesDeCharacter)
		{
			int iD = ID;
			if (interaccionesDeCharacter != null && interaccionesDeCharacter.Contiene(iD))
			{
				interaccionesDeCharacter.TryRemoveInteraction(iD);
			}
		}

		protected override ICharacter GetCharacter(IInteraccionesDeCharacter interactable)
		{
			return interactable?.character;
		}
	}
}
