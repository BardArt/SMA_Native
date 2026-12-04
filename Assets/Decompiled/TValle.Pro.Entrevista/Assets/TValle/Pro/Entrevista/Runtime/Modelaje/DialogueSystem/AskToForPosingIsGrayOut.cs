using System;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.UI.Interacciones.Donas;

namespace Assets.TValle.Pro.Entrevista.Runtime.Modelaje.DialogueSystem
{
	public class AskToForPosingIsGrayOut : CustomMonobehaviour, ICheckerIsGreyOut
	{
		private MemoriaDeCharacterGeneralTemporal m_mem;

		public bool isGreyOut
		{
			get
			{
				if (!MemoriaDeSMAModelosFemeninas.HabloSobreTipoDeModelaje(GlobalSingletonV2<MemoriaJson>.instance, m_mem.owner.ID_UnicoString))
				{
					return true;
				}
				if (MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "BribableAny", defaultValue: false))
				{
					return true;
				}
				return !MemoriaDeSMAModelosFemeninas.AceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, m_mem.owner.ID_UnicoString) || MemoriaDeSMAModelosFemeninas.AceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, m_mem.owner.ID_UnicoString);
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
