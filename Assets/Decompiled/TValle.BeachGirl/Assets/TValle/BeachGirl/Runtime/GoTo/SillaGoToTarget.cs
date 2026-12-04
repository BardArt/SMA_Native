using System;
using Assets.Base.Behaviours.Runtime.Anims;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers.GoTo;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.GoTo
{
	public class SillaGoToTarget : GoToTarget
	{
		private Transform m_sillaGoto;

		protected SillaGenerica m_SillaGenerica;

		protected override void AwakeUnityEvent()
		{
			m_SillaGenerica = GetComponentInParent<SillaGenerica>();
			if (m_SillaGenerica == null)
			{
				throw new ArgumentNullException("m_SillaGenerica", "m_SillaGenerica null reference.");
			}
			base.AwakeUnityEvent();
		}

		public override void Registrar()
		{
			UpdateSillaGoto();
			base.Registrar();
		}

		public virtual void UpdateSillaGoto()
		{
			m_SillaGenerica.Init();
			if (m_sillaGoto == null)
			{
				m_sillaGoto = base.data.transform;
			}
			if (m_sillaGoto == null)
			{
				m_sillaGoto = new GameObject("gOTO").transform;
				m_sillaGoto.parent = base.transform;
				base.data.SetTrasform(m_sillaGoto);
			}
			m_sillaGoto.SetPositionAndRotation(m_SillaGenerica.gotoWorldPositon, m_SillaGenerica.worldRotation);
		}

		protected override void OnUsing(ICharacterNavegable navegable, ICharacterTeleportable teleportable, ICharacter character)
		{
			base.OnUsing(navegable, teleportable, character);
			m_SillaGenerica.UpdateGoto(character);
			UpdateSillaGoto();
		}
	}
}
