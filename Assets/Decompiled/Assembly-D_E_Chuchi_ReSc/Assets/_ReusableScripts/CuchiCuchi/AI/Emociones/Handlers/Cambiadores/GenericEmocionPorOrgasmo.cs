using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Cambiadores
{
	public class GenericEmocionPorOrgasmo : EmocionPorEmocionMax
	{
		public Emocion emocionTarget;

		public float aumentoModificador = 1f;

		public float aumentoTemporalModificador = 1f;

		public float tiempoParaReducirAumentoTemporalAproxModificador = 1f;

		private PlacerBase m_placer;

		protected override Emocion atMax => m_placer;

		protected override Emocion target => emocionTarget;

		protected override float aumentoMod => aumentoModificador;

		protected override float aumentoTemporalMod => aumentoTemporalModificador;

		protected override float tiempoParaReducirAumentoTemporalAproxMod => tiempoParaReducirAumentoTemporalAproxModificador;

		protected override void AwakeUnityEvent()
		{
			if (emocionTarget == null)
			{
				throw new ArgumentNullException("emocionTarget", "emocionTarget null reference.");
			}
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			m_placer = emocionTarget.owner.placer;
			base.StartUnityEvent();
		}
	}
}
