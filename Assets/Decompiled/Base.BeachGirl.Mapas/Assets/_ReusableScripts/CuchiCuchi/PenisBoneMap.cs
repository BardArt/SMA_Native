using Assets.Base.BeachGirl.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[CreateAssetMenu(fileName = "PenisBoneMap", menuName = "Mapa de bones de penis")]
	public class PenisBoneMap : BoneMap, IPenisBoneMap
	{
		public string penisRoot;

		public string penisBase;

		public string penisTip;

		public GrupoDeBones penisTronco;

		string IPenisBoneMap.penisRoot => penisRoot;

		string IPenisBoneMap.penisBase => penisBase;

		string IPenisBoneMap.penisTip => penisTip;

		string IPenisBoneMap.GetNameOfIndex(int index)
		{
			return penisTronco[index].GetAsyncName();
		}
	}
}
