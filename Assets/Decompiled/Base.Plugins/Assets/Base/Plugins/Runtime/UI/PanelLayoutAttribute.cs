using System;

namespace Assets.Base.Plugins.Runtime.UI
{
	public sealed class PanelLayoutAttribute : Attribute
	{
		private bool m_alturaMinimaUsing;

		private bool m_alturaPreferidaUsing;

		private float m_alturaMinima;

		private float m_alturaPreferida;

		public bool alturaMinimaUsing => m_alturaMinimaUsing;

		public bool alturaPreferidaUsing => m_alturaPreferidaUsing;

		public float alturaMinima
		{
			get
			{
				return m_alturaMinima;
			}
			set
			{
				m_alturaMinima = value;
				m_alturaMinimaUsing = true;
			}
		}

		public float alturaPreferida
		{
			get
			{
				return m_alturaPreferida;
			}
			set
			{
				m_alturaPreferida = value;
				m_alturaPreferidaUsing = true;
			}
		}
	}
}
