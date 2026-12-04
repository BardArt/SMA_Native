using System;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.UI.Interacciones.Donas;

namespace Assets.TValle.Pro.Entrevista.Runtime.Sobornaje.DialogueSystem
{
	public class PracticeResumeIsGrayOut : CustomMonobehaviour, ICheckerIsGreyOut
	{
		private MemoriaDeCharacterGeneralTemporal m_mem;

		private IFemaleCharacterPracticanteDeModelaje m_modelaje;

		public bool isGreyOut
		{
			get
			{
				if (!MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "PracticeStared", defaultValue: false))
				{
					return true;
				}
				if (MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "PracticeTryingResume", defaultValue: false))
				{
					return true;
				}
				if (MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "PracticeEnded", defaultValue: false))
				{
					return true;
				}
				if (!m_modelaje.sessionEsPracticable)
				{
					return true;
				}
				if (m_modelaje.completed)
				{
					return true;
				}
				if (m_modelaje.ejecutandose)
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
			m_modelaje = this.GetComponentEnRoot<IFemaleCharacterPracticanteDeModelaje>();
			if (m_modelaje == null)
			{
				throw new ArgumentNullException("m_controler", "m_controler null reference.");
			}
		}
	}
}
