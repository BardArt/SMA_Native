using System;
using System.Collections.Generic;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.Globales;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets.Base.BeachGirl.Mapas.Materiales.Runtime
{
	[CreateAssetMenu(fileName = "MapaDeConjuntosDeMaterialesDePielMasculinos", menuName = "Objetos/Characters/Mapa De Conjuntos De Materiales De Piel Masculinos")]
	public class MapaDeConjuntosDeMaterialesDePielMasculinos : MapaConLazyLoadLista<MapaDeConjuntosDeMaterialesDePielMasculinos.Conjunto>
	{
		[Serializable]
		public class PosiblesConjunto
		{
			[Range(0f, 1f)]
			public float muscleWeigth;

			[Range(0f, 1f)]
			public float skinnyWeigth;

			[Range(0f, 1f)]
			public float oldWeigth;

			public TexturasDePieza texDeTorzo = new TexturasDePieza();

			public bool isValid => texDeTorzo.isValid;
		}

		[Serializable]
		public class Conjunto
		{
			[Range(0f, 1f)]
			public float muscleWeigth;

			[Range(0f, 1f)]
			public float skinnyWeigth;

			[Range(0f, 1f)]
			public float oldWeigth;

			public Pieza torzoBase;

			public Pieza torzoNormal;

			private static int[] m_temp = new int[1];

			public void LoadHead(Animator anim, Texture headTexture, IList<int> fields, ICollection<string> ignorarMateriales)
			{
				throw new NotSupportedException();
			}

			public void LoadTorzo(Animator anim, Texture torzoTexture, int field, ICollection<string> ignorarMateriales)
			{
				m_temp[0] = field;
				torzoBase.Load(anim, torzoTexture, m_temp, ignorarMateriales);
			}

			public bool IgualA(Conjunto other)
			{
				if (this == other)
				{
					return true;
				}
				bool flag = other.torzoBase.Address == torzoBase.Address;
				return other.torzoNormal.Address == torzoNormal.Address && flag;
			}
		}

		[Serializable]
		public class Pieza : PiezaDeTexturaBase
		{
			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeMaleMateriales), "fieldsEditor")]
			private List<string> m_materials = new List<string>();

			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeMaleMainSkins), "fieldsEditor")]
			private string m_skin;

			public AssetReference address;

			public override string rendererName => m_skin;

			public override List<string> materialsNames => m_materials;

			public override AssetReference Address => address;

			private Pieza(AssetReference Address)
			{
				if (Address == null)
				{
					throw new ArgumentNullException("address", "address null reference.");
				}
				address = Address;
			}

			public Pieza(TexturasDePieza owner, AssetReference Address)
				: this(Address)
			{
				if (owner == null)
				{
					throw new ArgumentNullException("owner", "owner null reference.");
				}
				m_skin = owner.rendererName;
				m_materials = owner.materialsNames;
			}
		}

		[Serializable]
		public class TexturasDePieza
		{
			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeMaleMainSkins), "fieldsEditor")]
			private string m_skin;

			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeMaleMateriales), "fieldsEditor")]
			private List<string> m_materials = new List<string>();

			public AssetReference baseMap = new AssetReference();

			public AssetReference normalMap = new AssetReference();

			public string rendererName => m_skin;

			public List<string> materialsNames => m_materials;

			public bool isValid
			{
				get
				{
					if (!string.IsNullOrEmpty(m_skin) && m_materials.Count > 0 && baseMap != null)
					{
						return normalMap != null;
					}
					return false;
				}
			}
		}

		public List<PosiblesConjunto> posiblesConjunto = new List<PosiblesConjunto>();

		public List<Conjunto> conjuntos => base.items;

		protected override void LoadLista(List<Conjunto> lista)
		{
			if (!SingletonV2<MapasSingletones>.IsInScene)
			{
				SingletonV2<MapasSingletones>.TryIniciar();
			}
			_ = Application.isEditor;
			new HashSet<AssetReference>();
			foreach (PosiblesConjunto item in posiblesConjunto)
			{
				if (!item.isValid)
				{
					Debug.LogError("Pieza individual de piel no es valida");
					continue;
				}
				Conjunto conjunto = new Conjunto();
				conjunto.muscleWeigth = item.muscleWeigth;
				conjunto.skinnyWeigth = item.skinnyWeigth;
				conjunto.oldWeigth = item.oldWeigth;
				Pieza torzoBase = new Pieza(item.texDeTorzo, item.texDeTorzo.baseMap);
				conjunto.torzoBase = torzoBase;
				Pieza torzoNormal = new Pieza(item.texDeTorzo, item.texDeTorzo.normalMap);
				conjunto.torzoNormal = torzoNormal;
				lista.Add(conjunto);
			}
		}
	}
}
