using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Adresables.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Globales
{
	public sealed class ConjuntosDeTexturasParaEyeLashes : Singleton<ConjuntosDeTexturasParaEyeLashes>
	{
		private abstract class BaseAddresableSingle : IAddressablesPorIndex
		{
			private readonly ConjuntosDeTexturasParaEyeLashes m_owner;

			public BaseAddresableSingle(ConjuntosDeTexturasParaEyeLashes owner)
			{
				if (owner == null)
				{
					throw new ArgumentNullException("owner", "owner null reference.");
				}
				m_owner = owner;
			}

			public AssetReference Obtener(int index)
			{
				if (!m_owner.m_conjuntos.ContieneIndex(index))
				{
					throw new InvalidOperationException();
				}
				Conjunto conjunto = m_owner.m_conjuntos[index];
				return ObtenerAssetReference(conjunto);
			}

			protected abstract AssetReference ObtenerAssetReference(Conjunto conjunto);
		}

		private class DiffuseAdresable : BaseAddresableSingle
		{
			public DiffuseAdresable(ConjuntosDeTexturasParaEyeLashes owner)
				: base(owner)
			{
			}

			protected override AssetReference ObtenerAssetReference(Conjunto conjunto)
			{
				return conjunto.difuse.address;
			}
		}

		private class NormalAdresable : BaseAddresableSingle
		{
			public NormalAdresable(ConjuntosDeTexturasParaEyeLashes owner)
				: base(owner)
			{
			}

			protected override AssetReference ObtenerAssetReference(Conjunto conjunto)
			{
				return conjunto.normal.address;
			}
		}

		private class SpeccAdresable : BaseAddresableSingle
		{
			public SpeccAdresable(ConjuntosDeTexturasParaEyeLashes owner)
				: base(owner)
			{
			}

			protected override AssetReference ObtenerAssetReference(Conjunto conjunto)
			{
				return conjunto.specGloss.address;
			}
		}

		[Serializable]
		public sealed class Conjunto
		{
			public Pieza difuse = new Pieza();

			public Pieza normal = new Pieza();

			public Pieza specGloss = new Pieza();

			public bool isValid
			{
				get
				{
					if (difuse.isValid && normal.isValid)
					{
						return specGloss.isValid;
					}
					return false;
				}
			}

			[Obsolete("", true)]
			public bool Usando(Animator anim)
			{
				throw new NotSupportedException();
			}

			[Obsolete("", true)]
			public void Load(Animator anim)
			{
				throw new NotSupportedException();
			}
		}

		[Serializable]
		public sealed class Pieza
		{
			public AssetReference address;

			public bool isValid => address != null;

			[Obsolete("", true)]
			public bool Usando(Animator anim, string fieldName)
			{
				throw new NotSupportedException();
			}

			public void Load(Animator anim, string fieldName, Texture textura)
			{
				if (textura == null)
				{
					return;
				}
				Transform transform = anim.transform.FindDeepChild(rendererName);
				if (transform == null)
				{
					return;
				}
				Renderer component = transform.GetComponent<Renderer>();
				if (!(component == null))
				{
					string matN = materialName;
					Material material = component.sharedMaterials.FirstOrDefault((Material m) => m.name.StartsWith(matN, StringComparison.Ordinal));
					if (!(material == null) && material.HasProperty(fieldName))
					{
						material.SetTexture(fieldName, textura);
					}
				}
			}
		}

		[Obsolete("", true)]
		public const string difuseField = "_MainTex";

		[Obsolete("", true)]
		public const string normalField = "_BumpMap";

		[Obsolete("", true)]
		public const string specGlossField = "_SpecGlossMap";

		private DiffuseAdresable m_DiffuseAdresable;

		private NormalAdresable m_NormalAdresable;

		private SpeccAdresable m_SpeccAdresable;

		[Header("No modificar orden de items ni removerlos")]
		[SerializeField]
		[CoolArrayItem(reorderable = false, removable = false)]
		private List<Conjunto> m_conjuntos = new List<Conjunto>();

		public static string rendererName => MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerValorDeField(MapaSingleton<MapaSingletonDeMainSkins>.instance.body);

		public static string materialName => MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.ObtenerValorDeField(MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.pestañas);

		public IAddressablesPorIndex diffuses => m_DiffuseAdresable;

		public IAddressablesPorIndex normales => m_NormalAdresable;

		public IAddressablesPorIndex specc => m_SpeccAdresable;

		public int Count => m_conjuntos.Count;

		private static void Load(Animator anim, Texture textura, string rendererName, string materialName, int fieldName)
		{
			TextureFieldMaterialLoader.LoadOnFemale(rendererName, materialName, anim, textura, fieldName);
		}

		public static void Load(Animator anim, Texture textura, int field)
		{
			Load(anim, textura, rendererName, materialName, field);
		}

		[Obsolete("", true)]
		public static void LoadDiffuse(Animator anim, Texture textura)
		{
		}

		[Obsolete("", true)]
		public static void LoadNormal(Animator anim, Texture textura)
		{
		}

		[Obsolete("", true)]
		public static void LoadSpecc(Animator anim, Texture textura)
		{
		}

		[Obsolete("", true)]
		public int ObtenerCurrentIndex(Animator anim)
		{
			throw new NotSupportedException();
		}

		[Obsolete("", true)]
		public void Load(int conjuntoIndex, Animator anim, Texture textura)
		{
			throw new NotSupportedException();
		}

		protected override void InitData(bool esEditorTime)
		{
			m_DiffuseAdresable = new DiffuseAdresable(this);
			m_NormalAdresable = new NormalAdresable(this);
			m_SpeccAdresable = new SpeccAdresable(this);
		}
	}
}
