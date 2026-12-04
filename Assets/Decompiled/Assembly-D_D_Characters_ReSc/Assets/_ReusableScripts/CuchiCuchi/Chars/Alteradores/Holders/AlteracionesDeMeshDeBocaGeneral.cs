using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Mouth", "US")]
	public sealed class AlteracionesDeMeshDeBocaGeneral : HolderDeAlteradores<AlteradorDeShapeKey>
	{
		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override void InstanciarAlteradores(List<AlteradorDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Mouth_Angle, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Mouth_Angle_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Mouth_Angle_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Mouth_Corner_Of_The_Mouth, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Mouth_Corner_Of_The_Mouth_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Mouth_Corner_Of_The_Mouth_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Mouth_Curves, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Mouth_Curves_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Mouth_Curves_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Mouth_Width, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Mouth_Width_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Mouth_Width_p, applyOnEveryUpdate: false, array));
			foreach (AlteradorDeShapeKey item in resultado)
			{
				item.esSensible = true;
			}
		}
	}
}
