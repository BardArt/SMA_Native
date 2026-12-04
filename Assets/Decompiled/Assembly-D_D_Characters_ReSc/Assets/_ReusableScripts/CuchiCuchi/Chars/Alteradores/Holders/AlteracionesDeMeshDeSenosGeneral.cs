using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Breasts", "US")]
	public sealed class AlteracionesDeMeshDeSenosGeneral : HolderPentaDeAlteradores<AlteradorDeScalaDeBone, AlteradorDePosicionLocalEnAxisDeBoneMiltipleMasterV2, AlteradorDeRotacionLocalEnAxisDeBoneDualV2, AlteradorGenericoSingle, AlteradorDePosicionLocalEnAxisDeBoneDual>
	{
		[Serializable]
		public class Medidas
		{
			public Vector3 minScala = Vector3.one * 0.55f;

			public Vector3 maxScala = Vector3.one * 2f;

			public float alturaPositivo = 0.015f;

			public float alturaNegativo = 0.015f;

			public float lateralPositivo = 0.02f;

			public float lateralNegativo = 0.01f;

			public float horizontalAnglePositivo = 20f;

			public float horizontalAngleNegativo = 12f;

			public float verticalAnglePositivo = 15f;

			public float verticalAngleNegativo = 10f;

			public float suavidadMaxMod = 1.5f;

			public float suavidadMinMod = 2f / 3f;

			public float pezonDistanciaMaxMod = 1.333f;

			public float pezonDistanciaMinMod = 0.7501876f;
		}

		public Medidas medidas = new Medidas();

		private ModificadorDeDistanciasDeJoint pezonEstirableModL;

		private ModificadorDeDistanciasDeJoint pezonEstirableModR;

		private ModificadorDeDriversDeJoint senoSuavizableModL;

		private ModificadorDeDriversDeJoint senoSuavizableModR;

		private Character m_character;

		private AlteradorDeScalaDeBone scaler_R;

		private AlteradorDeScalaDeBone scaler_L;

		private AlteradorDeRotacionLocalEnAxisDeBoneDualV2 rotadorHorizontal_R;

		private AlteradorDeRotacionLocalEnAxisDeBoneDualV2 rotadorHorizontal_L;

		private AlteradorDeRotacionLocalEnAxisDeBoneDualV2 rotadorVertical_R;

		private AlteradorDeRotacionLocalEnAxisDeBoneDualV2 rotadorVertical_L;

		private AlteradorDePosicionLocalEnAxisDeBoneMiltipleMasterV2 lateral_R;

		private AlteradorDePosicionLocalEnAxisDeBoneMiltipleMasterV2 lateral_L;

		[SerializeField]
		private float m_scaleToLateral = 0.7f;

		[SerializeField]
		private float m_scaleToLateralPower = 1.75f;

		[SerializeField]
		private float m_scaleToRotation = 0.7f;

		[SerializeField]
		private float m_scaleToRotationPower = 1.75f;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override GlobalUpdater.UpdateType? updateTypeC => null;

		protected override GlobalUpdater.UpdateType? updateTypeD => null;

		protected override GlobalUpdater.UpdateType? updateTypeE => null;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			FemaleSkins componentEnCharacter = this.GetComponentEnCharacter<FemaleSkins>();
			DistanciasDeJointModificable distanciasDeJointModificable = componentEnCharacter?.hitSkins?.partes?.senos002?.ObtenerParDeSide(Side.R)?.joint?.estiraciones?.estirable;
			DistanciasDeJointModificable distanciasDeJointModificable2 = componentEnCharacter?.hitSkins?.partes?.senos002?.ObtenerParDeSide(Side.L)?.joint?.estiraciones?.estirable;
			DriversDeJointModificable driversDeJointModificable = componentEnCharacter?.hitSkins?.partes?.senos000?.ObtenerParDeSide(Side.R)?.joint?.suavizaciones?.suavisable;
			DriversDeJointModificable driversDeJointModificable2 = componentEnCharacter?.hitSkins?.partes?.senos000?.ObtenerParDeSide(Side.L)?.joint?.suavizaciones?.suavisable;
			distanciasDeJointModificable?.TryRemoverModificadorAndSetNull(ref pezonEstirableModR);
			distanciasDeJointModificable2?.TryRemoverModificadorAndSetNull(ref pezonEstirableModL);
			driversDeJointModificable?.TryRemoverModificadorAndSetNull(ref senoSuavizableModR);
			driversDeJointModificable2?.TryRemoverModificadorAndSetNull(ref senoSuavizableModL);
		}

		protected override void InstanciarAlteradoresE(List<AlteradorDePosicionLocalEnAxisDeBoneDual> resultado)
		{
			FemaleSkins.HitSkins.ParPezones senos = this.GetComponentEnCharacter<FemaleSkins>().hitSkins.partes.senos002;
			if (senos?.l == null)
			{
				string text = Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.pezon.def.Get_FullName(Side.L);
				string text2 = Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.medioDeTeta.def.Get_FullName(Side.L);
				Transform boneTransform = m_character.bodyAnimator.GetBoneTransform(text);
				Transform boneTransform2 = m_character.bodyAnimator.GetBoneTransform(text2);
				if (boneTransform == null)
				{
					throw new ArgumentNullException("nipple", "nipple null reference.");
				}
				if (boneTransform2 == null)
				{
					throw new ArgumentNullException("middleTeta", "middleTeta null reference.");
				}
				AlteradorDePosicionLocalEnAxisDeBoneDual item = new AlteradorDePosicionLocalEnAxisDeBoneDual(DiccionarioDeNombresDeAlteradoresFemeninos.Estirador_Pezones_L, this, boneTransform, boneTransform2, Axis.z, medidas.pezonDistanciaMaxMod * 0.02399568f * 0.5f, medidas.pezonDistanciaMinMod * 0.02399568f * 0.5f);
				resultado.Add(item);
			}
			if (senos?.r == null)
			{
				string text3 = Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.pezon.def.Get_FullName(Side.R);
				string text4 = Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.medioDeTeta.def.Get_FullName(Side.R);
				Transform boneTransform3 = m_character.bodyAnimator.GetBoneTransform(text3);
				Transform boneTransform4 = m_character.bodyAnimator.GetBoneTransform(text4);
				if (boneTransform3 == null)
				{
					throw new ArgumentNullException("nipple", "nipple null reference.");
				}
				if (boneTransform4 == null)
				{
					throw new ArgumentNullException("middleTeta", "middleTeta null reference.");
				}
				AlteradorDePosicionLocalEnAxisDeBoneDual item2 = new AlteradorDePosicionLocalEnAxisDeBoneDual(DiccionarioDeNombresDeAlteradoresFemeninos.Estirador_Pezones_R, this, boneTransform3, boneTransform4, Axis.z, medidas.pezonDistanciaMaxMod * 0.02399568f * 0.5f, medidas.pezonDistanciaMinMod * 0.02399568f * 0.5f);
				resultado.Add(item2);
			}
		}

		protected override void InstanciarAlteradoresD(List<AlteradorGenericoSingle> resultado)
		{
			FemaleSkins componentEnCharacter = this.GetComponentEnCharacter<FemaleSkins>();
			FemaleSkins.HitSkins.ParPezones senos = componentEnCharacter.hitSkins.partes.senos002;
			FemaleSkins.HitSkins.ParBaseTetas senos2 = componentEnCharacter.hitSkins.partes.senos000;
			if (senos?.l != null)
			{
				pezonEstirableModL = senos.ObtenerParDeSide(Side.L).joint.estiraciones.estirable.ObtenerModificadorNotNull(DiccionarioDeNombresDeAlteradoresFemeninos.Estirador_Pezones_L);
				AlteradorGenericoSingle item = EXTHolderDeAlteradoresEXT.ProducirGenerico(this, DiccionarioDeNombresDeAlteradoresFemeninos.Estirador_Pezones_L, delegate(float v)
				{
					pezonEstirableModL.SetZTargetPositionTo(v);
				}, () => 1f, medidas.pezonDistanciaMinMod, medidas.pezonDistanciaMaxMod, applyOnEveryUpdate: false);
				resultado.Add(item);
			}
			if (senos?.r != null)
			{
				pezonEstirableModR = senos.ObtenerParDeSide(Side.R).joint.estiraciones.estirable.ObtenerModificadorNotNull(DiccionarioDeNombresDeAlteradoresFemeninos.Estirador_Pezones_R);
				AlteradorGenericoSingle item2 = EXTHolderDeAlteradoresEXT.ProducirGenerico(this, DiccionarioDeNombresDeAlteradoresFemeninos.Estirador_Pezones_R, delegate(float v)
				{
					pezonEstirableModR.SetZTargetPositionTo(v);
				}, () => 1f, medidas.pezonDistanciaMinMod, medidas.pezonDistanciaMaxMod, applyOnEveryUpdate: false);
				resultado.Add(item2);
			}
			if (senos2?.l != null)
			{
				senoSuavizableModL = senos2.ObtenerParDeSide(Side.L).joint.suavizaciones.suavisable.ObtenerModificadorNotNull(DiccionarioDeNombresDeAlteradoresFemeninos.Suavizador_Senos_L);
				AlteradorGenericoSingle item3 = EXTHolderDeAlteradoresEXT.ProducirGenerico(this, DiccionarioDeNombresDeAlteradoresFemeninos.Suavizador_Senos_L, delegate(float v)
				{
					senoSuavizableModL.SetAllTo(v, Mathf.Lerp(1f, v, 0.5f));
				}, () => 1f, medidas.suavidadMinMod, medidas.suavidadMaxMod, applyOnEveryUpdate: false);
				resultado.Add(item3);
			}
			if (senos2?.l != null)
			{
				senoSuavizableModR = senos2.ObtenerParDeSide(Side.R).joint.suavizaciones.suavisable.ObtenerModificadorNotNull(DiccionarioDeNombresDeAlteradoresFemeninos.Suavizador_Senos_R);
				AlteradorGenericoSingle item4 = EXTHolderDeAlteradoresEXT.ProducirGenerico(this, DiccionarioDeNombresDeAlteradoresFemeninos.Suavizador_Senos_R, delegate(float v)
				{
					senoSuavizableModR.SetAllTo(v, Mathf.Lerp(1f, v, 0.5f));
				}, () => 1f, medidas.suavidadMinMod, medidas.suavidadMaxMod, applyOnEveryUpdate: false);
				resultado.Add(item4);
			}
		}

		protected override void InstanciarAlteradoresC(List<AlteradorDeRotacionLocalEnAxisDeBoneDualV2> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			rotadorHorizontal_L = EXTHolderDeAlteradoresEXT.ProducirRotaLocalAxisDualV2(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.RotadorHorizontal_Seno_L, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.baseJointTrack.Get_FullName, AxisPolarizado.zPositive, medidas.horizontalAnglePositivo, medidas.horizontalAngleNegativo, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.generalScaler.Get_FullName, AxisPolarizado.yNegative, invertAngles: false, GetMinValorSenoRotL);
			rotadorHorizontal_R = EXTHolderDeAlteradoresEXT.ProducirRotaLocalAxisDualV2(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.RotadorHorizontal_Seno_R, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.baseJointTrack.Get_FullName, AxisPolarizado.zNegative, medidas.horizontalAngleNegativo, medidas.horizontalAnglePositivo, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.generalScaler.Get_FullName, AxisPolarizado.yPositive, invertAngles: true, GetMinValorSenoRotR);
			rotadorVertical_L = EXTHolderDeAlteradoresEXT.ProducirRotaLocalAxisDualV2(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.RotadorVertical_Seno_L, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.baseJointTrack.Get_FullName, AxisPolarizado.xNegative, medidas.verticalAnglePositivo, medidas.verticalAngleNegativo, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.generalScaler.Get_FullName, AxisPolarizado.xNegative, invertAngles: false);
			rotadorVertical_R = EXTHolderDeAlteradoresEXT.ProducirRotaLocalAxisDualV2(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.RotadorVertical_Seno_R, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.baseJointTrack.Get_FullName, AxisPolarizado.xNegative, medidas.verticalAngleNegativo, medidas.verticalAnglePositivo, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.generalScaler.Get_FullName, AxisPolarizado.xNegative, invertAngles: false);
			resultado.Add(rotadorHorizontal_L);
			resultado.Add(rotadorHorizontal_R);
			resultado.Add(rotadorVertical_L);
			resultado.Add(rotadorVertical_R);
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDePosicionLocalEnAxisDeBoneMiltipleMasterV2> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirDesplaLocalAxisMultipleV2(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.DesplazadorAltura_Seno_L, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.baseJointTrack.Get_FullName, Axis.z, medidas.alturaPositivo, medidas.alturaNegativo, false, true, null, null, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.alrededorDeTetas.Get_FullName, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.generalScaler.Get_FullName));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirDesplaLocalAxisMultipleV2(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.DesplazadorAltura_Seno_R, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.baseJointTrack.Get_FullName, Axis.z, medidas.alturaPositivo, medidas.alturaNegativo, false, true, null, null, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.alrededorDeTetas.Get_FullName, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.generalScaler.Get_FullName));
			lateral_L = EXTHolderDeAlteradoresEXT.ProducirDesplaLocalAxisMultipleV2(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.DesplazadorLateral_Seno_L, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.generalScaler.Get_FullName, Axis.x, medidas.lateralPositivo, medidas.lateralNegativo, false, false, null, GetMaxValorSenoLatL, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.alrededorDeTetas.Get_FullName, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.baseJointTrack.Get_FullName);
			lateral_R = EXTHolderDeAlteradoresEXT.ProducirDesplaLocalAxisMultipleV2(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.DesplazadorLateral_Seno_R, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.generalScaler.Get_FullName, Axis.x, medidas.lateralPositivo, medidas.lateralNegativo, false, true, null, GetMaxValorSenoLatR, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.alrededorDeTetas.Get_FullName, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.baseJointTrack.Get_FullName);
			resultado.Add(lateral_L);
			resultado.Add(lateral_R);
		}

		private float GetMinValorSenoRotL()
		{
			if (scaler_L == null)
			{
				return float.MinValue;
			}
			float valor = scaler_L.valor;
			float num = Mathf.InverseLerp(50f, 100f, valor).OutPow(m_scaleToRotationPower);
			return Mathf.Lerp(0f, num * 100f * m_scaleToRotation, num);
		}

		private float GetMinValorSenoRotR()
		{
			if (scaler_R == null)
			{
				return float.MinValue;
			}
			float valor = scaler_R.valor;
			float num = Mathf.InverseLerp(50f, 100f, valor).OutPow(m_scaleToRotationPower);
			return Mathf.Lerp(0f, num * 100f * m_scaleToRotation, num);
		}

		private float GetMaxValorSenoLatL()
		{
			if (scaler_L == null)
			{
				return float.MaxValue;
			}
			float valor = scaler_L.valor;
			float num = Mathf.InverseLerp(50f, 100f, valor).OutPow(m_scaleToLateralPower);
			return Mathf.Lerp(100f, 100f - num * 100f * m_scaleToLateral, num);
		}

		private float GetMaxValorSenoLatR()
		{
			if (scaler_R == null)
			{
				return float.MaxValue;
			}
			float valor = scaler_R.valor;
			float num = Mathf.InverseLerp(50f, 100f, valor).OutPow(m_scaleToLateralPower);
			return Mathf.Lerp(100f, 100f - num * 100f * m_scaleToLateral, num);
		}

		private void Scaler_L_afterApply(Alterador obj)
		{
			lateral_L.flagForceUpdate = (rotadorHorizontal_L.flagForceUpdate = (rotadorVertical_L.flagForceUpdate = true));
		}

		private void Scaler_R_afterApply(Alterador obj)
		{
			lateral_R.flagForceUpdate = (rotadorHorizontal_R.flagForceUpdate = (rotadorVertical_R.flagForceUpdate = true));
		}

		protected override void OnValidateUnityEvent()
		{
			base.OnValidateUnityEvent();
			if (base.isStared)
			{
				lateral_L.flagForceUpdate = (rotadorHorizontal_L.flagForceUpdate = (rotadorVertical_L.flagForceUpdate = true));
				lateral_R.flagForceUpdate = (rotadorHorizontal_R.flagForceUpdate = (rotadorVertical_R.flagForceUpdate = true));
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorDeScalaDeBone> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			scaler_R = SenoScaler(componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Seno_R);
			scaler_L = SenoScaler(componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Seno_L);
			scaler_R.changedAndApplyed += Scaler_R_afterApply;
			scaler_L.changedAndApplyed += Scaler_L_afterApply;
			resultado.Add(scaler_L);
			resultado.Add(scaler_R);
		}

		private AlteradorDeScalaDeBone SenoScaler(Animator anim, Side side, string nameBase)
		{
			string text = Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.generalScaler.Get_FullName(side);
			Transform boneTransform = anim.GetBoneTransform(text);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("scaler", "scaler null reference.");
			}
			return new AlteradorDeScalaDeBone(nameBase, this, boneTransform, medidas.minScala, medidas.maxScala);
		}
	}
}
