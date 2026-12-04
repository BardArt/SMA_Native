using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets
{
	[CreateAssetMenu(fileName = "SingletonDeMapaDeFemaleBones", menuName = "Objetos/Bones/SingletonDeMapaDeFemaleBones")]
	public class MapaSingletonDeFemaleBones : MapaSingleton<MapaSingletonDeFemaleBones>, IMapaDeHuesosDeCharacter, IMapaDeHuesos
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

		public string DEFClavicle_R;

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

		public string DEFClavicle_L;

		public string Ribs_R;

		public string Ribs_L;

		public string PeChoBase_R;

		public string DEFPechoBase_R;

		public string PeChoBase_L;

		public string DEFPechoBase_L;

		public string DEFClavicle_L_001;

		public string DEFClavicle_R_001;

		public string DEFSpine02;

		public string NeckTwist01;

		public string DEFNeckTwist01;

		public string NeckTwist02;

		public string Head;

		public string FacialBone;

		public string JawRoot;

		public string Tongue01;

		public string Tongue02;

		public string Tongue03;

		public string Teeth02;

		[Obsolete]
		public string REFERENCEBoca_D;

		[Obsolete]
		public string REFERENCEBoca_R;

		[Obsolete]
		public string REFERENCEBoca_L;

		[Obsolete]
		public string REFERENCEBoca_U;

		public string UpperJaw;

		public string EyeBall_R;

		public string DEFSkinOjoCara_R;

		public string EyeBall_L;

		public string DEFSkinOjoCara_L;

		public string DEFNeckTwist02;

		public string PHYSICSPechoTrack_R;

		public string PHYSICSPechoTrack_L;

		public string PHYSICSSCALERPecho_R;

		public string PHYSICSPecho_R;

		public string DEFPecho_R;

		public string PHYSICSPecho_R_001;

		public string DEFPecho_R_001;

		public string PHYSICSPecho_R_002;

		public string DEFPezon_R;

		public string PHYSICSSCALERPecho_L;

		public string PHYSICSPecho_L;

		public string DEFPecho_L;

		public string PHYSICSPecho_L_001;

		public string DEFPecho_L_001;

		public string PHYSICSPecho_L_002;

		public string DEFPezon_L;

		public string DEFSpine01;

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

		public string TavoKneeFix_R;

		public string TavoUpLegFix_R;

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

		public string TavoKneeFix_L;

		public string TavoUpLegFix_L;

		public string DEFPelvis;

		public string DEFPelvisLat_L;

		public string DEFPelvisLat_R;

		public string GlutenAperture_R;

		public string GlutenAperture_L;

		public string AnusRoot;

		public string AnusHole_F;

		public string DEFAnusHole_R_000;

		public string DEFAnusHole_L_000;

		public string AnusHole_B;

		public string AnusHole_R_002;

		public string DEFAnusHole_R_002;

		public string AnusHole_L_002;

		public string DEFAnusHole_L_002;

		public string AnusHole_R_001;

		public string DEFAnusHole_R_001;

		public string AnusHole_L_001;

		public string DEFAnusHole_L_001;

		public string AnusHole_R_003;

		public string DEFAnusHole_R_003;

		public string AnusHole_L_003;

		public string DEFAnusHole_L_003;

		public string AnusInnerHoleRoot;

		public string DEFAnusInnerHole_000;

		public string AnusHoleOutStretchTarget_F;

		public string STRETCHAnusHoleOut_F;

		public string DEFAnusHoleOut_F;

		public string AnusHoleOutStretchTarget_B;

		public string STRETCHAnusHoleOut_B;

		public string DEFAnusHoleOut_B_001;

		public string AnusHoleOutStretchTarget_R_002;

		public string STRETCHAnusHoleOut_R_002;

		public string DEFAnusHoleOut_R_002;

		public string AnusHoleOutStretchTarget_R_001;

		public string STRETCHAnusHoleOut_R_001;

		public string DEFAnusHoleOut_R_001;

		public string AnusHoleOutStretchTarget_R_003;

		public string STRETCHAnusHoleOut_R_003;

		public string DEFAnusHoleOut_R_003;

		public string AnusHoleOutStretchTarget_L_002;

		public string STRETCHAnusHoleOut_L_002;

		public string DEFAnusHoleOut_L_002;

		public string AnusHoleOutStretchTarget_L_001;

		public string STRETCHAnusHoleOut_L_001;

		public string DEFAnusHoleOut_L_001;

		public string AnusHoleOutStretchTarget_L_003;

		public string STRETCHAnusHoleOut_L_003;

		public string DEFAnusHoleOut_L_003;

		public string VagRoot;

		public string VagLabiaRoot;

		public string VagLip_L;

		public string DEFVagLip_L;

		public string VagLip_R;

		public string DEFVagLip_R;

		public string VagLip_L_001;

		public string DEFVagLip_L_001;

		public string VagLip_R_001;

		public string DEFVagLip_R_001;

		public string VagLip_L_002;

		public string DEFVagLip_L_002;

		public string VagLip_R_002;

		public string DEFVagLip_R_002;

		public string VagLip_L_003;

		public string DEFVagLip_L_003;

		public string VagLip_R_003;

		public string DEFVagLip_R_003;

		public string VagLip_L_004;

		public string DEFVagLip_L_004;

		public string VagLip_R_004;

		public string DEFVagLip_R_004;

		public string VagLip_L_005;

		public string DEFVagLip_L_005;

		public string VagLip_R_005;

		public string DEFVagLip_R_005;

		public string VagLip_L_006;

		public string DEFVagLip_L_006;

		public string VagLip_R_006;

		public string DEFVagLip_R_006;

		public string VagLip_B;

		public string VagLipOut_L;

		public string STRETCHVagLipOut_L;

		public string DEFVagLipOut_L;

		public string VagLipOut_R;

		public string STRETCHVagLipOut_R;

		public string DEFVagLipOut_R;

		public string VagLipOut_L_001;

		public string STRETCHVagLipOut_L_001;

		public string DEFVagLipOut_L_001;

		public string VagLipOut_R_001;

		public string STRETCHVagLipOut_R_001;

		public string DEFVagLipOut_R_001;

		public string VagLipOut_L_002;

		public string STRETCHVagLipOut_L_002;

		public string DEFVagLipOut_L_002;

		public string VagLipOut_R_002;

		public string STRETCHVagLipOut_R_002;

		public string DEFVagLipOut_R_002;

		public string VagLipOut_L_003;

		public string STRETCHVagLipOut_L_003;

		public string DEFVagLipOut_L_003;

		public string VagLipOut_R_003;

		public string STRETCHVagLipOut_R_003;

		public string DEFVagLipOut_R_003;

		public string VagLipOut_L_004;

		public string STRETCHVagLipOut_L_004;

		public string DEFVagLipOut_L_004;

		public string VagLipOut_R_004;

		public string STRETCHVagLipOut_R_004;

		public string DEFVagLipOut_R_004;

		public string VagLipOut_L_005;

		public string STRETCHVagLipOut_L_005;

		public string DEFVagLipOut_L_005;

		public string VagLipOut_R_005;

		public string STRETCHVagLipOut_R_005;

		public string DEFVagLipOut_R_005;

		public string VagLipOut_L_006;

		public string STRETCHVagLipOut_L_006;

		public string DEFVagLipOut_L_006;

		public string VagLipOut_R_006;

		public string STRETCHVagLipOut_R_006;

		public string DEFVagLipOut_R_006;

		public string DEFVagClitLipOut_L;

		public string DEFVagClitLipOut_R;

		public string VagHoleRoot;

		public string VagHole_F;

		public string DEFVagHole_R_000;

		public string DEFVagHole_L_000;

		public string VagHole_B;

		public string VagHole_R_001;

		public string DEFVagHole_R_001;

		public string VagHole_L_001;

		public string DEFVagHole_L_001;

		public string VagHole_R_002;

		public string DEFVagHole_R_002;

		public string VagHole_L_002;

		public string DEFVagHole_L_002;

		public string VagHole_R_003;

		public string DEFVagHole_R_003;

		public string VagHole_L_003;

		public string DEFVagHole_L_003;

		public string VagInnerHoleRoot;

		public string DEFVagInnerHole_001;

		public string VagMiddle_001;

		public string DEFVagMiddle_001;

		public string DEFVagUretra;

		public string VagMiddle_000;

		public string DEFVagMiddle_000;

		public string VagMiddle_002;

		public string DEFVagMiddle_002;

		public string VagClitBase;

		public string VagClitBase_001;

		public string DEFVagClitBaseToMiddle;

		public string DEFVagClit_001;

		public string DEFVagClit;

		public string GlutenRoot;

		public string GluteControl_L;

		public string CENTEROFMASSGlute_L;

		public string DAMPERGlute_L;

		public string SCALERGlute_L;

		public string DEFGlute_L;

		public string PHYSICSTrackGlute_L;

		public string GluteControl_R;

		public string CENTEROFMASSGlute_R;

		public string DAMPERGlute_R;

		public string SCALERGlute_R;

		public string DEFGlute_R;

		public string PHYSICSTrackGlute_R;

		public string DEFParpadoSup_L;

		public string DEFParpadoInf_L;

		public string DEFParpadoSup_R;

		public string DEFParpadoInf_R;

		public string LabiosRoot = "LabiosRoot";

		public string LabiosEntrada = "Labios.Closing";

		public string LabioInUp = "Labio_Up.Center";

		public string LabioInDown = "Labio_Down.Center";

		public string LabioInUp_R = "Labio_Up.R";

		public string LabioInUp_L = "Labio_Up.L";

		public string LabioInDown_R = "Labio_Down.R";

		public string LabioInDown_L = "Labio_Down.L";

		public string LabioInSide_R = "Labio.R";

		public string LabioInSide_L = "Labio.L";

		public string LabioOutUp = "Labio_Up_Out.Center";

		public string LabioOutDown = "Labio_Down_Out.Center";

		public string LabioOutUp_R = "Labio_Up_Out.R";

		public string LabioOutUp_L = "Labio_Up_Out.L";

		public string LabioOutDown_R = "Labio_Down_Out.R";

		public string LabioOutDown_L = "Labio_Down_Out.L";

		public string LabioOutSide_R = "Labio_Out.R";

		public string LabioOutSide_L = "Labio_Out.L";

		public string LabioOutSTREUp = "Labio_Up_Out_STRE.Center";

		public string LabioOutSTREDown = "Labio_Down_Out_STRE.Center";

		public string LabioOutSTREUp_R = "Labio_Up_Out_STRE.R";

		public string LabioOutSTREUp_L = "Labio_Up_Out_STRE.L";

		public string LabioOutSTREDown_R = "Labio_Down_Out_STRE.R";

		public string LabioOutSTREDown_L = "Labio_Down_Out_STRE.L";

		public string LabioOutSTRESide_R = "Labio_Out_STRE.R";

		public string LabioOutSTRESide_L = "Labio_Out_STRE.L";

		public string DEFLabioInUp_R = "Labio_Up_DEF.R";

		public string DEFLabioInUp_L = "Labio_Up_DEF.L";

		public string DEFLabioInDown_R = "Labio_Down_DEF.R";

		public string DEFLabioInDown_L = "Labio_Down_DEF.L";

		public string DEFLabioInUp_R_001 = "Labio_Up_DEF.R.001";

		public string DEFLabioInUp_L_001 = "Labio_Up_DEF.L.001";

		public string DEFLabioInDown_R_001 = "Labio_Down_DEF.R.001";

		public string DEFLabioInDown_L_001 = "Labio_Down_DEF.L.001";

		public string DEFLabioOutUp = "Labio_Up_Out_DEF.Center";

		public string DEFLabioOutDown = "Labio_Down_Out_DEF.Center";

		public string DEFLabioOutUp_R = "Labio_Up_Out_DEF.R";

		public string DEFLabioOutUp_L = "Labio_Up_Out_DEF.L";

		public string DEFLabioOutDown_R = "Labio_Down_Out_DEF.R";

		public string DEFLabioOutDown_L = "Labio_Down_Out_DEF.L";

		public string DEFLabioOutSide_R = "Labio_Out_DEF.R";

		public string DEFLabioOutSide_L = "Labio_Out_DEF.L";

		public string TavoNarizSkinScaler = "Tavo_NarizSkin_DEF_SCALER";

		public string TavoNarizSkinPoint = "Tavo_NarizSkin_POINT";

		public string TavoNarizSkinStretched = "Tavo_NarizSkin_DEF_STRETCHED";

		public string TavoNarizSkinTip = "Tavo_NarizSkin_Tip";

		public static List<string> bonesNamesEditor => MapaSingleton<MapaSingletonDeFemaleBones>.instance.bonesNames;

		public static List<string> bonesGroupNamesEditor => MapaSingleton<MapaSingletonDeFemaleBones>.instance.bonesGroupNames;

		public static List<string> fieldNamesEditor => MapaSingleton<MapaSingletonDeFemaleBones>.instance.fieldNames;

		public static List<string> fieldGroupNamesEditor => MapaSingleton<MapaSingletonDeFemaleBones>.instance.fieldGroupNames;

		public string tongue01 => Tongue01;

		public string tongue02 => Tongue02;

		public string tongue03 => Tongue03;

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

		[Obsolete]
		private void AddBoneName(string n, IList<string> target)
		{
			if (string.IsNullOrEmpty(n))
			{
				throw new InvalidOperationException();
			}
			target.Add(n);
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

		public string ObtenerNombreDeHuesoScaler(ParteDelCuerpoHumano parte, Side side)
		{
			if ((uint)side > 2u && (uint)(side - 3) <= 1u)
			{
				throw new ArgumentOutOfRangeException(side.ToString());
			}
			switch (parte)
			{
			case ParteDelCuerpoHumano.pecho:
				return DEFSpine02;
			case ParteDelCuerpoHumano.espalda:
				return DEFSpine02;
			case ParteDelCuerpoHumano.abdomen:
				return DEFSpine01;
			case ParteDelCuerpoHumano.cintura:
				return DEFSpine01;
			case ParteDelCuerpoHumano.caderas:
				return Hip;
			case ParteDelCuerpoHumano.cabeza:
				return Head;
			case ParteDelCuerpoHumano.cuello:
				return DEFNeckTwist01;
			case ParteDelCuerpoHumano.mandibula:
				return JawRoot;
			case ParteDelCuerpoHumano.labios:
				return LabiosRoot;
			case ParteDelCuerpoHumano.bocaInterno:
				return LabiosRoot;
			case ParteDelCuerpoHumano.nariz:
				return TavoNarizSkinScaler;
			case ParteDelCuerpoHumano.mejillas:
				return FacialBone;
			case ParteDelCuerpoHumano.ojos:
				if (side == Side.R)
				{
					return DEFSkinOjoCara_R;
				}
				return DEFSkinOjoCara_L;
			case ParteDelCuerpoHumano.globosOculares:
				if (side == Side.R)
				{
					return DEFSkinOjoCara_R;
				}
				return DEFSkinOjoCara_L;
			case ParteDelCuerpoHumano.cejas:
				return FacialBone;
			case ParteDelCuerpoHumano.cienes:
				return FacialBone;
			case ParteDelCuerpoHumano.frente:
				return FacialBone;
			case ParteDelCuerpoHumano.hombros:
				if (side == Side.R)
				{
					return DEFClavicle_R;
				}
				return DEFClavicle_L;
			case ParteDelCuerpoHumano.axilas:
				if (side == Side.R)
				{
					return DEFClavicle_R;
				}
				return DEFClavicle_L;
			case ParteDelCuerpoHumano.brazos:
				if (side == Side.R)
				{
					return UpperarmTwist01_R;
				}
				return UpperarmTwist01_L;
			case ParteDelCuerpoHumano.anteBrazos:
				if (side == Side.R)
				{
					return ForearmTwist01_R;
				}
				return ForearmTwist01_L;
			case ParteDelCuerpoHumano.manos:
				if (side == Side.R)
				{
					return Hand_R;
				}
				return Hand_L;
			case ParteDelCuerpoHumano.senos:
				if (side == Side.R)
				{
					return PHYSICSSCALERPecho_R;
				}
				return PHYSICSSCALERPecho_L;
			case ParteDelCuerpoHumano.pezones:
				if (side == Side.R)
				{
					return PHYSICSSCALERPecho_R;
				}
				return PHYSICSSCALERPecho_L;
			case ParteDelCuerpoHumano.coxis:
				return Hip;
			case ParteDelCuerpoHumano.vientre:
				return Hip;
			case ParteDelCuerpoHumano.nalgas:
				if (side == Side.R)
				{
					return SCALERGlute_R;
				}
				return SCALERGlute_L;
			case ParteDelCuerpoHumano.vientreBajo:
				return VagRoot;
			case ParteDelCuerpoHumano.labiosVaginales:
				return VagLabiaRoot;
			case ParteDelCuerpoHumano.clitoris:
				return VagClitBase;
			case ParteDelCuerpoHumano.perineo:
				return Hip;
			case ParteDelCuerpoHumano.ano:
				return AnusRoot;
			case ParteDelCuerpoHumano.vag:
				return VagRoot;
			case ParteDelCuerpoHumano.hombligo:
				return Spine01;
			case ParteDelCuerpoHumano.piernas:
				if (side == Side.R)
				{
					return ThighTwist01_R;
				}
				return ThighTwist01_L;
			case ParteDelCuerpoHumano.rodillas:
				if (side == Side.R)
				{
					return Knee_R;
				}
				return Knee_L;
			case ParteDelCuerpoHumano.canillas:
				if (side == Side.R)
				{
					return CalfTwist01_R;
				}
				return CalfTwist01_L;
			case ParteDelCuerpoHumano.pies:
				_ = 2;
				return Foot_R;
			case ParteDelCuerpoHumano.lengua:
				return Tongue03;
			case ParteDelCuerpoHumano.orejas:
				return FacialBone;
			case ParteDelCuerpoHumano.pene:
				return Hip;
			case ParteDelCuerpoHumano.testiculos:
				return Hip;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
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

		[Obsolete]
		private void LoadFieldGroupNames()
		{
			List<string> list = fieldNames;
			HashSet<string> hashSet = new HashSet<string>();
			foreach (string item in list)
			{
				string untilOrEmpty = GetUntilOrEmpty(item, "_");
				if (!string.IsNullOrEmpty(untilOrEmpty) && !hashSet.Contains(untilOrEmpty))
				{
					hashSet.Add(untilOrEmpty);
				}
			}
			m_fieldGroupNames = new List<string>(hashSet);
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
			bool flag = boneName.EndsWith(".001");
			boneGrupo = GetUntilOrEmpty(boneName, ".");
			if (num)
			{
				boneGrupo += "_end";
			}
			if (flag)
			{
				boneGrupo += ".001";
			}
			if (!string.IsNullOrEmpty(boneGrupo) && !m_bonesGroupNames.Contains(boneGrupo))
			{
				m_bonesGroupNames.Add(boneGrupo);
				return true;
			}
			return false;
		}

		[Obsolete]
		private void LoadBonesGroupNames()
		{
			List<string> list = bonesNames;
			HashSet<string> hashSet = new HashSet<string>();
			foreach (string item in list)
			{
				string untilOrEmpty = GetUntilOrEmpty(item, ".");
				if (!string.IsNullOrEmpty(untilOrEmpty) && !hashSet.Contains(untilOrEmpty))
				{
					hashSet.Add(untilOrEmpty);
				}
			}
			m_bonesGroupNames = new List<string>(hashSet);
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
			AddBoneName(DEFClavicle_R, "DEFClavicle_R");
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
			AddBoneName(DEFClavicle_L, "DEFClavicle_L");
			AddBoneName(Ribs_R, "Ribs_R");
			AddBoneName(Ribs_L, "Ribs_L");
			AddBoneName(PeChoBase_R, "PeChoBase_R");
			AddBoneName(DEFPechoBase_R, "DEFPechoBase_R");
			AddBoneName(PeChoBase_L, "PeChoBase_L");
			AddBoneName(DEFPechoBase_L, "DEFPechoBase_L");
			AddBoneName(DEFClavicle_L_001, "DEFClavicle_L_001");
			AddBoneName(DEFClavicle_R_001, "DEFClavicle_R_001");
			AddBoneName(DEFSpine02, "DEFSpine02");
			AddBoneName(NeckTwist01, "NeckTwist01");
			AddBoneName(DEFNeckTwist01, "DEFNeckTwist01");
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
			AddBoneName(DEFSkinOjoCara_R, "DEFSkinOjoCara_R");
			AddBoneName(EyeBall_L, "EyeBall_L");
			AddBoneName(DEFSkinOjoCara_L, "DEFSkinOjoCara_L");
			AddBoneName(DEFNeckTwist02, "DEFNeckTwist02");
			AddBoneName(PHYSICSPechoTrack_R, "PHYSICSPechoTrack_R");
			AddBoneName(PHYSICSPechoTrack_L, "PHYSICSPechoTrack_L");
			AddBoneName(PHYSICSSCALERPecho_R, "PHYSICSSCALERPecho_R");
			AddBoneName(PHYSICSPecho_R, "PHYSICSPecho_R");
			AddBoneName(DEFPecho_R, "DEFPecho_R");
			AddBoneName(PHYSICSPecho_R_001, "PHYSICSPecho_R_001");
			AddBoneName(DEFPecho_R_001, "DEFPecho_R_001");
			AddBoneName(PHYSICSPecho_R_002, "PHYSICSPecho_R_002");
			AddBoneName(DEFPezon_R, "DEFPezon_R");
			AddBoneName(PHYSICSSCALERPecho_L, "PHYSICSSCALERPecho_L");
			AddBoneName(PHYSICSPecho_L, "PHYSICSPecho_L");
			AddBoneName(DEFPecho_L, "DEFPecho_L");
			AddBoneName(PHYSICSPecho_L_001, "PHYSICSPecho_L_001");
			AddBoneName(DEFPecho_L_001, "DEFPecho_L_001");
			AddBoneName(PHYSICSPecho_L_002, "PHYSICSPecho_L_002");
			AddBoneName(DEFPezon_L, "DEFPezon_L");
			AddBoneName(DEFSpine01, "DEFSpine01");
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
			AddBoneName(TavoKneeFix_R, "TavoKneeFix_R");
			AddBoneName(TavoUpLegFix_R, "TavoUpLegFix_R");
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
			AddBoneName(TavoKneeFix_L, "TavoKneeFix_L");
			AddBoneName(TavoUpLegFix_L, "TavoUpLegFix_L");
			AddBoneName(DEFPelvis, "DEFPelvis");
			AddBoneName(DEFPelvisLat_L, "DEFPelvisLat_L");
			AddBoneName(DEFPelvisLat_R, "DEFPelvisLat_R");
			AddBoneName(GlutenAperture_R, "GlutenAperture_R");
			AddBoneName(GlutenAperture_L, "GlutenAperture_L");
			AddBoneName(AnusRoot, "AnusRoot");
			AddBoneName(AnusHole_F, "AnusHole_F");
			AddBoneName(DEFAnusHole_R_000, "DEFAnusHole_R_000");
			AddBoneName(DEFAnusHole_L_000, "DEFAnusHole_L_000");
			AddBoneName(AnusHole_B, "AnusHole_B");
			AddBoneName(AnusHole_R_002, "AnusHole_R_002");
			AddBoneName(DEFAnusHole_R_002, "DEFAnusHole_R_002");
			AddBoneName(AnusHole_L_002, "AnusHole_L_002");
			AddBoneName(DEFAnusHole_L_002, "DEFAnusHole_L_002");
			AddBoneName(AnusHole_R_001, "AnusHole_R_001");
			AddBoneName(DEFAnusHole_R_001, "DEFAnusHole_R_001");
			AddBoneName(AnusHole_L_001, "AnusHole_L_001");
			AddBoneName(DEFAnusHole_L_001, "DEFAnusHole_L_001");
			AddBoneName(AnusHole_R_003, "AnusHole_R_003");
			AddBoneName(DEFAnusHole_R_003, "DEFAnusHole_R_003");
			AddBoneName(AnusHole_L_003, "AnusHole_L_003");
			AddBoneName(DEFAnusHole_L_003, "DEFAnusHole_L_003");
			AddBoneName(AnusInnerHoleRoot, "AnusInnerHoleRoot");
			AddBoneName(DEFAnusInnerHole_000, "DEFAnusInnerHole_000");
			AddBoneName(AnusHoleOutStretchTarget_F, "AnusHoleOutStretchTarget_F");
			AddBoneName(STRETCHAnusHoleOut_F, "STRETCHAnusHoleOut_F");
			AddBoneName(DEFAnusHoleOut_F, "DEFAnusHoleOut_F");
			AddBoneName(AnusHoleOutStretchTarget_B, "AnusHoleOutStretchTarget_B");
			AddBoneName(STRETCHAnusHoleOut_B, "STRETCHAnusHoleOut_B");
			AddBoneName(DEFAnusHoleOut_B_001, "DEFAnusHoleOut_B_001");
			AddBoneName(AnusHoleOutStretchTarget_R_002, "AnusHoleOutStretchTarget_R_002");
			AddBoneName(STRETCHAnusHoleOut_R_002, "STRETCHAnusHoleOut_R_002");
			AddBoneName(DEFAnusHoleOut_R_002, "DEFAnusHoleOut_R_002");
			AddBoneName(AnusHoleOutStretchTarget_R_001, "AnusHoleOutStretchTarget_R_001");
			AddBoneName(STRETCHAnusHoleOut_R_001, "STRETCHAnusHoleOut_R_001");
			AddBoneName(DEFAnusHoleOut_R_001, "DEFAnusHoleOut_R_001");
			AddBoneName(AnusHoleOutStretchTarget_R_003, "AnusHoleOutStretchTarget_R_003");
			AddBoneName(STRETCHAnusHoleOut_R_003, "STRETCHAnusHoleOut_R_003");
			AddBoneName(DEFAnusHoleOut_R_003, "DEFAnusHoleOut_R_003");
			AddBoneName(AnusHoleOutStretchTarget_L_002, "AnusHoleOutStretchTarget_L_002");
			AddBoneName(STRETCHAnusHoleOut_L_002, "STRETCHAnusHoleOut_L_002");
			AddBoneName(DEFAnusHoleOut_L_002, "DEFAnusHoleOut_L_002");
			AddBoneName(AnusHoleOutStretchTarget_L_001, "AnusHoleOutStretchTarget_L_001");
			AddBoneName(STRETCHAnusHoleOut_L_001, "STRETCHAnusHoleOut_L_001");
			AddBoneName(DEFAnusHoleOut_L_001, "DEFAnusHoleOut_L_001");
			AddBoneName(AnusHoleOutStretchTarget_L_003, "AnusHoleOutStretchTarget_L_003");
			AddBoneName(STRETCHAnusHoleOut_L_003, "STRETCHAnusHoleOut_L_003");
			AddBoneName(DEFAnusHoleOut_L_003, "DEFAnusHoleOut_L_003");
			AddBoneName(VagRoot, "VagRoot");
			AddBoneName(VagLabiaRoot, "VagLabiaRoot");
			AddBoneName(VagLip_L, "VagLip_L");
			AddBoneName(DEFVagLip_L, "DEFVagLip_L");
			AddBoneName(VagLip_R, "VagLip_R");
			AddBoneName(DEFVagLip_R, "DEFVagLip_R");
			AddBoneName(VagLip_L_001, "VagLip_L_001");
			AddBoneName(DEFVagLip_L_001, "DEFVagLip_L_001");
			AddBoneName(VagLip_R_001, "VagLip_R_001");
			AddBoneName(DEFVagLip_R_001, "DEFVagLip_R_001");
			AddBoneName(VagLip_L_002, "VagLip_L_002");
			AddBoneName(DEFVagLip_L_002, "DEFVagLip_L_002");
			AddBoneName(VagLip_R_002, "VagLip_R_002");
			AddBoneName(DEFVagLip_R_002, "DEFVagLip_R_002");
			AddBoneName(VagLip_L_003, "VagLip_L_003");
			AddBoneName(DEFVagLip_L_003, "DEFVagLip_L_003");
			AddBoneName(VagLip_R_003, "VagLip_R_003");
			AddBoneName(DEFVagLip_R_003, "DEFVagLip_R_003");
			AddBoneName(VagLip_L_004, "VagLip_L_004");
			AddBoneName(DEFVagLip_L_004, "DEFVagLip_L_004");
			AddBoneName(VagLip_R_004, "VagLip_R_004");
			AddBoneName(DEFVagLip_R_004, "DEFVagLip_R_004");
			AddBoneName(VagLip_L_005, "VagLip_L_005");
			AddBoneName(DEFVagLip_L_005, "DEFVagLip_L_005");
			AddBoneName(VagLip_R_005, "VagLip_R_005");
			AddBoneName(DEFVagLip_R_005, "DEFVagLip_R_005");
			AddBoneName(VagLip_L_006, "VagLip_L_006");
			AddBoneName(DEFVagLip_L_006, "DEFVagLip_L_006");
			AddBoneName(VagLip_R_006, "VagLip_R_006");
			AddBoneName(DEFVagLip_R_006, "DEFVagLip_R_006");
			AddBoneName(VagLip_B, "VagLip_B");
			AddBoneName(VagLipOut_L, "VagLipOut_L");
			AddBoneName(STRETCHVagLipOut_L, "STRETCHVagLipOut_L");
			AddBoneName(DEFVagLipOut_L, "DEFVagLipOut_L");
			AddBoneName(VagLipOut_R, "VagLipOut_R");
			AddBoneName(STRETCHVagLipOut_R, "STRETCHVagLipOut_R");
			AddBoneName(DEFVagLipOut_R, "DEFVagLipOut_R");
			AddBoneName(VagLipOut_L_001, "VagLipOut_L_001");
			AddBoneName(STRETCHVagLipOut_L_001, "STRETCHVagLipOut_L_001");
			AddBoneName(DEFVagLipOut_L_001, "DEFVagLipOut_L_001");
			AddBoneName(VagLipOut_R_001, "VagLipOut_R_001");
			AddBoneName(STRETCHVagLipOut_R_001, "STRETCHVagLipOut_R_001");
			AddBoneName(DEFVagLipOut_R_001, "DEFVagLipOut_R_001");
			AddBoneName(VagLipOut_L_002, "VagLipOut_L_002");
			AddBoneName(STRETCHVagLipOut_L_002, "STRETCHVagLipOut_L_002");
			AddBoneName(DEFVagLipOut_L_002, "DEFVagLipOut_L_002");
			AddBoneName(VagLipOut_R_002, "VagLipOut_R_002");
			AddBoneName(STRETCHVagLipOut_R_002, "STRETCHVagLipOut_R_002");
			AddBoneName(DEFVagLipOut_R_002, "DEFVagLipOut_R_002");
			AddBoneName(VagLipOut_L_003, "VagLipOut_L_003");
			AddBoneName(STRETCHVagLipOut_L_003, "STRETCHVagLipOut_L_003");
			AddBoneName(DEFVagLipOut_L_003, "DEFVagLipOut_L_003");
			AddBoneName(VagLipOut_R_003, "VagLipOut_R_003");
			AddBoneName(STRETCHVagLipOut_R_003, "STRETCHVagLipOut_R_003");
			AddBoneName(DEFVagLipOut_R_003, "DEFVagLipOut_R_003");
			AddBoneName(VagLipOut_L_004, "VagLipOut_L_004");
			AddBoneName(STRETCHVagLipOut_L_004, "STRETCHVagLipOut_L_004");
			AddBoneName(DEFVagLipOut_L_004, "DEFVagLipOut_L_004");
			AddBoneName(VagLipOut_R_004, "VagLipOut_R_004");
			AddBoneName(STRETCHVagLipOut_R_004, "STRETCHVagLipOut_R_004");
			AddBoneName(DEFVagLipOut_R_004, "DEFVagLipOut_R_004");
			AddBoneName(VagLipOut_L_005, "VagLipOut_L_005");
			AddBoneName(STRETCHVagLipOut_L_005, "STRETCHVagLipOut_L_005");
			AddBoneName(DEFVagLipOut_L_005, "DEFVagLipOut_L_005");
			AddBoneName(VagLipOut_R_005, "VagLipOut_R_005");
			AddBoneName(STRETCHVagLipOut_R_005, "STRETCHVagLipOut_R_005");
			AddBoneName(DEFVagLipOut_R_005, "DEFVagLipOut_R_005");
			AddBoneName(VagLipOut_L_006, "VagLipOut_L_006");
			AddBoneName(STRETCHVagLipOut_L_006, "STRETCHVagLipOut_L_006");
			AddBoneName(DEFVagLipOut_L_006, "DEFVagLipOut_L_006");
			AddBoneName(VagLipOut_R_006, "VagLipOut_R_006");
			AddBoneName(STRETCHVagLipOut_R_006, "STRETCHVagLipOut_R_006");
			AddBoneName(DEFVagLipOut_R_006, "DEFVagLipOut_R_006");
			AddBoneName(DEFVagClitLipOut_L, "DEFVagClitLipOut_L");
			AddBoneName(DEFVagClitLipOut_R, "DEFVagClitLipOut_R");
			AddBoneName(VagHoleRoot, "VagHoleRoot");
			AddBoneName(VagHole_F, "VagHole_F");
			AddBoneName(DEFVagHole_R_000, "DEFVagHole_R_000");
			AddBoneName(DEFVagHole_L_000, "DEFVagHole_L_000");
			AddBoneName(VagHole_B, "VagHole_B");
			AddBoneName(VagHole_R_001, "VagHole_R_001");
			AddBoneName(DEFVagHole_R_001, "DEFVagHole_R_001");
			AddBoneName(VagHole_L_001, "VagHole_L_001");
			AddBoneName(DEFVagHole_L_001, "DEFVagHole_L_001");
			AddBoneName(VagHole_R_002, "VagHole_R_002");
			AddBoneName(DEFVagHole_R_002, "DEFVagHole_R_002");
			AddBoneName(VagHole_L_002, "VagHole_L_002");
			AddBoneName(DEFVagHole_L_002, "DEFVagHole_L_002");
			AddBoneName(VagHole_R_003, "VagHole_R_003");
			AddBoneName(DEFVagHole_R_003, "DEFVagHole_R_003");
			AddBoneName(VagHole_L_003, "VagHole_L_003");
			AddBoneName(DEFVagHole_L_003, "DEFVagHole_L_003");
			AddBoneName(VagInnerHoleRoot, "VagInnerHoleRoot");
			AddBoneName(DEFVagInnerHole_001, "DEFVagInnerHole_001");
			AddBoneName(VagMiddle_001, "VagMiddle_001");
			AddBoneName(DEFVagMiddle_001, "DEFVagMiddle_001");
			AddBoneName(DEFVagUretra, "DEFVagUretra");
			AddBoneName(VagMiddle_000, "VagMiddle_000");
			AddBoneName(DEFVagMiddle_000, "DEFVagMiddle_000");
			AddBoneName(VagMiddle_002, "VagMiddle_002");
			AddBoneName(DEFVagMiddle_002, "DEFVagMiddle_002");
			AddBoneName(VagClitBase, "VagClitBase");
			AddBoneName(VagClitBase_001, "VagClitBase_001");
			AddBoneName(DEFVagClitBaseToMiddle, "DEFVagClitBaseToMiddle");
			AddBoneName(DEFVagClit_001, "DEFVagClit_001");
			AddBoneName(DEFVagClit, "DEFVagClit");
			AddBoneName(GlutenRoot, "GlutenRoot");
			AddBoneName(GluteControl_L, "GluteControl_L");
			AddBoneName(CENTEROFMASSGlute_L, "CENTEROFMASSGlute_L");
			AddBoneName(DAMPERGlute_L, "DAMPERGlute_L");
			AddBoneName(SCALERGlute_L, "SCALERGlute_L");
			AddBoneName(DEFGlute_L, "DEFGlute_L");
			AddBoneName(PHYSICSTrackGlute_L, "PHYSICSTrackGlute_L");
			AddBoneName(GluteControl_R, "GluteControl_R");
			AddBoneName(CENTEROFMASSGlute_R, "CENTEROFMASSGlute_R");
			AddBoneName(DAMPERGlute_R, "DAMPERGlute_R");
			AddBoneName(SCALERGlute_R, "SCALERGlute_R");
			AddBoneName(DEFGlute_R, "DEFGlute_R");
			AddBoneName(PHYSICSTrackGlute_R, "PHYSICSTrackGlute_R");
			AddBoneName(DEFParpadoSup_L, "DEFParpadoSup_L");
			AddBoneName(DEFParpadoInf_L, "DEFParpadoInf_L");
			AddBoneName(DEFParpadoSup_R, "DEFParpadoSup_R");
			AddBoneName(DEFParpadoInf_R, "DEFParpadoInf_R");
			AddBoneName(LabiosRoot, "LabiosRoot");
			AddBoneName(LabiosEntrada, "LabiosEntrada");
			AddBoneName(LabioInUp, "LabioInUp");
			AddBoneName(LabioInDown, "LabioInDown");
			AddBoneName(LabioInUp_R, "LabioInUp_R");
			AddBoneName(LabioInUp_L, "LabioInUp_L");
			AddBoneName(LabioInDown_R, "LabioInDown_R");
			AddBoneName(LabioInDown_L, "LabioInDown_L");
			AddBoneName(LabioInSide_R, "LabioInSide_R");
			AddBoneName(LabioInSide_L, "LabioInSide_L");
			AddBoneName(LabioOutUp, "LabioOutUp");
			AddBoneName(LabioOutDown, "LabioOutDown");
			AddBoneName(LabioOutUp_R, "LabioOutUp_R");
			AddBoneName(LabioOutUp_L, "LabioOutUp_L");
			AddBoneName(LabioOutDown_R, "LabioOutDown_R");
			AddBoneName(LabioOutDown_L, "LabioOutDown_L");
			AddBoneName(LabioOutSide_R, "LabioOutSide_R");
			AddBoneName(LabioOutSide_L, "LabioOutSide_L");
			AddBoneName(LabioOutSTREUp, "LabioOutSTREUp");
			AddBoneName(LabioOutSTREDown, "LabioOutSTREDown");
			AddBoneName(LabioOutSTREUp_R, "LabioOutSTREUp_R");
			AddBoneName(LabioOutSTREUp_L, "LabioOutSTREUp_L");
			AddBoneName(LabioOutSTREDown_R, "LabioOutSTREDown_R");
			AddBoneName(LabioOutSTREDown_L, "LabioOutSTREDown_L");
			AddBoneName(LabioOutSTRESide_R, "LabioOutSTRESide_R");
			AddBoneName(LabioOutSTRESide_L, "LabioOutSTRESide_L");
			AddBoneName(DEFLabioInUp_R, "DEFLabioInUp_R");
			AddBoneName(DEFLabioInUp_L, "DEFLabioInUp_L");
			AddBoneName(DEFLabioInDown_R, "DEFLabioInDown_R");
			AddBoneName(DEFLabioInDown_L, "DEFLabioInDown_L");
			AddBoneName(DEFLabioInUp_R_001, "DEFLabioInUp_R_001");
			AddBoneName(DEFLabioInUp_L_001, "DEFLabioInUp_L_001");
			AddBoneName(DEFLabioInDown_R_001, "DEFLabioInDown_R_001");
			AddBoneName(DEFLabioInDown_L_001, "DEFLabioInDown_L_001");
			AddBoneName(DEFLabioOutUp, "DEFLabioOutUp");
			AddBoneName(DEFLabioOutDown, "DEFLabioOutDown");
			AddBoneName(DEFLabioOutUp_R, "DEFLabioOutUp_R");
			AddBoneName(DEFLabioOutUp_L, "DEFLabioOutUp_L");
			AddBoneName(DEFLabioOutDown_R, "DEFLabioOutDown_R");
			AddBoneName(DEFLabioOutDown_L, "DEFLabioOutDown_L");
			AddBoneName(DEFLabioOutSide_R, "DEFLabioOutSide_R");
			AddBoneName(DEFLabioOutSide_L, "DEFLabioOutSide_L");
			AddBoneName(TavoNarizSkinScaler, "TavoNarizSkinScaler");
			AddBoneName(TavoNarizSkinPoint, "TavoNarizSkinPoint");
			AddBoneName(TavoNarizSkinStretched, "TavoNarizSkinStretched");
			AddBoneName(TavoNarizSkinTip, "TavoNarizSkinTip");
		}
	}
}
