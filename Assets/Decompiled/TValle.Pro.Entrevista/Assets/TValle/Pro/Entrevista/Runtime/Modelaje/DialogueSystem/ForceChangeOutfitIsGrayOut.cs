using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.UI.Interacciones.Donas;

namespace Assets.TValle.Pro.Entrevista.Runtime.Modelaje.DialogueSystem
{
	public class ForceChangeOutfitIsGrayOut : CustomMonobehaviour, ICheckerIsGreyOut, IOverriderDescription
	{
		private MemoriaDeCharacterGeneralTemporal m_mem;

		private Character m_Character;

		public bool isGreyOut
		{
			get
			{
				if (!MemoriaDeSMAModelosFemeninas.AceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, m_mem.owner.ID_UnicoString))
				{
					return true;
				}
				bool num = Actividad.running?.ID == "tvalle.jobs.photoshoot";
				float num2 = AsyncSingleton<JobsManager>.instance.GetCharacterInMemory("tvalle.jobs.photoshoot", m_Character.ID_UnicoString).FindDataFloat("Exp", 0f);
				if (num)
				{
					return false;
				}
				return num2 < 3f;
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
				if (Actividad.running?.ID == "tvalle.jobs.photoshoot")
				{
					return string.Empty;
				}
				return "<color=red><size=8>" + "Req. Modeling lvl 3".GetLocalizedText() + "</size></color>";
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = this.GetComponentEnRoot<Character>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			m_mem = this.GetComponentEnRoot<MemoriaDeCharacterGeneralTemporal>();
			if (m_mem == null)
			{
				throw new ArgumentNullException("m_mem", "m_mem null reference.");
			}
		}
	}
}
