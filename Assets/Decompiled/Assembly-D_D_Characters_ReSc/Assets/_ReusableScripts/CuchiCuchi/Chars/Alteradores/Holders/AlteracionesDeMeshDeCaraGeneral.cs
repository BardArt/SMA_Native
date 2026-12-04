using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Face", "US")]
	public sealed class AlteracionesDeMeshDeCaraGeneral : HolderTrialDeAlteradores<AlteradorDeScalaDeBone, AlteradorDirectoDeShapeKey, AlteradorDeShapeKey>
	{
		[Serializable]
		public class Cambios
		{
			public Vector3 facialMinScala = new Vector3(0.99f, 0.99f, 0.99f);

			public Vector3 facialMaxScala = new Vector3(1.01f, 1.01f, 1.01f);
		}

		public Cambios cambios = new Cambios();

		protected Character m_character;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override GlobalUpdater.UpdateType? updateTypeC => null;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorDeScalaDeBone> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			AlteradorDeScalaDeBone alteradorDeScalaDeBone = EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.none, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Facial, (Side s) => MapaSingleton<MapaSingletonDeFemaleBones>.instance.FacialBone, cambios.facialMinScala, cambios.facialMaxScala, ignorarScalaDeParent: false);
			alteradorDeScalaDeBone.esSensible = true;
			resultado.Add(alteradorDeScalaDeBone);
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDirectoDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Old, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Old, applyOnEveryUpdate: false, 50f, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Young, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Young, applyOnEveryUpdate: false, array));
			foreach (AlteradorDirectoDeShapeKey item in resultado)
			{
				item.esSensible = true;
			}
		}

		protected override void InstanciarAlteradoresC(List<AlteradorDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Heart, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Heart_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Heart_p, applyOnEveryUpdate: false, 100f, 40f, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Narrow, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Narrow_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Narrow_p, applyOnEveryUpdate: false, 50f, 50f, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Round, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Round_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Round_p, applyOnEveryUpdate: false, 100f, 50f, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Square, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Square_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Square_p, applyOnEveryUpdate: false, array));
			resultado.Add(new AlteradorDeShapeKey(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_FrenteAncho, this, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Fente_Ancho_pn, 80f, array));
			resultado.Add(new AlteradorDeShapeKey(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_FrenteAdelante, this, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Fente_Adelante_pn, 100f, array));
			foreach (AlteradorDeShapeKey item in resultado)
			{
				item.esSensible = true;
			}
		}
	}
}
