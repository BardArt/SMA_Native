using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Materiales
{
	[Serializable]
	public sealed class AlteradorDeTextura : AlteradorPorcentajeDirectoSingle
	{
		private readonly Func<IReadOnlyList<Texture>> m_texturasGetter;

		private readonly string m_matFieldName;

		private readonly Renderer m_Renderer;

		private int m_ID;

		private float m_initialMod;

		public sealed override bool esSensible
		{
			get
			{
				return true;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public sealed override int indexCount
		{
			get
			{
				if (m_texturasGetter == null)
				{
					return 0;
				}
				return m_texturasGetter().Count;
			}
		}

		public sealed override int indexMaxCount => 100;

		public override bool isInitialState => m_initialMod == base.valor;

		public AlteradorDeTextura(Renderer renderer, string matFieldName, Func<IReadOnlyList<Texture>> texturasGetter, string name, HolderDeAlteradores holder)
			: base(name, holder)
		{
			if (texturasGetter == null || texturasGetter.Target.Equals(null))
			{
				throw new ArgumentNullException("texturasGetter", "texturasGetter null reference.");
			}
			m_texturasGetter = texturasGetter;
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
			base.valor = m_initialMod;
		}

		public override string GetLabelDeValorIndex(int index)
		{
			if (index == 0)
			{
				return "Index";
			}
			return index.ToString();
		}

		protected override void OnStart()
		{
			m_ID = Shader.PropertyToID(m_matFieldName);
			SetValorDeCurrent();
			m_initialMod = base.valor;
			SaveChanges();
		}

		protected override bool Updating()
		{
			if (m_texturasGetter != null)
			{
				return !m_texturasGetter.Target.Equals(null);
			}
			return false;
		}

		protected override void ApplyDefault()
		{
			SetTexturaDeMod(0f);
		}

		protected override void Apply(float mod)
		{
			SetTexturaDeMod(mod);
		}

		protected override void Applyed()
		{
		}

		protected override void Updated()
		{
		}

		private void SetValorDeCurrent()
		{
			Texture texture = m_Renderer.sharedMaterial.GetTexture(m_ID);
			IReadOnlyList<Texture> readOnlyList = m_texturasGetter();
			if (readOnlyList == null || readOnlyList.Count == 0)
			{
				throw new NotSupportedException("ningun item en lista de texturas de alterador: " + base.nombre);
			}
			int num = readOnlyList.IndexOf(texture);
			if (num < 0)
			{
				Debug.LogWarning("alterador: " + base.nombre + ". no encontro textura: " + texture.name + ", para usar por defecto, usara la primera de la lista.");
				base.valor = 0f;
				SetTexturaDeMod(0f);
			}
			else
			{
				base.valor = Alterador.GetValorDeIndex(num, readOnlyList.Count);
			}
		}

		private void SetTexturaDeMod(float mod)
		{
			IReadOnlyList<Texture> readOnlyList = m_texturasGetter();
			if (readOnlyList == null || readOnlyList.Count == 0)
			{
				throw new NotSupportedException("ningun item en lista de texturas de alterador: " + base.nombre);
			}
			int indexDeMod = Alterador.GetIndexDeMod(mod, readOnlyList.Count);
			Texture texture = readOnlyList[indexDeMod];
			if (texture == null)
			{
				throw new NotSupportedException("texture null reference.");
			}
			m_Renderer.sharedMaterial.SetTexture(m_ID, texture);
		}
	}
}
