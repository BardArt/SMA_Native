using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Jaw", "US")]
	public sealed class AlteracionesDeMeshDeJawGeneral : HolderDualDeAlteradores<AlteradorDirectoDeShapeKey, AlteradorDeShapeKey>
	{
		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override void InstanciarAlteradores(List<AlteradorDirectoDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Jaw_Define, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Jaw_Define, applyOnEveryUpdate: false, array));
			foreach (AlteradorDirectoDeShapeKey item in resultado)
			{
				item.esSensible = true;
			}
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Jaw_Angle, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Jaw_Angle_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Jaw_Angle_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Jaw_Corner_Width, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Jaw_Corner_Width_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Jaw_Corner_Width_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Jaw_Curve, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Jaw_Curve_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Jaw_Curve_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Jaw_Line_Depth, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Jaw_Line_Depth_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Jaw_Line_Depth_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Jaw_Size, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Jaw_Size_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Jaw_Size_p, applyOnEveryUpdate: false, array));
			foreach (AlteradorDeShapeKey item in resultado)
			{
				item.esSensible = true;
			}
		}
	}
}
