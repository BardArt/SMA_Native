using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets
{
	public class BonesTransforms
	{
		private Dictionary<Transform, DatosDeBoneBase> m_boneADatos;

		private Dictionary<int, DatosDeBoneBase> m_boneEnumADatos;

		[NonSerialized]
		private List<DatosDeBoneBase> m_lista;

		public DatosDeHumanBone eyeL = new DatosDeHumanBone();

		public DatosDeHumanBone eyeR = new DatosDeHumanBone();

		public DatosDeHumanBone head = new DatosDeHumanBone();

		public DatosDeNeck neck = new DatosDeNeck();

		public DatosDeHumanBone handR = new DatosDeHumanBone();

		public DatosDeHumanBone handL = new DatosDeHumanBone();

		public DatosDeHumanBone legR = new DatosDeHumanBone();

		public DatosDeHumanBone legL = new DatosDeHumanBone();

		public DatosDeHumanBone canillaR = new DatosDeHumanBone();

		public DatosDeHumanBone canillaL = new DatosDeHumanBone();

		public DatosDeHumanBone foreArmsR = new DatosDeHumanBone();

		public DatosDeHumanBone foreArmsL = new DatosDeHumanBone();

		public DatosDeHumanBone footR = new DatosDeHumanBone();

		public DatosDeHumanBone footL = new DatosDeHumanBone();

		public DatosDeHumanBone armsR = new DatosDeHumanBone();

		public DatosDeHumanBone armsL = new DatosDeHumanBone();

		public DatosDeHumanBone shoulderR = new DatosDeHumanBone();

		public DatosDeHumanBone shoulderL = new DatosDeHumanBone();

		public DatosDeHumanBone hips = new DatosDeHumanBone();

		public DatosDeNoHumanBone pelvis = new DatosDeNoHumanBone();

		public DatosDeHumanBone spine = new DatosDeHumanBone();

		public DatosDeHumanBone chest = new DatosDeHumanBone();

		public DatosDeJaw jaw = new DatosDeJaw();

		public DatosDeLengua lenguaBase = new DatosDeLengua();

		public DatosDeNoHumanBone bocaEntrada = new DatosDeNoHumanBone();

		[SerializeField]
		[ReadOnlyUI]
		private bool m_initiated;

		public bool initiated => m_initiated;

		public event Action onInitiated;

		public DatosDeBoneBase Obtener(Transform bone)
		{
			if (m_boneADatos.TryGetValue(bone, out var value))
			{
				return value;
			}
			return null;
		}

		public DatosDeBoneBase Obtener(HumanBodyBones bone)
		{
			if (m_boneEnumADatos.TryGetValue((int)bone, out var value))
			{
				return value;
			}
			return null;
		}

		public bool Contiene(HumanBodyBones bone)
		{
			return m_boneEnumADatos.ContainsKey((int)bone);
		}

		public void Init(Animator anim, IAnimatorCharacter character)
		{
			eyeL.Init(anim, HumanBodyBones.LeftEye);
			eyeR.Init(anim, HumanBodyBones.RightEye);
			head.Init(anim, HumanBodyBones.Head);
			handL.Init(anim, HumanBodyBones.LeftHand);
			handR.Init(anim, HumanBodyBones.RightHand);
			neck.Init(anim, HumanBodyBones.Neck);
			legL.Init(anim, HumanBodyBones.LeftUpperLeg);
			legR.Init(anim, HumanBodyBones.RightUpperLeg);
			canillaL.Init(anim, HumanBodyBones.LeftLowerLeg);
			canillaR.Init(anim, HumanBodyBones.RightLowerLeg);
			footL.Init(anim, HumanBodyBones.LeftFoot);
			footR.Init(anim, HumanBodyBones.RightFoot);
			shoulderL.Init(anim, HumanBodyBones.LeftShoulder);
			shoulderR.Init(anim, HumanBodyBones.RightShoulder);
			armsL.Init(anim, HumanBodyBones.LeftUpperArm);
			armsR.Init(anim, HumanBodyBones.RightUpperArm);
			foreArmsL.Init(anim, HumanBodyBones.LeftLowerArm);
			foreArmsR.Init(anim, HumanBodyBones.RightLowerArm);
			hips.Init(anim, HumanBodyBones.Hips);
			spine.Init(anim, HumanBodyBones.Spine);
			chest.Init(anim, HumanBodyBones.Chest);
			jaw.Init(anim, HumanBodyBones.Jaw);
			m_boneADatos = new Dictionary<Transform, DatosDeBoneBase>();
			m_boneADatos.Add(eyeL.transform, eyeL);
			m_boneADatos.Add(eyeR.transform, eyeR);
			m_boneADatos.Add(head.transform, head);
			m_boneADatos.Add(handL.transform, handL);
			m_boneADatos.Add(handR.transform, handR);
			m_boneADatos.Add(neck.transform, neck);
			m_boneADatos.Add(legL.transform, legL);
			m_boneADatos.Add(legR.transform, legR);
			m_boneADatos.Add(canillaL.transform, canillaL);
			m_boneADatos.Add(canillaR.transform, canillaR);
			m_boneADatos.Add(footL.transform, footL);
			m_boneADatos.Add(footR.transform, footR);
			m_boneADatos.Add(shoulderL.transform, shoulderL);
			m_boneADatos.Add(shoulderR.transform, shoulderR);
			m_boneADatos.Add(armsL.transform, armsL);
			m_boneADatos.Add(armsR.transform, armsR);
			m_boneADatos.Add(foreArmsL.transform, foreArmsL);
			m_boneADatos.Add(foreArmsR.transform, foreArmsR);
			m_boneADatos.Add(hips.transform, hips);
			m_boneADatos.Add(spine.transform, spine);
			m_boneADatos.Add(chest.transform, chest);
			m_boneADatos.Add(jaw.transform, jaw);
			m_boneEnumADatos = new Dictionary<int, DatosDeBoneBase>();
			m_boneEnumADatos.Add((int)eyeL.humanBodyBone, eyeL);
			m_boneEnumADatos.Add((int)eyeR.humanBodyBone, eyeR);
			m_boneEnumADatos.Add((int)head.humanBodyBone, head);
			m_boneEnumADatos.Add((int)handL.humanBodyBone, handL);
			m_boneEnumADatos.Add((int)handR.humanBodyBone, handR);
			m_boneEnumADatos.Add((int)neck.humanBodyBone, neck);
			m_boneEnumADatos.Add((int)legL.humanBodyBone, legL);
			m_boneEnumADatos.Add((int)legR.humanBodyBone, legR);
			m_boneEnumADatos.Add((int)canillaL.humanBodyBone, canillaL);
			m_boneEnumADatos.Add((int)canillaR.humanBodyBone, canillaR);
			m_boneEnumADatos.Add((int)footL.humanBodyBone, footL);
			m_boneEnumADatos.Add((int)footR.humanBodyBone, footR);
			m_boneEnumADatos.Add((int)shoulderL.humanBodyBone, shoulderL);
			m_boneEnumADatos.Add((int)shoulderR.humanBodyBone, shoulderR);
			m_boneEnumADatos.Add((int)armsL.humanBodyBone, armsL);
			m_boneEnumADatos.Add((int)armsR.humanBodyBone, armsR);
			m_boneEnumADatos.Add((int)foreArmsL.humanBodyBone, foreArmsL);
			m_boneEnumADatos.Add((int)foreArmsR.humanBodyBone, foreArmsR);
			m_boneEnumADatos.Add((int)hips.humanBodyBone, hips);
			m_boneEnumADatos.Add((int)spine.humanBodyBone, spine);
			m_boneEnumADatos.Add((int)chest.humanBodyBone, chest);
			m_boneEnumADatos.Add((int)jaw.humanBodyBone, jaw);
			IMapaDeHuesosDeCharacter mapaDeHuesos = character.mapaDeHuesos;
			if (mapaDeHuesos != null)
			{
				if (!string.IsNullOrWhiteSpace(mapaDeHuesos.tongue01))
				{
					lenguaBase.Init(anim, mapaDeHuesos.tongue01, mapaDeHuesos);
					m_boneADatos.Add(lenguaBase.transform, lenguaBase);
				}
				if (mapaDeHuesos.ContieneHueso("LabiosEntrada", anim))
				{
					bocaEntrada.Init(anim, "LabiosEntrada", mapaDeHuesos);
					m_boneADatos.Add(bocaEntrada.transform, bocaEntrada);
				}
				if (mapaDeHuesos.ContieneHueso("Pelvis", anim))
				{
					pelvis.Init(anim, "Pelvis", mapaDeHuesos);
					m_boneADatos.Add(pelvis.transform, pelvis);
				}
			}
			m_lista = m_boneADatos.Values.ToList();
			m_initiated = true;
			this.onInitiated?.Invoke();
			this.onInitiated = null;
		}

		public void OnPostAnimaciones()
		{
			for (int i = 0; i < m_lista.Count; i++)
			{
				m_lista[i].OnPostAnimation();
			}
		}

		public void OnPostProcesadoDeAnimaciones()
		{
			for (int i = 0; i < m_lista.Count; i++)
			{
				m_lista[i].OnPostProcesado();
			}
		}
	}
}
