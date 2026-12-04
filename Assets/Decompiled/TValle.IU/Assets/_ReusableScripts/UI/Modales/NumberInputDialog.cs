using System;
using System.Globalization;
using Assets.TValle.IU.Runtime;
using TMPro;
using TValleCustomClases;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Modales
{
	public class NumberInputDialog : CustomMonobehaviour
	{
		[SerializeField]
		private TextMeshProUGUI m_pregunta;

		[SerializeField]
		private Button m_aceptar;

		[SerializeField]
		private Button m_cancelar;

		[SerializeField]
		private TMP_InputField m_InputField;

		[SerializeField]
		private BotonSostenible m_increaseBoton;

		[SerializeField]
		private BotonSostenible m_reduceBoton;

		public int decimalCount = 2;

		public float incremento = 0.01f;

		public float minValue;

		public float maxValue = 1f;

		public float maxCoolDown = 0.666f;

		public float minCoolDown = 0.05f;

		public float coolDownChange = 0.2f;

		private bool m_increasing;

		private bool m_decreasing;

		private CoolDown m_increasingCoolDown = new CoolDown();

		private CoolDown m_decreasingCoolDown = new CoolDown();

		private float m_increasingCoolDownNext;

		private float m_decreasingCoolDownNext;

		public TextMeshProUGUI pregunta => m_pregunta;

		public Button aceptar => m_aceptar;

		public Button cancelar => m_cancelar;

		public TMP_InputField inputField => m_InputField;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_pregunta == null)
			{
				throw new ArgumentNullException("m_pregunta", "m_pregunta null reference.");
			}
			if (aceptar == null)
			{
				throw new ArgumentNullException("aceptar", "aceptar null reference.");
			}
			if (cancelar == null)
			{
				throw new ArgumentNullException("cancelar", "cancelar null reference.");
			}
			if (inputField == null)
			{
				throw new ArgumentNullException("inputField", "inputField null reference.");
			}
			if (m_increaseBoton == null)
			{
				throw new ArgumentNullException("m_increaseBoton", "m_increaseBoton null reference.");
			}
			if (m_reduceBoton == null)
			{
				throw new ArgumentNullException("m_reduceBoton", "m_reduceBoton null reference.");
			}
			m_reduceBoton.sostenido += OnReduced;
			m_increaseBoton.sostenido += OnIncreased;
			m_InputField.onValueChanged.AddListener(OnValueChanged);
			m_InputField.onEndEdit.AddListener(OnEndEdit);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			LoadConfig();
		}

		public void LoadConfig()
		{
			if (decimalCount <= 0)
			{
				m_InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
			}
			else
			{
				m_InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
			}
			if (ObtenerValor() < minValue)
			{
				SetValor(minValue);
			}
		}

		private void OnValueChanged(string value)
		{
			Check(value);
		}

		private void OnEndEdit(string value)
		{
			Check(value);
			ChangeNumber(0f);
		}

		private void Check(string value)
		{
			aceptar.interactable = !string.IsNullOrWhiteSpace(value);
		}

		private void LateUpdate()
		{
			if (!m_increasing && m_increasingCoolDownNext != maxCoolDown)
			{
				m_increasingCoolDownNext = maxCoolDown;
				m_increasingCoolDown.Clear();
			}
			if (!m_decreasing && m_decreasingCoolDownNext != maxCoolDown)
			{
				m_decreasingCoolDownNext = maxCoolDown;
				m_decreasingCoolDown.Clear();
			}
			m_decreasing = false;
			m_increasing = false;
		}

		private void OnReduced()
		{
			m_decreasingCoolDownNext -= coolDownChange * Time.deltaTime;
			m_decreasingCoolDownNext = Mathf.Clamp(m_decreasingCoolDownNext, minCoolDown, maxCoolDown);
			m_decreasing = true;
			if (!m_decreasingCoolDown.isOn)
			{
				ChangeNumber(0f - incremento);
				m_decreasingCoolDown.ApplyNext(m_decreasingCoolDownNext);
			}
		}

		private void OnIncreased()
		{
			m_increasingCoolDownNext -= coolDownChange * Time.deltaTime;
			m_increasingCoolDownNext = Mathf.Clamp(m_increasingCoolDownNext, minCoolDown, maxCoolDown);
			m_increasing = true;
			if (!m_increasingCoolDown.isOn)
			{
				ChangeNumber(incremento);
				m_increasingCoolDown.ApplyNext(m_increasingCoolDownNext);
			}
		}

		private void ChangeNumber(float change)
		{
			float num = ObtenerValor();
			num += change;
			SetValor(num);
		}

		private float LoadNumber(float number)
		{
			number = (float)Math.Round(number, decimalCount, MidpointRounding.AwayFromZero);
			number = Mathf.Clamp(number, minValue, maxValue);
			return number;
		}

		public void SetValor(float valor)
		{
			valor = LoadNumber(valor);
			m_InputField.text = valor.ToString("N" + decimalCount, CultureInfo.InvariantCulture);
		}

		public float ObtenerValor()
		{
			if (string.IsNullOrWhiteSpace(m_InputField.text) || !float.TryParse(m_InputField.text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var result))
			{
				result = 0f;
				m_InputField.text = "0";
			}
			LoadNumber(result);
			return result;
		}
	}
}
