using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public class RopaConfigParaCharacter : CustomUpdatedMonobehaviourBase, ICharacterSkinMeshConfig
	{
		[Tooltip("No es requerido si se esta usando hdrp")]
		public bool arreglaNormales;

		public bool recalculaNormales;

		public bool copiaShapeKeys;

		bool ICharacterSkinMeshConfig.arreglaNormalesMagnitud => arreglaNormales;

		bool ICharacterSkinMeshConfig.copiaShapeKeys => copiaShapeKeys;

		bool ICharacterSkinMeshConfig.recalculaNormales => recalculaNormales;
	}
}
