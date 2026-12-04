using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets
{
	[CreateAssetMenu(fileName = "SingletonDeMapaDeFemaleBonesEnRuntime", menuName = "Objetos/Bones/SingletonDeMapaDeFemaleBonesEnRuntime")]
	public class MapaSingletonDeFemaleBonesEnRuntime : MapaSingletonDeValoresUnicos<MapaSingletonDeFemaleBonesEnRuntime>, IMapaDeHuesos
	{
		public string thighKinematicTwist01_L = "ThighKinematicTwist01.L";

		public string thighKinematicTwist01_R = "ThighKinematicTwist01.R";

		public string thighKinematicTwist02_L = "ThighKinematicTwist02.L";

		public string thighKinematicTwist02_R = "ThighKinematicTwist02.R";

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

		protected override void OnJuegoLanzadoValoresUnicos()
		{
		}

		protected override void LoadValores(List<string> valores, List<string> fields)
		{
			valores.Add(thighKinematicTwist01_L);
			fields.Add("thighKinematicTwist01_L");
			valores.Add(thighKinematicTwist01_R);
			fields.Add("thighKinematicTwist01_R");
			valores.Add(thighKinematicTwist02_L);
			fields.Add("thighKinematicTwist02_L");
			valores.Add(thighKinematicTwist02_R);
			fields.Add("thighKinematicTwist02_R");
		}
	}
}
