using Assets._ReusableScripts.CuchiCuchi.Characters;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[System.Serializable]
	public struct CapturaPorCamara
	{
		public CamaraFotograficaDeCharacter camara;

		public HitSkinBasica skin;

		public RaycastHit hit;

		public ParteDelCuerpoHumano capturada;

		public Side side;
	}
}
