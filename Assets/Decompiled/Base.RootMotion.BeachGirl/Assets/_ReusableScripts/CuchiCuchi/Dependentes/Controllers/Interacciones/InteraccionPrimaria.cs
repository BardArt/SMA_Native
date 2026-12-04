using System;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public sealed class InteraccionPrimaria : InteraccionPrimariaBase
	{
		private AnimController m_animController;

		private IInteractionController m_InteractionsController;

		protected override bool detenerTodasDelMismoLayer => true;

		public sealed override IInteractionController user => m_InteractionsController;

		protected override AnimController animController => m_animController;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteractionsController = this.GetComponentEnRoot<IInteractionController>();
			m_animController = this.GetComponentEnRoot<AnimController>();
			if (m_InteractionsController == null)
			{
				throw new ArgumentNullException("m_InteractionsController", "m_InteractionsController null reference.");
			}
			if (m_animController == null)
			{
				throw new ArgumentNullException("m_animController", "m_animController null reference.");
			}
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (!m_datos.isValid)
			{
				Debug.LogWarning(base.name + "_Interaccion, no tiene datos validos");
			}
		}

		protected sealed override void DespuesDeDetenerse()
		{
			base.DespuesDeDetenerse();
		}

		protected sealed override bool AntesDeDetenerse()
		{
			return true;
		}

		protected override void OnForzada()
		{
		}

		protected sealed override bool OnPuedeEjecutarseConParametros(InteraccionStartParams parametros)
		{
			return true;
		}

		protected override void JustoAntesDeEjecutarse(ref InteraccionStartParams parametros)
		{
		}

		protected sealed override void DespuesDeEjecutarse(InteraccionStartParams parametros)
		{
		}
	}
}
