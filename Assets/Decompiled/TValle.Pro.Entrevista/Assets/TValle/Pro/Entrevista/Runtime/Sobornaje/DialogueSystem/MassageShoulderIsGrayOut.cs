using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.UI.Interacciones.Donas;

namespace Assets.TValle.Pro.Entrevista.Runtime.Sobornaje.DialogueSystem
{
	public class MassageShoulderIsGrayOut : CustomMonobehaviour, ICheckerIsGreyOut, IOverriderDescription
	{
		private MemoriaDeCharacterGeneralTemporal m_mem;

		public bool isGreyOut
		{
			get
			{
				if (MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "MassageShoulderOfered", defaultValue: false))
				{
					return true;
				}
				if (!Singleton<SMAGameplayController>.instance.IsHired(m_mem.owner.ID_UnicoString))
				{
					return true;
				}
				if (MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "MassageFeetOfered", defaultValue: false) && !MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "MassageFeetEnded", defaultValue: false))
				{
					return true;
				}
				return false;
			}
		}

		public string descriptionOverriding
		{
			get
			{
				if (!isGreyOut)
				{
					return null;
				}
				if (!Singleton<SMAGameplayController>.instance.IsHired(m_mem.owner.ID_UnicoString))
				{
					return "<color=red><size=11>" + "Must be hired.".GetLocalizedText() + "</size></color>";
				}
				if (MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "MassageFeetOfered", defaultValue: false) && !MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "MassageFeetEnded", defaultValue: false))
				{
					return "<color=red><size=11>" + "Must finish other massage requests.".GetLocalizedText() + "</size></color>";
				}
				if (MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "MassageShoulderOfered", defaultValue: false) && !MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "MassageShoulderEnded", defaultValue: false))
				{
					return "<color=yellow><size=11>" + "Pending...".GetLocalizedText() + "</size></color>";
				}
				if (MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "MassageShoulderOfered", defaultValue: false) && MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "MassageShoulderEnded", defaultValue: false))
				{
					return "<color=green><size=11>" + "Done.".GetLocalizedText() + "</size></color>";
				}
				return null;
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
