using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Adresables.Runtime;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales
{
	public class ConjuntosDeMaterialesDeMalePiel : Singleton<ConjuntosDeMaterialesDeMalePiel>
	{
		private abstract class BaseAddresableSingle : IAddressablesPorIndex
		{
			private readonly ConjuntosDeMaterialesDeMalePiel m_owner;

			public BaseAddresableSingle(ConjuntosDeMaterialesDeMalePiel owner)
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
				MapaDeConjuntosDeMaterialesDePielMasculinos.Conjunto conjunto = m_owner.m_conjuntos[index];
				return ObtenerAssetReference(conjunto);
			}

			protected abstract AssetReference ObtenerAssetReference(MapaDeConjuntosDeMaterialesDePielMasculinos.Conjunto conjunto);
		}

		private class TorzoDiffuseAdresable : BaseAddresableSingle
		{
			public TorzoDiffuseAdresable(ConjuntosDeMaterialesDeMalePiel owner)
				: base(owner)
			{
			}

			protected override AssetReference ObtenerAssetReference(MapaDeConjuntosDeMaterialesDePielMasculinos.Conjunto conjunto)
			{
				return conjunto.torzoBase.address;
			}
		}

		private class TorzoNormalAdresable : BaseAddresableSingle
		{
			public TorzoNormalAdresable(ConjuntosDeMaterialesDeMalePiel owner)
				: base(owner)
			{
			}

			protected override AssetReference ObtenerAssetReference(MapaDeConjuntosDeMaterialesDePielMasculinos.Conjunto conjunto)
			{
				return conjunto.torzoNormal.address;
			}
		}

		public List<MapaDeConjuntosDeMaterialesDePielMasculinos> mapas = new List<MapaDeConjuntosDeMaterialesDePielMasculinos>();

		[Header("Estos conjuntos se crean dinamicamente, no es necesario modificarlos")]
		[SerializeField]
		private List<MapaDeConjuntosDeMaterialesDePielMasculinos.Conjunto> m_conjuntos;

		private TorzoDiffuseAdresable m_TorzoDiffuseAdresable;

		private TorzoNormalAdresable m_TorzoNormalAdresable;

		public IAddressablesPorIndex torzoDiffuseAdresable => m_TorzoDiffuseAdresable;

		public IAddressablesPorIndex torzoNormalAdresable => m_TorzoNormalAdresable;

		public IReadOnlyList<MapaDeConjuntosDeMaterialesDePielMasculinos.Conjunto> conjuntos => m_conjuntos;

		public int Count => m_conjuntos.Count;

		public void LoadHead(int conjuntoIndex, Animator anim, Texture headTexture, IList<int> fields, ICollection<string> ignorarMateriales = null)
		{
			throw new NotSupportedException();
		}

		public void LoadTorzo(int conjuntoIndex, Animator anim, Texture torzoTexture, int field, ICollection<string> ignorarMateriales = null)
		{
			if (!m_conjuntos.ContieneIndex(conjuntoIndex))
			{
				throw new InvalidOperationException();
			}
			m_conjuntos[conjuntoIndex].LoadTorzo(anim, torzoTexture, field, ignorarMateriales);
		}

		protected override void InitData(bool esEditorTime)
		{
			m_TorzoDiffuseAdresable = new TorzoDiffuseAdresable(this);
			m_TorzoNormalAdresable = new TorzoNormalAdresable(this);
			if (mapas.Count == 0)
			{
				Debug.LogError("Ningun mapa de piel", this);
			}
			m_conjuntos = new List<MapaDeConjuntosDeMaterialesDePielMasculinos.Conjunto>();
			for (int i = 0; i < mapas.Count; i++)
			{
				MapaDeConjuntosDeMaterialesDePielMasculinos mapaDeConjuntosDeMaterialesDePielMasculinos = mapas[i];
				if ((UnityEngine.Object)(object)mapaDeConjuntosDeMaterialesDePielMasculinos == null)
				{
					Debug.LogError("mapa de piel en index: " + i + " es nullo.", this);
				}
				else
				{
					m_conjuntos.AddRange(mapaDeConjuntosDeMaterialesDePielMasculinos.conjuntos);
				}
			}
			m_conjuntos.Colisionar(collision);
		}

		private void collision(MapaDeConjuntosDeMaterialesDePielMasculinos.Conjunto a, MapaDeConjuntosDeMaterialesDePielMasculinos.Conjunto b)
		{
			if (a.IgualA(b))
			{
				Debug.LogError("conjuntos repetidos: " + b.torzoBase.Address.SubObjectName + ", " + a.torzoBase.Address.SubObjectName, this);
			}
		}
	}
}
