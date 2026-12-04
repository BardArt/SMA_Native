using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Adresables.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Globales
{
	public sealed class ConjuntosDeMaterialesDeFemalePiel : Singleton<ConjuntosDeMaterialesDeFemalePiel>
	{
		private abstract class BaseAddresableSingle : IAddressablesPorIndex
		{
			private readonly ConjuntosDeMaterialesDeFemalePiel m_owner;

			public BaseAddresableSingle(ConjuntosDeMaterialesDeFemalePiel owner)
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
				MapaDeConjuntosDeMaterialesDePielFemeninos.Conjunto conjunto = m_owner.m_conjuntos[index];
				return ObtenerAssetReference(conjunto);
			}

			protected abstract AssetReference ObtenerAssetReference(MapaDeConjuntosDeMaterialesDePielFemeninos.Conjunto conjunto);
		}

		private class HeadDiffuseAdresable : BaseAddresableSingle
		{
			public HeadDiffuseAdresable(ConjuntosDeMaterialesDeFemalePiel owner)
				: base(owner)
			{
			}

			protected override AssetReference ObtenerAssetReference(MapaDeConjuntosDeMaterialesDePielFemeninos.Conjunto conjunto)
			{
				return conjunto.head.address;
			}
		}

		private class TorzoDiffuseAdresable : BaseAddresableSingle
		{
			public TorzoDiffuseAdresable(ConjuntosDeMaterialesDeFemalePiel owner)
				: base(owner)
			{
			}

			protected override AssetReference ObtenerAssetReference(MapaDeConjuntosDeMaterialesDePielFemeninos.Conjunto conjunto)
			{
				return conjunto.torzo.address;
			}
		}

		[CoolArrayItem]
		public List<MapaDeConjuntosDeMaterialesDePielFemeninos> mapas = new List<MapaDeConjuntosDeMaterialesDePielFemeninos>();

		[Header("Estos conjuntos se crean dinamicamente, no es necesario modificarlos")]
		[SerializeField]
		private List<MapaDeConjuntosDeMaterialesDePielFemeninos.Conjunto> m_conjuntos;

		private HeadDiffuseAdresable m_HeadDiffuseAdresable;

		private TorzoDiffuseAdresable m_TorzoDiffuseAdresable;

		public IAddressablesPorIndex headDiffuseAdresable => m_HeadDiffuseAdresable;

		public IAddressablesPorIndex torzoDiffuseAdresable => m_TorzoDiffuseAdresable;

		public IReadOnlyList<MapaDeConjuntosDeMaterialesDePielFemeninos.Conjunto> conjuntos => m_conjuntos;

		public int Count => m_conjuntos.Count;

		public void LoadHead(int conjuntoIndex, Animator anim, Texture headTexture, IList<int> fields, ICollection<string> ignorarMateriales = null)
		{
			if (!m_conjuntos.ContieneIndex(conjuntoIndex))
			{
				throw new InvalidOperationException();
			}
			m_conjuntos[conjuntoIndex].LoadHead(anim, headTexture, fields, ignorarMateriales);
		}

		public void LoadTorzo(int conjuntoIndex, Animator anim, Texture torzoTexture, IList<int> fields, ICollection<string> ignorarMateriales = null)
		{
			if (!m_conjuntos.ContieneIndex(conjuntoIndex))
			{
				throw new InvalidOperationException();
			}
			m_conjuntos[conjuntoIndex].LoadTorzo(anim, torzoTexture, fields, ignorarMateriales);
		}

		[Obsolete("", true)]
		public int ObtenerCurrentIndex(Animator anim)
		{
			throw new NotSupportedException();
		}

		protected override void InitData(bool esEditorTime)
		{
			m_HeadDiffuseAdresable = new HeadDiffuseAdresable(this);
			m_TorzoDiffuseAdresable = new TorzoDiffuseAdresable(this);
			if (mapas.Count == 0)
			{
				Debug.LogError("Ningun mapa de piel", this);
			}
			m_conjuntos = new List<MapaDeConjuntosDeMaterialesDePielFemeninos.Conjunto>();
			for (int i = 0; i < mapas.Count; i++)
			{
				MapaDeConjuntosDeMaterialesDePielFemeninos mapaDeConjuntosDeMaterialesDePielFemeninos = mapas[i];
				if ((UnityEngine.Object)(object)mapaDeConjuntosDeMaterialesDePielFemeninos == null)
				{
					Debug.LogError("mapa de piel en index: " + i + " es nullo.", this);
				}
				else
				{
					m_conjuntos.AddRange(mapaDeConjuntosDeMaterialesDePielFemeninos.conjuntos);
				}
			}
			m_conjuntos.Colisionar(collision);
			if (!esEditorTime)
			{
				_ = Application.isEditor;
			}
		}

		private void collision(MapaDeConjuntosDeMaterialesDePielFemeninos.Conjunto a, MapaDeConjuntosDeMaterialesDePielFemeninos.Conjunto b)
		{
			if (a.IgualA(b))
			{
				Debug.LogError("conjuntos repetidos: " + b.head.Address.SubObjectName + ", " + a.head.Address.SubObjectName, this);
			}
		}
	}
}
