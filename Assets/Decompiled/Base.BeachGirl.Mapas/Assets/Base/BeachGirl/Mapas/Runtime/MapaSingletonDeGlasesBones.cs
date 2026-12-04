using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.Base.BeachGirl.Mapas.Runtime
{
	[CreateAssetMenu(fileName = "MapaSingletonDeGlasesBones", menuName = "Objetos/Bones/MapaSingletonDeGlasesBones")]
	public class MapaSingletonDeGlasesBones : MapaSingletonDeValoresUnicos<MapaSingletonDeGlasesBones>, IMapaDeHuesos
	{
		public string head = "Head";

		public string frente = "Frente";

		public string ear_L = "Ear.L";

		public string ear_R = "Ear.R";

		public string temporal_L = "Temporal.L";

		public string temporal_R = "Temporal.R";

		public string nose_L = "Nose.L";

		public string nose_R = "Nose.R";

		public string back_def_L = "DEF_Back.L";

		public string back_def_R = "DEF_Back.R";

		public string temporal_def_L = "DEF_Temporal.L";

		public string temporal_def_R = "DEF_Temporal.R";

		public string front_def_Center = "DEF_Front.Center";

		public string front_def_L = "DEF_Front.R";

		public string front_def_R = "DEF_Front.L";

		public string eye_def_L = "DEF_Eye.L";

		public string eye_def_R = "DEF_Eye.R";

		public string nose_def_L = "DEF_Nose.L";

		public string nose_def_R = "DEF_Nose.R";

		public bool ContieneHueso(string fieldONombre, Animator anim)
		{
			return ObtenerHueso(fieldONombre, anim) != null;
		}

		public Transform ObtenerHueso(string fieldONombre, Animator anim)
		{
			if (anim == null)
			{
				return null;
			}
			return anim.GetBoneTransform(ObtenerValorDeField(fieldONombre), fieldONombre);
		}

		protected override void LoadValores(List<string> valores, List<string> fields)
		{
			valores.Add(head);
			fields.Add("head");
			valores.Add(frente);
			fields.Add("frente");
			valores.Add(ear_L);
			fields.Add("ear_L");
			valores.Add(ear_R);
			fields.Add("ear_R");
			valores.Add(nose_L);
			fields.Add("nose_L");
			valores.Add(nose_R);
			fields.Add("nose_R");
			valores.Add(back_def_L);
			fields.Add("back_def_L");
			valores.Add(back_def_R);
			fields.Add("back_def_R");
			valores.Add(front_def_Center);
			fields.Add("front_def_Center");
			valores.Add(front_def_L);
			fields.Add("front_def_L");
			valores.Add(front_def_R);
			fields.Add("front_def_R");
			valores.Add(eye_def_L);
			fields.Add("eye_def_L");
			valores.Add(eye_def_R);
			fields.Add("eye_def_R");
			valores.Add(nose_def_L);
			fields.Add("nose_def_L");
			valores.Add(nose_def_R);
			fields.Add("nose_def_R");
		}

		protected override void OnJuegoLanzadoValoresUnicos()
		{
		}
	}
}
