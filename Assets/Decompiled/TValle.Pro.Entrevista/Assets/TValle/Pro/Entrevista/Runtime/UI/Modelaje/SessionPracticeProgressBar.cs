using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje
{
	public class SessionPracticeProgressBar : CustomMonobehaviour
	{
		[SerializeField]
		private GameObject m_barOutline;

		[SerializeField]
		private Image m_barPanel;

		[SerializeField]
		private RectTransform m_barFill;

		[SerializeField]
		private Image m_barFillPanel;

		[SerializeField]
		private SimpleTooltip m_tooltip;

		[SerializeField]
		private GameObject m_toggle;

		private CoroutineCapsule m_enableCheck;

		private CoroutineCapsule m_progress;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_barEnabled;

		[ReadOnlyUI]
		[SerializeField]
		private float m_maxSessionCap;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastW;

		[ReadOnlyUI]
		[SerializeField]
		private float m_initialMaxSize;

		private Color m_defaultColor;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_maxSessionCap = 1f;
			m_initialMaxSize = m_barFill.sizeDelta.x;
			m_enableCheck = new CoroutineCapsule(EnableCheckRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			m_progress = new CoroutineCapsule(ProgressRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			m_defaultColor = m_barFillPanel.color;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			DoEnabledCheck();
		}

		public void DoEnabledCheck()
		{
			try
			{
				if (!Singleton<ActividadesManager>.IsInScene)
				{
					m_barEnabled = false;
					return;
				}
				Actividad current = Singleton<ActividadesManager>.instance.current;
				if (current == null || !(current is IModelingPracticeActivity))
				{
					m_barEnabled = false;
					return;
				}
				if (current.mainNonPlayerCharacter == null || current.mainPlayerCharacter == null)
				{
					m_barEnabled = false;
					return;
				}
				IModelingPracticeActivity modelingPracticeActivity = (IModelingPracticeActivity)current;
				if (!modelingPracticeActivity.showProgress || modelingPracticeActivity.maxSessionModelingExpGain <= 0f)
				{
					m_barEnabled = false;
					return;
				}
				m_maxSessionCap = modelingPracticeActivity.maxSessionModelingExpGain;
				if (modelingPracticeActivity.showProgressOnlyIfGameObjectivesIsShowing && (!Singleton<GameplayObjectives>.IsInScene || !Singleton<GameplayObjectives>.instance.isShowing))
				{
					m_barEnabled = false;
					return;
				}
				if (modelingPracticeActivity.showProgressOnlyIfDefaultGoto)
				{
					if (string.IsNullOrWhiteSpace(modelingPracticeActivity.practiceGotoID))
					{
						m_barEnabled = false;
						return;
					}
					Character mainNonPlayerCharacter = current.mainNonPlayerCharacter;
					Transform transform = mainNonPlayerCharacter?.animatorRootMotionTransform;
					if (mainNonPlayerCharacter == null || !mainNonPlayerCharacter.isAwaken || transform == null)
					{
						m_barEnabled = false;
						return;
					}
					if (!Singleton<GoToScenaManager>.instance.IsOn(modelingPracticeActivity.practiceGotoID, transform.position, transform.rotation, null))
					{
						m_barEnabled = false;
						return;
					}
				}
				if (modelingPracticeActivity.showProgressOnlyIfModelIsInPractice && (!Singleton<GameplayObjectives>.IsInScene || !Singleton<GameplayObjectives>.instance.isShowing))
				{
					IFemaleCharacterPracticanteDeModelaje componentEnRoot = current.mainNonPlayerCharacter.GetComponentEnRoot<IFemaleCharacterPracticanteDeModelaje>();
					if (componentEnRoot == null || !componentEnRoot.ejecutandose)
					{
						m_barEnabled = false;
						return;
					}
				}
				m_barEnabled = true;
			}
			finally
			{
				UpdateEnableState();
				UpdateToolTipState();
			}
		}

		public void DrawProgress()
		{
			if (m_toggle.gameObject.activeSelf)
			{
				m_toggle.gameObject.SetActive(value: false);
			}
			m_barFillPanel.color = m_defaultColor;
			if (!m_barEnabled || !Singleton<ActividadesManager>.IsInScene)
			{
				return;
			}
			Actividad current = Singleton<ActividadesManager>.instance.current;
			if (current == null || current.mainNonPlayerCharacter == null || current.mainPlayerCharacter == null)
			{
				return;
			}
			if (m_maxSessionCap <= 0f)
			{
				m_maxSessionCap = 0.0001f;
			}
			float value = Singleton<ActividadesManager>.instance.CalculeModelingExp(m_maxSessionCap);
			m_lastW = Mathf.InverseLerp(0f, m_maxSessionCap, value);
			Vector2 sizeDelta = m_barFill.sizeDelta;
			sizeDelta.x = Mathf.Lerp(0f, m_initialMaxSize, m_lastW);
			m_barFill.sizeDelta = sizeDelta;
			if (m_lastW >= 1f)
			{
				if (!m_toggle.gameObject.activeSelf)
				{
					m_toggle.gameObject.SetActive(value: true);
				}
				m_barFillPanel.color = new Color(0.69803923f, 1f, 67f / 85f, 1f);
			}
		}

		private void UpdateEnableState()
		{
			bool activeSelf = m_barPanel.gameObject.activeSelf;
			m_barOutline.SetActive(m_barEnabled);
			m_barPanel.gameObject.SetActive(m_barEnabled);
			if (activeSelf != m_barEnabled)
			{
				DrawProgress();
			}
		}

		private void UpdateToolTipState()
		{
			if (Singleton<GameplayObjectives>.IsInScene && Singleton<GameplayObjectives>.instance.isShowing)
			{
				m_tooltip.enabled = m_barEnabled;
				m_barPanel.raycastTarget = m_barEnabled;
			}
			else
			{
				m_tooltip.enabled = false;
				m_barPanel.raycastTarget = false;
			}
		}

		private IEnumerator EnableCheckRutine()
		{
			WaitForSeconds w = new WaitForSeconds(0.6666f);
			while (true)
			{
				yield return w;
				DoEnabledCheck();
			}
		}

		private IEnumerator ProgressRutine()
		{
			WaitForSeconds w = new WaitForSeconds(0.333f);
			while (true)
			{
				yield return w;
				DrawProgress();
			}
		}
	}
}
