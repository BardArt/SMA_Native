using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Nose", "US")]
	public sealed class AlteracionesDeMeshDeNarizGeneral : HolderTrialDeAlteradores<AlteradorDeScalaDeBone, AlteradorDePosicionLocalDeBone, AlteradorDeShapeKey>
	{
		[Serializable]
		public class Cambios
		{
			public Vector3 narizMinScala = new Vector3(0.8f, 0.8f, 0.8f);

			public Vector3 narizMaxScala = new Vector3(1.1f, 1.1f, 1.1f);

			public Vector3 narizDesplazamientoNegativo = new Vector3(0.0013333333f, 0.0033333334f, 0.0033333334f);

			public Vector3 narizDesplazamientoPositivo = new Vector3(0.0013333333f, 0.0033333334f, 0.0033333334f);
		}

		public Cambios cambios = new Cambios();

		private Character m_character;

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
			AlteradorDeScalaDeBone item = EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.none, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nariz, (Side s) => MapaSingleton<MapaSingletonDeFemaleBones>.instance.TavoNarizSkinScaler, cambios.narizMinScala, cambios.narizMaxScala, ignorarScalaDeParent: false);
			resultado.Add(item);
			foreach (AlteradorDeScalaDeBone item2 in resultado)
			{
				item2.esSensible = true;
			}
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDePosicionLocalDeBone> resultado)
		{
			Transform boneTransform = m_character.GetComponentInChildren<Animator>().GetBoneTransform(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerNombreDeHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.TavoNarizSkinScaler), MapaSingleton<MapaSingletonDeFemaleBones>.instance.TavoNarizSkinScaler);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("narizbone", "narizbone null reference.");
			}
			AlteradorDePosicionLocalDeBone item = new AlteradorDePosicionLocalDeBone(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Nariz, this, boneTransform, cambios.narizDesplazamientoPositivo, cambios.narizDesplazamientoNegativo);
			resultado.Add(item);
			foreach (AlteradorDePosicionLocalDeBone item2 in resultado)
			{
				item2.esSensible = true;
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
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Chisel_Nose, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Chisel_Nose_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Chisel_Nose_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Nose_Pinch, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Pinch_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Nose_Pinch_p, applyOnEveryUpdate: false, array));
			foreach (AlteradorDeShapeKey item in resultado)
			{
				item.esSensible = true;
			}
		}
	}
}
