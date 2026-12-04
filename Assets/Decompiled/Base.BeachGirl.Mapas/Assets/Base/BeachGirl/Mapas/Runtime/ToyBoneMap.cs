using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using UnityEngine;

namespace Assets.Base.BeachGirl.Mapas.Runtime
{
	[CreateAssetMenu(fileName = "ToyBoneMap", menuName = "Mapa de bones de Toy")]
	public class ToyBoneMap : BoneMap, IPenisBoneMap
	{
		public string penisRoot;

		public string penisBase;

		public string penisTip;

		public GrupoDeBones penisTronco;

		public string handleRoot;

		string IPenisBoneMap.penisRoot => penisRoot;

		string IPenisBoneMap.penisBase => penisBase;

		string IPenisBoneMap.penisTip => penisTip;

		string IPenisBoneMap.GetNameOfIndex(int index)
		{
			return penisTronco[index].GetAsyncName();
		}
	}
}
