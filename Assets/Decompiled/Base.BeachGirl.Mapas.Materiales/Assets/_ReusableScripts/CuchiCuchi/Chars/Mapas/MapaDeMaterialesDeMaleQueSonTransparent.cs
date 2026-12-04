using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Mapas
{
	[CreateAssetMenu(fileName = "MapaDeMaterialesDeMaleQueSonTransparent", menuName = "Objetos/Characters/Mapa De Materiales De Male Que Son Transparent")]
	public class MapaDeMaterialesDeMaleQueSonTransparent : MapaSingleton<MapaDeMaterialesDeMaleQueSonTransparent>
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

		public Par cuerpo = new Par();

		public Par cabeza = new Par();

		public Par pestañas = new Par();

		public Par uñasManos = new Par();

		public Par uñasPies = new Par();

		public Par ojo = new Par();

		public Par dientesSuperior = new Par();

		public Par dientesInferior = new Par();

		public Par lengua = new Par();

		public Par pene = new Par();

		public Par peneInner = new Par();

		public Par peneHead = new Par();

		public List<Par> materialesDeSkins => m_items;

		protected override void OnJuegoLanzado()
		{
			m_items.Clear();
			LoadLista(m_items);
		}

		protected void LoadLista(List<Par> lista)
		{
			AddPar(lista, cuerpo);
			AddPar(lista, cabeza);
			AddPar(lista, pestañas);
			AddPar(lista, uñasManos);
			AddPar(lista, uñasPies);
			AddPar(lista, ojo);
			AddPar(lista, dientesSuperior);
			AddPar(lista, dientesInferior);
			AddPar(lista, lengua);
			AddPar(lista, pene);
			AddPar(lista, peneInner);
			AddPar(lista, peneHead);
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
