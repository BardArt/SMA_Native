using System;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.EyeAdvance
{
	[RequireComponent(typeof(Renderer))]
	public class ControlDeDilatacionDePupila : CustomUpdatedMonobehaviourBase
	{
		public bool clonarMateriales = true;

		public bool updateRing = true;

		[Range(0f, 1f)]
		public float dilatacion = 0.55f;

		[Range(0f, 1f)]
		public float minRing = 0.3f;

		[Range(0f, 2f)]
		public float maxRing = 0.55f;

		[Range(0f, 1f)]
		public float dilatacionToMinRing;

		[Range(0f, 1f)]
		public float dilatacionToMaxRing = 0.5f;

		[NonSerialized]
		public float velocidad = 0.75f;

		[ReadOnlyUI]
		[SerializeField]
		private Renderer m_renderer;

		[NonSerialized]
		private float m_smoothDilatacion;

		[NonSerialized]
		private float m_lastDilatacion;

		[NonSerialized]
		private int m_dilatacionNameID;

		[NonSerialized]
		private int m_ringNameID;

		[NonSerialized]
		private Material m_mat;

		[SerializeField]
		private Vector3 m_posicionDePupilaLocal = new Vector3(0f, 0f, 0.025f);

		[NonSerialized]
		private int m_IrisSizeID;

		[SerializeField]
		private float m_defIrisSize = 2.3f;

		[SerializeField]
		private float m_irisSizePowerWhenBigger = 4f;

		[SerializeField]
		private float m_irisSizePowerWhenSmaller = 6f;

		private CoolDown m_updateDilatacionInverseCoolDown = new CoolDown();

		public sealed override int updateEvent1Index => 6;

		public Renderer render => m_renderer;

		public Vector3 posicionDePupilaGlobal => base.transform.TransformPoint(m_posicionDePupilaLocal);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (clonarMateriales)
			{
				m_mat = m_renderer.material;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			LoadDependencias();
			dilatacion = m_renderer.sharedMaterial.GetFloat("_pupilSize");
			m_ringNameID = Shader.PropertyToID("_limbus");
			m_defIrisSize = m_renderer.sharedMaterial.GetFloat(m_IrisSizeID);
			if (m_defIrisSize == 0f)
			{
				throw new InvalidOperationException();
			}
		}

		protected sealed override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_mat)
			{
				UnityEngine.Object.Destroy(m_mat);
			}
		}

		public sealed override void OnUpdateEvent1()
		{
			UpdateDilatacion();
		}

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			m_renderer = GetComponent<Renderer>();
		}

		private void LoadDependencias()
		{
			m_renderer = GetComponent<Renderer>();
			if (m_renderer == null)
			{
				throw new NotSupportedException();
			}
			if (m_renderer.sharedMaterial == null)
			{
				throw new NotSupportedException();
			}
			m_dilatacionNameID = Shader.PropertyToID("_pupilSize");
			m_ringNameID = Shader.PropertyToID("_limbus");
			m_IrisSizeID = Shader.PropertyToID("_irisSize");
		}

		protected sealed override void OnValidateUnityEvent()
		{
			base.OnValidateUnityEvent();
			if (!Application.isPlaying)
			{
				LoadDependencias();
			}
			else if (base.isStared)
			{
				UpdateDilatacion();
			}
		}

		private void UpdateDilatacion()
		{
			if (Application.isPlaying && m_lastDilatacion == dilatacion)
			{
				if (m_updateDilatacionInverseCoolDown.isOn)
				{
					return;
				}
				m_updateDilatacionInverseCoolDown.ApplyNext(1f);
			}
			if (m_renderer == null)
			{
				return;
			}
			Material sharedMaterial = m_renderer.sharedMaterial;
			if (!(sharedMaterial == null))
			{
				float num = m_renderer.sharedMaterial.GetFloat(m_IrisSizeID);
				float p = ((num < m_defIrisSize) ? m_irisSizePowerWhenBigger : ((!(num > m_defIrisSize)) ? 1f : m_irisSizePowerWhenSmaller));
				float num2;
				if (Application.isPlaying)
				{
					m_smoothDilatacion = Mathf.MoveTowards(m_smoothDilatacion, dilatacion, Time.deltaTime * velocidad);
					num2 = Mathf.Pow(num / m_defIrisSize, p);
				}
				else
				{
					m_smoothDilatacion = dilatacion;
					num2 = Mathf.Pow(num / m_defIrisSize, p);
				}
				m_lastDilatacion = m_smoothDilatacion;
				float t = Mathf.InverseLerp(dilatacionToMinRing, dilatacionToMaxRing / num2, m_lastDilatacion);
				float num3 = Mathf.Lerp(minRing * num2, maxRing * num2, t);
				sharedMaterial.SetFloat(m_dilatacionNameID, m_lastDilatacion);
				if (updateRing && !float.IsNaN(num3))
				{
					sharedMaterial.SetFloat(m_ringNameID, num3);
				}
			}
		}
	}
}
