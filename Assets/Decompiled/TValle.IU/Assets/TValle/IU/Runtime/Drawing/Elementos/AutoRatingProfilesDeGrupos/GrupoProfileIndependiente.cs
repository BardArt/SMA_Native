using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.AutoRatingProfilesDeGrupos
{
	public class GrupoProfileIndependiente : GrupoProfile
	{
		[SerializeField]
		private Button m_new;

		public event Action<GrupoProfile> onNew;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_new == null)
			{
				throw new ArgumentNullException("m_new", "m_new null reference.");
			}
			m_new.onClick.AddListener(OnNew);
		}

		protected override void UpdateControls()
		{
			base.UpdateControls();
			m_remover.gameObject.SetActive(value: false);
			switch (portraitDeGrupo.modo)
			{
			case PortraitDeGrupo.Modo.applyed:
			case PortraitDeGrupo.Modo.notFound:
			case PortraitDeGrupo.Modo.manual:
				m_new.gameObject.SetActive(value: true);
				break;
			case PortraitDeGrupo.Modo.displayOnly:
				m_new.gameObject.SetActive(value: false);
				break;
			default:
				throw new ArgumentOutOfRangeException(portraitDeGrupo.modo.ToString());
			}
		}

		private void OnNew()
		{
			this.onNew?.Invoke(this);
		}
	}
}
