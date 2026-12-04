using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets._ReusableScripts.CuchiCuchi;
using TMPro;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.Spa
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class BalanceShow : CustomMonobehaviour
	{
		private TextMeshProUGUI m_TextMeshProUGUI;

		private CoroutineCapsule m_CoroutineCapsule;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_TextMeshProUGUI = GetComponent<TextMeshProUGUI>();
			m_CoroutineCapsule = new CoroutineCapsule(UpdateBalnceUIRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		private IEnumerator UpdateBalnceUIRutine()
		{
			WaitForSeconds w = new WaitForSeconds(0.5f);
			while (true)
			{
				yield return w;
				JobsManager jobsManager = (AsyncSingleton<JobsManager>.IsInScene ? AsyncSingleton<JobsManager>.instance : null);
				if (Singleton<CharacteresActivos>.IsInScene && jobsManager?.current != null && !jobsManager.isloadingJob && jobsManager.current.mainPlayerCharacter != null)
				{
					Guid iD = jobsManager.current.mainPlayerCharacter.ID;
					if (Singleton<CharacteresActivos>.instance.Obtener(iD) != null)
					{
						CharacterWallet characterWallet = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<CharacterWallet>(iD, includeInactive: false);
						if (characterWallet != null)
						{
							float num = characterWallet.Current("fiat");
							m_TextMeshProUGUI.text = "Balance: " + num.ToString("C0");
							continue;
						}
					}
				}
				m_TextMeshProUGUI.text = "Balance: " + 0f.ToString("C");
			}
		}
	}
}
