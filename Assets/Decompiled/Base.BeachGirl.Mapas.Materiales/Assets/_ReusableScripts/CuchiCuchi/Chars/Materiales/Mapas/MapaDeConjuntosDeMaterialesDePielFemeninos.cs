using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas
{
	[CreateAssetMenu(fileName = "MapaDeConjuntosDeMaterialesDePielFemeninos", menuName = "Objetos/Characters/Mapa De Conjuntos De Materiales De Piel Femeninos")]
	public class MapaDeConjuntosDeMaterialesDePielFemeninos : MapaConLazyLoadLista<MapaDeConjuntosDeMaterialesDePielFemeninos.Conjunto>
	{
		[Serializable]
		public class PosiblesConjunto
		{
			[Range(0f, 1f)]
			public float tanWeigth;

			[Range(0f, 1f)]
			public float varWeigth;

			[Range(0f, 1f)]
			public float qualityWeigth;

			[Header("Por ahora main es SIEMPRE textura de cabeza")]
			public PiezaDeTexturaGenericaFemenina main = new PiezaDeTexturaGenericaFemenina();

			[Header("Por ahora axiliares son SIEMPRE textura de torzo")]
			public List<TexturasDePieza> auxiliaresIndividuales = new List<TexturasDePieza>();

			public bool isValid => main.isValid;
		}

		[Serializable]
		public class PiezasAuxiliares
		{
			[CoolArrayItem]
			public List<PiezaDeTexturaGenericaFemenina> piezas = new List<PiezaDeTexturaGenericaFemenina>();
		}

		[Serializable]
		public class TexturasDePieza
		{
			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeFemaleMateriales), "fieldsEditor")]
			private List<string> m_materials = new List<string>();

			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeMainSkins), "fieldsEditor")]
			private string m_skin;

			[Obsolete("", true)]
			public string fieldName;

			public List<AssetReference> adresses = new List<AssetReference>();

			public string rendererName => m_skin;

			public List<string> materialsNames => m_materials;

			public bool isValid
			{
				get
				{
					if (!string.IsNullOrEmpty(m_skin) && m_materials.Count > 0)
					{
						return adresses.Count > 0;
					}
					return false;
				}
			}
		}

		[Serializable]
		public class Pieza : PiezaDeTexturaBase
		{
			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeFemaleMateriales), "fieldsEditor")]
			private List<string> m_materials = new List<string>();

			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeMainSkins), "fieldsEditor")]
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

			public Pieza(PiezaDeTexturaBase other)
				: this(other?.Address)
			{
				if (other == null)
				{
					throw new ArgumentNullException("other", "other null reference.");
				}
				m_skin = other.rendererName;
				m_materials = other.materialsNames;
			}
		}

		[Serializable]
		public class Conjunto
		{
			[Range(0f, 1f)]
			public float tanWeigth;

			[Range(0f, 1f)]
			public float varWeigth;

			[Range(0f, 1f)]
			public float qualityWeigth;

			public Pieza head;

			public Pieza torzo;

			[Obsolete("", true)]
			public List<Pieza> piezas = new List<Pieza>();

			[Obsolete("", true)]
			public bool Usando(Animator anim)
			{
				throw new NotSupportedException();
			}

			public void LoadHead(Animator anim, Texture headTexture, IList<int> fields, ICollection<string> ignorarMateriales)
			{
				head.Load(anim, headTexture, fields, ignorarMateriales);
			}

			public void LoadTorzo(Animator anim, Texture torzoTexture, IList<int> fields, ICollection<string> ignorarMateriales)
			{
				torzo.Load(anim, torzoTexture, fields, ignorarMateriales);
			}

			public bool IgualA(Conjunto other)
			{
				if (this == other)
				{
					return true;
				}
				bool flag = other.head.Address == head.Address;
				return other.torzo.Address == torzo.Address && flag;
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
			HashSet<AssetReference> hashSet = new HashSet<AssetReference>();
			foreach (PosiblesConjunto item in posiblesConjunto)
			{
				if (!item.isValid)
				{
					continue;
				}
				if (item.auxiliaresIndividuales.Count == 0)
				{
					Conjunto conjunto = new Conjunto();
					conjunto.tanWeigth = item.tanWeigth;
					conjunto.varWeigth = item.varWeigth;
					conjunto.qualityWeigth = item.qualityWeigth;
					Pieza head = new Pieza(item.main);
					if (!hashSet.Add(item.main.Address))
					{
						Debug.LogError("textura main repetida: " + item.main.Address.SubObjectName, (UnityEngine.Object)(object)this);
					}
					conjunto.head = head;
					lista.Add(conjunto);
					Debug.LogWarning("Existe un conjunto sin textura para torzo", (UnityEngine.Object)(object)this);
					continue;
				}
				foreach (TexturasDePieza auxiliaresIndividuale in item.auxiliaresIndividuales)
				{
					if (!auxiliaresIndividuale.isValid)
					{
						Debug.LogError("Pieza individual de piel femenina no es valida");
						continue;
					}
					foreach (AssetReference adress in auxiliaresIndividuale.adresses)
					{
						Conjunto conjunto2 = new Conjunto();
						conjunto2.tanWeigth = item.tanWeigth;
						conjunto2.varWeigth = item.varWeigth;
						conjunto2.qualityWeigth = item.qualityWeigth;
						Pieza head2 = new Pieza(item.main);
						conjunto2.head = head2;
						Pieza torzo = new Pieza(auxiliaresIndividuale, adress);
						conjunto2.torzo = torzo;
						lista.Add(conjunto2);
					}
				}
			}
		}
	}
}
