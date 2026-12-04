using System;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.UI.Interacciones.Donas;

namespace Assets.TValle.Pro.Entrevista.Runtime.Sobornaje.DialogueSystem
{
	public class PayHerIsGrayOut : CustomMonobehaviour, ICheckerIsGreyOut
	{
		private MemoriaDeCharacterGeneralPermanente m_memPerma;

		private MemoriaDeCharacterGeneralTemporal m_memTemp;

		public bool isGreyOut
		{
			get
			{
				if (!m_memPerma.ConoceACurrentMainCharacter())
				{
					return true;
				}
				if (MemoriaDeCharacterBase.LeerDeepBoolean(m_memTemp, null, "DownPaymentPaid", defaultValue: false))
				{
					return true;
				}
				if (MemoriaDeCharacterBase.LeerDeepBoolean(m_memTemp, null, "DownPaymentTalked", defaultValue: false))
				{
					return true;
				}
				return (CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.GetComponentEnRoot<CharacterWallet>()?.Current("fiat") ?? 0f) < 50f;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_memPerma = this.GetComponentEnRoot<MemoriaDeCharacterGeneralPermanente>();
			if (m_memPerma == null)
			{
				throw new ArgumentNullException("m_memPerma", "m_memPerma null reference.");
			}
			m_memTemp = this.GetComponentEnRoot<MemoriaDeCharacterGeneralTemporal>();
			if (m_memTemp == null)
			{
				throw new ArgumentNullException("m_memTemp", "m_memTemp null reference.");
			}
		}
	}
}
