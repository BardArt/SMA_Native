using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Clases;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.XRays.Inputs
{
	[RequireComponent(typeof(XRaysParaFemaleCharacter))]
	public sealed class ShowXRaysUserController : CustomUpdatedMonobehaviourBase
	{
		private XRaysParaFemaleCharacter m_XRaysParaFemaleCharacter;

		[SerializeField]
		private ModificableDeBool m_puedeMostrarXRaysAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public ModificableDeBool puedeMostrarXRaysAND => m_puedeMostrarXRaysAND;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_XRaysParaFemaleCharacter = GetComponent<XRaysParaFemaleCharacter>();
		}

		public sealed override void OnUpdateEvent1()
		{
			InputProxyVirtualesV2 characterActions = Singleton<PlayerInputProxy>.instance.characterActions;
			if (characterActions.tooled9)
			{
				if (m_puedeMostrarXRaysAND.And(valor: true))
				{
					m_XRaysParaFemaleCharacter.ChangePelvis(show: false, -1);
					m_XRaysParaFemaleCharacter.ToggleBoca();
				}
				else
				{
					m_XRaysParaFemaleCharacter.ChangePelvis(show: false, -1);
					m_XRaysParaFemaleCharacter.ChangeBoca(show: false);
				}
			}
			if (characterActions.tooled10)
			{
				if (m_puedeMostrarXRaysAND.And(valor: true))
				{
					m_XRaysParaFemaleCharacter.ChangeBoca(show: false);
					m_XRaysParaFemaleCharacter.TogglePelvis();
				}
				else
				{
					m_XRaysParaFemaleCharacter.ChangePelvis(show: false, -1);
					m_XRaysParaFemaleCharacter.ChangeBoca(show: false);
				}
			}
		}
	}
}
