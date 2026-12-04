using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI
{
	public class GameOverPanel : Singleton<GameOverPanel>
	{
		private ModificadorDeBool m_canHideCursor;

		[SerializeField]
		private Image m_Panel;

		[SerializeField]
		private Button m_RestartButton;

		public Button restartButton => m_RestartButton;

		private void Start()
		{
			if (m_RestartButton == null)
			{
				throw new ArgumentNullException("m_RestartButton", "m_RestartButton null reference.");
			}
			m_canHideCursor = Singleton<ConfiguracionGeneralDeMouse>.instance.canHideCursorModificableAnd.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			m_canHideCursor?.TryRemoverDeOwner();
			m_canHideCursor = null;
		}

		private void Update()
		{
			if (m_Panel.isActiveAndEnabled)
			{
				m_canHideCursor.valor.valor = false;
			}
			else
			{
				m_canHideCursor.valor.valor = true;
			}
		}

		public void ChangeState(bool show)
		{
			m_Panel.gameObject.SetActive(show);
		}

		protected override void InitData(bool esEditorTime)
		{
			esGlobal = false;
		}
	}
}
