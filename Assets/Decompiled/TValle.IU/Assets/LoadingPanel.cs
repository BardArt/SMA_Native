using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using TMPro;
using UnityEngine;

namespace Assets
{
	public class LoadingPanel : Singleton<LoadingPanel>
	{
		[SerializeField]
		[ReadOnlyUI]
		private bool m_showing;

		[SerializeField]
		private ModificableDeBool m_hidingModificable = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		private List<GameObject> m_children = new List<GameObject>();

		[SerializeField]
		[ReadOnlyUI]
		private string m_defaultText = "Loading...";

		[SerializeField]
		[ReadOnlyUI]
		private string m_nextUserText;

		[SerializeField]
		private TextMeshProUGUI m_loadingTextField;

		[SerializeField]
		private ModificadorDeBool m_enabledInputs;

		public ModificableDeBool hidingModificable => m_hidingModificable;

		public string defaultText => m_defaultText;

		public string nextUserText
		{
			get
			{
				return m_nextUserText;
			}
			set
			{
				if (m_showing)
				{
					m_loadingTextField.text = value;
					m_nextUserText = string.Empty;
				}
			}
		}

		protected override void InitData(bool esEditorTime)
		{
			m_children = (from t in GetComponentsInChildren<Transform>(includeInactive: true)
				where t != base.transform
				select t.gameObject).ToList();
			m_children.ForEach(delegate(GameObject x)
			{
				x.SetActive(value: false);
			});
		}

		protected override void Awaking()
		{
			base.Awaking();
			esGlobal = false;
		}

		protected override void DoAwake()
		{
			base.DoAwake();
			if (!Singleton<ConfiguracionGeneralDeInputs>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeInputs>.TryIniciar();
			}
			m_enabledInputs = Singleton<ConfiguracionGeneralDeInputs>.instance.activoOverallAND.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			m_enabledInputs?.TryRemoverDeOwner();
		}

		public void Update()
		{
			if (!initiated)
			{
				return;
			}
			bool flag = m_hidingModificable.And(valor: true);
			if (!flag != m_showing)
			{
				m_showing = !flag;
				m_children.ForEach(delegate(GameObject x)
				{
					x.SetActive(m_showing);
				});
				if (m_showing)
				{
					if (!string.IsNullOrWhiteSpace(m_nextUserText))
					{
						m_loadingTextField.text = m_nextUserText;
						m_nextUserText = string.Empty;
					}
					else
					{
						m_loadingTextField.text = m_defaultText;
					}
				}
			}
			m_enabledInputs.valor.valor = !m_showing;
		}
	}
}
