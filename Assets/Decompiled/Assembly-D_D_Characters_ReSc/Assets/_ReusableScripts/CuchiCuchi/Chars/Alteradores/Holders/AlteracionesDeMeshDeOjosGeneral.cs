using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Materiales;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Eyes", "US")]
	public sealed class AlteracionesDeMeshDeOjosGeneral : HolderPentaDeAlteradores<AlteradorDePosicionLocalDeBoneDual, AlteradorDeScalaDeBoneDual, AlteradorDeMatFloatConRango, AlteradorDirectoDeShapeKey, AlteradorDeShapeKey>
	{
		[Serializable]
		public class Cambios
		{
			public Vector3 ojosDesplazamientoNegativo = new Vector3(0.0025f, 0.0025f, 0.0025f);

			public Vector3 ojosDesplazamientoPositivo = new Vector3(0.0025f, 0.0025f, 0.0025f);

			public Vector3 ojosScalaNegativo = new Vector3(0.9f, 0.9f, 0.9f);

			public Vector3 ojosScalaPositivo = new Vector3(1.15f, 1.15f, 1.15f);
		}

		public Cambios cambios = new Cambios();

		private bool m_tieneEyeAdvance;

		private Transform m_eyeL;

		private Transform m_eyeR;

		private Renderer m_eyeLRenderer;

		private Renderer m_eyeRRenderer;

		private Animator m_anim;

		private Character m_character;

		protected override GlobalUpdater.UpdateType? updateTypeE => null;

		protected override GlobalUpdater.UpdateType? updateTypeD => null;

		protected override GlobalUpdater.UpdateType? updateTypeC => GlobalUpdater.UpdateType.lateUpdate1;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_anim = this.GetComponentEnCharacter<Animator>();
			if (m_anim == null)
			{
				throw new ArgumentNullException("m_anim", "m_anim null reference.");
			}
			m_eyeL = m_anim.GetBoneTransform(HumanBodyBones.LeftEye);
			m_eyeR = m_anim.GetBoneTransform(HumanBodyBones.RightEye);
			if (m_eyeL == null || m_eyeR == null)
			{
				m_tieneEyeAdvance = false;
				return;
			}
			m_eyeLRenderer = m_eyeL.GetComponentInChildren<Renderer>();
			m_eyeRRenderer = m_eyeR.GetComponentInChildren<Renderer>();
			if (m_eyeLRenderer == null || m_eyeRRenderer == null)
			{
				m_tieneEyeAdvance = false;
			}
			else
			{
				m_tieneEyeAdvance = true;
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorDePosicionLocalDeBoneDual> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirPositionLocalDual(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_L, HumanBodyBones.LeftEye, Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.ojosDEF.Get_FullName, cambios.ojosDesplazamientoNegativo, cambios.ojosDesplazamientoPositivo, applyOnEveryUpdate: true));
			AlteradorDePosicionLocalDeBoneDual alteradorDePosicionLocalDeBoneDual = EXTHolderDeAlteradoresEXT.ProducirPositionLocalDual(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_R, HumanBodyBones.RightEye, Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.ojosDEF.Get_FullName, cambios.ojosDesplazamientoNegativo, cambios.ojosDesplazamientoPositivo, applyOnEveryUpdate: true);
			alteradorDePosicionLocalDeBoneDual.invertirX = true;
			resultado.Add(alteradorDePosicionLocalDeBoneDual);
			foreach (AlteradorDePosicionLocalDeBoneDual item in resultado)
			{
				item.esSensible = true;
			}
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDeScalaDeBoneDual> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScalaDual(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ojo_L, HumanBodyBones.LeftEye, Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.ojosDEF.Get_FullName, cambios.ojosScalaNegativo, cambios.ojosScalaPositivo, Vector3.one));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScalaDual(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ojo_R, HumanBodyBones.RightEye, Singleton<MapasDeHuesos>.instance.mapas.femaleBonesMap.ojosDEF.Get_FullName, cambios.ojosScalaNegativo, cambios.ojosScalaPositivo, Vector3.one));
			foreach (AlteradorDeScalaDeBoneDual item in resultado)
			{
				item.esSensible = true;
			}
		}

		protected override void InstanciarAlteradoresC(List<AlteradorDeMatFloatConRango> resultado)
		{
			if (!m_tieneEyeAdvance)
			{
				return;
			}
			AlteradorDeMatFloatConRango item = new AlteradorDeMatFloatConRango(m_eyeRRenderer, "_irisSize", 0.1f, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Iris_R, this);
			AlteradorDeMatFloatConRango item2 = new AlteradorDeMatFloatConRango(m_eyeLRenderer, "_irisSize", 0.1f, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Iris_L, this);
			resultado.Add(item);
			resultado.Add(item2);
			AlteradorDeMatFloatConRango item3 = new AlteradorDeMatFloatConRango(m_eyeRRenderer, "_scleraSize", 0.11f, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Sclera_R, this);
			AlteradorDeMatFloatConRango item4 = new AlteradorDeMatFloatConRango(m_eyeLRenderer, "_scleraSize", 0.11f, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Sclera_L, this);
			resultado.Add(item3);
			resultado.Add(item4);
			foreach (AlteradorDeMatFloatConRango item5 in resultado)
			{
				item5.esSensible = true;
			}
		}

		protected override void InstanciarAlteradoresD(List<AlteradorDirectoDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_DownTurned_Eye, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eye_DownTurned_Eye, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Round, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eye_Round, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Thin, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eye_Thin, applyOnEveryUpdate: false, array));
			foreach (AlteradorDirectoDeShapeKey item in resultado)
			{
				item.esSensible = true;
			}
		}

		protected override void InstanciarAlteradoresE(List<AlteradorDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Almond_Inner, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eye_Almond_Inner_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eye_Almond_Inner_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Height_Inner, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eye_Height_Inner_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eye_Height_Inner_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Height_Outer, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eye_Height_Outer_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eye_Height_Outer_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Lacrimals_Pinch, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eye_Lacrimals_Pinch_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eye_Lacrimals_Pinch_p, applyOnEveryUpdate: false, array));
			foreach (AlteradorDeShapeKey item in resultado)
			{
				item.esSensible = true;
			}
		}
	}
}
