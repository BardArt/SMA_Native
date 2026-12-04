using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	[Serializable]
	public struct InteraccionStartParams
	{
		[ReadOnlyUI]
		[SerializeField]
		private bool m_usarTransicionEntreInteracionesEnMismoLayerSiDisponible;

		[ReadOnlyUI]
		[SerializeField]
		private int m_prioridad;

		[ReadOnlyUI]
		[SerializeField]
		private float m_duracion;

		[ReadOnlyUI]
		[SerializeField]
		private ControllerPrioridadConfig m_priConfig;

		[ReadOnlyUI]
		[SerializeField]
		private float m_initialVelocidadInMod;

		[ReadOnlyUI]
		[SerializeField]
		private float m_velocidadInMod;

		[ReadOnlyUI]
		[SerializeField]
		private float m_velocidadOutMod;

		public bool usarTransicionEntreInteracionesEnMismoLayerSiDisponible => m_usarTransicionEntreInteracionesEnMismoLayerSiDisponible;

		public int prioridad => m_prioridad;

		public float duracion => m_duracion;

		public ControllerPrioridadConfig priConfig => m_priConfig;

		public float initialVelocidadInMod => m_initialVelocidadInMod;

		public float velocidadInMod => m_velocidadInMod;

		public float velocidadOutMod => m_velocidadOutMod;

		public InteraccionStartParams(int Prioridad, float Duracion, ControllerPrioridadConfig PriConfig, float InitialVelocidadInMod, float VelocidadInMod, float VelocidadOutMod, bool usarTransicionEntreInteracionesEnMismoLayerSiDisponible)
		{
			m_prioridad = Prioridad;
			m_duracion = Duracion;
			m_priConfig = PriConfig;
			m_initialVelocidadInMod = InitialVelocidadInMod;
			m_velocidadInMod = VelocidadInMod;
			m_velocidadOutMod = VelocidadOutMod;
			m_usarTransicionEntreInteracionesEnMismoLayerSiDisponible = usarTransicionEntreInteracionesEnMismoLayerSiDisponible;
		}

		public InteraccionStartParams Modificado(InteraccionStartParamsModificadores modificador)
		{
			InteraccionStartParams result = this;
			result.m_duracion *= modificador.duracion;
			result.m_velocidadInMod *= modificador.velocidadIn;
			result.m_velocidadOutMod *= modificador.velocidadOut;
			return result;
		}
	}
}
