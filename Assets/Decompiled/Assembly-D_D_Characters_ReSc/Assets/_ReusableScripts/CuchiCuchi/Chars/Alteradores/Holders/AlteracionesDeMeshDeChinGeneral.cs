using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Chin", "US")]
	public sealed class AlteracionesDeMeshDeChinGeneral : HolderDualDeAlteradores<AlteradorDirectoDeShapeKey, AlteradorDeShapeKey>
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
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Chin_Cleft, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Chin_Cleft, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Sharp_Chin, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Sharp_Chin, applyOnEveryUpdate: false, array));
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
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Chin_Crease, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Chin_Crease_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Chin_Crease_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Chin_Depth, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Chin_Depth_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Chin_Depth_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Chin_Length, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Chin_Length_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Chin_Length_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Chin_Recede, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Chin_Recede_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Chin_Recede_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Chin_Square, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Chin_Square_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Chin_Square_p, applyOnEveryUpdate: false, array));
			AlteradorDeShapeKey item = new AlteradorDeShapeKey(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Chin__Width, this, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Chin__Width, 100f, array);
			resultado.Add(item);
			foreach (AlteradorDeShapeKey item2 in resultado)
			{
				item2.esSensible = true;
			}
		}
	}
}
