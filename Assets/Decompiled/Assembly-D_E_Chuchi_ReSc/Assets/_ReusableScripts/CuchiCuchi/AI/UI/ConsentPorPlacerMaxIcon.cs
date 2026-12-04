using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Cambiadores;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.CuchiCuchi.AI.UI
{
	[RequireComponent(typeof(Image))]
	public class ConsentPorPlacerMaxIcon : CharacterUI
	{
		private Image m_Image;

		private ConsentPorInteraciones m_IConsentPorSessionesChanger;

		private ConsentToHero m_ConsentToHero;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Image = GetComponent<Image>();
		}

		protected override void LateUpdate()
		{
			base.LateUpdate();
			bool flag = m_IConsentPorSessionesChanger?.alMaximo == true || m_ConsentToHero?.valueAtMax == true;
			if (m_Image.enabled != flag)
			{
				m_Image.enabled = flag;
			}
		}

		protected override void OnCleared()
		{
			base.OnCleared();
			m_IConsentPorSessionesChanger = null;
			m_ConsentToHero = null;
			m_Image.enabled = false;
		}

		protected override void OnChanged()
		{
			base.OnChanged();
			m_IConsentPorSessionesChanger = base.current.GetComponentInChildren<ConsentPorInteraciones>();
			m_ConsentToHero = base.current.GetComponentInChildren<ConsentToHero>();
		}
	}
}
