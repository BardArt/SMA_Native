using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public class ShowCursorOnConversacion : OnConversationBase
	{
		private ModificadorDeBool m_canHideCursor;

		protected void Start()
		{
			m_canHideCursor = Singleton<ConfiguracionGeneralDeMouse>.instance.canHideCursorModificableAnd.ObtenerModificadorNotNull(this);
		}

		protected void OnDestroy()
		{
			m_canHideCursor?.TryRemoverDeOwner();
			m_canHideCursor = null;
		}

		protected override Transform ObtenerCurrentActor()
		{
			return null;
		}

		protected override void OnConversationComienza(Transform currentActor, Transform currentConversant)
		{
			m_canHideCursor.valor.valor = false;
		}

		protected override void OnConversationTermina(Transform currentActor, Transform currentConversant)
		{
			m_canHideCursor.valor.valor = true;
		}
	}
}
