using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public sealed class InteraccionGenerica : Interaccion
	{
		[SerializeField]
		private int m_interactionLayer = -1;

		[SerializeField]
		private bool m_detenerTodasDelMismoLayer;

		[SerializeField]
		[CoolArrayItem]
		private List<Interaccion> m_ejecutarAntesDeEjecutar = new List<Interaccion>();

		[SerializeField]
		[CoolArrayItem]
		private List<Interaccion> m_detenerAntesDeEjecutar = new List<Interaccion>();

		private IInteractionController m_InteractionsController;

		public override int Tipo => m_interactionLayer;

		protected override bool detenerTodasDelMismoLayer => m_detenerTodasDelMismoLayer;

		public sealed override IInteractionController user => m_InteractionsController;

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
			m_InteractionsController = this.GetComponentEnRoot<IInteractionController>();
			if (m_InteractionsController == null)
			{
				return false;
			}
			return true;
		}

		protected override void OnForzada()
		{
			if (m_InteractionsController == null)
			{
				m_InteractionsController = this.GetComponentEnRoot<IInteractionController>();
			}
		}

		protected override void JustoAntesDeEjecutarse(ref InteraccionStartParams parametros)
		{
			for (int i = 0; i < m_detenerAntesDeEjecutar.Count; i++)
			{
				Interaccion interaccion = m_detenerAntesDeEjecutar[i];
				if (!(interaccion == this) && interaccion.algunaEstaEjecutandose)
				{
					interaccion.Detener();
				}
			}
			for (int j = 0; j < m_ejecutarAntesDeEjecutar.Count; j++)
			{
				Interaccion interaccion2 = m_ejecutarAntesDeEjecutar[j];
				if (!(interaccion2 == this) && !interaccion2.algunaEstaEjecutandose)
				{
					interaccion2.Ejecutar(parametros.prioridad, parametros.duracion, parametros.priConfig, parametros.velocidadInMod, parametros.velocidadOutMod, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
				}
			}
		}

		protected sealed override void DespuesDeEjecutarse(InteraccionStartParams parametros)
		{
		}

		protected sealed override bool AntesDeDetenerse()
		{
			if (m_InteractionsController == null)
			{
				m_InteractionsController = this.GetComponentEnRoot<IInteractionController>();
			}
			return m_InteractionsController != null;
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
