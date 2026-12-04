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
	[CreateAssetMenu(fileName = "MapaSingletonDeFemalePubesTextures", menuName = "Objetos/Texturas/MapaSingletonDeFemalePubesTextures")]
	public sealed class MapaSingletonDeFemalePubesTextures : MapaSingleton<MapaSingletonDeFemalePubesTextures>
	{
		private abstract class BaseAddresableSingle : IAddressablesPorIndex
		{
			private readonly MapaSingletonDeFemalePubesTextures m_owner;

			public BaseAddresableSingle(MapaSingletonDeFemalePubesTextures owner)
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
			public DiffuseAdresable(MapaSingletonDeFemalePubesTextures owner)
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
			public NormalAdresable(MapaSingletonDeFemalePubesTextures owner)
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
			[Range(0f, 1f)]
			public float densidadSubjetiva = -1f;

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

		[Header("No modificar orden ni reducir tamaño a no ser q sea necesario")]
		[CoolArrayItem(reorderable = false, removable = false)]
		[SerializeField]
		private List<Conjunto> m_Conjuntos = new List<Conjunto>();

		private DiffuseAdresable m_DiffuseAdresable;

		private NormalAdresable m_NormalAdresable;

		[SerializeField]
		[ReadOnlyUI]
		private Conjunto m_conjuntoMenosDenso;

		[SerializeField]
		[ReadOnlyUI]
		private Conjunto m_conjuntoIntermedioDenso;

		[SerializeField]
		[ReadOnlyUI]
		private Conjunto m_conjuntoMasDenso;

		public static string rendererName => MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerValorDeField(MapaSingleton<MapaSingletonDeMainSkins>.instance.pubes);

		public static string materialName => MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.ObtenerValorDeField(MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.pubes);

		public int Count => m_Conjuntos.Count;

		public IReadOnlyList<Conjunto> conjuntos => m_Conjuntos;

		public IAddressablesPorIndex diffuses => m_DiffuseAdresable;

		public IAddressablesPorIndex normales => m_NormalAdresable;

		public Conjunto menosDenso => m_conjuntoMenosDenso;

		public Conjunto intermedioDenso => m_conjuntoIntermedioDenso;

		public Conjunto masDenso => m_conjuntoMasDenso;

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
			foreach (Conjunto conjunto in m_Conjuntos)
			{
				if (!conjunto.isValid)
				{
					Debug.LogError("conjunto de textura de cejas no es valido", (UnityEngine.Object)(object)this);
					continue;
				}
				if (m_conjuntoMenosDenso == null || m_conjuntoMenosDenso.densidadSubjetiva < 0f || conjunto.densidadSubjetiva < m_conjuntoMenosDenso.densidadSubjetiva)
				{
					m_conjuntoMenosDenso = conjunto;
				}
				if (m_conjuntoMasDenso == null || m_conjuntoMasDenso.densidadSubjetiva < 0f || conjunto.densidadSubjetiva > m_conjuntoMasDenso.densidadSubjetiva)
				{
					m_conjuntoMasDenso = conjunto;
				}
				if (m_conjuntoIntermedioDenso == null || m_conjuntoIntermedioDenso.densidadSubjetiva < 0f || (conjunto.densidadSubjetiva > 0.4f && conjunto.densidadSubjetiva < 0.6f))
				{
					m_conjuntoIntermedioDenso = conjunto;
				}
			}
			m_DiffuseAdresable = new DiffuseAdresable(this);
			m_NormalAdresable = new NormalAdresable(this);
		}

		protected override void OnJuegoFinalizado()
		{
			base.OnJuegoFinalizado();
			m_conjuntoMenosDenso = null;
			m_conjuntoIntermedioDenso = null;
			m_conjuntoMasDenso = null;
		}
	}
}
