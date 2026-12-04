using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Mapas
{
	[CreateAssetMenu(fileName = "MapaDeMaterialesDeMaleQueSonPiel", menuName = "Objetos/Characters/Mapa De Materiales De Male Que Son Piel")]
	public class MapaDeMaterialesDeMaleQueSonPiel : MapaSingleton<MapaDeMaterialesDeMaleQueSonPiel>
	{
		[Serializable]
		public class Par : IPielPar
		{
			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeMaleMainSkins), "fieldsEditor")]
			private string m_skin;

			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeMaleMateriales), "fieldsEditor")]
			private string m_material;

			public string rendererName => MapaSingleton<MapaSingletonDeMaleMainSkins>.instance.ObtenerValorDeField(m_skin);

			public string materialName => MapaSingleton<MapaSingletonDeMaleMateriales>.instance.ObtenerValorDeField(m_material);

			public bool isValid
			{
				get
				{
					if (!string.IsNullOrEmpty(m_skin))
					{
						return !string.IsNullOrEmpty(m_material);
					}
					return false;
				}
			}
		}

		[NonSerialized]
		private List<Par> m_items = new List<Par>();

		[NonSerialized]
		private List<Par> m_itemsPartial = new List<Par>();

		[NonSerialized]
		private List<Par> m_itemsUnlit = new List<Par>();

		[NonSerialized]
		private List<Par> m_itemsInternal = new List<Par>();

		public Par head = new Par();

		public Par body = new Par();

		public Par penis = new Par();

		public Par penisInner = new Par();

		public Par penisHead = new Par();

		public Par penisXRay = new Par();

		public Par fingerXRay = new Par();

		public Par penisXRayInternals = new Par();

		public Par fingerXRayInternals = new Par();

		public List<Par> materialesDeSkins => m_items;

		public List<Par> materialesDeSkinsPartial => m_itemsPartial;

		public List<Par> materialesDeSkinsUnlit => m_itemsUnlit;

		public List<Par> materialesDeSkinsInternal => m_itemsInternal;

		protected override void OnJuegoLanzado()
		{
			m_items.Clear();
			m_itemsPartial.Clear();
			m_itemsUnlit.Clear();
			LoadLista(m_items);
			LoadListaPartial(m_itemsPartial);
			LoadListaUnlit(m_itemsUnlit);
			LoadListaInternal(m_itemsInternal);
		}

		protected void LoadLista(List<Par> lista)
		{
			AddPar(lista, head);
			AddPar(lista, body);
			AddPar(lista, penis);
		}

		protected void LoadListaPartial(List<Par> lista)
		{
			AddPar(lista, penisInner);
			AddPar(lista, penisHead);
		}

		protected void LoadListaUnlit(List<Par> lista)
		{
			AddPar(lista, penisXRay);
			AddPar(lista, fingerXRay);
		}

		protected void LoadListaInternal(List<Par> lista)
		{
			AddPar(lista, penisXRayInternals);
			AddPar(lista, fingerXRayInternals);
		}

		private static void AddPar(List<Par> lista, Par par)
		{
			if (par != null && par.isValid)
			{
				lista.Add(par);
			}
		}
	}
}
