using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Nose Tip", "US")]
	public sealed class AlteracionesDeMeshDeNarizPunta : HolderDualDeAlteradores<AlteradorDirectoDeShapeKey, AlteradorDeShapeKey>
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
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Flat, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Flat, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Tip_Flat, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Tip_Flat, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Tip_Round, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Tip_Round, applyOnEveryUpdate: false, array));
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
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Tip_Depth, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Tip_Depth_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Tip_Depth_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Tip_Height, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Tip_Height_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Tip_Height_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Tip_Slope, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Tip_Slope_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Tip_Slope_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Tip_Tone, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Tip_Tone_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Tip_Tone_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Tip_Width, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Tip_Width_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Tip_Width_p, applyOnEveryUpdate: false, array));
			foreach (AlteradorDeShapeKey item in resultado)
			{
				item.esSensible = true;
			}
		}
	}
}
