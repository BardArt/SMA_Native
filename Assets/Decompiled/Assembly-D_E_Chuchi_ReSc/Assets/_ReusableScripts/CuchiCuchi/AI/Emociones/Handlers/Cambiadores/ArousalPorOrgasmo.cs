using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Cambiadores
{
	public class ArousalPorOrgasmo : EmocionPorEmocionMax
	{
		private Arousal m_Arousal;

		private PlacerBase m_placer;

		private Personalidad m_personalidad;

		protected override Emocion atMax => m_placer;

		protected override Emocion target => m_Arousal;

		protected override float aumentoMod => 1f;

		protected override float aumentoTemporalMod => ModDeTrait(m_personalidad.GetTraitScore(TraitHumano.orgasmoAumentoTempDeArousal));

		protected override float tiempoParaReducirAumentoTemporalAproxMod => ModDeTrait(m_personalidad.GetTraitScore(TraitHumano.orgasmoRecuperacionDeArousal));

		protected override void AwakeUnityEvent()
		{
			m_Arousal = GetComponentInParent<Arousal>();
			if (m_Arousal == null)
			{
				throw new ArgumentNullException("m_Arousal", "m_Arousal null reference.");
			}
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			m_personalidad = m_Arousal.owner.GetComponentInParent<CharAi>()?.GetComponentInChildren<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
			}
			m_placer = m_Arousal.owner.placer;
			base.StartUnityEvent();
		}

		private float ModDeTrait(HumanTraitScore score)
		{
			return score switch
			{
				HumanTraitScore.normal => 1f, 
				HumanTraitScore.alto => 1.5f, 
				HumanTraitScore.muyAlto => 2.5f, 
				HumanTraitScore.bajo => 0.5f, 
				HumanTraitScore.muyBajo => 0.2f, 
				_ => throw new ArgumentOutOfRangeException(score.ToString()), 
			};
		}
	}
}
