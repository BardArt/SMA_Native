using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Eyebrows", "US")]
	public sealed class AlteracionesDeMeshDeCejas : HolderTrialDeAlteradores<AlteradorGenericoDual, AlteradorDirectoDeShapeKey, AlteradorDeShapeKey>
	{
		private ControlladorDeFemaleCejasApariencia m_cejasController;

		protected Character m_character;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override GlobalUpdater.UpdateType? updateTypeC => null;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_cejasController = this.GetComponentEnCharacter<ControlladorDeFemaleCejasApariencia>();
			if (m_cejasController == null)
			{
				throw new ArgumentNullException("m_cejasController", "m_cejasController null reference.");
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoDual> resultado)
		{
			AlteradorGenericoDual item = new AlteradorGenericoDual(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ceja_L, this, delegate(float x, float y)
			{
				m_cejasController.lEscala.x = x;
				m_cejasController.lEscala.y = y;
				m_cejasController.ActualizarEscalaL();
			}, 0f, -1f, 1f, 0f, -1f, 1f);
			AlteradorGenericoDual item2 = new AlteradorGenericoDual(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ceja_R, this, delegate(float x, float y)
			{
				m_cejasController.rEscala.x = x;
				m_cejasController.rEscala.y = y;
				m_cejasController.ActualizarEscalaR();
			}, 0f, -1f, 1f, 0f, -1f, 1f);
			AlteradorGenericoDual item3 = new AlteradorGenericoDual(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ceja_L, this, delegate(float x, float y)
			{
				m_cejasController.lOffset.x = x;
				m_cejasController.lOffset.y = y;
				m_cejasController.ActualizarEscalaL();
			}, 0f, -1f, 1f, 0f, -1f, 1f);
			AlteradorGenericoDual item4 = new AlteradorGenericoDual(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ceja_R, this, delegate(float x, float y)
			{
				m_cejasController.rOffset.x = x;
				m_cejasController.rOffset.y = y;
				m_cejasController.ActualizarEscalaR();
			}, 0f, -1f, 1f, 0f, -1f, 1f);
			resultado.Add(item);
			resultado.Add(item2);
			resultado.Add(item3);
			resultado.Add(item4);
			foreach (AlteradorGenericoDual item5 in resultado)
			{
				item5.esSensible = true;
			}
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDirectoDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brow__Wrinkle, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Brow__Wrinkle, applyOnEveryUpdate: false, array));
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
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brow_Lower, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Brow_Lower_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Brow_Lower_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brow_Near_Brown, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Brow_Near_Brown_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Brow_Near_Brown_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brow_Width, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Brow_Width_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Brow_Width_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brown_Angle, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Brown_Angle_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Brown_Angle_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brown_Depth, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Brown_Depth_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Brown_Depth_p, applyOnEveryUpdate: false, array));
			foreach (AlteradorDeShapeKey item in resultado)
			{
				item.esSensible = true;
			}
		}
	}
}
