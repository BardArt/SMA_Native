using System;

namespace Assets._ReusableScripts.Historiales
{
	public class HistorialGenerico<T> where T : class
	{
		private EstadoDeHistorial<T> m_currentEstado = new EstadoDeHistorial<T>();

		private EstadoDeHistorial<T> m_lastEstado = new EstadoDeHistorial<T>();

		private EstadoDeHistorial<T> m_lastLastEstado = new EstadoDeHistorial<T>();

		public HistorialResultado AddAndObtainHistorialDeItem(T item)
		{
			HistorialResultado result = HistorialDeItem(item);
			AddToCurrentEstado(item);
			return result;
		}

		public HistorialResultado HistorialDeItem(T item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item", "item null reference.");
			}
			if (m_lastEstado.Contiene(item))
			{
				return HistorialResultado.stay;
			}
			if (!m_lastLastEstado.Contiene(item))
			{
				return HistorialResultado.enter;
			}
			return HistorialResultado.exit;
		}

		public void AddToCurrentEstado(T item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item", "item null reference.");
			}
			m_currentEstado.Add(item);
		}

		public void FinalizarEstado()
		{
			try
			{
			}
			finally
			{
				m_lastLastEstado.CopiarOther(m_lastEstado);
				m_lastEstado.CopiarOther(m_currentEstado);
				m_currentEstado.Clear();
			}
		}
	}
}
