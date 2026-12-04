using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas
{
	[CreateAssetMenu(fileName = "MapaSingletonDeMaleMateriales", menuName = "Objetos/Materiales/Mapa Singleton De Male Materiales")]
	public class MapaSingletonDeMaleMateriales : MapaSingletonDeValoresUnicos<MapaSingletonDeMaleMateriales>
	{
		public string cuerpo;

		public string cabeza;

		public string pestañas;

		public string uñasManos;

		public string uñasPies;

		public string ojo;

		public string cornea;

		public string dientesSuperior;

		public string dientesInferior;

		public string lengua;

		public string pene;

		public string peneInner;

		public string peneHead;

		public string peneXRay;

		public string fingerXRay;

		public string peneXRayInter;

		public string fingerXRayInter;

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
			names.Add(ojo);
			fields.Add("ojo");
			names.Add(cornea);
			fields.Add("cornea");
			names.Add(dientesSuperior);
			fields.Add("dientesSuperior");
			names.Add(dientesInferior);
			fields.Add("dientesInferior");
			names.Add(lengua);
			fields.Add("lengua");
			names.Add(pene);
			fields.Add("pene");
			names.Add(peneInner);
			fields.Add("peneInner");
			names.Add(peneHead);
			fields.Add("peneHead");
			names.Add(peneXRay);
			fields.Add("peneXRay");
			names.Add(fingerXRay);
			fields.Add("fingerXRay");
			names.Add(peneXRayInter);
			fields.Add("peneXRayInter");
			names.Add(fingerXRayInter);
			fields.Add("fingerXRayInter");
		}

		protected override void OnJuegoLanzadoValoresUnicos()
		{
		}
	}
}
