using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets
{
	[CreateAssetMenu(fileName = "SingletonDeMapaDeMaleBones", menuName = "Objetos/Bones/SingletonDeMapaDeMaleBones")]
	public class MapaSingletonDeMaleBones : MapaSingleton<MapaSingletonDeMaleBones>, IMapaDeHuesosDeCharacter, IMapaDeHuesos
	{
		public const string namesEditorPropertyName = "bonesNamesEditor";

		public const string fieldsEditorPropertyName = "fieldNamesEditor";

		[NonSerialized]
		private List<string> m_fieldNames;

		[NonSerialized]
		private List<string> m_fieldGroupNames;

		[NonSerialized]
		private List<string> m_bonesNames;

		[NonSerialized]
		private List<string> m_bonesGroupNames;

		[NonSerialized]
		private Dictionary<string, string> m_fieldToBone;

		[NonSerialized]
		private Dictionary<string, string> m_fieldGrupoToBoneGrupo;

		public string Root;

		public string Hip;

		public string Waist;

		public string Spine01;

		public string Spine02;

		public string Clavicle_R;

		public string Upperarm_R;

		public string UpperarmTwist01_R;

		public string UpperarmTwist02_R;

		public string Forearm_R;

		public string Elbow_R;

		public string ForearmTwist01_R;

		public string ForearmTwist02_R;

		public string Hand_R;

		public string Finger00_R;

		public string Finger01_R;

		public string Finger02_R;

		public string Finger02Nub_R;

		public string Finger10_R;

		public string Finger11_R;

		public string Finger12_R;

		public string Finger12_R_001;

		public string Finger20_R;

		public string Finger21_R;

		public string Finger22_R;

		public string Finger22_R_001;

		public string Finger30_R;

		public string Finger31_R;

		public string Finger32_R;

		public string Finger32_R_001;

		public string Finger40_R;

		public string Finger41_R;

		public string Finger42_R;

		public string Finger42_R_001;

		public string Clavicle_L;

		public string Upperarm_L;

		public string UpperarmTwist01_L;

		public string UpperarmTwist02_L;

		public string Forearm_L;

		public string Elbow_L;

		public string ForearmTwist01_L;

		public string ForearmTwist02_L;

		public string Hand_L;

		public string Finger00_L;

		public string Finger01_L;

		public string Finger02_L;

		public string Finger02Nub_L;

		public string Finger10_L;

		public string Finger11_L;

		public string Finger12_L;

		public string Finger12_L_001;

		public string Finger20_L;

		public string Finger21_L;

		public string Finger22_L;

		public string Finger22_L_001;

		public string Finger30_L;

		public string Finger31_L;

		public string Finger32_L;

		public string Finger32_L_001;

		public string Finger40_L;

		public string Finger41_L;

		public string Finger42_L;

		public string Finger42_L_001;

		public string Ribs_R;

		public string Ribs_L;

		public string PeChoBase_R;

		public string PeChoBase_L;

		public string NeckTwist01;

		public string NeckTwist02;

		public string Head;

		public string FacialBone;

		public string JawRoot;

		public string Tongue01;

		public string Tongue02;

		public string Tongue03;

		public string Teeth02;

		public string UpperJaw;

		public string EyeBall_R;

		public string EyeBall_L;

		public string Pelvis;

		public string Thigh_R;

		public string ThighTwist01_R;

		public string ThighTwist02_R;

		public string Calf_R;

		public string Knee_R;

		public string CalfTwist01_R;

		public string CalfTwist02_R;

		public string Foot_R;

		public string ToeBase_R;

		public string Toe00_R;

		public string Toe10_R;

		public string Toe20_R;

		public string Toe30_R;

		public string Toe40_R;

		public string Thigh_L;

		public string ThighTwist01_L;

		public string ThighTwist02_L;

		public string Calf_L;

		public string Knee_L;

		public string CalfTwist01_L;

		public string CalfTwist02_L;

		public string Foot_L;

		public string ToeBase_L;

		public string Toe40_L;

		public string Toe30_L;

		public string Toe20_L;

		public string Toe10_L;

		public string Toe00_L;

		public static List<string> bonesNamesEditor => MapaSingleton<MapaSingletonDeMaleBones>.instance.bonesNames;

		public static List<string> bonesGroupNamesEditor => MapaSingleton<MapaSingletonDeMaleBones>.instance.bonesGroupNames;

		public static List<string> fieldNamesEditor => MapaSingleton<MapaSingletonDeMaleBones>.instance.fieldNames;

		public static List<string> fieldGroupNamesEditor => MapaSingleton<MapaSingletonDeMaleBones>.instance.fieldGroupNames;

		public string tongue01 => null;

		public string tongue02 => null;

		public string tongue03 => null;

		public List<string> fieldGroupNames
		{
			get
			{
				if (m_fieldGroupNames == null)
				{
					m_fieldGroupNames = new List<string>();
				}
				if (m_fieldGroupNames.Count == 0)
				{
					LoadBonesNames();
				}
				return m_fieldGroupNames;
			}
		}

		public List<string> fieldNames
		{
			get
			{
				if (m_fieldNames == null)
				{
					m_fieldNames = new List<string>();
				}
				if (m_fieldNames.Count == 0)
				{
					LoadBonesNames();
				}
				return m_fieldNames;
			}
		}

		public List<string> bonesNames
		{
			get
			{
				if (m_bonesNames == null)
				{
					m_bonesNames = new List<string>();
				}
				if (m_bonesNames.Count == 0)
				{
					LoadBonesNames();
				}
				return m_bonesNames;
			}
		}

		public List<string> bonesGroupNames
		{
			get
			{
				if (m_bonesGroupNames == null)
				{
					m_bonesGroupNames = new List<string>();
				}
				if (m_bonesGroupNames.Count == 0)
				{
					LoadBonesNames();
				}
				return m_bonesGroupNames;
			}
		}

		protected override void OnJuegoLanzado()
		{
			Clear();
		}

		private void Clear()
		{
			m_bonesNames = null;
			m_bonesGroupNames = null;
			m_fieldNames = null;
			m_fieldGroupNames = null;
			m_fieldToBone = null;
			m_fieldGrupoToBoneGrupo = null;
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				playTimeVisible = false,
				text = "Limpiar Listas"
			};
		}

		protected override void OnAplicar1()
		{
			base.OnAplicar1();
			Clear();
		}

		private void AddBoneName(string bone, string fieldName)
		{
			if (string.IsNullOrEmpty(bone))
			{
				throw new InvalidOperationException();
			}
			if (string.IsNullOrEmpty(fieldName))
			{
				throw new InvalidOperationException();
			}
			if (m_bonesNames == null)
			{
				m_bonesNames = new List<string>();
			}
			if (m_fieldNames == null)
			{
				m_fieldNames = new List<string>();
			}
			if (m_fieldGroupNames == null)
			{
				m_fieldGroupNames = new List<string>();
			}
			if (m_bonesGroupNames == null)
			{
				m_bonesGroupNames = new List<string>();
			}
			if (m_fieldToBone == null)
			{
				m_fieldToBone = new Dictionary<string, string>();
			}
			if (m_fieldGrupoToBoneGrupo == null)
			{
				m_fieldGrupoToBoneGrupo = new Dictionary<string, string>();
			}
			m_bonesNames.Add(bone);
			m_fieldNames.Add(fieldName);
			m_fieldToBone.Add(fieldName, bone);
			string boneGrupo;
			bool num = LoadBoneGroupName(bone, out boneGrupo);
			string fieldGrupo;
			bool flag = LoadFieldGroupName(fieldName, out fieldGrupo);
			if (num != flag)
			{
				throw new InvalidOperationException();
			}
			if (num || flag)
			{
				if (m_fieldGrupoToBoneGrupo.ContainsKey(fieldGrupo))
				{
					throw new InvalidOperationException();
				}
				m_fieldGrupoToBoneGrupo.Add(fieldGrupo, boneGrupo);
			}
		}

		public string ObtenerGrupoDeHueso(string fieldGroupName)
		{
			if (m_fieldGrupoToBoneGrupo == null)
			{
				m_fieldGrupoToBoneGrupo = new Dictionary<string, string>();
			}
			if (m_fieldGrupoToBoneGrupo.Count == 0)
			{
				LoadBonesNames();
			}
			try
			{
				if (!m_fieldGrupoToBoneGrupo.TryGetValue(fieldGroupName, out var value))
				{
					return fieldGroupName;
				}
				return value;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public bool ContieneHueso(string fieldONombre, Animator anim)
		{
			return ObtenerHueso(fieldONombre, anim) != null;
		}

		public Transform ObtenerHueso(string fieldONombre, Animator anim)
		{
			if (anim == null)
			{
				return null;
			}
			return anim.GetBoneTransform(ObtenerNombreDeHueso(fieldONombre), fieldONombre);
		}

		public string ObtenerNombreDeHueso(string fieldONombre)
		{
			if (m_fieldToBone == null)
			{
				m_fieldToBone = new Dictionary<string, string>();
			}
			if (!Application.isPlaying)
			{
				m_fieldToBone.Clear();
			}
			if (m_fieldToBone.Count == 0)
			{
				LoadBonesNames();
			}
			try
			{
				if (!m_fieldToBone.TryGetValue(fieldONombre, out var value))
				{
					return fieldONombre;
				}
				return value;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private bool LoadFieldGroupName(string fieldName, out string fieldGrupo)
		{
			bool num = fieldName.EndsWith("_001");
			fieldGrupo = GetUntilOrEmpty(fieldName, "_");
			if (num)
			{
				fieldGrupo += "_001";
			}
			if (!string.IsNullOrEmpty(fieldGrupo) && !m_fieldGroupNames.Contains(fieldGrupo))
			{
				m_fieldGroupNames.Add(fieldGrupo);
				return true;
			}
			return false;
		}

		private bool LoadBoneGroupName(string boneName, out string boneGrupo)
		{
			bool num = boneName.EndsWith("_end");
			bool flag = boneName.EndsWith("_001");
			boneGrupo = GetUntilOrEmpty(boneName, ".");
			if (num)
			{
				boneGrupo += "_end";
			}
			if (flag)
			{
				boneGrupo += "_001";
			}
			if (!string.IsNullOrEmpty(boneGrupo) && !m_bonesGroupNames.Contains(boneGrupo))
			{
				m_bonesGroupNames.Add(boneGrupo);
				return true;
			}
			return false;
		}

		private static string GetUntilOrEmpty(string text, string stopAt)
		{
			if (!string.IsNullOrEmpty(text))
			{
				int num = text.IndexOf(stopAt, StringComparison.Ordinal);
				if (num > 0)
				{
					return text.Substring(0, num);
				}
				return text;
			}
			return string.Empty;
		}

		private void LoadBonesNames()
		{
			AddBoneName(Root, "Root");
			AddBoneName(Hip, "Hip");
			AddBoneName(Waist, "Waist");
			AddBoneName(Spine01, "Spine01");
			AddBoneName(Spine02, "Spine02");
			AddBoneName(Clavicle_R, "Clavicle_R");
			AddBoneName(Upperarm_R, "Upperarm_R");
			AddBoneName(UpperarmTwist01_R, "UpperarmTwist01_R");
			AddBoneName(UpperarmTwist02_R, "UpperarmTwist02_R");
			AddBoneName(Forearm_R, "Forearm_R");
			AddBoneName(Elbow_R, "Elbow_R");
			AddBoneName(ForearmTwist01_R, "ForearmTwist01_R");
			AddBoneName(ForearmTwist02_R, "ForearmTwist02_R");
			AddBoneName(Hand_R, "Hand_R");
			AddBoneName(Finger00_R, "Finger00_R");
			AddBoneName(Finger01_R, "Finger01_R");
			AddBoneName(Finger02_R, "Finger02_R");
			AddBoneName(Finger02Nub_R, "Finger02Nub_R");
			AddBoneName(Finger10_R, "Finger10_R");
			AddBoneName(Finger11_R, "Finger11_R");
			AddBoneName(Finger12_R, "Finger12_R");
			AddBoneName(Finger12_R_001, "Finger12_R_001");
			AddBoneName(Finger20_R, "Finger20_R");
			AddBoneName(Finger21_R, "Finger21_R");
			AddBoneName(Finger22_R, "Finger22_R");
			AddBoneName(Finger22_R_001, "Finger22_R_001");
			AddBoneName(Finger30_R, "Finger30_R");
			AddBoneName(Finger31_R, "Finger31_R");
			AddBoneName(Finger32_R, "Finger32_R");
			AddBoneName(Finger32_R_001, "Finger32_R_001");
			AddBoneName(Finger40_R, "Finger40_R");
			AddBoneName(Finger41_R, "Finger41_R");
			AddBoneName(Finger42_R, "Finger42_R");
			AddBoneName(Finger42_R_001, "Finger42_R_001");
			AddBoneName(Clavicle_L, "Clavicle_L");
			AddBoneName(Upperarm_L, "Upperarm_L");
			AddBoneName(UpperarmTwist01_L, "UpperarmTwist01_L");
			AddBoneName(UpperarmTwist02_L, "UpperarmTwist02_L");
			AddBoneName(Forearm_L, "Forearm_L");
			AddBoneName(Elbow_L, "Elbow_L");
			AddBoneName(ForearmTwist01_L, "ForearmTwist01_L");
			AddBoneName(ForearmTwist02_L, "ForearmTwist02_L");
			AddBoneName(Hand_L, "Hand_L");
			AddBoneName(Finger00_L, "Finger00_L");
			AddBoneName(Finger01_L, "Finger01_L");
			AddBoneName(Finger02_L, "Finger02_L");
			AddBoneName(Finger02Nub_L, "Finger02Nub_L");
			AddBoneName(Finger10_L, "Finger10_L");
			AddBoneName(Finger11_L, "Finger11_L");
			AddBoneName(Finger12_L, "Finger12_L");
			AddBoneName(Finger12_L_001, "Finger12_L_001");
			AddBoneName(Finger20_L, "Finger20_L");
			AddBoneName(Finger21_L, "Finger21_L");
			AddBoneName(Finger22_L, "Finger22_L");
			AddBoneName(Finger22_L_001, "Finger22_L_001");
			AddBoneName(Finger30_L, "Finger30_L");
			AddBoneName(Finger31_L, "Finger31_L");
			AddBoneName(Finger32_L, "Finger32_L");
			AddBoneName(Finger32_L_001, "Finger32_L_001");
			AddBoneName(Finger40_L, "Finger40_L");
			AddBoneName(Finger41_L, "Finger41_L");
			AddBoneName(Finger42_L, "Finger42_L");
			AddBoneName(Finger42_L_001, "Finger42_L_001");
			AddBoneName(Ribs_R, "Ribs_R");
			AddBoneName(Ribs_L, "Ribs_L");
			AddBoneName(PeChoBase_R, "PeChoBase_R");
			AddBoneName(PeChoBase_L, "PeChoBase_L");
			AddBoneName(NeckTwist01, "NeckTwist01");
			AddBoneName(NeckTwist02, "NeckTwist02");
			AddBoneName(Head, "Head");
			AddBoneName(FacialBone, "FacialBone");
			AddBoneName(JawRoot, "JawRoot");
			AddBoneName(Tongue01, "Tongue01");
			AddBoneName(Tongue02, "Tongue02");
			AddBoneName(Tongue03, "Tongue03");
			AddBoneName(Teeth02, "Teeth02");
			AddBoneName(UpperJaw, "UpperJaw");
			AddBoneName(EyeBall_R, "EyeBall_R");
			AddBoneName(EyeBall_L, "EyeBall_L");
			AddBoneName(Pelvis, "Pelvis");
			AddBoneName(Thigh_R, "Thigh_R");
			AddBoneName(ThighTwist01_R, "ThighTwist01_R");
			AddBoneName(ThighTwist02_R, "ThighTwist02_R");
			AddBoneName(Calf_R, "Calf_R");
			AddBoneName(Knee_R, "Knee_R");
			AddBoneName(CalfTwist01_R, "CalfTwist01_R");
			AddBoneName(CalfTwist02_R, "CalfTwist02_R");
			AddBoneName(Foot_R, "Foot_R");
			AddBoneName(ToeBase_R, "ToeBase_R");
			AddBoneName(Toe00_R, "Toe00_R");
			AddBoneName(Toe10_R, "Toe10_R");
			AddBoneName(Toe20_R, "Toe20_R");
			AddBoneName(Toe30_R, "Toe30_R");
			AddBoneName(Toe40_R, "Toe40_R");
			AddBoneName(Thigh_L, "Thigh_L");
			AddBoneName(ThighTwist01_L, "ThighTwist01_L");
			AddBoneName(ThighTwist02_L, "ThighTwist02_L");
			AddBoneName(Calf_L, "Calf_L");
			AddBoneName(Knee_L, "Knee_L");
			AddBoneName(CalfTwist01_L, "CalfTwist01_L");
			AddBoneName(CalfTwist02_L, "CalfTwist02_L");
			AddBoneName(Foot_L, "Foot_L");
			AddBoneName(ToeBase_L, "ToeBase_L");
			AddBoneName(Toe40_L, "Toe40_L");
			AddBoneName(Toe30_L, "Toe30_L");
			AddBoneName(Toe20_L, "Toe20_L");
			AddBoneName(Toe10_L, "Toe10_L");
			AddBoneName(Toe00_L, "Toe00_L");
		}
	}
}
