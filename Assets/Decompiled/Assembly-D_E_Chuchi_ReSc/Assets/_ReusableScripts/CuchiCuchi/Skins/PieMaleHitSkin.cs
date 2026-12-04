using System;
using System.Collections.Generic;
using Assets._ReusableScripts.BoneColliders;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.Skins.Colliders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class PieMaleHitSkin : NonSkinnedMaleHitSkin<PieMaleHitSkin.Colliders>
	{
		[Serializable]
		public class Colliders : BaseColliders
		{
			public TalonPieCollider talon;

			public TobilloCollider tobillo;

			public PlantaPieCollider piePlanta;

			public PlantaSuperiorPieCollider piePlantaSuperior;

			public PlantaMediaPieCollider piePlantaMedia;

			public PlantaPieDedoGordoToDedoPequeno plantaDedoToDedo;

			public CapsuleParteCollider thumb;

			public CapsuleParteCollider index;

			public CapsuleParteCollider middle;

			public CapsuleParteCollider ring;

			public CapsuleParteCollider little;
		}

		[Serializable]
		public class Bones
		{
			public Transform feet;

			public Transform fingersRoot;

			public Transform thumbProximal;

			public Transform indexProximal;

			public Transform middleProximal;

			public Transform ringProximal;

			public Transform littleProximal;
		}

		[Serializable]
		public class Medidas
		{
			public float feetAlto = 0.03f;

			public float feetAncho = 0.07f;

			public float tobilloAncho = 0.07f;

			public float thumbAncho = 0.028f;

			public float thumbLargo = 0.045f;

			public float indexAncho = 0.016f;

			public float indexLargo = 0.04f;

			public float middleAncho = 0.015f;

			public float middleLargo = 0.03f;

			public float ringAncho = 0.014f;

			public float ringLargo = 0.028f;

			public float littleAncho = 0.014f;

			public float littleLargo = 0.024f;
		}

		[ReadOnlyUI]
		[SerializeField]
		private Side m_side;

		[SerializeField]
		private FeetBoneMap m_FeetBonesMap;

		public Bones bones = new Bones();

		public Medidas localMedidas = new Medidas();

		private List<BoneCollider> m_pieColliders = new List<BoneCollider>();

		public override Side side => m_side;

		public virtual void Init(Side pieSide, Skin VisualSkin, FeetBoneMap feetBoneMap)
		{
			if (feetBoneMap == null)
			{
				throw new ArgumentNullException("feetBoneMap", "feetBoneMap null reference.");
			}
			ParteQuePuedeEstimular parte = ParteQuePuedeEstimular.piernas;
			Transform feet = pieSide switch
			{
				Side.none => throw new InvalidOperationException(), 
				Side.L => base.owner.animator.GetBoneTransform(HumanBodyBones.LeftFoot), 
				Side.R => base.owner.animator.GetBoneTransform(HumanBodyBones.RightFoot), 
				Side.F => throw new InvalidOperationException(), 
				Side.B => throw new InvalidOperationException(), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
			m_side = pieSide;
			m_FeetBonesMap = feetBoneMap;
			if (m_FeetBonesMap == null)
			{
				throw new ArgumentNullException("m_FeetBonesMap", "m_FeetBonesMap null reference.");
			}
			Transform boneTransform = base.owner.animator.GetBoneTransform(HumanBodyBones.Hips);
			bones.feet = feet;
			switch (m_side)
			{
			case Side.none:
				throw new InvalidOperationException();
			case Side.L:
				bones.fingersRoot = boneTransform.FindDeepChild(m_FeetBonesMap.root.l);
				bones.thumbProximal = boneTransform.FindDeepChild(m_FeetBonesMap.thumb.l);
				bones.indexProximal = boneTransform.FindDeepChild(m_FeetBonesMap.index.l);
				bones.middleProximal = boneTransform.FindDeepChild(m_FeetBonesMap.middle.l);
				bones.ringProximal = boneTransform.FindDeepChild(m_FeetBonesMap.ring.l);
				bones.littleProximal = boneTransform.FindDeepChild(m_FeetBonesMap.little.l);
				break;
			case Side.R:
				bones.fingersRoot = boneTransform.FindDeepChild(m_FeetBonesMap.root.r);
				bones.thumbProximal = boneTransform.FindDeepChild(m_FeetBonesMap.thumb.r);
				bones.indexProximal = boneTransform.FindDeepChild(m_FeetBonesMap.index.r);
				bones.middleProximal = boneTransform.FindDeepChild(m_FeetBonesMap.middle.r);
				bones.ringProximal = boneTransform.FindDeepChild(m_FeetBonesMap.ring.r);
				bones.littleProximal = boneTransform.FindDeepChild(m_FeetBonesMap.little.r);
				break;
			case Side.F:
				throw new InvalidOperationException();
			case Side.B:
				throw new InvalidOperationException();
			default:
				throw new ArgumentOutOfRangeException();
			}
			CrearCollidersDeMano();
			Init(parte, feet, VisualSkin);
		}

		protected virtual void CrearCollidersDeMano()
		{
			base.colliders.talon = CrearTalom(bones.feet, bones.fingersRoot, localMedidas.feetAlto * 1.8f);
			base.colliders.thumb = CrearDedo(bones.thumbProximal, localMedidas.thumbLargo, localMedidas.thumbAncho);
			base.colliders.index = CrearDedo(bones.indexProximal, localMedidas.indexLargo, localMedidas.indexAncho);
			base.colliders.middle = CrearDedo(bones.middleProximal, localMedidas.middleLargo, localMedidas.middleAncho);
			base.colliders.ring = CrearDedo(bones.ringProximal, localMedidas.ringLargo, localMedidas.ringAncho);
			base.colliders.little = CrearDedo(bones.littleProximal, localMedidas.littleLargo, localMedidas.littleAncho);
			base.colliders.piePlanta = CrearPlanta(bones.feet, base.colliders.talon, bones.thumbProximal, bones.littleProximal, localMedidas.feetAlto, localMedidas.feetAncho);
			base.colliders.tobillo = CrearTobillo(bones.feet, localMedidas.tobilloAncho);
			base.colliders.piePlantaSuperior = CrearPlanta(bones.feet, bones.thumbProximal, bones.littleProximal, localMedidas.feetAlto, localMedidas.feetAncho * 0.75f);
			base.colliders.piePlantaMedia = CrearMediaPlanta(bones.feet, base.colliders.talon, bones.thumbProximal, bones.littleProximal, localMedidas.feetAlto, localMedidas.feetAncho * 0.85f);
			base.colliders.plantaDedoToDedo = CrearPlantaDedoToDedo(bones.fingersRoot, bones.thumbProximal, bones.littleProximal, localMedidas.feetAlto);
		}

		protected virtual TalonPieCollider CrearTalom(Transform pieBaseBone, Transform dedosRoot, float ancho)
		{
			TalonPieCollider talonPieCollider = TalonPieCollider.Crear<TalonPieCollider>(this, pieBaseBone, ancho, dedosRoot, base.transform, BoneCollider.Mode.yAxis);
			m_pieColliders.Add(talonPieCollider);
			return talonPieCollider;
		}

		protected virtual CapsuleParteCollider CrearDedo(Transform pieBaseBone, float largo, float ancho)
		{
			CapsuleParteCollider capsuleParteCollider = CapsuleParteCollider.Crear<CapsuleParteCollider>(this, pieBaseBone, largo, ancho, base.transform, BoneCollider.Mode.yAxis);
			m_pieColliders.Add(capsuleParteCollider);
			return capsuleParteCollider;
		}

		protected virtual PlantaPieCollider CrearPlanta(Transform pieBase, TalonPieCollider talon, Transform dedoGordo, Transform dedoPequeño, float alto, float ancho)
		{
			PlantaPieCollider plantaPieCollider = PlantaPieCollider.Crear<PlantaPieCollider>(this, pieBase, talon, dedoGordo, dedoPequeño, alto, ancho, base.transform, BoneCollider.Mode.yAxis);
			m_pieColliders.Add(plantaPieCollider);
			return plantaPieCollider;
		}

		protected virtual TobilloCollider CrearTobillo(Transform pieBase, float ancho)
		{
			TobilloCollider tobilloCollider = TobilloCollider.Crear<TobilloCollider>(this, pieBase, ancho, base.transform);
			m_pieColliders.Add(tobilloCollider);
			return tobilloCollider;
		}

		protected virtual PlantaSuperiorPieCollider CrearPlanta(Transform pieBase, Transform dedoGordo, Transform dedoPequeño, float alto, float ancho)
		{
			PlantaSuperiorPieCollider plantaSuperiorPieCollider = PlantaSuperiorPieCollider.Crear<PlantaSuperiorPieCollider>(this, pieBase, dedoGordo, dedoPequeño, alto, ancho, base.transform, BoneCollider.Mode.yAxis);
			m_pieColliders.Add(plantaSuperiorPieCollider);
			return plantaSuperiorPieCollider;
		}

		protected virtual PlantaMediaPieCollider CrearMediaPlanta(Transform pieBase, TalonPieCollider talon, Transform dedoGordo, Transform dedoPequeño, float alto, float ancho)
		{
			PlantaMediaPieCollider plantaMediaPieCollider = PlantaMediaPieCollider.Crear<PlantaMediaPieCollider>(this, pieBase, talon, dedoGordo, dedoPequeño, alto, ancho, base.transform, BoneCollider.Mode.yAxis);
			m_pieColliders.Add(plantaMediaPieCollider);
			return plantaMediaPieCollider;
		}

		protected virtual PlantaPieDedoGordoToDedoPequeno CrearPlantaDedoToDedo(Transform rootFiengers, Transform dedoGordo, Transform dedoPequeño, float ancho)
		{
			PlantaPieDedoGordoToDedoPequeno plantaPieDedoGordoToDedoPequeno = PlantaPieDedoGordoToDedoPequeno.Crear<PlantaPieDedoGordoToDedoPequeno>(this, rootFiengers, dedoGordo, dedoPequeño, ancho, base.transform);
			m_pieColliders.Add(plantaPieDedoGordoToDedoPequeno);
			return plantaPieDedoGordoToDedoPequeno;
		}
	}
}
