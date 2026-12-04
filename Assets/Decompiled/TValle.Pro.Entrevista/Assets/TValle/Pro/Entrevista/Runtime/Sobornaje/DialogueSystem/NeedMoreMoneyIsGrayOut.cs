using System;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.UI.Interacciones.Donas;

namespace Assets.TValle.Pro.Entrevista.Runtime.Sobornaje.DialogueSystem
{
	public class NeedMoreMoneyIsGrayOut : CustomMonobehaviour, ICheckerIsGreyOut
	{
		private MemoriaDeCharacterGeneralTemporal m_mem;

		public bool isGreyOut
		{
			get
			{
				if (!MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "DownPaymentPaid", defaultValue: false))
				{
					return true;
				}
				if (MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "BribableAsked", defaultValue: false))
				{
					return true;
				}
				if (MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "BribableAny", defaultValue: false))
				{
					return true;
				}
				return false;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_mem = this.GetComponentEnRoot<MemoriaDeCharacterGeneralTemporal>();
			if (m_mem == null)
			{
				throw new ArgumentNullException("m_mem", "m_mem null reference.");
			}
		}
	}
}
