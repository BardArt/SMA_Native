using System;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.UI.Interacciones.Donas;

namespace Assets.TValle.Pro.Entrevista.Runtime.Modelaje.DialogueSystem
{
	public class PosingIsGrayOut : CustomMonobehaviour, ICheckerIsGreyOut
	{
		public bool validoParaFotografias;

		private MemoriaDeCharacterGeneralTemporal m_mem;

		public bool isGreyOut
		{
			get
			{
				if (MemoriaDeSMAModelosFemeninas.AceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, m_mem.owner.ID_UnicoString))
				{
					return false;
				}
				if (validoParaFotografias && MemoriaDeSMAModelosFemeninas.AceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, m_mem.owner.ID_UnicoString))
				{
					return false;
				}
				if (MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "AnalBribed", defaultValue: false) || MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "VaginalBribed", defaultValue: false) || MemoriaDeCharacterBase.LeerDeepBoolean(m_mem, null, "OralBribed", defaultValue: false))
				{
					return false;
				}
				return true;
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
