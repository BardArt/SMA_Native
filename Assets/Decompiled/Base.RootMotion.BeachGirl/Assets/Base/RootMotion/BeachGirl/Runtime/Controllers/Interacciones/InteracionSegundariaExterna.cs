using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones
{
	public class InteracionSegundariaExterna : InteraccionSegundariaBase
	{
		public bool followCharacterPoseBeforeStart;

		[SerializeField]
		private IInteractionController m_User;

		private AnimController m_animController;

		[ReadOnlyUI]
		[SerializeField]
		private IInteractionController m_ejecutandoseUser;

		[SerializeField]
		private List<FullBodyBipedEffector> m_detenerAntesDeEjecutar = new List<FullBodyBipedEffector>();

		public override IInteractionController user => m_User;

		protected override bool detenerTodasDelMismoLayer => false;

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (!m_datos.isValid)
			{
				Debug.LogWarning(base.name + "_Interaccion, no tiene datos validos");
			}
		}

		protected override void OnAdded(IInteraccionesDeCharacter interaccionesDeCharacter)
		{
			base.OnAdded(interaccionesDeCharacter);
			m_User = interaccionesDeCharacter.character.GetComponentInChildren<IInteractionController>(includeInactive: false);
		}

		protected override void OnRemoved(IInteraccionesDeCharacter interaccionesDeCharacter)
		{
			base.OnRemoved(interaccionesDeCharacter);
			m_User = null;
		}

		protected override bool AntesDeDetenerse()
		{
			return true;
		}

		protected override void Comienza()
		{
			m_ejecutandoseUser = user;
			ICharacter componentInParent = ((Component)user).GetComponentInParent<ICharacter>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("@char", "@char null reference.");
			}
			m_animController = componentInParent.GetComponentInChildren<AnimController>();
		}

		protected override void DespuesDeDetenerse()
		{
		}

		protected override void DespuesDeEjecutarse(InteraccionStartParams parametros)
		{
		}

		protected override void JustoAntesDeEjecutarse(ref InteraccionStartParams parametros)
		{
			IReadOnlyList<InteraccionDeCharacter> interaccionesSegundariasBases = base.owner.interaccionesSegundariasBases;
			for (int i = 0; i < interaccionesSegundariasBases.Count; i++)
			{
				Interaccion inter = interaccionesSegundariasBases[i]?.instancia;
				if (!(inter == null) && !(inter == this) && inter.ejecutandose && m_detenerAntesDeEjecutar.Where((FullBodyBipedEffector effect) => inter.datosDeParesDeEfecctors.effectorsInteractionsDictionary.TryGetValue((int)effect, out var _)).Count() > 0)
				{
					inter.Detener();
				}
			}
			if (followCharacterPoseBeforeStart)
			{
				FolloweOwnerCharacterPose(followScalePose);
			}
		}

		protected override void OnForzada()
		{
		}

		protected override bool OnPuedeEjecutarseConParametros(InteraccionStartParams parametros)
		{
			return true;
		}

		protected override void Termina()
		{
			m_animController = null;
			m_ejecutandoseUser = null;
		}
	}
}
