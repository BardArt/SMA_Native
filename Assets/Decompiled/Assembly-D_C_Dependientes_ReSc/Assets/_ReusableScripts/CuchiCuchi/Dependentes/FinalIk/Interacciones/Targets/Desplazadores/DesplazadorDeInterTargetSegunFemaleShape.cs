using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Shapes;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets.Desplazadores
{
	public class DesplazadorDeInterTargetSegunFemaleShape : DesplazadorSegunFemaleShape
	{
		private Interaccion m_interaccion;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_interaccion = GetComponentInParent<Interaccion>();
			if (m_interaccion == null)
			{
				throw new ArgumentNullException("m_interaccion", "m_interaccion null reference.");
			}
			m_interaccion.comenzada += M_interaccion_comenzada;
			m_interaccion.terminada += M_interaccion_terminada;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			base.enabled = false;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_interaccion != null)
			{
				m_interaccion.comenzada -= M_interaccion_comenzada;
				m_interaccion.terminada -= M_interaccion_terminada;
			}
		}

		private void M_interaccion_comenzada(Interaccion obj)
		{
			m_defaultLocalPosition = target.localPosition;
			base.enabled = true;
		}

		private void M_interaccion_terminada(Interaccion obj)
		{
			base.enabled = false;
		}

		public override void OnUpdateEvent1()
		{
			if (m_interaccion.ejecutandose)
			{
				base.OnUpdateEvent1();
			}
		}
	}
}
