using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Materiales
{
	[Serializable]
	public sealed class AlteradorDeMatFloatConRango : AlteradorPorcentajeSingle
	{
		private readonly float m_rangeMod;

		private float m_defValue;

		private float m_range;

		private readonly string m_matFieldName;

		private readonly Renderer m_Renderer;

		private int m_ID;

		public AlteradorDeMatFloatConRango(Renderer renderer, string matFieldName, float rangeMod, string name, HolderDeAlteradores holder)
			: base(name, holder)
		{
			if (rangeMod == 0f)
			{
				throw new NotSupportedException();
			}
			m_rangeMod = Mathf.Clamp01(rangeMod);
			if (renderer == null)
			{
				throw new ArgumentNullException("renderer", "renderer null reference.");
			}
			m_Renderer = renderer;
			if (string.IsNullOrEmpty(matFieldName))
			{
				throw new InvalidOperationException();
			}
			m_matFieldName = matFieldName;
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
		}

		protected override void OnStart()
		{
			m_ID = Shader.PropertyToID(m_matFieldName);
			m_defValue = m_Renderer.sharedMaterial.GetFloat(m_ID);
			m_range = m_defValue * m_rangeMod;
		}

		protected override void ApplyDefault()
		{
			m_Renderer.sharedMaterial.SetFloat(m_ID, m_defValue);
		}

		protected override void Apply(float modPolarizado)
		{
			float value = MathfExtension.LerpPolarizado(m_defValue - m_range, m_defValue, m_defValue + m_range, modPolarizado);
			m_Renderer.sharedMaterial.SetFloat(m_ID, value);
		}

		protected override void ApplyHaciaAbajo(float mod)
		{
		}

		protected override void ApplyHaciaArriba(float mod)
		{
		}

		protected override bool Updating()
		{
			if (m_Renderer != null)
			{
				return m_Renderer.sharedMaterial != null;
			}
			return false;
		}

		protected override void Updated()
		{
		}

		protected override void Applyed()
		{
		}
	}
}
