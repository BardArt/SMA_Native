using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.UI.Interacciones.Donas;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Chats.UI
{
	public class SayHelloIsGrayOut : CustomMonobehaviour, ICheckerIsGreyOut
	{
		private MemoriaDeCharacterGeneralPermanente m_mem;

		public bool isGreyOut
		{
			get
			{
				if (Singleton<SMAGameplayController>.instance.IsHired(m_mem.owner.ID_UnicoString))
				{
					return true;
				}
				return m_mem.ConoceACurrentMainCharacter();
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_mem = this.GetComponentEnRoot<MemoriaDeCharacterGeneralPermanente>();
			if (m_mem == null)
			{
				throw new ArgumentNullException("m_mem", "m_mem null reference.");
			}
		}
	}
}
