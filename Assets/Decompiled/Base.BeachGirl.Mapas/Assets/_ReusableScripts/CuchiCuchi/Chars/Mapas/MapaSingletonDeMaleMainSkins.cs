using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Mapas
{
	[CreateAssetMenu(fileName = "MapaSingletonDeMaleMainSkins", menuName = "Objetos/Characters/Mapa Singleton De Male Main Skins")]
	public class MapaSingletonDeMaleMainSkins : MapaSingletonDeValoresUnicos<MapaSingletonDeMaleMainSkins>
	{
		public string head;

		public string body;

		public string ojos;

		public string dientes;

		public string lengua;

		public string penis;

		public string penisxRay;

		public string fingerxRay;

		public string penisxRayInter;

		public string fingerxRayInter;

		public Renderer ObtenerRenderer(Animator anim, string field)
		{
			string aName = ObtenerValorDeField(field);
			return anim.transform.FindDeepChild(aName)?.GetComponent<Renderer>();
		}

		protected override void LoadValores(List<string> names, List<string> fields)
		{
			names.Add(head);
			fields.Add("head");
			names.Add(body);
			fields.Add("body");
			names.Add(ojos);
			fields.Add("ojos");
			names.Add(dientes);
			fields.Add("dientes");
			names.Add(lengua);
			fields.Add("lengua");
			names.Add(penis);
			fields.Add("penis");
			names.Add(penisxRay);
			fields.Add("penisxRay");
			names.Add(fingerxRay);
			fields.Add("fingerxRay");
			names.Add(penisxRayInter);
			fields.Add("penisxRayInter");
			names.Add(fingerxRayInter);
			fields.Add("fingerxRayInter");
		}

		protected override void OnJuegoLanzadoValoresUnicos()
		{
		}
	}
}
