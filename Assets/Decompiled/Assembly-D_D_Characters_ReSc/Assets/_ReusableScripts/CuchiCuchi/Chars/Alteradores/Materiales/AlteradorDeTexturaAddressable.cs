using System;
using System.Collections.Generic;
using Assets.TValle.Adresables.Runtime;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Materiales
{
	[Serializable]
	public sealed class AlteradorDeTexturaAddressable : AlteradorPorcentajeDirectoSingle, IAddressablesPorIndex
	{
		private readonly int defaultIndex;

		private readonly Func<IReadOnlyList<AssetReference>> m_addresGetter;

		private readonly string m_matFieldName;

		private readonly Renderer m_Renderer;

		private int m_ID;

		private float m_initialMod;

		private LoadAssetAsyncQueueByIndex<Texture> m_toLoad;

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
				if (m_addresGetter == null)
				{
					return 0;
				}
				return m_addresGetter().Count;
			}
		}

		public sealed override int indexMaxCount => 100;

		public override bool isInitialState => m_initialMod == base.valor;

		public AlteradorDeTexturaAddressable(Renderer renderer, string matFieldName, int DefaultIndex, Func<IReadOnlyList<AssetReference>> addresGetter, string name, HolderDeAlteradores holder)
			: base(name, holder)
		{
			if (addresGetter == null || addresGetter.Target.Equals(null))
			{
				throw new ArgumentNullException("texturasGetter", "texturasGetter null reference.");
			}
			m_addresGetter = addresGetter;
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
			defaultIndex = DefaultIndex;
		}

		public override string GetLabelDeValorIndex(int index)
		{
			if (index == 0)
			{
				return "Index";
			}
			return index.ToString();
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
			base.valor = m_initialMod;
		}

		protected override void OnStart()
		{
			StartAddressables();
			m_ID = Shader.PropertyToID(m_matFieldName);
			SetValorDeCurrent();
			m_initialMod = base.valor;
			SaveChanges();
		}

		protected override void Destroyed(bool quitting)
		{
			base.Destroyed(quitting);
			DestroyAddressables();
		}

		protected override bool Updating()
		{
			if (m_addresGetter != null)
			{
				return !m_addresGetter.Target.Equals(null);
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
			IReadOnlyList<AssetReference> readOnlyList = m_addresGetter();
			if (readOnlyList == null || readOnlyList.Count == 0)
			{
				throw new NotSupportedException("ningun item en lista de texturas de alterador: " + base.nombre);
			}
			base.valor = Alterador.GetValorDeIndex(defaultIndex, readOnlyList.Count);
		}

		private void SetTexturaDeMod(float mod)
		{
			IReadOnlyList<AssetReference> readOnlyList = m_addresGetter();
			if (readOnlyList == null || readOnlyList.Count == 0)
			{
				throw new NotSupportedException("ningun item en lista de texturas de alterador: " + base.nombre);
			}
			int indexDeMod = Alterador.GetIndexDeMod(mod, readOnlyList.Count);
			ChangeTo(indexDeMod);
		}

		private void StartAddressables()
		{
			m_toLoad = new LoadAssetAsyncQueueByIndex<Texture>(this);
			m_toLoad.completed += M_toLoad_completed;
		}

		private void DestroyAddressables()
		{
			if (m_toLoad != null)
			{
				m_toLoad.completed -= M_toLoad_completed;
				m_toLoad.Dispose();
				m_toLoad = null;
			}
		}

		public void ChangeTo(int index)
		{
			try
			{
				m_toLoad.EnQueue(index);
			}
			catch (Exception)
			{
				throw;
			}
		}

		private void M_toLoad_completed(Texture obj, int index)
		{
			m_Renderer.sharedMaterial.SetTexture(m_ID, obj);
		}

		AssetReference IAddressablesPorIndex.Obtener(int index)
		{
			IReadOnlyList<AssetReference> readOnlyList = m_addresGetter();
			if (!readOnlyList.ContieneIndexReadOnly(index))
			{
				throw new InvalidOperationException();
			}
			return readOnlyList[index];
		}
	}
}
