using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.TValle.Adresables.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Mapas
{
	[CreateAssetMenu(fileName = "MapaSingletonDeFemaleCejasTextures", menuName = "Objetos/Texturas/MapaSingletonDeFemaleCejasTextures")]
	public sealed class MapaSingletonDeFemaleCejasTextures : MapaSingleton<MapaSingletonDeFemaleCejasTextures>
	{
		private abstract class BaseAddresableSingle : IAddressablesPorIndex
		{
			private readonly MapaSingletonDeFemaleCejasTextures m_owner;

			public BaseAddresableSingle(MapaSingletonDeFemaleCejasTextures owner)
			{
				if ((UnityEngine.Object)(object)owner == null)
				{
					throw new ArgumentNullException("owner", "owner null reference.");
				}
				m_owner = owner;
			}

			public AssetReference Obtener(int index)
			{
				if (!m_owner.m_Conjuntos.ContieneIndex(index))
				{
					throw new InvalidOperationException();
				}
				Conjunto conjunto = m_owner.conjuntos[index];
				return ObtenerAssetReference(conjunto);
			}

			protected abstract AssetReference ObtenerAssetReference(Conjunto conjunto);
		}

		private class DiffuseAdresable : BaseAddresableSingle
		{
			public DiffuseAdresable(MapaSingletonDeFemaleCejasTextures owner)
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
			public NormalAdresable(MapaSingletonDeFemaleCejasTextures owner)
				: base(owner)
			{
			}

			protected override AssetReference ObtenerAssetReference(Conjunto conjunto)
			{
				return conjunto.normal.address;
			}
		}

		private class OclusionAdresable : BaseAddresableSingle
		{
			public OclusionAdresable(MapaSingletonDeFemaleCejasTextures owner)
				: base(owner)
			{
			}

			protected override AssetReference ObtenerAssetReference(Conjunto conjunto)
			{
				return conjunto.oclusion.address;
			}
		}

		[Serializable]
		public class Conjunto
		{
			public Pieza difuse = new Pieza();

			public Pieza normal = new Pieza();

			[Header("en realidad es maskMap")]
			public Pieza oclusion = new Pieza();

			public bool isValid
			{
				get
				{
					if (difuse.isValid && normal.isValid)
					{
						return oclusion.isValid;
					}
					return false;
				}
			}

			[Obsolete]
			public bool UsandoL(Animator anim)
			{
				if (difuse.UsandoL(anim, "_MainTex") && normal.UsandoL(anim, "_BumpMap"))
				{
					return oclusion.UsandoL(anim, "_OcclusionMap");
				}
				return false;
			}

			[Obsolete]
			public bool UsandoR(Animator anim)
			{
				if (difuse.UsandoR(anim, "_MainTex") && normal.UsandoR(anim, "_BumpMap"))
				{
					return oclusion.UsandoR(anim, "_OcclusionMap");
				}
				return false;
			}
		}

		[Serializable]
		public class Pieza
		{
			public AssetReference address;

			public bool isValid => address != null;

			[Obsolete]
			public bool UsandoL(Animator anim, string fieldName)
			{
				return Usando(anim, rendererName, materialNameL, fieldName);
			}

			[Obsolete]
			public bool UsandoR(Animator anim, string fieldName)
			{
				return Usando(anim, rendererName, materialNameR, fieldName);
			}

			[Obsolete]
			private bool Usando(Animator anim, string rendererName, string materialName, string fieldName)
			{
				throw new InvalidOperationException();
			}
		}

		[Obsolete("", true)]
		public const string difuseField = "_MainTex";

		[Obsolete("", true)]
		public const string normalField = "_BumpMap";

		[Obsolete("", true)]
		public const string oclusionField = "_OcclusionMap";

		[Header("No modificar orden ni reducir tamaño a no ser q sea necesario")]
		[CoolArrayItem(reorderable = false, removable = false)]
		[SerializeField]
		private List<Conjunto> m_Conjuntos = new List<Conjunto>();

		private DiffuseAdresable m_DiffuseAdresable;

		private NormalAdresable m_NormalAdresable;

		private OclusionAdresable m_OclusionAdresable;

		public static string rendererName => MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerValorDeField(MapaSingleton<MapaSingletonDeMainSkins>.instance.cejas);

		public static string materialNameL => MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.ObtenerValorDeField(MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.cejaL);

		public static string materialNameR => MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.ObtenerValorDeField(MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.cejaR);

		public int Count => m_Conjuntos.Count;

		public IReadOnlyList<Conjunto> conjuntos => m_Conjuntos;

		public IAddressablesPorIndex diffuses => m_DiffuseAdresable;

		public IAddressablesPorIndex normales => m_NormalAdresable;

		public IAddressablesPorIndex oclusiones => m_OclusionAdresable;

		private static void Load(Animator anim, Texture textura, string rendererName, string materialName, int fieldName)
		{
			TextureFieldMaterialLoader.LoadOnFemale(rendererName, materialName, anim, textura, fieldName);
		}

		public static void LoadL(Animator anim, Texture textura, int field)
		{
			Load(anim, textura, rendererName, materialNameL, field);
		}

		public static void LoadR(Animator anim, Texture textura, int field)
		{
			Load(anim, textura, rendererName, materialNameR, field);
		}

		[Obsolete("", true)]
		public static void LoadDiffuseL(Animator anim, Texture textura)
		{
		}

		[Obsolete("", true)]
		public static void LoadDiffuseR(Animator anim, Texture textura)
		{
		}

		[Obsolete("", true)]
		public static void LoadNormalL(Animator anim, Texture textura)
		{
		}

		[Obsolete("", true)]
		public static void LoadNormalR(Animator anim, Texture textura)
		{
		}

		[Obsolete("", true)]
		public static void LoadOclusionL(Animator anim, Texture textura)
		{
		}

		[Obsolete("", true)]
		public static void LoadOclusionR(Animator anim, Texture textura)
		{
		}

		protected override void OnJuegoLanzado()
		{
			foreach (Conjunto conjunto in m_Conjuntos)
			{
				if (!conjunto.isValid)
				{
					Debug.LogError("conjunto de textura de cejas no es valido", (UnityEngine.Object)(object)this);
				}
			}
			m_DiffuseAdresable = new DiffuseAdresable(this);
			m_NormalAdresable = new NormalAdresable(this);
			m_OclusionAdresable = new OclusionAdresable(this);
		}

		[Obsolete]
		public int ObtenerCurrentIndexL(Animator anim)
		{
			for (int i = 0; i < conjuntos.Count; i++)
			{
				if (conjuntos[i].UsandoL(anim))
				{
					return i;
				}
			}
			return -1;
		}

		[Obsolete("", true)]
		public void LoadL(int conjuntoIndex, Animator anim)
		{
		}

		[Obsolete]
		public int ObtenerCurrentIndexR(Animator anim)
		{
			for (int i = 0; i < conjuntos.Count; i++)
			{
				if (conjuntos[i].UsandoR(anim))
				{
					return i;
				}
			}
			return -1;
		}

		[Obsolete("", true)]
		public void LoadR(int conjuntoIndex, Animator anim)
		{
		}
	}
}
