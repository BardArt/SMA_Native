using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Materiales
{
	[Serializable]
	public sealed class AlteradorDeHSVColor : AlteradorPorcentajeTripleDirecto
	{
		private readonly string m_matFieldName;

		private readonly Renderer m_Renderer;

		private int m_ColorID;

		private Color m_default;

		private Color m_initial;

		[Range(-360f, 360f)]
		public float minHue;

		[Range(-360f, 360f)]
		public float maxHue = 360f;

		[Range(0f, 100f)]
		public float minSaturation;

		[Range(0f, 100f)]
		public float maxSaturation = 100f;

		[Range(0f, 100f)]
		public float minBrightness;

		[Range(0f, 100f)]
		public float maxBrightness = 100f;

		public override bool isInitialState
		{
			get
			{
				Color.RGBToHSV(m_initial, out var H, out var S, out var V);
				if (Mathf.Approximately(base.a, H * 100f) && Mathf.Approximately(base.b, S * 100f))
				{
					return Mathf.Approximately(base.c, V * 100f);
				}
				return false;
			}
		}

		public AlteradorDeHSVColor(Renderer renderer, string matFieldName, string name, HolderDeAlteradores holder)
			: base(name, holder)
		{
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

		public override string GetLabelDeValorIndex(int index)
		{
			return index switch
			{
				0 => "Hue", 
				1 => "Saturation", 
				2 => "Value", 
				_ => index.ToString(), 
			};
		}

		protected sealed override void ResetToStart()
		{
			Color.RGBToHSV(m_initial, out var H, out var S, out var V);
			base.a = H * 100f;
			base.b = S * 100f;
			base.c = V * 100f;
		}

		protected override void OnStart()
		{
			m_ColorID = Shader.PropertyToID(m_matFieldName);
			m_default = Color.HSVToRGB(0f, 0f, 0f);
			m_initial = m_Renderer.sharedMaterial.GetColor(m_ColorID);
			Color.RGBToHSV(m_initial, out var H, out var S, out var V);
			base.a = H * 100f;
			base.b = S * 100f;
			base.c = V * 100f;
			SaveChanges();
		}

		protected override void Apply(float aMod, float bMod, float cMod)
		{
			SetColor(Color.HSVToRGB(aMod, bMod, cMod));
		}

		protected override void ApplyDefault()
		{
			SetColor(m_default);
		}

		private void SetColor(Color col)
		{
			m_Renderer.sharedMaterial.SetColor(m_ColorID, col);
		}

		protected override void Applyed()
		{
		}

		protected override void Updated()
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
	}
}
