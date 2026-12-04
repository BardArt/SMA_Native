using System;
using Assets._ReusableScripts.CuchiCuchi.AI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Interacciones
{
	public abstract class ReacctorDeInteraccionesPartesPrivadasConPersonalidad<TCalculo> : ReacctorDeInteraccionesPartesPrivadas<TCalculo> where TCalculo : class, ICalculoDeInteracionEstimulante
	{
		protected Personalidad m_Personalidad;

		public float pudorInvertMod => MathfExtension.LerpConMedio(4f, 1f, 0.25f, m_Personalidad.timidez);

		public float pudorMod => MathfExtension.LerpConMedio(0.25f, 1f, 4f, m_Personalidad.timidez);

		public float personalidadWeight
		{
			get
			{
				float timidez = m_Personalidad.timidez;
				float num = 1f - m_Personalidad.exhibicionismo;
				return (timidez + num) / 2f;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Personalidad = this.GetComponentEnCharacter<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}
	}
}
