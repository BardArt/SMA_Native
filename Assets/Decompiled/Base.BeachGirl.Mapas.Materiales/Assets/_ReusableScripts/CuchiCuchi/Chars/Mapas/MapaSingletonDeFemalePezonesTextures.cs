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
	[CreateAssetMenu(fileName = "MapaSingletonDeFemalePezonesTextures", menuName = "Objetos/Texturas/MapaSingletonDeFemalePezonesTextures")]
	public sealed class MapaSingletonDeFemalePezonesTextures : MapaSingleton<MapaSingletonDeFemalePezonesTextures>
	{
		private abstract class BaseAddresableSingle : IAddressablesPorIndex
		{
			private readonly MapaSingletonDeFemalePezonesTextures m_owner;

			public BaseAddresableSingle(MapaSingletonDeFemalePezonesTextures owner)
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
			public DiffuseAdresable(MapaSingletonDeFemalePezonesTextures owner)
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
			public NormalAdresable(MapaSingletonDeFemalePezonesTextures owner)
				: base(owner)
			{
			}

			protected override AssetReference ObtenerAssetReference(Conjunto conjunto)
			{
				return conjunto.normal.address;
			}
		}

		[Serializable]
		public class Conjunto
		{
			[Range(0.1f, 0.9f)]
			public float radioAureolaSubjetivo = -1f;

			[Range(0.1f, 0.9f)]
			public float sizePezonSubjetivo = -1f;

			[StringSelector(typeof(MapaDeFemaleBlendShapes), "fieldsEditor")]
			public string shape;

			public Pieza difuse = new Pieza();

			public Pieza normal = new Pieza();

			public bool isValid
			{
				get
				{
					if (difuse.isValid)
					{
						return normal.isValid;
					}
					return false;
				}
			}
		}

		[Serializable]
		public class Pieza
		{
			public AssetReference address;

			public bool isValid => address != null;
		}

		private List<string> m_shapesDeConjuntos = new List<string>();

		[Header("No modificar orden ni reducir tamaño a no ser q sea necesario")]
		[SerializeField]
		private List<Conjunto> m_Conjuntos = new List<Conjunto>();

		private DiffuseAdresable m_DiffuseAdresable;

		private NormalAdresable m_NormalAdresable;

		public static string rendererName => MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerValorDeField(MapaSingleton<MapaSingletonDeMainSkins>.instance.body);

		public static string materialName => MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.ObtenerValorDeField(MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.pezones);

		public int Count => m_Conjuntos.Count;

		public IReadOnlyList<Conjunto> conjuntos => m_Conjuntos;

		public IReadOnlyList<string> shapesDeConjuntos => m_shapesDeConjuntos;

		public IAddressablesPorIndex diffuses => m_DiffuseAdresable;

		public IAddressablesPorIndex normales => m_NormalAdresable;

		private static void Load(Animator anim, Texture textura, string rendererName, string materialName, int fieldName)
		{
			TextureFieldMaterialLoader.LoadOnFemale(rendererName, materialName, anim, textura, fieldName);
		}

		public static void Load(Animator anim, Texture textura, int field)
		{
			Load(anim, textura, rendererName, materialName, field);
		}

		protected override void OnJuegoLanzado()
		{
			m_shapesDeConjuntos.Clear();
			foreach (Conjunto conjunto in m_Conjuntos)
			{
				if (!conjunto.isValid)
				{
					Debug.LogError("conjunto de textura de cejas no es valido", (UnityEngine.Object)(object)this);
				}
				else
				{
					m_shapesDeConjuntos.Add(conjunto.shape);
				}
			}
			m_DiffuseAdresable = new DiffuseAdresable(this);
			m_NormalAdresable = new NormalAdresable(this);
		}

		protected override void OnJuegoFinalizado()
		{
			base.OnJuegoFinalizado();
		}
	}
}
