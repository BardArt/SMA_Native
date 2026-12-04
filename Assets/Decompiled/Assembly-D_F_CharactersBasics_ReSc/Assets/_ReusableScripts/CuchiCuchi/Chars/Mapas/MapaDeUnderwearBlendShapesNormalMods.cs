using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Mapas
{
	[CreateAssetMenu(fileName = "MapaDeUnderwearBlendShapesNormalMods", menuName = "Objetos/Mapas/Singletones/Mapa De Underwear BlendShapes Normal Mods")]
	public class MapaDeUnderwearBlendShapesNormalMods : MapaSingletonDeValores<MapaDeUnderwearBlendShapesNormalMods, float>, IMapaDeFemaleBlendShapes<float>, IMapaDeFemaleVagHoleBlendShapes<float>, IMapaDeFemaleVAnusHoleBlendShapes<float>
	{
		[Range(0f, 1f)]
		public float FACE_Eye_Almond_Inner_p;

		[Range(0f, 1f)]
		public float FACE_Eye_Almond_Inner_n;

		[Range(0f, 1f)]
		public float FACE_Eye_Crows_Feet;

		[Range(0f, 1f)]
		public float FACE_Eye_Double_eyelid_type_n;

		[Range(0f, 1f)]
		public float FACE_Eye_Double_eyelid_type_p;

		[Range(0f, 1f)]
		public float FACE_Eye_DownTurned_Eye;

		[Range(0f, 1f)]
		public float FACE_Eye_Height_Inner_n;

		[Range(0f, 1f)]
		public float FACE_Eye_Height_Inner_p;

		[Range(0f, 1f)]
		public float FACE_Eye_Height_Outer_n;

		[Range(0f, 1f)]
		public float FACE_Eye_Height_Outer_p;

		[Range(0f, 1f)]
		public float FACE_Eye_Inner_Depth_n;

		[Range(0f, 1f)]
		public float FACE_Eye_Inner_Depth_p;

		[Range(0f, 1f)]
		public float FACE_Eye_Lacrimals_Pinch_n;

		[Range(0f, 1f)]
		public float FACE_Eye_Lacrimals_Pinch_p;

		[Range(0f, 1f)]
		public float FACE_Eye_Lower_Eyelashes_Length;

		[Range(0f, 1f)]
		public float FACE_Eye_Round;

		[Range(0f, 1f)]
		public float FACE_Eye_Thin;

		[Range(0f, 1f)]
		public float FACE_Eye_Upper_Eyelashes_Length;

		[Range(0f, 1f)]
		public float FACE_Eye_Wrinkle_Inner_n;

		[Range(0f, 1f)]
		public float FACE_Eye_Wrinkle_Inner_p;

		[Range(0f, 1f)]
		public float FACE_Eyelid_Bottom_Define;

		[Range(0f, 1f)]
		public float FACE_Eyelid_Bottom_Out_Height_n;

		[Range(0f, 1f)]
		public float FACE_Eyelid_Bottom_Out_Height_p;

		[Range(0f, 1f)]
		public float FACE_Eyelid_Heavy;

		[Range(0f, 1f)]
		public float FACE_Eyelid_Lower_Height_n;

		[Range(0f, 1f)]
		public float FACE_Eyelid_Lower_Height_p;

		[Range(0f, 1f)]
		public float FACE_Eyelid_Smooth_n;

		[Range(0f, 1f)]
		public float FACE_Eyelid_Smooth_p;

		[Range(0f, 1f)]
		public float FACE_Eyelid_Top_Flat;

		[Range(0f, 1f)]
		public float FACE_Eyelid_Top_In_Height_n;

		[Range(0f, 1f)]
		public float FACE_Eyelid_Top_In_Height_p;

		[Range(0f, 1f)]
		public float FACE_Eyelid_Upper_Height_n;

		[Range(0f, 1f)]
		public float FACE_Eyelid_Upper_Height_p;

		[Range(0f, 1f)]
		public float FACE_Cheek_Bones_Bulge;

		[Range(0f, 1f)]
		public float FACE_Cheek_Bones_Height_n;

		[Range(0f, 1f)]
		public float FACE_Cheek_Bones_Height_p;

		[Range(0f, 1f)]
		public float FACE_Cheek_Bones_Size_p;

		[Range(0f, 1f)]
		public float FACE_Cheek_Bones_Size_n;

		[Range(0f, 1f)]
		public float FACE_Cheek_Depth_p;

		[Range(0f, 1f)]
		public float FACE_Cheek_Depth_n;

		[Range(0f, 1f)]
		public float FACE_Cheek_Dimple_Crease;

		[Range(0f, 1f)]
		public float FACE_Cheek_Face_Flat_p;

		[Range(0f, 1f)]
		public float FACE_Cheek_Face_Flat_n;

		[Range(0f, 1f)]
		public float FACE_Cheek_Mouth_Sphincter;

		[Range(0f, 1f)]
		public float FACE_Cheek_Sink;

		[Range(0f, 1f)]
		public float FACE_Crease_Inner_Cheek;

		[Range(0f, 1f)]
		public float FACE_Crease_Lower_Cheek;

		[Range(0f, 1f)]
		public float FACE_Nose_Aquiline_nose;

		[Range(0f, 1f)]
		public float FACE_Nose_Bridge_Depth_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Bridge_Depth_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Bridge_Flatten;

		[Range(0f, 1f)]
		public float FACE_Nose_Bridge_Height_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Bridge_Height_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Bridge_Skew_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Bridge_Skew_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Bridge_Slope_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Bridge_Slope_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Bump_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Bump_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Chisel_Nose_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Chisel_Nose_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Dorsal_Hump;

		[Range(0f, 1f)]
		public float FACE_Nose_Flat;

		[Range(0f, 1f)]
		public float FACE_Nose_Philtrum_Concave_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Philtrum_Concave_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Pinch_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Pinch_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Ridge_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Ridge_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Ridge_Width_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Ridge_Width_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Scale;

		[Range(0f, 1f)]
		public float FACE_Nose_Septum_Depth;

		[Range(0f, 1f)]
		public float FACE_Nose_Septum_Height_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Septum_Height_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Septum_Width_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Septum_Width_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Tip_Depth_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Tip_Depth_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Tip_Flat;

		[Range(0f, 1f)]
		public float FACE_Nose_Tip_Height_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Tip_Height_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Tip_Round;

		[Range(0f, 1f)]
		public float FACE_Nose_Tip_Slope_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Tip_Slope_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Tip_Tone_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Tip_Tone_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Tip_Width_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Tip_Width_n;

		[Range(0f, 1f)]
		public float FACE_Nose_Twist_p;

		[Range(0f, 1f)]
		public float FACE_Nose_Twist_n;

		[Range(0f, 1f)]
		public float FACE_Nostril_Angle_p;

		[Range(0f, 1f)]
		public float FACE_Nostril_Angle_n;

		[Range(0f, 1f)]
		public float FACE_Nostril_Depth_n;

		[Range(0f, 1f)]
		public float FACE_Nostril_Flesh_Size_p;

		[Range(0f, 1f)]
		public float FACE_Nostril_Flesh_Size_n;

		[Range(0f, 1f)]
		public float FACE_Nostril_Height_p;

		[Range(0f, 1f)]
		public float FACE_Nostril_Height_n;

		[Range(0f, 1f)]
		public float FACE_Nostril_Scale_p;

		[Range(0f, 1f)]
		public float FACE_Nostril_Scale_n;

		[Range(0f, 1f)]
		public float FACE_Nostril_Type_A_p;

		[Range(0f, 1f)]
		public float FACE_Nostril_Type_A_n;

		[Range(0f, 1f)]
		public float FACE_Nostrils_Width_p;

		[Range(0f, 1f)]
		public float FACE_Nostrils_Width_n;

		[Range(0f, 1f)]
		public float FACE_Lip_Edge_Define_p;

		[Range(0f, 1f)]
		public float FACE_Lip_Edge_Define_n;

		[Range(0f, 1f)]
		public float FACE_Lip_Lower_Depth;

		[Range(0f, 1f)]
		public float FACE_Lip_Lower_Size_p;

		[Range(0f, 1f)]
		public float FACE_Lip_Lower_Size_n;

		[Range(0f, 1f)]
		public float FACE_Lip_Lower_Width_p;

		[Range(0f, 1f)]
		public float FACE_Lip_Lower_Width_n;

		[Range(0f, 1f)]
		public float FACE_Lip_Tone_p;

		[Range(0f, 1f)]
		public float FACE_Lip_Tone_n;

		[Range(0f, 1f)]
		public float FACE_Lip_Top_Peak_p;

		[Range(0f, 1f)]
		public float FACE_Lip_Top_Peak_n;

		[Range(0f, 1f)]
		public float FACE_Lip_Upper_Curves_p;

		[Range(0f, 1f)]
		public float FACE_Lip_Upper_Curves_n;

		[Range(0f, 1f)]
		public float FACE_Lip_Upper_Lip_Groove_Angle_p;

		[Range(0f, 1f)]
		public float FACE_Lip_Upper_Lip_Groove_Angle_n;

		[Range(0f, 1f)]
		public float FACE_Lip_Upper_Lip_Groove_Depth;

		[Range(0f, 1f)]
		public float FACE_Lip_Upper_Lip_Groove_Tone_n;

		[Range(0f, 1f)]
		public float FACE_Lip_Upper_Lip_Groove_Tone_p;

		[Range(0f, 1f)]
		public float FACE_Lip_Upper_Lip_Groove_Width_p;

		[Range(0f, 1f)]
		public float FACE_Lip_Upper_Lip_Groove_Width_n;

		[Range(0f, 1f)]
		public float FACE_Lip_Upper_Lip_Middle_Fill;

		[Range(0f, 1f)]
		public float FACE_Lip_Upper_Size_p;

		[Range(0f, 1f)]
		public float FACE_Lip_Upper_Size_n;

		[Range(0f, 1f)]
		public float FACE_Lips_Heart;

		[Range(0f, 1f)]
		public float FACE_Mouth_Angle_p;

		[Range(0f, 1f)]
		public float FACE_Mouth_Angle_n;

		[Range(0f, 1f)]
		public float FACE_Mouth_Corner_Of_The_Mouth_p;

		[Range(0f, 1f)]
		public float FACE_Mouth_Corner_Of_The_Mouth_n;

		[Range(0f, 1f)]
		public float FACE_Mouth_Curves_p;

		[Range(0f, 1f)]
		public float FACE_Mouth_Curves_n;

		[Range(0f, 1f)]
		public float FACE_Mouth_Width_p;

		[Range(0f, 1f)]
		public float FACE_Mouth_Width_n;

		[Range(0f, 1f)]
		public float FACE_Brow__Wrinkle;

		[Range(0f, 1f)]
		public float FACE_Brow_Lower_n;

		[Range(0f, 1f)]
		public float FACE_Brow_Lower_p;

		[Range(0f, 1f)]
		public float FACE_Brow_Near_Brown_n;

		[Range(0f, 1f)]
		public float FACE_Brow_Near_Brown_p;

		[Range(0f, 1f)]
		public float FACE_Brow_Width_p;

		[Range(0f, 1f)]
		public float FACE_Brow_Width_n;

		[Range(0f, 1f)]
		public float FACE_Brown_Angle_p;

		[Range(0f, 1f)]
		public float FACE_Brown_Angle_n;

		[Range(0f, 1f)]
		public float FACE_Brown_Depth_p;

		[Range(0f, 1f)]
		public float FACE_Brown_Depth_n;

		[Range(0f, 1f)]
		public float FACE_Chin__Width;

		[Range(0f, 1f)]
		public float FACE_Chin_Cleft;

		[Range(0f, 1f)]
		public float FACE_Chin_Crease_p;

		[Range(0f, 1f)]
		public float FACE_Chin_Crease_n;

		[Range(0f, 1f)]
		public float FACE_Chin_Depth_p;

		[Range(0f, 1f)]
		public float FACE_Chin_Depth_n;

		[Range(0f, 1f)]
		public float FACE_Chin_Length_p;

		[Range(0f, 1f)]
		public float FACE_Chin_Length_n;

		[Range(0f, 1f)]
		public float FACE_Chin_Recede_p;

		[Range(0f, 1f)]
		public float FACE_Chin_Recede_n;

		[Range(0f, 1f)]
		public float FACE_Chin_Square_p;

		[Range(0f, 1f)]
		public float FACE_Chin_Square_n;

		[Range(0f, 1f)]
		public float FACE_Jaw_Angle_p;

		[Range(0f, 1f)]
		public float FACE_Jaw_Angle_n;

		[Range(0f, 1f)]
		public float FACE_Jaw_Corner_Width_p;

		[Range(0f, 1f)]
		public float FACE_Jaw_Corner_Width_n;

		[Range(0f, 1f)]
		public float FACE_Jaw_Curve_p;

		[Range(0f, 1f)]
		public float FACE_Jaw_Curve_n;

		[Range(0f, 1f)]
		public float FACE_Jaw_Define;

		[Range(0f, 1f)]
		public float FACE_Jaw_Line_Depth_p;

		[Range(0f, 1f)]
		public float FACE_Jaw_Line_Depth_n;

		[Range(0f, 1f)]
		public float FACE_Jaw_Size_p;

		[Range(0f, 1f)]
		public float FACE_Jaw_Size_n;

		[Range(0f, 1f)]
		public float FACE_Sharp_Chin;

		[Range(0f, 1f)]
		public float FACE_Heart_p;

		[Range(0f, 1f)]
		public float FACE_Heart_n;

		[Range(0f, 1f)]
		public float FACE_Narrow_p;

		[Range(0f, 1f)]
		public float FACE_Narrow_n;

		[Range(0f, 1f)]
		public float FACE_Old;

		[Range(0f, 1f)]
		public float FACE_Round_p;

		[Range(0f, 1f)]
		public float FACE_Round_n;

		[Range(0f, 1f)]
		public float FACE_Square_p;

		[Range(0f, 1f)]
		public float FACE_Square_n;

		[Range(0f, 1f)]
		public float FACE_Young;

		[Range(0f, 1f)]
		public float BODY_Niple_OutSize_p;

		[Range(0f, 1f)]
		public float BODY_Niple_OutSize_n;

		[Range(0f, 1f)]
		public float BODY_Niple_Punta_Definicion;

		[Range(0f, 1f)]
		public float BODY_Niple_Base_Definicion;

		[Range(0f, 1f)]
		public float BODY_VagLav_Ancho_Bajos;

		[Range(0f, 1f)]
		public float BODY_VagLav_Ancho_Medios;

		[Range(0f, 1f)]
		public float BODY_VagLav_Ancho_Altos;

		[Range(0f, 1f)]
		public float BODY_VagLav_Altura_p;

		[Range(0f, 1f)]
		public float BODY_VagLav_Altura_n;

		[Range(0f, 1f)]
		public float BODY_VagLav_Close_l;

		[Range(0f, 1f)]
		public float BODY_VagLav_Close_r;

		[Range(0f, 1f)]
		public float BODY_VagLav_Open_l;

		[Range(0f, 1f)]
		public float BODY_VagLav_Open_r;

		[Range(0f, 1f)]
		public float BODY_VagLav_AnchoDentro_Bajos;

		[Range(0f, 1f)]
		public float BODY_VagLav_AnchoDentro_Medios;

		[Range(0f, 1f)]
		public float BODY_VagLav_AnchoDentro_Altos;

		[Range(0f, 1f)]
		public float BODY_VagLav_Irregularidad_a;

		[Range(0f, 1f)]
		public float BODY_VagLav_Irregularidad_b;

		[Range(0f, 1f)]
		public float BODY_VagLav_Irregularidad_c;

		[Range(0f, 1f)]
		public float BODY_VagLav_Desgaste;

		[Range(0f, 1f)]
		public float BODY_VagHole_Contraste_p;

		[Range(0f, 1f)]
		public float BODY_VagHole_Contraste_n;

		[Range(0f, 1f)]
		public float BODY_VagHole_Irregularidad_a;

		[Range(0f, 1f)]
		public float BODY_VagHole_Irregularidad_b;

		[Range(0f, 1f)]
		public float BODY_VagHole_Irregularidad_c;

		[Range(0f, 1f)]
		public float BODY_VagHole_Abierto;

		[Range(0f, 1f)]
		public float BODY_VagHole_Cerrado;

		[Range(0f, 1f)]
		public float BODY_AnusHole_Irregularidad_a;

		[Range(0f, 1f)]
		public float BODY_AnusHole_Irregularidad_b;

		[Range(0f, 1f)]
		public float BODY_AnusHole_Irregularidad_c;

		[Range(0f, 1f)]
		public float BODY_AnusHole_Arrugas;

		[Range(0f, 1f)]
		public float BODY_AnusHole_Irregularidad_d;

		[Range(0f, 1f)]
		public float BODY_AnusHole_Profundidad;

		[Range(0f, 1f)]
		public float BODY_Vag_Anus_Coneccion;

		[Range(0f, 1f)]
		public float BODY_Fat_p = 1f;

		[Range(0f, 1f)]
		public float BODY_Fat_n = 1f;

		[Range(0f, 1f)]
		public float FACE_Fente_Ancho_pn = 1f;

		[Range(0f, 1f)]
		public float FACE_Fente_Adelante_pn = 1f;

		[Range(0f, 1f)]
		public float PEZON_tipo_Zero = -1f;

		[Header("Editor Tools")]
		[SerializeField]
		[Range(0f, 1f)]
		private float m_valorParaReemplazarTodos;

		[SerializeField]
		[ConstraintType(typeof(IMapaDeFemaleBlendShapes<float>))]
		private Object m_CopiarValoresDe;

		float IMapaDeFemaleBlendShapes<float>.BODY_Fat_p => BODY_Fat_p;

		float IMapaDeFemaleBlendShapes<float>.BODY_Fat_n => BODY_Fat_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Almond_Inner_p => FACE_Eye_Almond_Inner_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Almond_Inner_n => FACE_Eye_Almond_Inner_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Crows_Feet => FACE_Eye_Crows_Feet;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Double_eyelid_type_n => FACE_Eye_Double_eyelid_type_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Double_eyelid_type_p => FACE_Eye_Double_eyelid_type_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_DownTurned_Eye => FACE_Eye_DownTurned_Eye;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Height_Inner_n => FACE_Eye_Height_Inner_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Height_Inner_p => FACE_Eye_Height_Inner_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Height_Outer_n => FACE_Eye_Height_Outer_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Height_Outer_p => FACE_Eye_Height_Outer_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Inner_Depth_n => FACE_Eye_Inner_Depth_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Inner_Depth_p => FACE_Eye_Inner_Depth_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Lacrimals_Pinch_n => FACE_Eye_Lacrimals_Pinch_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Lacrimals_Pinch_p => FACE_Eye_Lacrimals_Pinch_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Lower_Eyelashes_Length => FACE_Eye_Lower_Eyelashes_Length;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Round => FACE_Eye_Round;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Thin => FACE_Eye_Thin;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Upper_Eyelashes_Length => FACE_Eye_Upper_Eyelashes_Length;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Wrinkle_Inner_n => FACE_Eye_Wrinkle_Inner_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eye_Wrinkle_Inner_p => FACE_Eye_Wrinkle_Inner_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eyelid_Bottom_Define => FACE_Eyelid_Bottom_Define;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eyelid_Bottom_Out_Height_n => FACE_Eyelid_Bottom_Out_Height_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eyelid_Bottom_Out_Height_p => FACE_Eyelid_Bottom_Out_Height_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eyelid_Heavy => FACE_Eyelid_Heavy;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eyelid_Lower_Height_n => FACE_Eyelid_Lower_Height_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eyelid_Lower_Height_p => FACE_Eyelid_Lower_Height_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eyelid_Smooth_n => FACE_Eyelid_Smooth_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eyelid_Smooth_p => FACE_Eyelid_Smooth_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eyelid_Top_Flat => FACE_Eyelid_Top_Flat;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eyelid_Top_In_Height_n => FACE_Eyelid_Top_In_Height_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eyelid_Top_In_Height_p => FACE_Eyelid_Top_In_Height_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eyelid_Upper_Height_n => FACE_Eyelid_Upper_Height_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Eyelid_Upper_Height_p => FACE_Eyelid_Upper_Height_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Cheek_Bones_Bulge => FACE_Cheek_Bones_Bulge;

		float IMapaDeFemaleBlendShapes<float>.FACE_Cheek_Bones_Height_n => FACE_Cheek_Bones_Height_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Cheek_Bones_Height_p => FACE_Cheek_Bones_Height_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Cheek_Bones_Size_p => FACE_Cheek_Bones_Size_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Cheek_Bones_Size_n => FACE_Cheek_Bones_Size_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Cheek_Depth_p => FACE_Cheek_Depth_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Cheek_Depth_n => FACE_Cheek_Depth_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Cheek_Dimple_Crease => FACE_Cheek_Dimple_Crease;

		float IMapaDeFemaleBlendShapes<float>.FACE_Cheek_Face_Flat_p => FACE_Cheek_Face_Flat_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Cheek_Face_Flat_n => FACE_Cheek_Face_Flat_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Cheek_Mouth_Sphincter => FACE_Cheek_Mouth_Sphincter;

		float IMapaDeFemaleBlendShapes<float>.FACE_Cheek_Sink => FACE_Cheek_Sink;

		float IMapaDeFemaleBlendShapes<float>.FACE_Crease_Inner_Cheek => FACE_Crease_Inner_Cheek;

		float IMapaDeFemaleBlendShapes<float>.FACE_Crease_Lower_Cheek => FACE_Crease_Lower_Cheek;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Aquiline_nose => FACE_Nose_Aquiline_nose;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Bridge_Depth_p => FACE_Nose_Bridge_Depth_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Bridge_Depth_n => FACE_Nose_Bridge_Depth_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Bridge_Flatten => FACE_Nose_Bridge_Flatten;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Bridge_Height_p => FACE_Nose_Bridge_Height_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Bridge_Height_n => FACE_Nose_Bridge_Height_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Bridge_Skew_p => FACE_Nose_Bridge_Skew_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Bridge_Skew_n => FACE_Nose_Bridge_Skew_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Bridge_Slope_p => FACE_Nose_Bridge_Slope_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Bridge_Slope_n => FACE_Nose_Bridge_Slope_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Bump_p => FACE_Nose_Bump_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Bump_n => FACE_Nose_Bump_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Chisel_Nose_n => FACE_Nose_Chisel_Nose_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Chisel_Nose_p => FACE_Nose_Chisel_Nose_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Dorsal_Hump => FACE_Nose_Dorsal_Hump;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Flat => FACE_Nose_Flat;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Philtrum_Concave_p => FACE_Nose_Philtrum_Concave_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Philtrum_Concave_n => FACE_Nose_Philtrum_Concave_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Pinch_p => FACE_Nose_Pinch_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Pinch_n => FACE_Nose_Pinch_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Ridge_p => FACE_Nose_Ridge_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Ridge_n => FACE_Nose_Ridge_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Ridge_Width_p => FACE_Nose_Ridge_Width_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Ridge_Width_n => FACE_Nose_Ridge_Width_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Scale => FACE_Nose_Scale;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Septum_Depth => FACE_Nose_Septum_Depth;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Septum_Height_p => FACE_Nose_Septum_Height_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Septum_Height_n => FACE_Nose_Septum_Height_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Septum_Width_p => FACE_Nose_Septum_Width_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Septum_Width_n => FACE_Nose_Septum_Width_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Tip_Depth_p => FACE_Nose_Tip_Depth_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Tip_Depth_n => FACE_Nose_Tip_Depth_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Tip_Flat => FACE_Nose_Tip_Flat;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Tip_Height_p => FACE_Nose_Tip_Height_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Tip_Height_n => FACE_Nose_Tip_Height_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Tip_Round => FACE_Nose_Tip_Round;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Tip_Slope_p => FACE_Nose_Tip_Slope_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Tip_Slope_n => FACE_Nose_Tip_Slope_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Tip_Tone_p => FACE_Nose_Tip_Tone_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Tip_Tone_n => FACE_Nose_Tip_Tone_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Tip_Width_p => FACE_Nose_Tip_Width_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Tip_Width_n => FACE_Nose_Tip_Width_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Twist_p => FACE_Nose_Twist_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nose_Twist_n => FACE_Nose_Twist_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nostril_Angle_p => FACE_Nostril_Angle_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nostril_Angle_n => FACE_Nostril_Angle_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nostril_Depth_n => FACE_Nostril_Depth_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nostril_Flesh_Size_p => FACE_Nostril_Flesh_Size_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nostril_Flesh_Size_n => FACE_Nostril_Flesh_Size_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nostril_Height_p => FACE_Nostril_Height_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nostril_Height_n => FACE_Nostril_Height_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nostril_Scale_p => FACE_Nostril_Scale_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nostril_Scale_n => FACE_Nostril_Scale_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nostril_Type_A_p => FACE_Nostril_Type_A_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nostril_Type_A_n => FACE_Nostril_Type_A_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nostrils_Width_p => FACE_Nostrils_Width_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Nostrils_Width_n => FACE_Nostrils_Width_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Edge_Define_p => FACE_Lip_Edge_Define_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Edge_Define_n => FACE_Lip_Edge_Define_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Lower_Depth => FACE_Lip_Lower_Depth;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Lower_Size_p => FACE_Lip_Lower_Size_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Lower_Size_n => FACE_Lip_Lower_Size_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Lower_Width_p => FACE_Lip_Lower_Width_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Lower_Width_n => FACE_Lip_Lower_Width_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Tone_p => FACE_Lip_Tone_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Tone_n => FACE_Lip_Tone_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Top_Peak_p => FACE_Lip_Top_Peak_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Top_Peak_n => FACE_Lip_Top_Peak_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Upper_Curves_p => FACE_Lip_Upper_Curves_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Upper_Curves_n => FACE_Lip_Upper_Curves_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Upper_Lip_Groove_Angle_p => FACE_Lip_Upper_Lip_Groove_Angle_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Upper_Lip_Groove_Angle_n => FACE_Lip_Upper_Lip_Groove_Angle_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Upper_Lip_Groove_Depth => FACE_Lip_Upper_Lip_Groove_Depth;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Upper_Lip_Groove_Tone_n => FACE_Lip_Upper_Lip_Groove_Tone_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Upper_Lip_Groove_Tone_p => FACE_Lip_Upper_Lip_Groove_Tone_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Upper_Lip_Groove_Width_p => FACE_Lip_Upper_Lip_Groove_Width_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Upper_Lip_Groove_Width_n => FACE_Lip_Upper_Lip_Groove_Width_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Upper_Lip_Middle_Fill => FACE_Lip_Upper_Lip_Middle_Fill;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Upper_Size_p => FACE_Lip_Upper_Size_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lip_Upper_Size_n => FACE_Lip_Upper_Size_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Lips_Heart => FACE_Lips_Heart;

		float IMapaDeFemaleBlendShapes<float>.FACE_Mouth_Angle_p => FACE_Mouth_Angle_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Mouth_Angle_n => FACE_Mouth_Angle_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Mouth_Corner_Of_The_Mouth_p => FACE_Mouth_Corner_Of_The_Mouth_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Mouth_Corner_Of_The_Mouth_n => FACE_Mouth_Corner_Of_The_Mouth_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Mouth_Curves_p => FACE_Mouth_Curves_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Mouth_Curves_n => FACE_Mouth_Curves_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Mouth_Width_p => FACE_Mouth_Width_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Mouth_Width_n => FACE_Mouth_Width_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Brow__Wrinkle => FACE_Brow__Wrinkle;

		float IMapaDeFemaleBlendShapes<float>.FACE_Brow_Lower_n => FACE_Brow_Lower_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Brow_Lower_p => FACE_Brow_Lower_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Brow_Near_Brown_n => FACE_Brow_Near_Brown_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Brow_Near_Brown_p => FACE_Brow_Near_Brown_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Brow_Width_p => FACE_Brow_Width_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Brow_Width_n => FACE_Brow_Width_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Brown_Angle_p => FACE_Brown_Angle_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Brown_Angle_n => FACE_Brown_Angle_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Brown_Depth_p => FACE_Brown_Depth_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Brown_Depth_n => FACE_Brown_Depth_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Chin__Width => FACE_Chin__Width;

		float IMapaDeFemaleBlendShapes<float>.FACE_Chin_Cleft => FACE_Chin_Cleft;

		float IMapaDeFemaleBlendShapes<float>.FACE_Chin_Crease_p => FACE_Chin_Crease_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Chin_Crease_n => FACE_Chin_Crease_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Chin_Depth_p => FACE_Chin_Depth_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Chin_Depth_n => FACE_Chin_Depth_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Chin_Length_p => FACE_Chin_Length_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Chin_Length_n => FACE_Chin_Length_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Chin_Recede_p => FACE_Chin_Recede_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Chin_Recede_n => FACE_Chin_Recede_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Chin_Square_p => FACE_Chin_Square_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Chin_Square_n => FACE_Chin_Square_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Jaw_Angle_p => FACE_Jaw_Angle_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Jaw_Angle_n => FACE_Jaw_Angle_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Jaw_Corner_Width_p => FACE_Jaw_Corner_Width_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Jaw_Corner_Width_n => FACE_Jaw_Corner_Width_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Jaw_Curve_p => FACE_Jaw_Curve_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Jaw_Curve_n => FACE_Jaw_Curve_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Jaw_Define => FACE_Jaw_Define;

		float IMapaDeFemaleBlendShapes<float>.FACE_Jaw_Line_Depth_p => FACE_Jaw_Line_Depth_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Jaw_Line_Depth_n => FACE_Jaw_Line_Depth_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Jaw_Size_p => FACE_Jaw_Size_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Jaw_Size_n => FACE_Jaw_Size_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Sharp_Chin => FACE_Sharp_Chin;

		float IMapaDeFemaleBlendShapes<float>.FACE_Heart_p => FACE_Heart_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Heart_n => FACE_Heart_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Narrow_p => FACE_Narrow_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Narrow_n => FACE_Narrow_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Old => FACE_Old;

		float IMapaDeFemaleBlendShapes<float>.FACE_Round_p => FACE_Round_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Round_n => FACE_Round_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Square_p => FACE_Square_p;

		float IMapaDeFemaleBlendShapes<float>.FACE_Square_n => FACE_Square_n;

		float IMapaDeFemaleBlendShapes<float>.FACE_Young => FACE_Young;

		float IMapaDeFemaleBlendShapes<float>.BODY_Niple_OutSize_p => BODY_Niple_OutSize_p;

		float IMapaDeFemaleBlendShapes<float>.BODY_Niple_OutSize_n => BODY_Niple_OutSize_n;

		float IMapaDeFemaleBlendShapes<float>.BODY_Niple_Punta_Definicion => BODY_Niple_Punta_Definicion;

		float IMapaDeFemaleBlendShapes<float>.BODY_Niple_Base_Definicion => BODY_Niple_Base_Definicion;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_Ancho_Bajos => BODY_VagLav_Ancho_Bajos;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_Ancho_Medios => BODY_VagLav_Ancho_Medios;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_Ancho_Altos => BODY_VagLav_Ancho_Altos;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_Altura_p => BODY_VagLav_Altura_p;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_Altura_n => BODY_VagLav_Altura_n;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_Close_l => BODY_VagLav_Close_l;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_Close_r => BODY_VagLav_Close_r;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_Open_l => BODY_VagLav_Open_l;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_Open_r => BODY_VagLav_Open_r;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_AnchoDentro_Bajos => BODY_VagLav_AnchoDentro_Bajos;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_AnchoDentro_Medios => BODY_VagLav_AnchoDentro_Medios;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_AnchoDentro_Altos => BODY_VagLav_AnchoDentro_Altos;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_Irregularidad_a => BODY_VagLav_Irregularidad_a;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_Irregularidad_b => BODY_VagLav_Irregularidad_b;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_Irregularidad_c => BODY_VagLav_Irregularidad_c;

		float IMapaDeFemaleBlendShapes<float>.BODY_VagLav_Desgaste => BODY_VagLav_Desgaste;

		float IMapaDeFemaleVagHoleBlendShapes<float>.BODY_VagHole_Contraste_p => BODY_VagHole_Contraste_p;

		float IMapaDeFemaleVagHoleBlendShapes<float>.BODY_VagHole_Contraste_n => BODY_VagHole_Contraste_n;

		float IMapaDeFemaleVagHoleBlendShapes<float>.BODY_VagHole_Irregularidad_a => BODY_VagHole_Irregularidad_a;

		float IMapaDeFemaleVagHoleBlendShapes<float>.BODY_VagHole_Irregularidad_b => BODY_VagHole_Irregularidad_b;

		float IMapaDeFemaleVagHoleBlendShapes<float>.BODY_VagHole_Irregularidad_c => BODY_VagHole_Irregularidad_c;

		float IMapaDeFemaleVagHoleBlendShapes<float>.BODY_VagHole_Abierto => BODY_VagHole_Abierto;

		float IMapaDeFemaleVagHoleBlendShapes<float>.BODY_VagHole_Cerrado => BODY_VagHole_Cerrado;

		float IMapaDeFemaleVAnusHoleBlendShapes<float>.BODY_AnusHole_Irregularidad_a => BODY_AnusHole_Irregularidad_a;

		float IMapaDeFemaleVAnusHoleBlendShapes<float>.BODY_AnusHole_Irregularidad_b => BODY_AnusHole_Irregularidad_b;

		float IMapaDeFemaleVAnusHoleBlendShapes<float>.BODY_AnusHole_Irregularidad_c => BODY_AnusHole_Irregularidad_c;

		float IMapaDeFemaleVAnusHoleBlendShapes<float>.BODY_AnusHole_Arrugas => BODY_AnusHole_Arrugas;

		float IMapaDeFemaleVAnusHoleBlendShapes<float>.BODY_AnusHole_Irregularidad_d => BODY_AnusHole_Irregularidad_d;

		float IMapaDeFemaleVAnusHoleBlendShapes<float>.BODY_AnusHole_Profundidad => BODY_AnusHole_Profundidad;

		float IMapaDeFemaleBlendShapes<float>.BODY_Vag_Anus_Coneccion => BODY_Vag_Anus_Coneccion;

		float IMapaDeFemaleBlendShapes<float>.FACE_Fente_Ancho_pn => FACE_Fente_Ancho_pn;

		float IMapaDeFemaleBlendShapes<float>.FACE_Fente_Adelante_pn => FACE_Fente_Adelante_pn;

		float IMapaDeFemaleBlendShapes<float>.PEZON_tipo_Zero => PEZON_tipo_Zero;

		public float PEZON_tipo_A => 1f;

		public float PEZON_tipo_D_Extra => 1f;

		public float PEZON_tipo_A_Normales => 1f;

		public float PEZON_tipo_A_Extra => 1f;

		public float PEZON_tipo_B => 1f;

		public float PEZON_tipo_B_Extra => 1f;

		public float PEZON_tipo_C => 1f;

		public float PEZON_tipo_D => 1f;

		protected override void OnJuegoHaSidoLanzado()
		{
		}

		protected override void LoadValores(List<float> valores, List<string> fields)
		{
			fields.Add("FACE_Eye_Almond_Inner_p");
			fields.Add("FACE_Eye_Almond_Inner_n");
			fields.Add("FACE_Eye_Crows_Feet");
			fields.Add("FACE_Eye_Double_eyelid_type_n");
			fields.Add("FACE_Eye_Double_eyelid_type_p");
			fields.Add("FACE_Eye_DownTurned_Eye");
			fields.Add("FACE_Eye_Height_Inner_n");
			fields.Add("FACE_Eye_Height_Inner_p");
			fields.Add("FACE_Eye_Height_Outer_n");
			fields.Add("FACE_Eye_Height_Outer_p");
			fields.Add("FACE_Eye_Inner_Depth_n");
			fields.Add("FACE_Eye_Inner_Depth_p");
			fields.Add("FACE_Eye_Lacrimals_Pinch_n");
			fields.Add("FACE_Eye_Lacrimals_Pinch_p");
			fields.Add("FACE_Eye_Lower_Eyelashes_Length");
			fields.Add("FACE_Eye_Round");
			fields.Add("FACE_Eye_Thin");
			fields.Add("FACE_Eye_Upper_Eyelashes_Length");
			fields.Add("FACE_Eye_Wrinkle_Inner_n");
			fields.Add("FACE_Eye_Wrinkle_Inner_p");
			fields.Add("FACE_Eyelid_Bottom_Define");
			fields.Add("FACE_Eyelid_Bottom_Out_Height_n");
			fields.Add("FACE_Eyelid_Bottom_Out_Height_p");
			fields.Add("FACE_Eyelid_Heavy");
			fields.Add("FACE_Eyelid_Lower_Height_n");
			fields.Add("FACE_Eyelid_Lower_Height_p");
			fields.Add("FACE_Eyelid_Smooth_n");
			fields.Add("FACE_Eyelid_Smooth_p");
			fields.Add("FACE_Eyelid_Top_Flat");
			fields.Add("FACE_Eyelid_Top_In_Height_n");
			fields.Add("FACE_Eyelid_Top_In_Height_p");
			fields.Add("FACE_Eyelid_Upper_Height_n");
			fields.Add("FACE_Eyelid_Upper_Height_p");
			fields.Add("FACE_Cheek_Bones_Bulge");
			fields.Add("FACE_Cheek_Bones_Height_n");
			fields.Add("FACE_Cheek_Bones_Height_p");
			fields.Add("FACE_Cheek_Bones_Size_p");
			fields.Add("FACE_Cheek_Bones_Size_n");
			fields.Add("FACE_Cheek_Depth_p");
			fields.Add("FACE_Cheek_Depth_n");
			fields.Add("FACE_Cheek_Dimple_Crease");
			fields.Add("FACE_Cheek_Face_Flat_p");
			fields.Add("FACE_Cheek_Face_Flat_n");
			fields.Add("FACE_Cheek_Mouth_Sphincter");
			fields.Add("FACE_Cheek_Sink");
			fields.Add("FACE_Crease_Inner_Cheek");
			fields.Add("FACE_Crease_Lower_Cheek");
			fields.Add("FACE_Nose_Aquiline_nose");
			fields.Add("FACE_Nose_Bridge_Depth_p");
			fields.Add("FACE_Nose_Bridge_Depth_n");
			fields.Add("FACE_Nose_Bridge_Flatten");
			fields.Add("FACE_Nose_Bridge_Height_p");
			fields.Add("FACE_Nose_Bridge_Height_n");
			fields.Add("FACE_Nose_Bridge_Skew_p");
			fields.Add("FACE_Nose_Bridge_Skew_n");
			fields.Add("FACE_Nose_Bridge_Slope_p");
			fields.Add("FACE_Nose_Bridge_Slope_n");
			fields.Add("FACE_Nose_Bump_p");
			fields.Add("FACE_Nose_Bump_n");
			fields.Add("FACE_Nose_Chisel_Nose_n");
			fields.Add("FACE_Nose_Chisel_Nose_p");
			fields.Add("FACE_Nose_Dorsal_Hump");
			fields.Add("FACE_Nose_Flat");
			fields.Add("FACE_Nose_Philtrum_Concave_p");
			fields.Add("FACE_Nose_Philtrum_Concave_n");
			fields.Add("FACE_Nose_Pinch_p");
			fields.Add("FACE_Nose_Pinch_n");
			fields.Add("FACE_Nose_Ridge_p");
			fields.Add("FACE_Nose_Ridge_n");
			fields.Add("FACE_Nose_Ridge_Width_p");
			fields.Add("FACE_Nose_Ridge_Width_n");
			fields.Add("FACE_Nose_Scale");
			fields.Add("FACE_Nose_Septum_Depth");
			fields.Add("FACE_Nose_Septum_Height_p");
			fields.Add("FACE_Nose_Septum_Height_n");
			fields.Add("FACE_Nose_Septum_Width_p");
			fields.Add("FACE_Nose_Septum_Width_n");
			fields.Add("FACE_Nose_Tip_Depth_p");
			fields.Add("FACE_Nose_Tip_Depth_n");
			fields.Add("FACE_Nose_Tip_Flat");
			fields.Add("FACE_Nose_Tip_Height_p");
			fields.Add("FACE_Nose_Tip_Height_n");
			fields.Add("FACE_Nose_Tip_Round");
			fields.Add("FACE_Nose_Tip_Slope_p");
			fields.Add("FACE_Nose_Tip_Slope_n");
			fields.Add("FACE_Nose_Tip_Tone_p");
			fields.Add("FACE_Nose_Tip_Tone_n");
			fields.Add("FACE_Nose_Tip_Width_p");
			fields.Add("FACE_Nose_Tip_Width_n");
			fields.Add("FACE_Nose_Twist_p");
			fields.Add("FACE_Nose_Twist_n");
			fields.Add("FACE_Nostril_Angle_p");
			fields.Add("FACE_Nostril_Angle_n");
			fields.Add("FACE_Nostril_Depth_n");
			fields.Add("FACE_Nostril_Flesh_Size_p");
			fields.Add("FACE_Nostril_Flesh_Size_n");
			fields.Add("FACE_Nostril_Height_p");
			fields.Add("FACE_Nostril_Height_n");
			fields.Add("FACE_Nostril_Scale_p");
			fields.Add("FACE_Nostril_Scale_n");
			fields.Add("FACE_Nostril_Type_A_p");
			fields.Add("FACE_Nostril_Type_A_n");
			fields.Add("FACE_Nostrils_Width_p");
			fields.Add("FACE_Nostrils_Width_n");
			fields.Add("FACE_Lip_Edge_Define_p");
			fields.Add("FACE_Lip_Edge_Define_n");
			fields.Add("FACE_Lip_Lower_Depth");
			fields.Add("FACE_Lip_Lower_Size_p");
			fields.Add("FACE_Lip_Lower_Size_n");
			fields.Add("FACE_Lip_Lower_Width_p");
			fields.Add("FACE_Lip_Lower_Width_n");
			fields.Add("FACE_Lip_Tone_p");
			fields.Add("FACE_Lip_Tone_n");
			fields.Add("FACE_Lip_Top_Peak_p");
			fields.Add("FACE_Lip_Top_Peak_n");
			fields.Add("FACE_Lip_Upper_Curves_p");
			fields.Add("FACE_Lip_Upper_Curves_n");
			fields.Add("FACE_Lip_Upper_Lip_Groove_Angle_p");
			fields.Add("FACE_Lip_Upper_Lip_Groove_Angle_n");
			fields.Add("FACE_Lip_Upper_Lip_Groove_Depth");
			fields.Add("FACE_Lip_Upper_Lip_Groove_Tone_n");
			fields.Add("FACE_Lip_Upper_Lip_Groove_Tone_p");
			fields.Add("FACE_Lip_Upper_Lip_Groove_Width_p");
			fields.Add("FACE_Lip_Upper_Lip_Groove_Width_n");
			fields.Add("FACE_Lip_Upper_Lip_Middle_Fill");
			fields.Add("FACE_Lip_Upper_Size_p");
			fields.Add("FACE_Lip_Upper_Size_n");
			fields.Add("FACE_Lips_Heart");
			fields.Add("FACE_Mouth_Angle_p");
			fields.Add("FACE_Mouth_Angle_n");
			fields.Add("FACE_Mouth_Corner_Of_The_Mouth_p");
			fields.Add("FACE_Mouth_Corner_Of_The_Mouth_n");
			fields.Add("FACE_Mouth_Curves_p");
			fields.Add("FACE_Mouth_Curves_n");
			fields.Add("FACE_Mouth_Width_p");
			fields.Add("FACE_Mouth_Width_n");
			fields.Add("FACE_Brow__Wrinkle");
			fields.Add("FACE_Brow_Lower_n");
			fields.Add("FACE_Brow_Lower_p");
			fields.Add("FACE_Brow_Near_Brown_n");
			fields.Add("FACE_Brow_Near_Brown_p");
			fields.Add("FACE_Brow_Width_p");
			fields.Add("FACE_Brow_Width_n");
			fields.Add("FACE_Brown_Angle_p");
			fields.Add("FACE_Brown_Angle_n");
			fields.Add("FACE_Brown_Depth_p");
			fields.Add("FACE_Brown_Depth_n");
			fields.Add("FACE_Chin__Width");
			fields.Add("FACE_Chin_Cleft");
			fields.Add("FACE_Chin_Crease_p");
			fields.Add("FACE_Chin_Crease_n");
			fields.Add("FACE_Chin_Depth_p");
			fields.Add("FACE_Chin_Depth_n");
			fields.Add("FACE_Chin_Length_p");
			fields.Add("FACE_Chin_Length_n");
			fields.Add("FACE_Chin_Recede_p");
			fields.Add("FACE_Chin_Recede_n");
			fields.Add("FACE_Chin_Square_p");
			fields.Add("FACE_Chin_Square_n");
			fields.Add("FACE_Jaw_Angle_p");
			fields.Add("FACE_Jaw_Angle_n");
			fields.Add("FACE_Jaw_Corner_Width_p");
			fields.Add("FACE_Jaw_Corner_Width_n");
			fields.Add("FACE_Jaw_Curve_p");
			fields.Add("FACE_Jaw_Curve_n");
			fields.Add("FACE_Jaw_Define");
			fields.Add("FACE_Jaw_Line_Depth_p");
			fields.Add("FACE_Jaw_Line_Depth_n");
			fields.Add("FACE_Jaw_Size_p");
			fields.Add("FACE_Jaw_Size_n");
			fields.Add("FACE_Sharp_Chin");
			fields.Add("FACE_Heart_p");
			fields.Add("FACE_Heart_n");
			fields.Add("FACE_Narrow_p");
			fields.Add("FACE_Narrow_n");
			fields.Add("FACE_Old");
			fields.Add("FACE_Round_p");
			fields.Add("FACE_Round_n");
			fields.Add("FACE_Square_p");
			fields.Add("FACE_Square_n");
			fields.Add("FACE_Young");
			fields.Add("BODY_Niple_OutSize_p");
			fields.Add("BODY_Niple_OutSize_n");
			fields.Add("BODY_Niple_Punta_Definicion");
			fields.Add("BODY_Niple_Base_Definicion");
			fields.Add("BODY_VagLav_Ancho_Bajos");
			fields.Add("BODY_VagLav_Ancho_Medios");
			fields.Add("BODY_VagLav_Ancho_Altos");
			fields.Add("BODY_VagLav_Altura_p");
			fields.Add("BODY_VagLav_Altura_n");
			fields.Add("BODY_VagLav_Close_l");
			fields.Add("BODY_VagLav_Close_r");
			fields.Add("BODY_VagLav_Open_l");
			fields.Add("BODY_VagLav_Open_r");
			fields.Add("BODY_VagLav_AnchoDentro_Bajos");
			fields.Add("BODY_VagLav_AnchoDentro_Medios");
			fields.Add("BODY_VagLav_AnchoDentro_Altos");
			fields.Add("BODY_VagLav_Irregularidad_a");
			fields.Add("BODY_VagLav_Irregularidad_b");
			fields.Add("BODY_VagLav_Irregularidad_c");
			fields.Add("BODY_VagLav_Desgaste");
			fields.Add("BODY_VagHole_Contraste_p");
			fields.Add("BODY_VagHole_Contraste_n");
			fields.Add("BODY_VagHole_Irregularidad_a");
			fields.Add("BODY_VagHole_Irregularidad_b");
			fields.Add("BODY_VagHole_Irregularidad_c");
			fields.Add("BODY_VagHole_Abierto");
			fields.Add("BODY_VagHole_Cerrado");
			fields.Add("BODY_AnusHole_Irregularidad_a");
			fields.Add("BODY_AnusHole_Irregularidad_b");
			fields.Add("BODY_AnusHole_Irregularidad_c");
			fields.Add("BODY_AnusHole_Arrugas");
			fields.Add("BODY_AnusHole_Irregularidad_d");
			fields.Add("BODY_AnusHole_Profundidad");
			fields.Add("BODY_Vag_Anus_Coneccion");
			valores.Add(FACE_Eye_Almond_Inner_p);
			valores.Add(FACE_Eye_Almond_Inner_n);
			valores.Add(FACE_Eye_Crows_Feet);
			valores.Add(FACE_Eye_Double_eyelid_type_n);
			valores.Add(FACE_Eye_Double_eyelid_type_p);
			valores.Add(FACE_Eye_DownTurned_Eye);
			valores.Add(FACE_Eye_Height_Inner_n);
			valores.Add(FACE_Eye_Height_Inner_p);
			valores.Add(FACE_Eye_Height_Outer_n);
			valores.Add(FACE_Eye_Height_Outer_p);
			valores.Add(FACE_Eye_Inner_Depth_n);
			valores.Add(FACE_Eye_Inner_Depth_p);
			valores.Add(FACE_Eye_Lacrimals_Pinch_n);
			valores.Add(FACE_Eye_Lacrimals_Pinch_p);
			valores.Add(FACE_Eye_Lower_Eyelashes_Length);
			valores.Add(FACE_Eye_Round);
			valores.Add(FACE_Eye_Thin);
			valores.Add(FACE_Eye_Upper_Eyelashes_Length);
			valores.Add(FACE_Eye_Wrinkle_Inner_n);
			valores.Add(FACE_Eye_Wrinkle_Inner_p);
			valores.Add(FACE_Eyelid_Bottom_Define);
			valores.Add(FACE_Eyelid_Bottom_Out_Height_n);
			valores.Add(FACE_Eyelid_Bottom_Out_Height_p);
			valores.Add(FACE_Eyelid_Heavy);
			valores.Add(FACE_Eyelid_Lower_Height_n);
			valores.Add(FACE_Eyelid_Lower_Height_p);
			valores.Add(FACE_Eyelid_Smooth_n);
			valores.Add(FACE_Eyelid_Smooth_p);
			valores.Add(FACE_Eyelid_Top_Flat);
			valores.Add(FACE_Eyelid_Top_In_Height_n);
			valores.Add(FACE_Eyelid_Top_In_Height_p);
			valores.Add(FACE_Eyelid_Upper_Height_n);
			valores.Add(FACE_Eyelid_Upper_Height_p);
			valores.Add(FACE_Cheek_Bones_Bulge);
			valores.Add(FACE_Cheek_Bones_Height_n);
			valores.Add(FACE_Cheek_Bones_Height_p);
			valores.Add(FACE_Cheek_Bones_Size_p);
			valores.Add(FACE_Cheek_Bones_Size_n);
			valores.Add(FACE_Cheek_Depth_p);
			valores.Add(FACE_Cheek_Depth_n);
			valores.Add(FACE_Cheek_Dimple_Crease);
			valores.Add(FACE_Cheek_Face_Flat_p);
			valores.Add(FACE_Cheek_Face_Flat_n);
			valores.Add(FACE_Cheek_Mouth_Sphincter);
			valores.Add(FACE_Cheek_Sink);
			valores.Add(FACE_Crease_Inner_Cheek);
			valores.Add(FACE_Crease_Lower_Cheek);
			valores.Add(FACE_Nose_Aquiline_nose);
			valores.Add(FACE_Nose_Bridge_Depth_p);
			valores.Add(FACE_Nose_Bridge_Depth_n);
			valores.Add(FACE_Nose_Bridge_Flatten);
			valores.Add(FACE_Nose_Bridge_Height_p);
			valores.Add(FACE_Nose_Bridge_Height_n);
			valores.Add(FACE_Nose_Bridge_Skew_p);
			valores.Add(FACE_Nose_Bridge_Skew_n);
			valores.Add(FACE_Nose_Bridge_Slope_p);
			valores.Add(FACE_Nose_Bridge_Slope_n);
			valores.Add(FACE_Nose_Bump_p);
			valores.Add(FACE_Nose_Bump_n);
			valores.Add(FACE_Nose_Chisel_Nose_n);
			valores.Add(FACE_Nose_Chisel_Nose_p);
			valores.Add(FACE_Nose_Dorsal_Hump);
			valores.Add(FACE_Nose_Flat);
			valores.Add(FACE_Nose_Philtrum_Concave_p);
			valores.Add(FACE_Nose_Philtrum_Concave_n);
			valores.Add(FACE_Nose_Pinch_p);
			valores.Add(FACE_Nose_Pinch_n);
			valores.Add(FACE_Nose_Ridge_p);
			valores.Add(FACE_Nose_Ridge_n);
			valores.Add(FACE_Nose_Ridge_Width_p);
			valores.Add(FACE_Nose_Ridge_Width_n);
			valores.Add(FACE_Nose_Scale);
			valores.Add(FACE_Nose_Septum_Depth);
			valores.Add(FACE_Nose_Septum_Height_p);
			valores.Add(FACE_Nose_Septum_Height_n);
			valores.Add(FACE_Nose_Septum_Width_p);
			valores.Add(FACE_Nose_Septum_Width_n);
			valores.Add(FACE_Nose_Tip_Depth_p);
			valores.Add(FACE_Nose_Tip_Depth_n);
			valores.Add(FACE_Nose_Tip_Flat);
			valores.Add(FACE_Nose_Tip_Height_p);
			valores.Add(FACE_Nose_Tip_Height_n);
			valores.Add(FACE_Nose_Tip_Round);
			valores.Add(FACE_Nose_Tip_Slope_p);
			valores.Add(FACE_Nose_Tip_Slope_n);
			valores.Add(FACE_Nose_Tip_Tone_p);
			valores.Add(FACE_Nose_Tip_Tone_n);
			valores.Add(FACE_Nose_Tip_Width_p);
			valores.Add(FACE_Nose_Tip_Width_n);
			valores.Add(FACE_Nose_Twist_p);
			valores.Add(FACE_Nose_Twist_n);
			valores.Add(FACE_Nostril_Angle_p);
			valores.Add(FACE_Nostril_Angle_n);
			valores.Add(FACE_Nostril_Depth_n);
			valores.Add(FACE_Nostril_Flesh_Size_p);
			valores.Add(FACE_Nostril_Flesh_Size_n);
			valores.Add(FACE_Nostril_Height_p);
			valores.Add(FACE_Nostril_Height_n);
			valores.Add(FACE_Nostril_Scale_p);
			valores.Add(FACE_Nostril_Scale_n);
			valores.Add(FACE_Nostril_Type_A_p);
			valores.Add(FACE_Nostril_Type_A_n);
			valores.Add(FACE_Nostrils_Width_p);
			valores.Add(FACE_Nostrils_Width_n);
			valores.Add(FACE_Lip_Edge_Define_p);
			valores.Add(FACE_Lip_Edge_Define_n);
			valores.Add(FACE_Lip_Lower_Depth);
			valores.Add(FACE_Lip_Lower_Size_p);
			valores.Add(FACE_Lip_Lower_Size_n);
			valores.Add(FACE_Lip_Lower_Width_p);
			valores.Add(FACE_Lip_Lower_Width_n);
			valores.Add(FACE_Lip_Tone_p);
			valores.Add(FACE_Lip_Tone_n);
			valores.Add(FACE_Lip_Top_Peak_p);
			valores.Add(FACE_Lip_Top_Peak_n);
			valores.Add(FACE_Lip_Upper_Curves_p);
			valores.Add(FACE_Lip_Upper_Curves_n);
			valores.Add(FACE_Lip_Upper_Lip_Groove_Angle_p);
			valores.Add(FACE_Lip_Upper_Lip_Groove_Angle_n);
			valores.Add(FACE_Lip_Upper_Lip_Groove_Depth);
			valores.Add(FACE_Lip_Upper_Lip_Groove_Tone_n);
			valores.Add(FACE_Lip_Upper_Lip_Groove_Tone_p);
			valores.Add(FACE_Lip_Upper_Lip_Groove_Width_p);
			valores.Add(FACE_Lip_Upper_Lip_Groove_Width_n);
			valores.Add(FACE_Lip_Upper_Lip_Middle_Fill);
			valores.Add(FACE_Lip_Upper_Size_p);
			valores.Add(FACE_Lip_Upper_Size_n);
			valores.Add(FACE_Lips_Heart);
			valores.Add(FACE_Mouth_Angle_p);
			valores.Add(FACE_Mouth_Angle_n);
			valores.Add(FACE_Mouth_Corner_Of_The_Mouth_p);
			valores.Add(FACE_Mouth_Corner_Of_The_Mouth_n);
			valores.Add(FACE_Mouth_Curves_p);
			valores.Add(FACE_Mouth_Curves_n);
			valores.Add(FACE_Mouth_Width_p);
			valores.Add(FACE_Mouth_Width_n);
			valores.Add(FACE_Brow__Wrinkle);
			valores.Add(FACE_Brow_Lower_n);
			valores.Add(FACE_Brow_Lower_p);
			valores.Add(FACE_Brow_Near_Brown_n);
			valores.Add(FACE_Brow_Near_Brown_p);
			valores.Add(FACE_Brow_Width_p);
			valores.Add(FACE_Brow_Width_n);
			valores.Add(FACE_Brown_Angle_p);
			valores.Add(FACE_Brown_Angle_n);
			valores.Add(FACE_Brown_Depth_p);
			valores.Add(FACE_Brown_Depth_n);
			valores.Add(FACE_Chin__Width);
			valores.Add(FACE_Chin_Cleft);
			valores.Add(FACE_Chin_Crease_p);
			valores.Add(FACE_Chin_Crease_n);
			valores.Add(FACE_Chin_Depth_p);
			valores.Add(FACE_Chin_Depth_n);
			valores.Add(FACE_Chin_Length_p);
			valores.Add(FACE_Chin_Length_n);
			valores.Add(FACE_Chin_Recede_p);
			valores.Add(FACE_Chin_Recede_n);
			valores.Add(FACE_Chin_Square_p);
			valores.Add(FACE_Chin_Square_n);
			valores.Add(FACE_Jaw_Angle_p);
			valores.Add(FACE_Jaw_Angle_n);
			valores.Add(FACE_Jaw_Corner_Width_p);
			valores.Add(FACE_Jaw_Corner_Width_n);
			valores.Add(FACE_Jaw_Curve_p);
			valores.Add(FACE_Jaw_Curve_n);
			valores.Add(FACE_Jaw_Define);
			valores.Add(FACE_Jaw_Line_Depth_p);
			valores.Add(FACE_Jaw_Line_Depth_n);
			valores.Add(FACE_Jaw_Size_p);
			valores.Add(FACE_Jaw_Size_n);
			valores.Add(FACE_Sharp_Chin);
			valores.Add(FACE_Heart_p);
			valores.Add(FACE_Heart_n);
			valores.Add(FACE_Narrow_p);
			valores.Add(FACE_Narrow_n);
			valores.Add(FACE_Old);
			valores.Add(FACE_Round_p);
			valores.Add(FACE_Round_n);
			valores.Add(FACE_Square_p);
			valores.Add(FACE_Square_n);
			valores.Add(FACE_Young);
			valores.Add(BODY_Niple_OutSize_p);
			valores.Add(BODY_Niple_OutSize_n);
			valores.Add(BODY_Niple_Punta_Definicion);
			valores.Add(BODY_Niple_Base_Definicion);
			valores.Add(BODY_VagLav_Ancho_Bajos);
			valores.Add(BODY_VagLav_Ancho_Medios);
			valores.Add(BODY_VagLav_Ancho_Altos);
			valores.Add(BODY_VagLav_Altura_p);
			valores.Add(BODY_VagLav_Altura_n);
			valores.Add(BODY_VagLav_Close_l);
			valores.Add(BODY_VagLav_Close_r);
			valores.Add(BODY_VagLav_Open_l);
			valores.Add(BODY_VagLav_Open_r);
			valores.Add(BODY_VagLav_AnchoDentro_Bajos);
			valores.Add(BODY_VagLav_AnchoDentro_Medios);
			valores.Add(BODY_VagLav_AnchoDentro_Altos);
			valores.Add(BODY_VagLav_Irregularidad_a);
			valores.Add(BODY_VagLav_Irregularidad_b);
			valores.Add(BODY_VagLav_Irregularidad_c);
			valores.Add(BODY_VagLav_Desgaste);
			valores.Add(BODY_VagHole_Contraste_p);
			valores.Add(BODY_VagHole_Contraste_n);
			valores.Add(BODY_VagHole_Irregularidad_a);
			valores.Add(BODY_VagHole_Irregularidad_b);
			valores.Add(BODY_VagHole_Irregularidad_c);
			valores.Add(BODY_VagHole_Abierto);
			valores.Add(BODY_VagHole_Cerrado);
			valores.Add(BODY_AnusHole_Irregularidad_a);
			valores.Add(BODY_AnusHole_Irregularidad_b);
			valores.Add(BODY_AnusHole_Irregularidad_c);
			valores.Add(BODY_AnusHole_Arrugas);
			valores.Add(BODY_AnusHole_Irregularidad_d);
			valores.Add(BODY_AnusHole_Profundidad);
			valores.Add(BODY_Vag_Anus_Coneccion);
			valores.Add(BODY_Fat_p);
			fields.Add("BODY_Fat_p");
			valores.Add(BODY_Fat_n);
			fields.Add("BODY_Fat_n");
			valores.Add(FACE_Fente_Ancho_pn);
			fields.Add("FACE_Fente_Ancho_pn");
			valores.Add(FACE_Fente_Adelante_pn);
			fields.Add("FACE_Fente_Adelante_pn");
			valores.Add(PEZON_tipo_Zero);
			fields.Add("PEZON_tipo_Zero");
			valores.Add(PEZON_tipo_A_Normales);
			fields.Add("PEZON_tipo_A_Normales");
			valores.Add(PEZON_tipo_A);
			fields.Add("PEZON_tipo_A");
			valores.Add(PEZON_tipo_A_Extra);
			fields.Add("PEZON_tipo_A_Extra");
			valores.Add(PEZON_tipo_B);
			fields.Add("PEZON_tipo_B");
			valores.Add(PEZON_tipo_B_Extra);
			fields.Add("PEZON_tipo_B_Extra");
			valores.Add(PEZON_tipo_C);
			fields.Add("PEZON_tipo_C");
			valores.Add(PEZON_tipo_D);
			fields.Add("PEZON_tipo_D");
			valores.Add(PEZON_tipo_D_Extra);
			fields.Add("PEZON_tipo_D_Extra");
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				playTimeVisible = false,
				text = "Reemplazar Todos Los Valores Con:"
			};
		}

		protected override void OnAplicar1()
		{
			base.OnAplicar1();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				playTimeVisible = false,
				text = "Copiar Valores De:"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
		}
	}
}
