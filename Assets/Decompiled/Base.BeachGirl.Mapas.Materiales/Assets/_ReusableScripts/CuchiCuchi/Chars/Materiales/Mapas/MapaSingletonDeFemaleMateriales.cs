using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas
{
	[CreateAssetMenu(fileName = "MapaSingletonDeFemaleMateriales", menuName = "Objetos/Materiales/Mapa Singleton De Female Materiales")]
	public class MapaSingletonDeFemaleMateriales : MapaSingletonDeValoresUnicos<MapaSingletonDeFemaleMateriales>
	{
		public string cuerpo;

		public string cabeza;

		public string pestañas;

		public string uñasManos;

		public string uñasPies;

		public string vag;

		public string ano;

		public string labios;

		public string pezones;

		public string cejaL;

		public string cejaR;

		public string ojo;

		public string cornea;

		public string iris;

		public string cueroCabelludo;

		public string cabello;

		public string dientesSuperior;

		public string dientesInferior;

		public string lengua;

		public string pubes;

		public string vagInternals;

		public string anusInternals;

		public Material ObtenerMaterial(Renderer renderer, string field)
		{
			string matName = ObtenerValorDeField(field);
			return renderer.sharedMaterials.FirstOrDefault((Material n) => n.name.StartsWith(matName, StringComparison.Ordinal));
		}

		protected override void LoadValores(List<string> names, List<string> fields)
		{
			names.Add(cuerpo);
			fields.Add("cuerpo");
			names.Add(cabeza);
			fields.Add("cabeza");
			names.Add(pestañas);
			fields.Add("pestañas");
			names.Add(uñasManos);
			fields.Add("uñasManos");
			names.Add(uñasPies);
			fields.Add("uñasPies");
			names.Add(vag);
			fields.Add("vag");
			names.Add(ano);
			fields.Add("ano");
			names.Add(labios);
			fields.Add("labios");
			names.Add(pezones);
			fields.Add("pezones");
			names.Add(cejaL);
			fields.Add("cejaL");
			names.Add(cejaR);
			fields.Add("cejaR");
			names.Add(ojo);
			fields.Add("ojo");
			names.Add(cornea);
			fields.Add("cornea");
			names.Add(iris);
			fields.Add("iris");
			names.Add(cueroCabelludo);
			fields.Add("cueroCabelludo");
			names.Add(cabello);
			fields.Add("cabello");
			names.Add(dientesSuperior);
			fields.Add("dientesSuperior");
			names.Add(dientesInferior);
			fields.Add("dientesInferior");
			names.Add(lengua);
			fields.Add("lengua");
			names.Add(pubes);
			fields.Add("pubes");
			names.Add(vagInternals);
			fields.Add("vagInternals");
			names.Add(anusInternals);
			fields.Add("anusInternals");
		}

		protected override void OnJuegoLanzadoValoresUnicos()
		{
		}
	}
}
