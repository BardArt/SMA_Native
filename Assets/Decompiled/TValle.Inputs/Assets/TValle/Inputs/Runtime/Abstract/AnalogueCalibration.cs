using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.TValle.Inputs.Runtime.Abstract
{
	public abstract class AnalogueCalibration : MonoBehaviour
	{
		public float AnalogueEditorSesitivity = 0.1f;

		public float sensibilidadPositiva = 10f;

		public float sensibilidadNegativa = 10f;

		public bool sobrepasandoPositivo;

		public bool sobrepasandoNegativo;

		[Range(-1f, 1f)]
		public float weight;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_wasUpdated;

		[Range(0f, 1f)]
		public float currentProgreso;

		private SmoothFloats m_sensibilidadPositiva = new SmoothFloats(300);

		private SmoothFloats m_sensibilidadNegativa = new SmoothFloats(300);

		private Coroutine m_Coroutine;

		private List<float> m_inputsOnUpdate = new List<float>();

		public bool wasUpdated => m_wasUpdated;

		protected abstract float GetAxis();

		public virtual bool CanUpdate()
		{
			return true;
		}

		protected virtual void Updating()
		{
		}

		private void Awake()
		{
			sensibilidadPositiva = 1f / AnalogueEditorSesitivity;
			sensibilidadNegativa = 1f / AnalogueEditorSesitivity;
		}

		private void OnEnable()
		{
			m_Coroutine = StartCoroutine(Calibrate());
		}

		private void OnDisable()
		{
			if (m_Coroutine != null)
			{
				StopCoroutine(m_Coroutine);
				m_Coroutine = null;
			}
		}

		public float Progreso()
		{
			return (Mathf.InverseLerp(0f, m_sensibilidadPositiva.capacity, m_sensibilidadPositiva.length) + Mathf.InverseLerp(0f, m_sensibilidadNegativa.capacity, m_sensibilidadNegativa.length)) / 2f;
		}

		private IEnumerator Calibrate()
		{
			WaitForSeconds w = new WaitForSeconds(0.05f);
			while (true)
			{
				DoCali();
				yield return w;
			}
		}

		private void Update()
		{
			m_inputsOnUpdate.Add(GetAxis());
		}

		private void DoCali()
		{
			m_wasUpdated = false;
			if (!CanUpdate())
			{
				return;
			}
			Updating();
			sobrepasandoPositivo = false;
			sobrepasandoNegativo = false;
			try
			{
				float num = m_inputsOnUpdate.Sum();
				m_inputsOnUpdate.Clear();
				float num2;
				SmoothFloats smoothFloats;
				float num3;
				Action<bool> action;
				Action<float> action2;
				if (num > 0f)
				{
					num2 = 1f;
					smoothFloats = m_sensibilidadPositiva;
					num3 = ((!smoothFloats.contieneAlgo) ? sensibilidadPositiva : smoothFloats.suavizado);
					action = delegate(bool s)
					{
						sobrepasandoPositivo = s;
					};
					action2 = delegate(float va)
					{
						sensibilidadPositiva = va;
					};
				}
				else
				{
					if (!(num < 0f))
					{
						return;
					}
					num2 = -1f;
					smoothFloats = m_sensibilidadNegativa;
					num3 = ((!smoothFloats.contieneAlgo) ? sensibilidadNegativa : smoothFloats.suavizado);
					action = delegate(bool s)
					{
						sobrepasandoNegativo = s;
					};
					action2 = delegate(float va)
					{
						sensibilidadNegativa = va;
					};
				}
				float num4 = (weight = num3 * num);
				if (Mathf.Abs(num4) > Mathf.Abs(num2))
				{
					action(obj: true);
					float num5 = Mathf.InverseLerp(0f, num4, num2);
					num3 *= num5;
				}
				if (Mathf.Abs(num4) < Mathf.Abs(num2))
				{
					if (num3 != 0f && num2 != 0f)
					{
						float num6 = Mathf.InverseLerp(0f, num2, num4);
						num3 /= num6;
					}
					else
					{
						num3 = 0f;
					}
				}
				m_wasUpdated = true;
				smoothFloats.Add(num3);
				action2(smoothFloats.suavizado);
			}
			finally
			{
				currentProgreso = Progreso();
			}
		}
	}
}
