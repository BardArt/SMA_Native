using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Mapas
{
	[CreateAssetMenu(fileName = "MapaSingletonDeMainSkins", menuName = "Objetos/Characters/Mapa Singleton De Female Main Skins")]
	public class MapaSingletonDeMainSkins : MapaSingletonDeValoresUnicos<MapaSingletonDeMainSkins>
	{
		public string head;

		public string body;

		public string cejas;

		[NonSerialized]
		[Obsolete("", true)]
		public string cejaL;

		[NonSerialized]
		[Obsolete("", true)]
		public string cejaR;

		public string ojos;

		public string cueroCabelludo;

		public string dientes;

		public string lengua;

		public string xRayPelvis;

		public string xRayBoca;

		public string pubes;

		public string vagInternals;

		public string anusInternals;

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
			names.Add(cejas);
			fields.Add("cejas");
			names.Add(ojos);
			fields.Add("ojos");
			names.Add(cueroCabelludo);
			fields.Add("cueroCabelludo");
			names.Add(dientes);
			fields.Add("dientes");
			names.Add(lengua);
			fields.Add("lengua");
			names.Add(xRayPelvis);
			fields.Add("xRayPelvis");
			names.Add(xRayBoca);
			fields.Add("xRayBoca");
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
