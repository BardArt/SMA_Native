using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Middle Nose Area", "US")]
	public sealed class AlteracionesDeMeshDeNarizMedio : HolderDualDeAlteradores<AlteradorDirectoDeShapeKey, AlteradorDeShapeKey>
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
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Aquiline_nose, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Aquiline_nose, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Dorsal_Hump, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Dorsal_Hump, applyOnEveryUpdate: false, array));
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
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Bridge_Skew, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Bridge_Skew_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Bridge_Skew_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Bridge_Slope, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Bridge_Slope_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Bridge_Slope_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Ridge, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Ridge_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Ridge_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Bump, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Bump_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Bump_p, applyOnEveryUpdate: false, array));
			foreach (AlteradorDeShapeKey item in resultado)
			{
				item.esSensible = true;
			}
		}
	}
}
