using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.UI;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI
{
	public class BarrasDeDeseosEnabling : CustomMonobehaviour
	{
		private Transform[] m_barras;

		private CharacterUISetter m_uiSetter;

		private bool m_flagToUpdate;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_uiSetter = GetComponent<CharacterUISetter>();
			m_uiSetter.OnChangeToFem += M_uiSetter_OnChangeToFem;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_barras = (from t in GetComponentsInChildren<Transform>(includeInactive: true)
				where t != base.transform
				select t).ToArray();
			EnableBarras(enabled: false);
		}

		public void EnableBarras(bool enabled)
		{
			m_barras.ForEach(delegate(Transform t)
			{
				t.gameObject.SetActive(enabled);
			});
		}

		private void M_uiSetter_OnChangeToFem(Character current)
		{
			if (!AsyncSingleton<JobsManager>.instanceInitiated || !AsyncSingleton<JobsManager>.IsInScene)
			{
				EnableBarras(enabled: false);
			}
			else if (AsyncSingleton<JobsManager>.instance.current != null)
			{
				EnableBarras(enabled: false);
			}
			else if (current == null)
			{
				EnableBarras(enabled: false);
			}
			else if (AsyncSingleton<JobsManager>.instance.GetCharacterInMemory("tvalle.jobs.spa", current.ID_UnicoString).FindDataFloat("Exp", 0f) >= 3f)
			{
				EnableBarras(enabled: true);
			}
			else
			{
				EnableBarras(enabled: false);
			}
		}
	}
}
