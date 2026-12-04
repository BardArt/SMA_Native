using UnityEngine;

namespace Assets._ReusableScripts.Sonidos.Modificadores.Abstracts
{
	[RequireComponent(typeof(ReproductorDeSonidos))]
	public abstract class ModificadorDePreResolusionDePedidos : CustomUpdatedMonobehaviourBase
	{
		private ReproductorDeSonidos m_reproductor;

		public ReproductorDeSonidos reproductor => m_reproductor;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_reproductor = GetComponent<ReproductorDeSonidos>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_reproductor.resolviendoPedidos += OnResolviendoPedidos;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_reproductor != null)
			{
				m_reproductor.resolviendoPedidos -= OnResolviendoPedidos;
			}
		}

		protected abstract void OnResolviendoPedidos(ReproductorDeSonidos sender);
	}
}
