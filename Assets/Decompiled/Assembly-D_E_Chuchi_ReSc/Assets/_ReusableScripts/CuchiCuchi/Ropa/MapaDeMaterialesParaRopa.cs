using Assets._ReusableScripts.Materiales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	[CreateAssetMenu(fileName = "MapaDeMaterialesParaRopa", menuName = "Objetos/Ropa/MapaDeMaterialesParaRopa")]
	public class MapaDeMaterialesParaRopa : MapaDeMaterialesGenerica<MaterialParaRopaData>
	{
		public enum MaterialParaRopaPreSetId
		{
			None = 0,
			rallasColores = 1,
			transparenteFlores = 2,
			pana = 3,
			cottonBlanco = 4,
			drilBlanco = 5,
			leatherBlanco = 6,
			spandexBlanco = 7,
			nylonBlanco = 8,
			defaultBlanco = 9,
			customBlanco0 = 1000,
			customBlanco1 = 1001,
			customBlanco2 = 1002,
			customBlanco3 = 1003,
			customBlanco4 = 1004,
			customBlanco5 = 1005,
			customBlanco6 = 1006,
			customBlanco7 = 1007,
			customBlanco8 = 1008,
			customBlanco9 = 1009,
			customBlancoTransparencia0 = 10000,
			customBlancoTransparencia1 = 10001,
			customBlancoTransparencia2 = 10002,
			customBlancoTransparencia3 = 10003,
			customBlancoTransparencia4 = 10004,
			customBlancoCutOut0 = 10005,
			customBlancoCutOut1 = 10006,
			customBlancoCutOut2 = 10007,
			customBlancoCutOut3 = 10008,
			customBlancoCutOut4 = 10009,
			custom0 = 100000,
			custom1 = 100001,
			custom2 = 100002,
			custom3 = 100003,
			custom4 = 100004,
			custom5 = 100005,
			custom6 = 100006,
			custom7 = 100007,
			custom8 = 100008,
			custom9 = 100009,
			plasticBlanco = 100010
		}
	}
}
