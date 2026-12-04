using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Props
{
	public class DrawOnTopGuiasDeProps : Singleton<DrawOnTopGuiasDeProps>
	{
		[SerializeField]
		private GameObject m_DrawOnTopVolumes;

		[SerializeField]
		private ModificableDeBool m_DrawOnTopOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		public ModificableDeBool drawOnTopOR => m_DrawOnTopOR;

		private void Update()
		{
			bool activeSelf = m_DrawOnTopVolumes.activeSelf;
			bool flag = m_DrawOnTopOR.Or(valor: false);
			if (activeSelf != flag)
			{
				m_DrawOnTopVolumes.SetActive(flag);
			}
		}
	}
}
