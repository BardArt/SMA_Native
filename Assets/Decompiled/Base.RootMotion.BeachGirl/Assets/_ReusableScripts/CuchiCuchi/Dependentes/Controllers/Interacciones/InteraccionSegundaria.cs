using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public sealed class InteraccionSegundaria : InteraccionSegundariaBase
	{
		[SerializeField]
		[CoolArrayItem]
		private List<InteraccionSegundaria> m_detenerAntesDeEjecutar = new List<InteraccionSegundaria>();

		[ConstraintType(typeof(IInteractionController), true)]
		[SerializeField]
		private Object m_interactionsController;

		protected override bool detenerTodasDelMismoLayer => false;

		public sealed override IInteractionController user => interactionsController;

		private IInteractionController interactionsController
		{
			get
			{
				return m_interactionsController as IInteractionController;
			}
			set
			{
				m_interactionsController = value as Object;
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

		protected sealed override bool OnPuedeEjecutarseConParametros(InteraccionStartParams parametros)
		{
			interactionsController = this.GetComponentEnRoot<IInteractionController>();
			if (interactionsController == null)
			{
				return false;
			}
			return true;
		}

		protected override void OnForzada()
		{
			if (interactionsController == null)
			{
				interactionsController = this.GetComponentEnRoot<IInteractionController>();
			}
		}

		protected override void JustoAntesDeEjecutarse(ref InteraccionStartParams parametros)
		{
			for (int i = 0; i < m_detenerAntesDeEjecutar.Count; i++)
			{
				InteraccionSegundaria interaccionSegundaria = m_detenerAntesDeEjecutar[i];
				if (!(interaccionSegundaria == this) && interaccionSegundaria.ejecutandose)
				{
					interaccionSegundaria.Detener();
				}
			}
			FolloweOwnerCharacterPose(followScalePose);
		}

		protected sealed override void DespuesDeEjecutarse(InteraccionStartParams parametros)
		{
		}

		protected sealed override bool AntesDeDetenerse()
		{
			if (interactionsController == null)
			{
				interactionsController = this.GetComponentEnRoot<IInteractionController>();
			}
			return interactionsController != null;
		}

		protected sealed override void DespuesDeDetenerse()
		{
		}

		protected sealed override void Comienza()
		{
		}

		protected sealed override void Termina()
		{
		}
	}
}
