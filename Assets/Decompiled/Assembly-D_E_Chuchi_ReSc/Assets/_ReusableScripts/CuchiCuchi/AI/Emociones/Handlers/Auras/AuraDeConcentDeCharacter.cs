using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Auras
{
	[Obsolete("reeemplazado por EmocionAuraReceiver y EmocionAuraProducer", true)]
	public class AuraDeConcentDeCharacter : CustomUpdatedMonobehaviourBase
	{
		public float defaultAura;

		public ModificableDeFloat addicionesDeConcent = new ModificableDeFloat(0f);

		private Character m_Character;

		public Character character => m_Character;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = this.GetComponentEnRoot<Character>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
		}

		public float ObtenerCurrentAura()
		{
			return addicionesDeConcent.AdicinarValorIncluyendo(defaultAura);
		}
	}
}
