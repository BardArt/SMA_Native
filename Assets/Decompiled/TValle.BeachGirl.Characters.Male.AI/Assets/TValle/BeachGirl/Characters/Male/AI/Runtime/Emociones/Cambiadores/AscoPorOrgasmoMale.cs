using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Cambiadores;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones.Cambiadores
{
	public class AscoPorOrgasmoMale : EmocionPorEmocionMax
	{
		private AscoMale m_AscoMale;

		private PlacerMale m_PlacerMale;

		protected override Emocion atMax => m_PlacerMale;

		protected override Emocion target => m_AscoMale;

		protected override float aumentoMod => 1f;

		protected override float aumentoTemporalMod => 0f;

		protected override float tiempoParaReducirAumentoTemporalAproxMod => 1f;

		protected override void AwakeUnityEvent()
		{
			m_AscoMale = GetComponentInParent<AscoMale>();
			if (m_AscoMale == null)
			{
				throw new ArgumentNullException("m_AscoMale", "m_AscoMale null reference.");
			}
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			m_PlacerMale = (PlacerMale)m_AscoMale.owner.placer;
			base.StartUnityEvent();
		}
	}
}
