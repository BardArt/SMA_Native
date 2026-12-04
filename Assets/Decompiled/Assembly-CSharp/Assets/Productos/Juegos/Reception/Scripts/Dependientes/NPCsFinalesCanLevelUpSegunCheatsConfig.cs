using System;
using Assets.Productos.Juegos.Reception.Scripts.Genetica.Globales;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Dependientes
{
	[Obsolete("", true)]
	[RequireComponent(typeof(NPCsFinalesEsperandoPiscina))]
	public class NPCsFinalesCanLevelUpSegunCheatsConfig : CustomMonobehaviour
	{
		private NPCsFinalesEsperandoPiscina m_NPCsFinalesEsperandoPiscina;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_NPCsFinalesEsperandoPiscina = GetComponent<NPCsFinalesEsperandoPiscina>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_NPCsFinalesEsperandoPiscina.canDoALevelUp += M_NPCsFinalesEsperandoPiscina_canDoALevelUp;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_NPCsFinalesEsperandoPiscina)
			{
				m_NPCsFinalesEsperandoPiscina.canDoALevelUp -= M_NPCsFinalesEsperandoPiscina_canDoALevelUp;
			}
		}

		private void M_NPCsFinalesEsperandoPiscina_canDoALevelUp(ref bool canlevelUp, NPCsFinalesEsperandoPiscina sender)
		{
		}
	}
}
