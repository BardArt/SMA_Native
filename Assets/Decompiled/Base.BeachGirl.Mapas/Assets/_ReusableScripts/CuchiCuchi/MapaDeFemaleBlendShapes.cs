using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[CreateAssetMenu(fileName = "MapaDeFemaleBlendShapes", menuName = "Objetos/Mapas/Mapa De Female Blend Shapes")]
	public sealed class MapaDeFemaleBlendShapes : MapaSingletonDeValoresUnicos<MapaDeFemaleBlendShapes>, IMapaDeFemaleBlendShapes<string>, IMapaDeFemaleVagHoleBlendShapes<string>, IMapaDeFemaleVAnusHoleBlendShapes<string>
	{
		public string FACE_Eye_Almond_Inner_p = "FACE_Eye Almond Inner p";

		public string FACE_Eye_Almond_Inner_n = "FACE_Eye Almond Inner n";

		public string FACE_Eye_Crows_Feet = "FACE_Eye Crows Feet";

		public string FACE_Eye_Double_eyelid_type_n = "FACE_Eye Double eyelid type n";

		public string FACE_Eye_Double_eyelid_type_p = "FACE_Eye Double eyelid type p";

		public string FACE_Eye_DownTurned_Eye = "FACE_Eye DownTurned Eye";

		public string FACE_Eye_Height_Inner_n = "FACE_Eye Height Inner n";

		public string FACE_Eye_Height_Inner_p = "FACE_Eye Height Inner p";

		public string FACE_Eye_Height_Outer_n = "FACE_Eye Height Outer n";

		public string FACE_Eye_Height_Outer_p = "FACE_Eye Height Outer p";

		public string FACE_Eye_Inner_Depth_n = "FACE_Eye Inner Depth n";

		public string FACE_Eye_Inner_Depth_p = "FACE_Eye Inner Depth p";

		public string FACE_Eye_Lacrimals_Pinch_n = "FACE_Eye Lacrimals Pinch n";

		public string FACE_Eye_Lacrimals_Pinch_p = "FACE_Eye Lacrimals Pinch p";

		public string FACE_Eye_Lower_Eyelashes_Length = "FACE_Eye Lower Eyelashes Length";

		public string FACE_Eye_Round = "FACE_Eye Round";

		public string FACE_Eye_Thin = "FACE_Eye Thin";

		public string FACE_Eye_Upper_Eyelashes_Length = "FACE_Eye Upper Eyelashes Length";

		public string FACE_Eye_Wrinkle_Inner_n = "FACE_Eye Wrinkle Inner n";

		public string FACE_Eye_Wrinkle_Inner_p = "FACE_Eye Wrinkle Inner p";

		public string FACE_Eyelid_Bottom_Define = "FACE_Eyelid Bottom Define";

		public string FACE_Eyelid_Bottom_Out_Height_n = "FACE_Eyelid Bottom Out Height n";

		public string FACE_Eyelid_Bottom_Out_Height_p = "FACE_Eyelid Bottom Out Height p";

		public string FACE_Eyelid_Heavy = "FACE_Eyelid Heavy";

		public string FACE_Eyelid_Lower_Height_n = "FACE_Eyelid Lower Height n";

		public string FACE_Eyelid_Lower_Height_p = "FACE_Eyelid Lower Height p";

		public string FACE_Eyelid_Smooth_n = "FACE_Eyelid Smooth n";

		public string FACE_Eyelid_Smooth_p = "FACE_Eyelid Smooth p";

		public string FACE_Eyelid_Top_Flat = "FACE_Eyelid Top Flat";

		public string FACE_Eyelid_Top_In_Height_n = "FACE_Eyelid Top In Height n";

		public string FACE_Eyelid_Top_In_Height_p = "FACE_Eyelid Top In Height p";

		public string FACE_Eyelid_Upper_Height_n = "FACE_Eyelid Upper Height n";

		public string FACE_Eyelid_Upper_Height_p = "FACE_Eyelid Upper Height p";

		public string FACE_Cheek_Bones_Bulge = "FACE_Cheek Bones Bulge";

		public string FACE_Cheek_Bones_Height_n = "FACE_Cheek Bones Height n";

		public string FACE_Cheek_Bones_Height_p = "FACE_Cheek Bones Height p";

		public string FACE_Cheek_Bones_Size_p = "FACE_Cheek Bones Size p";

		public string FACE_Cheek_Bones_Size_n = "FACE_Cheek Bones Size n";

		public string FACE_Cheek_Depth_p = "FACE_Cheek Depth p";

		public string FACE_Cheek_Depth_n = "FACE_Cheek Depth n";

		public string FACE_Cheek_Dimple_Crease = "FACE_Cheek Dimple Crease";

		public string FACE_Cheek_Face_Flat_p = "FACE_Cheek Face Flat p";

		public string FACE_Cheek_Face_Flat_n = "FACE_Cheek Face Flat n";

		public string FACE_Cheek_Mouth_Sphincter = "FACE_Cheek Mouth Sphincter";

		public string FACE_Cheek_Sink = "FACE_Cheek Sink";

		public string FACE_Crease_Inner_Cheek = "FACE_Crease Inner Cheek";

		public string FACE_Crease_Lower_Cheek = "FACE_Crease Lower Cheek";

		public string FACE_Nose_Aquiline_nose = "FACE_Nose Aquiline nose";

		public string FACE_Nose_Bridge_Depth_p = "FACE_Nose Bridge Depth p";

		public string FACE_Nose_Bridge_Depth_n = "FACE_Nose Bridge Depth n";

		public string FACE_Nose_Bridge_Flatten = "FACE_Nose Bridge Flatten";

		public string FACE_Nose_Bridge_Height_p = "FACE_Nose Bridge Height p";

		public string FACE_Nose_Bridge_Height_n = "FACE_Nose Bridge Height n";

		public string FACE_Nose_Bridge_Skew_p = "FACE_Nose Bridge Skew p";

		public string FACE_Nose_Bridge_Skew_n = "FACE_Nose Bridge Skew n";

		public string FACE_Nose_Bridge_Slope_p = "FACE_Nose Bridge Slope p";

		public string FACE_Nose_Bridge_Slope_n = "FACE_Nose Bridge Slope n";

		public string FACE_Nose_Bump_p = "FACE_Nose Bump p";

		public string FACE_Nose_Bump_n = "FACE_Nose Bump n";

		public string FACE_Nose_Chisel_Nose_n = "FACE_Nose Chisel Nose n";

		public string FACE_Nose_Chisel_Nose_p = "FACE_Nose Chisel Nose p";

		public string FACE_Nose_Dorsal_Hump = "FACE_Nose Dorsal Hump";

		public string FACE_Nose_Flat = "FACE_Nose Flat";

		public string FACE_Nose_Philtrum_Concave_p = "FACE_Nose Philtrum Concave p";

		public string FACE_Nose_Philtrum_Concave_n = "FACE_Nose Philtrum Concave n";

		public string FACE_Nose_Pinch_p = "FACE_Nose Pinch p";

		public string FACE_Nose_Pinch_n = "FACE_Nose Pinch n";

		public string FACE_Nose_Ridge_p = "FACE_Nose Ridge p";

		public string FACE_Nose_Ridge_n = "FACE_Nose Ridge n";

		public string FACE_Nose_Ridge_Width_p = "FACE_Nose Ridge Width p";

		public string FACE_Nose_Ridge_Width_n = "FACE_Nose Ridge Width n";

		public string FACE_Nose_Scale = "FACE_Nose Scale";

		public string FACE_Nose_Septum_Depth = "FACE_Nose Septum Depth";

		public string FACE_Nose_Septum_Height_p = "FACE_Nose Septum Height p";

		public string FACE_Nose_Septum_Height_n = "FACE_Nose Septum Height n";

		public string FACE_Nose_Septum_Width_p = "FACE_Nose Septum Width p";

		public string FACE_Nose_Septum_Width_n = "FACE_Nose Septum Width n";

		public string FACE_Nose_Tip_Depth_p = "FACE_Nose Tip Depth p";

		public string FACE_Nose_Tip_Depth_n = "FACE_Nose Tip Depth n";

		public string FACE_Nose_Tip_Flat = "FACE_Nose Tip Flat";

		public string FACE_Nose_Tip_Height_p = "FACE_Nose Tip Height p";

		public string FACE_Nose_Tip_Height_n = "FACE_Nose Tip Height n";

		public string FACE_Nose_Tip_Round = "FACE_Nose Tip Round";

		public string FACE_Nose_Tip_Slope_p = "FACE_Nose Tip Slope p";

		public string FACE_Nose_Tip_Slope_n = "FACE_Nose Tip Slope n";

		public string FACE_Nose_Tip_Tone_p = "FACE_Nose Tip Tone p";

		public string FACE_Nose_Tip_Tone_n = "FACE_Nose Tip Tone n";

		public string FACE_Nose_Tip_Width_p = "FACE_Nose Tip Width p";

		public string FACE_Nose_Tip_Width_n = "FACE_Nose Tip Width n";

		public string FACE_Nose_Twist_p = "FACE_Nose Twist p";

		public string FACE_Nose_Twist_n = "FACE_Nose Twist n";

		public string FACE_Nostril_Angle_p = "FACE_Nostril Angle p";

		public string FACE_Nostril_Angle_n = "FACE_Nostril Angle n";

		public string FACE_Nostril_Depth_n = "FACE_Nostril Depth n";

		public string FACE_Nostril_Flesh_Size_p = "FACE_Nostril Flesh Size p";

		public string FACE_Nostril_Flesh_Size_n = "FACE_Nostril Flesh Size n";

		public string FACE_Nostril_Height_p = "FACE_Nostril Height p";

		public string FACE_Nostril_Height_n = "FACE_Nostril Height n";

		public string FACE_Nostril_Scale_p = "FACE_Nostril Scale p";

		public string FACE_Nostril_Scale_n = "FACE_Nostril Scale n";

		public string FACE_Nostril_Type_A_p = "FACE_Nostril Type A p";

		public string FACE_Nostril_Type_A_n = "FACE_Nostril Type A n";

		public string FACE_Nostrils_Width_p = "FACE_Nostrils Width p";

		public string FACE_Nostrils_Width_n = "FACE_Nostrils Width n";

		public string FACE_Lip_Edge_Define_p = "FACE_Lip Edge Define p";

		public string FACE_Lip_Edge_Define_n = "FACE_Lip Edge Define n";

		public string FACE_Lip_Lower_Depth = "FACE_Lip Lower Depth";

		public string FACE_Lip_Lower_Size_p = "FACE_Lip Lower Size p";

		public string FACE_Lip_Lower_Size_n = "FACE_Lip Lower Size n";

		public string FACE_Lip_Lower_Width_p = "FACE_Lip Lower Width p";

		public string FACE_Lip_Lower_Width_n = "FACE_Lip Lower Width n";

		public string FACE_Lip_Tone_p = "FACE_Lip Tone p";

		public string FACE_Lip_Tone_n = "FACE_Lip Tone n";

		public string FACE_Lip_Top_Peak_p = "FACE_Lip Top Peak p";

		public string FACE_Lip_Top_Peak_n = "FACE_Lip Top Peak n";

		public string FACE_Lip_Upper_Curves_p = "FACE_Lip Upper Curves p";

		public string FACE_Lip_Upper_Curves_n = "FACE_Lip Upper Curves n";

		public string FACE_Lip_Upper_Lip_Groove_Angle_p = "FACE_Lip Upper Lip Groove Angle p";

		public string FACE_Lip_Upper_Lip_Groove_Angle_n = "FACE_Lip Upper Lip Groove Angle n";

		public string FACE_Lip_Upper_Lip_Groove_Depth = "FACE_Lip Upper Lip Groove Depth";

		public string FACE_Lip_Upper_Lip_Groove_Tone_n = "FACE_Lip Upper Lip Groove Tone n";

		public string FACE_Lip_Upper_Lip_Groove_Tone_p = "FACE_Lip Upper Lip Groove Tone p";

		public string FACE_Lip_Upper_Lip_Groove_Width_p = "FACE_Lip Upper Lip Groove Width p";

		public string FACE_Lip_Upper_Lip_Groove_Width_n = "FACE_Lip Upper Lip Groove Width n";

		public string FACE_Lip_Upper_Lip_Middle_Fill = "FACE_Lip Upper Lip Middle Fill";

		public string FACE_Lip_Upper_Size_p = "FACE_Lip Upper Size p";

		public string FACE_Lip_Upper_Size_n = "FACE_Lip Upper Size n";

		public string FACE_Lips_Heart = "FACE_Lips Heart";

		public string FACE_Mouth_Angle_p = "FACE_Mouth Angle p";

		public string FACE_Mouth_Angle_n = "FACE_Mouth Angle n";

		public string FACE_Mouth_Corner_Of_The_Mouth_p = "FACE_Mouth Corner Of The Mouth p";

		public string FACE_Mouth_Corner_Of_The_Mouth_n = "FACE_Mouth Corner Of The Mouth n";

		public string FACE_Mouth_Curves_p = "FACE_Mouth Curves p";

		public string FACE_Mouth_Curves_n = "FACE_Mouth Curves n";

		public string FACE_Mouth_Width_p = "FACE_Mouth Width p";

		public string FACE_Mouth_Width_n = "FACE_Mouth Width n";

		public string FACE_Brow__Wrinkle = "FACE_Brow  Wrinkle";

		public string FACE_Brow_Lower_n = "FACE_Brow Lower n";

		public string FACE_Brow_Lower_p = "FACE_Brow Lower p";

		public string FACE_Brow_Near_Brown_n = "FACE_Brow Near Brown n";

		public string FACE_Brow_Near_Brown_p = "FACE_Brow Near Brown p";

		public string FACE_Brow_Width_p = "FACE_Brow Width p";

		public string FACE_Brow_Width_n = "FACE_Brow Width n";

		public string FACE_Brown_Angle_p = "FACE_Brown Angle p";

		public string FACE_Brown_Angle_n = "FACE_Brown Angle n";

		public string FACE_Brown_Depth_p = "FACE_Brown Depth p";

		public string FACE_Brown_Depth_n = "FACE_Brown Depth n";

		public string FACE_Chin__Width = "FACE_Chin  Width";

		public string FACE_Chin_Cleft = "FACE_Chin Cleft";

		public string FACE_Chin_Crease_p = "FACE_Chin Crease p";

		public string FACE_Chin_Crease_n = "FACE_Chin Crease n";

		public string FACE_Chin_Depth_p = "FACE_Chin Depth p";

		public string FACE_Chin_Depth_n = "FACE_Chin Depth n";

		public string FACE_Chin_Length_p = "FACE_Chin Length p";

		public string FACE_Chin_Length_n = "FACE_Chin Length n";

		public string FACE_Chin_Recede_p = "FACE_Chin Recede p";

		public string FACE_Chin_Recede_n = "FACE_Chin Recede n";

		public string FACE_Chin_Square_p = "FACE_Chin Square p";

		public string FACE_Chin_Square_n = "FACE_Chin Square n";

		public string FACE_Jaw_Angle_p = "FACE_Jaw Angle p";

		public string FACE_Jaw_Angle_n = "FACE_Jaw Angle n";

		public string FACE_Jaw_Corner_Width_p = "FACE_Jaw Corner Width p";

		public string FACE_Jaw_Corner_Width_n = "FACE_Jaw Corner Width n";

		public string FACE_Jaw_Curve_p = "FACE_Jaw Curve p";

		public string FACE_Jaw_Curve_n = "FACE_Jaw Curve n";

		public string FACE_Jaw_Define = "FACE_Jaw Define";

		public string FACE_Jaw_Line_Depth_p = "FACE_Jaw Line Depth p";

		public string FACE_Jaw_Line_Depth_n = "FACE_Jaw Line Depth n";

		public string FACE_Jaw_Size_p = "FACE_Jaw Size p";

		public string FACE_Jaw_Size_n = "FACE_Jaw Size n";

		public string FACE_Sharp_Chin = "FACE_Sharp Chin";

		public string FACE_Heart_p = "FACE_Heart p";

		public string FACE_Heart_n = "FACE_Heart n";

		public string FACE_Narrow_p = "FACE_Narrow p";

		public string FACE_Narrow_n = "FACE_Narrow n";

		public string FACE_Old = "FACE_Old";

		public string FACE_Round_p = "FACE_Round p";

		public string FACE_Round_n = "FACE_Round n";

		public string FACE_Square_p = "FACE_Square p";

		public string FACE_Square_n = "FACE_Square n";

		public string FACE_Young = "FACE_Young";

		public string BODY_Niple_OutSize_p = "BODY_Niple_OutSize_p";

		public string BODY_Niple_OutSize_n = "BODY_Niple_OutSize_n";

		public string BODY_Niple_Punta_Definicion = "BODY_Niple_Punta_Definicion";

		public string BODY_Niple_Base_Definicion = "BODY_Niple_Base_Definicion";

		public string BODY_VagLav_Ancho_Bajos = "BODY_VagLav_Ancho_Bajos";

		public string BODY_VagLav_Ancho_Medios = "BODY_VagLav_Ancho_Medios";

		public string BODY_VagLav_Ancho_Altos = "BODY_VagLav_Ancho_Altos";

		public string BODY_VagLav_Altura_p = "BODY_VagLav_Altura p";

		public string BODY_VagLav_Altura_n = "BODY_VagLav_Altura n";

		public string BODY_VagLav_Close_l = "BODY_VagLav_Close l";

		public string BODY_VagLav_Close_r = "BODY_VagLav_Close r";

		public string BODY_VagLav_Open_l = "BODY_VagLav_Open l";

		public string BODY_VagLav_Open_r = "BODY_VagLav_Open r";

		public string BODY_VagLav_AnchoDentro_Bajos = "BODY_VagLav_AnchoDentro_Bajos";

		public string BODY_VagLav_AnchoDentro_Medios = "BODY_VagLav_AnchoDentro_Medios";

		public string BODY_VagLav_AnchoDentro_Altos = "BODY_VagLav_AnchoDentro_Altos";

		public string BODY_VagLav_Irregularidad_a = "BODY_VagLav_Irregularidad a";

		public string BODY_VagLav_Irregularidad_b = "BODY_VagLav_Irregularidad b";

		public string BODY_VagLav_Irregularidad_c = "BODY_VagLav_Irregularidad c";

		public string BODY_VagLav_Desgaste = "BODY_VagLav_Desgaste";

		public string BODY_VagHole_Contraste_p = "BODY_VagHole_Contraste p";

		public string BODY_VagHole_Contraste_n = "BODY_VagHole_Contraste n";

		public string BODY_VagHole_Irregularidad_a = "BODY_VagHole_Irregularidad a";

		public string BODY_VagHole_Irregularidad_b = "BODY_VagHole_Irregularidad b";

		public string BODY_VagHole_Irregularidad_c = "BODY_VagHole_Irregularidad c";

		public string BODY_VagHole_Abierto = "BODY_VagHole_Abierto";

		public string BODY_VagHole_Cerrado = "BODY_VagHole_Cerrado";

		public string BODY_AnusHole_Irregularidad_a = "BODY_AnusHole_Irregularidad a";

		public string BODY_AnusHole_Irregularidad_b = "BODY_AnusHole_Irregularidad b";

		public string BODY_AnusHole_Irregularidad_c = "BODY_AnusHole_Irregularidad c";

		public string BODY_AnusHole_Arrugas = "BODY_AnusHole_Arrugas";

		public string BODY_AnusHole_Irregularidad_d = "BODY_AnusHole_Irregularidad d";

		public string BODY_AnusHole_Profundidad = "BODY_AnusHole_Profundidad";

		public string BODY_Vag_Anus_Coneccion = "BODY_Vag_Anus_Coneccion";

		public string BODY_Fat_p = "BODY_Fat p";

		public string BODY_Fat_n = "BODY_Fat n";

		public string FACE_Fente_Ancho_pn = "FACE_Fente Ancho pn";

		public string FACE_Fente_Adelante_pn = "FACE_Fente Adelante pn";

		public string PEZON_tipo_Zero = "PEZON_Typo_Zero";

		public string PEZON_tipo_A_Normales = "PEZON_Typo_A_Normal";

		public string PEZON_tipo_A = "PEZON_Typo_A";

		public string PEZON_tipo_A_Extra = "PEZON_Typo_A_Extra";

		public string PEZON_tipo_B = "PEZON_Typo_B";

		public string PEZON_tipo_B_Extra = "PEZON_Typo_B Extra";

		public string PEZON_tipo_C = "PEZON_Typo_C";

		public string PEZON_tipo_D = "PEZON_Typo_D";

		public string PEZON_tipo_D_Extra = "PEZON_Typo_D_Extra";

		string IMapaDeFemaleBlendShapes<string>.PEZON_tipo_Zero => PEZON_tipo_Zero;

		string IMapaDeFemaleBlendShapes<string>.PEZON_tipo_A_Normales => PEZON_tipo_A_Normales;

		string IMapaDeFemaleBlendShapes<string>.PEZON_tipo_A => PEZON_tipo_A;

		string IMapaDeFemaleBlendShapes<string>.PEZON_tipo_A_Extra => PEZON_tipo_A_Extra;

		string IMapaDeFemaleBlendShapes<string>.PEZON_tipo_B => PEZON_tipo_B;

		string IMapaDeFemaleBlendShapes<string>.PEZON_tipo_B_Extra => PEZON_tipo_B_Extra;

		string IMapaDeFemaleBlendShapes<string>.PEZON_tipo_C => PEZON_tipo_C;

		string IMapaDeFemaleBlendShapes<string>.PEZON_tipo_D => PEZON_tipo_D;

		string IMapaDeFemaleBlendShapes<string>.PEZON_tipo_D_Extra => PEZON_tipo_D_Extra;

		string IMapaDeFemaleBlendShapes<string>.BODY_Fat_p => BODY_Fat_p;

		string IMapaDeFemaleBlendShapes<string>.BODY_Fat_n => BODY_Fat_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Almond_Inner_p => FACE_Eye_Almond_Inner_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Almond_Inner_n => FACE_Eye_Almond_Inner_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Crows_Feet => FACE_Eye_Crows_Feet;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Double_eyelid_type_n => FACE_Eye_Double_eyelid_type_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Double_eyelid_type_p => FACE_Eye_Double_eyelid_type_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_DownTurned_Eye => FACE_Eye_DownTurned_Eye;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Height_Inner_n => FACE_Eye_Height_Inner_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Height_Inner_p => FACE_Eye_Height_Inner_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Height_Outer_n => FACE_Eye_Height_Outer_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Height_Outer_p => FACE_Eye_Height_Outer_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Inner_Depth_n => FACE_Eye_Inner_Depth_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Inner_Depth_p => FACE_Eye_Inner_Depth_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Lacrimals_Pinch_n => FACE_Eye_Lacrimals_Pinch_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Lacrimals_Pinch_p => FACE_Eye_Lacrimals_Pinch_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Lower_Eyelashes_Length => FACE_Eye_Lower_Eyelashes_Length;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Round => FACE_Eye_Round;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Thin => FACE_Eye_Thin;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Upper_Eyelashes_Length => FACE_Eye_Upper_Eyelashes_Length;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Wrinkle_Inner_n => FACE_Eye_Wrinkle_Inner_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eye_Wrinkle_Inner_p => FACE_Eye_Wrinkle_Inner_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eyelid_Bottom_Define => FACE_Eyelid_Bottom_Define;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eyelid_Bottom_Out_Height_n => FACE_Eyelid_Bottom_Out_Height_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eyelid_Bottom_Out_Height_p => FACE_Eyelid_Bottom_Out_Height_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eyelid_Heavy => FACE_Eyelid_Heavy;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eyelid_Lower_Height_n => FACE_Eyelid_Lower_Height_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eyelid_Lower_Height_p => FACE_Eyelid_Lower_Height_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eyelid_Smooth_n => FACE_Eyelid_Smooth_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eyelid_Smooth_p => FACE_Eyelid_Smooth_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eyelid_Top_Flat => FACE_Eyelid_Top_Flat;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eyelid_Top_In_Height_n => FACE_Eyelid_Top_In_Height_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eyelid_Top_In_Height_p => FACE_Eyelid_Top_In_Height_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eyelid_Upper_Height_n => FACE_Eyelid_Upper_Height_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Eyelid_Upper_Height_p => FACE_Eyelid_Upper_Height_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Cheek_Bones_Bulge => FACE_Cheek_Bones_Bulge;

		string IMapaDeFemaleBlendShapes<string>.FACE_Cheek_Bones_Height_n => FACE_Cheek_Bones_Height_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Cheek_Bones_Height_p => FACE_Cheek_Bones_Height_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Cheek_Bones_Size_p => FACE_Cheek_Bones_Size_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Cheek_Bones_Size_n => FACE_Cheek_Bones_Size_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Cheek_Depth_p => FACE_Cheek_Depth_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Cheek_Depth_n => FACE_Cheek_Depth_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Cheek_Dimple_Crease => FACE_Cheek_Dimple_Crease;

		string IMapaDeFemaleBlendShapes<string>.FACE_Cheek_Face_Flat_p => FACE_Cheek_Face_Flat_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Cheek_Face_Flat_n => FACE_Cheek_Face_Flat_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Cheek_Mouth_Sphincter => FACE_Cheek_Mouth_Sphincter;

		string IMapaDeFemaleBlendShapes<string>.FACE_Cheek_Sink => FACE_Cheek_Sink;

		string IMapaDeFemaleBlendShapes<string>.FACE_Crease_Inner_Cheek => FACE_Crease_Inner_Cheek;

		string IMapaDeFemaleBlendShapes<string>.FACE_Crease_Lower_Cheek => FACE_Crease_Lower_Cheek;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Aquiline_nose => FACE_Nose_Aquiline_nose;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Bridge_Depth_p => FACE_Nose_Bridge_Depth_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Bridge_Depth_n => FACE_Nose_Bridge_Depth_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Bridge_Flatten => FACE_Nose_Bridge_Flatten;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Bridge_Height_p => FACE_Nose_Bridge_Height_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Bridge_Height_n => FACE_Nose_Bridge_Height_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Bridge_Skew_p => FACE_Nose_Bridge_Skew_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Bridge_Skew_n => FACE_Nose_Bridge_Skew_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Bridge_Slope_p => FACE_Nose_Bridge_Slope_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Bridge_Slope_n => FACE_Nose_Bridge_Slope_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Bump_p => FACE_Nose_Bump_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Bump_n => FACE_Nose_Bump_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Chisel_Nose_n => FACE_Nose_Chisel_Nose_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Chisel_Nose_p => FACE_Nose_Chisel_Nose_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Dorsal_Hump => FACE_Nose_Dorsal_Hump;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Flat => FACE_Nose_Flat;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Philtrum_Concave_p => FACE_Nose_Philtrum_Concave_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Philtrum_Concave_n => FACE_Nose_Philtrum_Concave_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Pinch_p => FACE_Nose_Pinch_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Pinch_n => FACE_Nose_Pinch_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Ridge_p => FACE_Nose_Ridge_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Ridge_n => FACE_Nose_Ridge_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Ridge_Width_p => FACE_Nose_Ridge_Width_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Ridge_Width_n => FACE_Nose_Ridge_Width_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Scale => FACE_Nose_Scale;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Septum_Depth => FACE_Nose_Septum_Depth;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Septum_Height_p => FACE_Nose_Septum_Height_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Septum_Height_n => FACE_Nose_Septum_Height_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Septum_Width_p => FACE_Nose_Septum_Width_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Septum_Width_n => FACE_Nose_Septum_Width_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Tip_Depth_p => FACE_Nose_Tip_Depth_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Tip_Depth_n => FACE_Nose_Tip_Depth_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Tip_Flat => FACE_Nose_Tip_Flat;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Tip_Height_p => FACE_Nose_Tip_Height_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Tip_Height_n => FACE_Nose_Tip_Height_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Tip_Round => FACE_Nose_Tip_Round;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Tip_Slope_p => FACE_Nose_Tip_Slope_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Tip_Slope_n => FACE_Nose_Tip_Slope_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Tip_Tone_p => FACE_Nose_Tip_Tone_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Tip_Tone_n => FACE_Nose_Tip_Tone_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Tip_Width_p => FACE_Nose_Tip_Width_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Tip_Width_n => FACE_Nose_Tip_Width_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Twist_p => FACE_Nose_Twist_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nose_Twist_n => FACE_Nose_Twist_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nostril_Angle_p => FACE_Nostril_Angle_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nostril_Angle_n => FACE_Nostril_Angle_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nostril_Depth_n => FACE_Nostril_Depth_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nostril_Flesh_Size_p => FACE_Nostril_Flesh_Size_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nostril_Flesh_Size_n => FACE_Nostril_Flesh_Size_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nostril_Height_p => FACE_Nostril_Height_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nostril_Height_n => FACE_Nostril_Height_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nostril_Scale_p => FACE_Nostril_Scale_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nostril_Scale_n => FACE_Nostril_Scale_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nostril_Type_A_p => FACE_Nostril_Type_A_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nostril_Type_A_n => FACE_Nostril_Type_A_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nostrils_Width_p => FACE_Nostrils_Width_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Nostrils_Width_n => FACE_Nostrils_Width_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Edge_Define_p => FACE_Lip_Edge_Define_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Edge_Define_n => FACE_Lip_Edge_Define_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Lower_Depth => FACE_Lip_Lower_Depth;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Lower_Size_p => FACE_Lip_Lower_Size_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Lower_Size_n => FACE_Lip_Lower_Size_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Lower_Width_p => FACE_Lip_Lower_Width_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Lower_Width_n => FACE_Lip_Lower_Width_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Tone_p => FACE_Lip_Tone_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Tone_n => FACE_Lip_Tone_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Top_Peak_p => FACE_Lip_Top_Peak_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Top_Peak_n => FACE_Lip_Top_Peak_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Upper_Curves_p => FACE_Lip_Upper_Curves_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Upper_Curves_n => FACE_Lip_Upper_Curves_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Upper_Lip_Groove_Angle_p => FACE_Lip_Upper_Lip_Groove_Angle_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Upper_Lip_Groove_Angle_n => FACE_Lip_Upper_Lip_Groove_Angle_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Upper_Lip_Groove_Depth => FACE_Lip_Upper_Lip_Groove_Depth;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Upper_Lip_Groove_Tone_n => FACE_Lip_Upper_Lip_Groove_Tone_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Upper_Lip_Groove_Tone_p => FACE_Lip_Upper_Lip_Groove_Tone_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Upper_Lip_Groove_Width_p => FACE_Lip_Upper_Lip_Groove_Width_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Upper_Lip_Groove_Width_n => FACE_Lip_Upper_Lip_Groove_Width_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Upper_Lip_Middle_Fill => FACE_Lip_Upper_Lip_Middle_Fill;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Upper_Size_p => FACE_Lip_Upper_Size_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lip_Upper_Size_n => FACE_Lip_Upper_Size_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Lips_Heart => FACE_Lips_Heart;

		string IMapaDeFemaleBlendShapes<string>.FACE_Mouth_Angle_p => FACE_Mouth_Angle_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Mouth_Angle_n => FACE_Mouth_Angle_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Mouth_Corner_Of_The_Mouth_p => FACE_Mouth_Corner_Of_The_Mouth_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Mouth_Corner_Of_The_Mouth_n => FACE_Mouth_Corner_Of_The_Mouth_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Mouth_Curves_p => FACE_Mouth_Curves_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Mouth_Curves_n => FACE_Mouth_Curves_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Mouth_Width_p => FACE_Mouth_Width_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Mouth_Width_n => FACE_Mouth_Width_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Brow__Wrinkle => FACE_Brow__Wrinkle;

		string IMapaDeFemaleBlendShapes<string>.FACE_Brow_Lower_n => FACE_Brow_Lower_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Brow_Lower_p => FACE_Brow_Lower_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Brow_Near_Brown_n => FACE_Brow_Near_Brown_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Brow_Near_Brown_p => FACE_Brow_Near_Brown_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Brow_Width_p => FACE_Brow_Width_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Brow_Width_n => FACE_Brow_Width_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Brown_Angle_p => FACE_Brown_Angle_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Brown_Angle_n => FACE_Brown_Angle_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Brown_Depth_p => FACE_Brown_Depth_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Brown_Depth_n => FACE_Brown_Depth_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Chin__Width => FACE_Chin__Width;

		string IMapaDeFemaleBlendShapes<string>.FACE_Chin_Cleft => FACE_Chin_Cleft;

		string IMapaDeFemaleBlendShapes<string>.FACE_Chin_Crease_p => FACE_Chin_Crease_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Chin_Crease_n => FACE_Chin_Crease_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Chin_Depth_p => FACE_Chin_Depth_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Chin_Depth_n => FACE_Chin_Depth_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Chin_Length_p => FACE_Chin_Length_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Chin_Length_n => FACE_Chin_Length_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Chin_Recede_p => FACE_Chin_Recede_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Chin_Recede_n => FACE_Chin_Recede_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Chin_Square_p => FACE_Chin_Square_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Chin_Square_n => FACE_Chin_Square_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Jaw_Angle_p => FACE_Jaw_Angle_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Jaw_Angle_n => FACE_Jaw_Angle_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Jaw_Corner_Width_p => FACE_Jaw_Corner_Width_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Jaw_Corner_Width_n => FACE_Jaw_Corner_Width_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Jaw_Curve_p => FACE_Jaw_Curve_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Jaw_Curve_n => FACE_Jaw_Curve_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Jaw_Define => FACE_Jaw_Define;

		string IMapaDeFemaleBlendShapes<string>.FACE_Jaw_Line_Depth_p => FACE_Jaw_Line_Depth_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Jaw_Line_Depth_n => FACE_Jaw_Line_Depth_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Jaw_Size_p => FACE_Jaw_Size_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Jaw_Size_n => FACE_Jaw_Size_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Sharp_Chin => FACE_Sharp_Chin;

		string IMapaDeFemaleBlendShapes<string>.FACE_Heart_p => FACE_Heart_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Heart_n => FACE_Heart_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Narrow_p => FACE_Narrow_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Narrow_n => FACE_Narrow_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Old => FACE_Old;

		string IMapaDeFemaleBlendShapes<string>.FACE_Round_p => FACE_Round_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Round_n => FACE_Round_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Square_p => FACE_Square_p;

		string IMapaDeFemaleBlendShapes<string>.FACE_Square_n => FACE_Square_n;

		string IMapaDeFemaleBlendShapes<string>.FACE_Young => FACE_Young;

		string IMapaDeFemaleBlendShapes<string>.BODY_Niple_OutSize_p => BODY_Niple_OutSize_p;

		string IMapaDeFemaleBlendShapes<string>.BODY_Niple_OutSize_n => BODY_Niple_OutSize_n;

		string IMapaDeFemaleBlendShapes<string>.BODY_Niple_Punta_Definicion => BODY_Niple_Punta_Definicion;

		string IMapaDeFemaleBlendShapes<string>.BODY_Niple_Base_Definicion => BODY_Niple_Base_Definicion;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_Ancho_Bajos => BODY_VagLav_Ancho_Bajos;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_Ancho_Medios => BODY_VagLav_Ancho_Medios;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_Ancho_Altos => BODY_VagLav_Ancho_Altos;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_Altura_p => BODY_VagLav_Altura_p;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_Altura_n => BODY_VagLav_Altura_n;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_Close_l => BODY_VagLav_Close_l;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_Close_r => BODY_VagLav_Close_r;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_Open_l => BODY_VagLav_Open_l;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_Open_r => BODY_VagLav_Open_r;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_AnchoDentro_Bajos => BODY_VagLav_AnchoDentro_Bajos;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_AnchoDentro_Medios => BODY_VagLav_AnchoDentro_Medios;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_AnchoDentro_Altos => BODY_VagLav_AnchoDentro_Altos;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_Irregularidad_a => BODY_VagLav_Irregularidad_a;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_Irregularidad_b => BODY_VagLav_Irregularidad_b;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_Irregularidad_c => BODY_VagLav_Irregularidad_c;

		string IMapaDeFemaleBlendShapes<string>.BODY_VagLav_Desgaste => BODY_VagLav_Desgaste;

		string IMapaDeFemaleBlendShapes<string>.BODY_Vag_Anus_Coneccion => BODY_Vag_Anus_Coneccion;

		string IMapaDeFemaleBlendShapes<string>.FACE_Fente_Ancho_pn => FACE_Fente_Ancho_pn;

		string IMapaDeFemaleBlendShapes<string>.FACE_Fente_Adelante_pn => FACE_Fente_Adelante_pn;

		string IMapaDeFemaleVagHoleBlendShapes<string>.BODY_VagHole_Contraste_p => BODY_VagHole_Contraste_p;

		string IMapaDeFemaleVagHoleBlendShapes<string>.BODY_VagHole_Contraste_n => BODY_VagHole_Contraste_n;

		string IMapaDeFemaleVagHoleBlendShapes<string>.BODY_VagHole_Irregularidad_a => BODY_VagHole_Irregularidad_a;

		string IMapaDeFemaleVagHoleBlendShapes<string>.BODY_VagHole_Irregularidad_b => BODY_VagHole_Irregularidad_b;

		string IMapaDeFemaleVagHoleBlendShapes<string>.BODY_VagHole_Irregularidad_c => BODY_VagHole_Irregularidad_c;

		string IMapaDeFemaleVagHoleBlendShapes<string>.BODY_VagHole_Abierto => BODY_VagHole_Abierto;

		string IMapaDeFemaleVagHoleBlendShapes<string>.BODY_VagHole_Cerrado => BODY_VagHole_Cerrado;

		string IMapaDeFemaleVAnusHoleBlendShapes<string>.BODY_AnusHole_Irregularidad_a => BODY_AnusHole_Irregularidad_a;

		string IMapaDeFemaleVAnusHoleBlendShapes<string>.BODY_AnusHole_Irregularidad_b => BODY_AnusHole_Irregularidad_b;

		string IMapaDeFemaleVAnusHoleBlendShapes<string>.BODY_AnusHole_Irregularidad_c => BODY_AnusHole_Irregularidad_c;

		string IMapaDeFemaleVAnusHoleBlendShapes<string>.BODY_AnusHole_Arrugas => BODY_AnusHole_Arrugas;

		string IMapaDeFemaleVAnusHoleBlendShapes<string>.BODY_AnusHole_Irregularidad_d => BODY_AnusHole_Irregularidad_d;

		string IMapaDeFemaleVAnusHoleBlendShapes<string>.BODY_AnusHole_Profundidad => BODY_AnusHole_Profundidad;

		protected override void OnJuegoLanzadoValoresUnicos()
		{
		}

		protected override void LoadValores(List<string> names, List<string> fields)
		{
			names.Add(FACE_Eye_Almond_Inner_p);
			fields.Add("FACE_Eye_Almond_Inner_p");
			names.Add(FACE_Eye_Almond_Inner_n);
			fields.Add("FACE_Eye_Almond_Inner_n");
			names.Add(FACE_Eye_Crows_Feet);
			fields.Add("FACE_Eye_Crows_Feet");
			names.Add(FACE_Eye_Double_eyelid_type_n);
			fields.Add("FACE_Eye_Double_eyelid_type_n");
			names.Add(FACE_Eye_Double_eyelid_type_p);
			fields.Add("FACE_Eye_Double_eyelid_type_p");
			names.Add(FACE_Eye_DownTurned_Eye);
			fields.Add("FACE_Eye_DownTurned_Eye");
			names.Add(FACE_Eye_Height_Inner_n);
			fields.Add("FACE_Eye_Height_Inner_n");
			names.Add(FACE_Eye_Height_Inner_p);
			fields.Add("FACE_Eye_Height_Inner_p");
			names.Add(FACE_Eye_Height_Outer_n);
			fields.Add("FACE_Eye_Height_Outer_n");
			names.Add(FACE_Eye_Height_Outer_p);
			fields.Add("FACE_Eye_Height_Outer_p");
			names.Add(FACE_Eye_Inner_Depth_n);
			fields.Add("FACE_Eye_Inner_Depth_n");
			names.Add(FACE_Eye_Inner_Depth_p);
			fields.Add("FACE_Eye_Inner_Depth_p");
			names.Add(FACE_Eye_Lacrimals_Pinch_n);
			fields.Add("FACE_Eye_Lacrimals_Pinch_n");
			names.Add(FACE_Eye_Lacrimals_Pinch_p);
			fields.Add("FACE_Eye_Lacrimals_Pinch_p");
			names.Add(FACE_Eye_Lower_Eyelashes_Length);
			fields.Add("FACE_Eye_Lower_Eyelashes_Length");
			names.Add(FACE_Eye_Round);
			fields.Add("FACE_Eye_Round");
			names.Add(FACE_Eye_Thin);
			fields.Add("FACE_Eye_Thin");
			names.Add(FACE_Eye_Upper_Eyelashes_Length);
			fields.Add("FACE_Eye_Upper_Eyelashes_Length");
			names.Add(FACE_Eye_Wrinkle_Inner_n);
			fields.Add("FACE_Eye_Wrinkle_Inner_n");
			names.Add(FACE_Eye_Wrinkle_Inner_p);
			fields.Add("FACE_Eye_Wrinkle_Inner_p");
			names.Add(FACE_Eyelid_Bottom_Define);
			fields.Add("FACE_Eyelid_Bottom_Define");
			names.Add(FACE_Eyelid_Bottom_Out_Height_n);
			fields.Add("FACE_Eyelid_Bottom_Out_Height_n");
			names.Add(FACE_Eyelid_Bottom_Out_Height_p);
			fields.Add("FACE_Eyelid_Bottom_Out_Height_p");
			names.Add(FACE_Eyelid_Heavy);
			fields.Add("FACE_Eyelid_Heavy");
			names.Add(FACE_Eyelid_Lower_Height_n);
			fields.Add("FACE_Eyelid_Lower_Height_n");
			names.Add(FACE_Eyelid_Lower_Height_p);
			fields.Add("FACE_Eyelid_Lower_Height_p");
			names.Add(FACE_Eyelid_Smooth_n);
			fields.Add("FACE_Eyelid_Smooth_n");
			names.Add(FACE_Eyelid_Smooth_p);
			fields.Add("FACE_Eyelid_Smooth_p");
			names.Add(FACE_Eyelid_Top_Flat);
			fields.Add("FACE_Eyelid_Top_Flat");
			names.Add(FACE_Eyelid_Top_In_Height_n);
			fields.Add("FACE_Eyelid_Top_In_Height_n");
			names.Add(FACE_Eyelid_Top_In_Height_p);
			fields.Add("FACE_Eyelid_Top_In_Height_p");
			names.Add(FACE_Eyelid_Upper_Height_n);
			fields.Add("FACE_Eyelid_Upper_Height_n");
			names.Add(FACE_Eyelid_Upper_Height_p);
			fields.Add("FACE_Eyelid_Upper_Height_p");
			names.Add(FACE_Cheek_Bones_Bulge);
			fields.Add("FACE_Cheek_Bones_Bulge");
			names.Add(FACE_Cheek_Bones_Height_n);
			fields.Add("FACE_Cheek_Bones_Height_n");
			names.Add(FACE_Cheek_Bones_Height_p);
			fields.Add("FACE_Cheek_Bones_Height_p");
			names.Add(FACE_Cheek_Bones_Size_p);
			fields.Add("FACE_Cheek_Bones_Size_p");
			names.Add(FACE_Cheek_Bones_Size_n);
			fields.Add("FACE_Cheek_Bones_Size_n");
			names.Add(FACE_Cheek_Depth_p);
			fields.Add("FACE_Cheek_Depth_p");
			names.Add(FACE_Cheek_Depth_n);
			fields.Add("FACE_Cheek_Depth_n");
			names.Add(FACE_Cheek_Dimple_Crease);
			fields.Add("FACE_Cheek_Dimple_Crease");
			names.Add(FACE_Cheek_Face_Flat_p);
			fields.Add("FACE_Cheek_Face_Flat_p");
			names.Add(FACE_Cheek_Face_Flat_n);
			fields.Add("FACE_Cheek_Face_Flat_n");
			names.Add(FACE_Cheek_Mouth_Sphincter);
			fields.Add("FACE_Cheek_Mouth_Sphincter");
			names.Add(FACE_Cheek_Sink);
			fields.Add("FACE_Cheek_Sink");
			names.Add(FACE_Crease_Inner_Cheek);
			fields.Add("FACE_Crease_Inner_Cheek");
			names.Add(FACE_Crease_Lower_Cheek);
			fields.Add("FACE_Crease_Lower_Cheek");
			names.Add(FACE_Nose_Aquiline_nose);
			fields.Add("FACE_Nose_Aquiline_nose");
			names.Add(FACE_Nose_Bridge_Depth_p);
			fields.Add("FACE_Nose_Bridge_Depth_p");
			names.Add(FACE_Nose_Bridge_Depth_n);
			fields.Add("FACE_Nose_Bridge_Depth_n");
			names.Add(FACE_Nose_Bridge_Flatten);
			fields.Add("FACE_Nose_Bridge_Flatten");
			names.Add(FACE_Nose_Bridge_Height_p);
			fields.Add("FACE_Nose_Bridge_Height_p");
			names.Add(FACE_Nose_Bridge_Height_n);
			fields.Add("FACE_Nose_Bridge_Height_n");
			names.Add(FACE_Nose_Bridge_Skew_p);
			fields.Add("FACE_Nose_Bridge_Skew_p");
			names.Add(FACE_Nose_Bridge_Skew_n);
			fields.Add("FACE_Nose_Bridge_Skew_n");
			names.Add(FACE_Nose_Bridge_Slope_p);
			fields.Add("FACE_Nose_Bridge_Slope_p");
			names.Add(FACE_Nose_Bridge_Slope_n);
			fields.Add("FACE_Nose_Bridge_Slope_n");
			names.Add(FACE_Nose_Bump_p);
			fields.Add("FACE_Nose_Bump_p");
			names.Add(FACE_Nose_Bump_n);
			fields.Add("FACE_Nose_Bump_n");
			names.Add(FACE_Nose_Chisel_Nose_n);
			fields.Add("FACE_Nose_Chisel_Nose_n");
			names.Add(FACE_Nose_Chisel_Nose_p);
			fields.Add("FACE_Nose_Chisel_Nose_p");
			names.Add(FACE_Nose_Dorsal_Hump);
			fields.Add("FACE_Nose_Dorsal_Hump");
			names.Add(FACE_Nose_Flat);
			fields.Add("FACE_Nose_Flat");
			names.Add(FACE_Nose_Philtrum_Concave_p);
			fields.Add("FACE_Nose_Philtrum_Concave_p");
			names.Add(FACE_Nose_Philtrum_Concave_n);
			fields.Add("FACE_Nose_Philtrum_Concave_n");
			names.Add(FACE_Nose_Pinch_p);
			fields.Add("FACE_Nose_Pinch_p");
			names.Add(FACE_Nose_Pinch_n);
			fields.Add("FACE_Nose_Pinch_n");
			names.Add(FACE_Nose_Ridge_p);
			fields.Add("FACE_Nose_Ridge_p");
			names.Add(FACE_Nose_Ridge_n);
			fields.Add("FACE_Nose_Ridge_n");
			names.Add(FACE_Nose_Ridge_Width_p);
			fields.Add("FACE_Nose_Ridge_Width_p");
			names.Add(FACE_Nose_Ridge_Width_n);
			fields.Add("FACE_Nose_Ridge_Width_n");
			names.Add(FACE_Nose_Scale);
			fields.Add("FACE_Nose_Scale");
			names.Add(FACE_Nose_Septum_Depth);
			fields.Add("FACE_Nose_Septum_Depth");
			names.Add(FACE_Nose_Septum_Height_p);
			fields.Add("FACE_Nose_Septum_Height_p");
			names.Add(FACE_Nose_Septum_Height_n);
			fields.Add("FACE_Nose_Septum_Height_n");
			names.Add(FACE_Nose_Septum_Width_p);
			fields.Add("FACE_Nose_Septum_Width_p");
			names.Add(FACE_Nose_Septum_Width_n);
			fields.Add("FACE_Nose_Septum_Width_n");
			names.Add(FACE_Nose_Tip_Depth_p);
			fields.Add("FACE_Nose_Tip_Depth_p");
			names.Add(FACE_Nose_Tip_Depth_n);
			fields.Add("FACE_Nose_Tip_Depth_n");
			names.Add(FACE_Nose_Tip_Flat);
			fields.Add("FACE_Nose_Tip_Flat");
			names.Add(FACE_Nose_Tip_Height_p);
			fields.Add("FACE_Nose_Tip_Height_p");
			names.Add(FACE_Nose_Tip_Height_n);
			fields.Add("FACE_Nose_Tip_Height_n");
			names.Add(FACE_Nose_Tip_Round);
			fields.Add("FACE_Nose_Tip_Round");
			names.Add(FACE_Nose_Tip_Slope_p);
			fields.Add("FACE_Nose_Tip_Slope_p");
			names.Add(FACE_Nose_Tip_Slope_n);
			fields.Add("FACE_Nose_Tip_Slope_n");
			names.Add(FACE_Nose_Tip_Tone_p);
			fields.Add("FACE_Nose_Tip_Tone_p");
			names.Add(FACE_Nose_Tip_Tone_n);
			fields.Add("FACE_Nose_Tip_Tone_n");
			names.Add(FACE_Nose_Tip_Width_p);
			fields.Add("FACE_Nose_Tip_Width_p");
			names.Add(FACE_Nose_Tip_Width_n);
			fields.Add("FACE_Nose_Tip_Width_n");
			names.Add(FACE_Nose_Twist_p);
			fields.Add("FACE_Nose_Twist_p");
			names.Add(FACE_Nose_Twist_n);
			fields.Add("FACE_Nose_Twist_n");
			names.Add(FACE_Nostril_Angle_p);
			fields.Add("FACE_Nostril_Angle_p");
			names.Add(FACE_Nostril_Angle_n);
			fields.Add("FACE_Nostril_Angle_n");
			names.Add(FACE_Nostril_Depth_n);
			fields.Add("FACE_Nostril_Depth_n");
			names.Add(FACE_Nostril_Flesh_Size_p);
			fields.Add("FACE_Nostril_Flesh_Size_p");
			names.Add(FACE_Nostril_Flesh_Size_n);
			fields.Add("FACE_Nostril_Flesh_Size_n");
			names.Add(FACE_Nostril_Height_p);
			fields.Add("FACE_Nostril_Height_p");
			names.Add(FACE_Nostril_Height_n);
			fields.Add("FACE_Nostril_Height_n");
			names.Add(FACE_Nostril_Scale_p);
			fields.Add("FACE_Nostril_Scale_p");
			names.Add(FACE_Nostril_Scale_n);
			fields.Add("FACE_Nostril_Scale_n");
			names.Add(FACE_Nostril_Type_A_p);
			fields.Add("FACE_Nostril_Type_A_p");
			names.Add(FACE_Nostril_Type_A_n);
			fields.Add("FACE_Nostril_Type_A_n");
			names.Add(FACE_Nostrils_Width_p);
			fields.Add("FACE_Nostrils_Width_p");
			names.Add(FACE_Nostrils_Width_n);
			fields.Add("FACE_Nostrils_Width_n");
			names.Add(FACE_Lip_Edge_Define_p);
			fields.Add("FACE_Lip_Edge_Define_p");
			names.Add(FACE_Lip_Edge_Define_n);
			fields.Add("FACE_Lip_Edge_Define_n");
			names.Add(FACE_Lip_Lower_Depth);
			fields.Add("FACE_Lip_Lower_Depth");
			names.Add(FACE_Lip_Lower_Size_p);
			fields.Add("FACE_Lip_Lower_Size_p");
			names.Add(FACE_Lip_Lower_Size_n);
			fields.Add("FACE_Lip_Lower_Size_n");
			names.Add(FACE_Lip_Lower_Width_p);
			fields.Add("FACE_Lip_Lower_Width_p");
			names.Add(FACE_Lip_Lower_Width_n);
			fields.Add("FACE_Lip_Lower_Width_n");
			names.Add(FACE_Lip_Tone_p);
			fields.Add("FACE_Lip_Tone_p");
			names.Add(FACE_Lip_Tone_n);
			fields.Add("FACE_Lip_Tone_n");
			names.Add(FACE_Lip_Top_Peak_p);
			fields.Add("FACE_Lip_Top_Peak_p");
			names.Add(FACE_Lip_Top_Peak_n);
			fields.Add("FACE_Lip_Top_Peak_n");
			names.Add(FACE_Lip_Upper_Curves_p);
			fields.Add("FACE_Lip_Upper_Curves_p");
			names.Add(FACE_Lip_Upper_Curves_n);
			fields.Add("FACE_Lip_Upper_Curves_n");
			names.Add(FACE_Lip_Upper_Lip_Groove_Angle_p);
			fields.Add("FACE_Lip_Upper_Lip_Groove_Angle_p");
			names.Add(FACE_Lip_Upper_Lip_Groove_Angle_n);
			fields.Add("FACE_Lip_Upper_Lip_Groove_Angle_n");
			names.Add(FACE_Lip_Upper_Lip_Groove_Depth);
			fields.Add("FACE_Lip_Upper_Lip_Groove_Depth");
			names.Add(FACE_Lip_Upper_Lip_Groove_Tone_n);
			fields.Add("FACE_Lip_Upper_Lip_Groove_Tone_n");
			names.Add(FACE_Lip_Upper_Lip_Groove_Tone_p);
			fields.Add("FACE_Lip_Upper_Lip_Groove_Tone_p");
			names.Add(FACE_Lip_Upper_Lip_Groove_Width_p);
			fields.Add("FACE_Lip_Upper_Lip_Groove_Width_p");
			names.Add(FACE_Lip_Upper_Lip_Groove_Width_n);
			fields.Add("FACE_Lip_Upper_Lip_Groove_Width_n");
			names.Add(FACE_Lip_Upper_Lip_Middle_Fill);
			fields.Add("FACE_Lip_Upper_Lip_Middle_Fill");
			names.Add(FACE_Lip_Upper_Size_p);
			fields.Add("FACE_Lip_Upper_Size_p");
			names.Add(FACE_Lip_Upper_Size_n);
			fields.Add("FACE_Lip_Upper_Size_n");
			names.Add(FACE_Lips_Heart);
			fields.Add("FACE_Lips_Heart");
			names.Add(FACE_Mouth_Angle_p);
			fields.Add("FACE_Mouth_Angle_p");
			names.Add(FACE_Mouth_Angle_n);
			fields.Add("FACE_Mouth_Angle_n");
			names.Add(FACE_Mouth_Corner_Of_The_Mouth_p);
			fields.Add("FACE_Mouth_Corner_Of_The_Mouth_p");
			names.Add(FACE_Mouth_Corner_Of_The_Mouth_n);
			fields.Add("FACE_Mouth_Corner_Of_The_Mouth_n");
			names.Add(FACE_Mouth_Curves_p);
			fields.Add("FACE_Mouth_Curves_p");
			names.Add(FACE_Mouth_Curves_n);
			fields.Add("FACE_Mouth_Curves_n");
			names.Add(FACE_Mouth_Width_p);
			fields.Add("FACE_Mouth_Width_p");
			names.Add(FACE_Mouth_Width_n);
			fields.Add("FACE_Mouth_Width_n");
			names.Add(FACE_Brow__Wrinkle);
			fields.Add("FACE_Brow__Wrinkle");
			names.Add(FACE_Brow_Lower_n);
			fields.Add("FACE_Brow_Lower_n");
			names.Add(FACE_Brow_Lower_p);
			fields.Add("FACE_Brow_Lower_p");
			names.Add(FACE_Brow_Near_Brown_n);
			fields.Add("FACE_Brow_Near_Brown_n");
			names.Add(FACE_Brow_Near_Brown_p);
			fields.Add("FACE_Brow_Near_Brown_p");
			names.Add(FACE_Brow_Width_p);
			fields.Add("FACE_Brow_Width_p");
			names.Add(FACE_Brow_Width_n);
			fields.Add("FACE_Brow_Width_n");
			names.Add(FACE_Brown_Angle_p);
			fields.Add("FACE_Brown_Angle_p");
			names.Add(FACE_Brown_Angle_n);
			fields.Add("FACE_Brown_Angle_n");
			names.Add(FACE_Brown_Depth_p);
			fields.Add("FACE_Brown_Depth_p");
			names.Add(FACE_Brown_Depth_n);
			fields.Add("FACE_Brown_Depth_n");
			names.Add(FACE_Chin__Width);
			fields.Add("FACE_Chin__Width");
			names.Add(FACE_Chin_Cleft);
			fields.Add("FACE_Chin_Cleft");
			names.Add(FACE_Chin_Crease_p);
			fields.Add("FACE_Chin_Crease_p");
			names.Add(FACE_Chin_Crease_n);
			fields.Add("FACE_Chin_Crease_n");
			names.Add(FACE_Chin_Depth_p);
			fields.Add("FACE_Chin_Depth_p");
			names.Add(FACE_Chin_Depth_n);
			fields.Add("FACE_Chin_Depth_n");
			names.Add(FACE_Chin_Length_p);
			fields.Add("FACE_Chin_Length_p");
			names.Add(FACE_Chin_Length_n);
			fields.Add("FACE_Chin_Length_n");
			names.Add(FACE_Chin_Recede_p);
			fields.Add("FACE_Chin_Recede_p");
			names.Add(FACE_Chin_Recede_n);
			fields.Add("FACE_Chin_Recede_n");
			names.Add(FACE_Chin_Square_p);
			fields.Add("FACE_Chin_Square_p");
			names.Add(FACE_Chin_Square_n);
			fields.Add("FACE_Chin_Square_n");
			names.Add(FACE_Jaw_Angle_p);
			fields.Add("FACE_Jaw_Angle_p");
			names.Add(FACE_Jaw_Angle_n);
			fields.Add("FACE_Jaw_Angle_n");
			names.Add(FACE_Jaw_Corner_Width_p);
			fields.Add("FACE_Jaw_Corner_Width_p");
			names.Add(FACE_Jaw_Corner_Width_n);
			fields.Add("FACE_Jaw_Corner_Width_n");
			names.Add(FACE_Jaw_Curve_p);
			fields.Add("FACE_Jaw_Curve_p");
			names.Add(FACE_Jaw_Curve_n);
			fields.Add("FACE_Jaw_Curve_n");
			names.Add(FACE_Jaw_Define);
			fields.Add("FACE_Jaw_Define");
			names.Add(FACE_Jaw_Line_Depth_p);
			fields.Add("FACE_Jaw_Line_Depth_p");
			names.Add(FACE_Jaw_Line_Depth_n);
			fields.Add("FACE_Jaw_Line_Depth_n");
			names.Add(FACE_Jaw_Size_p);
			fields.Add("FACE_Jaw_Size_p");
			names.Add(FACE_Jaw_Size_n);
			fields.Add("FACE_Jaw_Size_n");
			names.Add(FACE_Sharp_Chin);
			fields.Add("FACE_Sharp_Chin");
			names.Add(FACE_Heart_p);
			fields.Add("FACE_Heart_p");
			names.Add(FACE_Heart_n);
			fields.Add("FACE_Heart_n");
			names.Add(FACE_Narrow_p);
			fields.Add("FACE_Narrow_p");
			names.Add(FACE_Narrow_n);
			fields.Add("FACE_Narrow_n");
			names.Add(FACE_Old);
			fields.Add("FACE_Old");
			names.Add(FACE_Round_p);
			fields.Add("FACE_Round_p");
			names.Add(FACE_Round_n);
			fields.Add("FACE_Round_n");
			names.Add(FACE_Square_p);
			fields.Add("FACE_Square_p");
			names.Add(FACE_Square_n);
			fields.Add("FACE_Square_n");
			names.Add(FACE_Young);
			fields.Add("FACE_Young");
			names.Add(BODY_Niple_OutSize_p);
			fields.Add("BODY_Niple_OutSize_p");
			names.Add(BODY_Niple_OutSize_n);
			fields.Add("BODY_Niple_OutSize_n");
			names.Add(BODY_Niple_Punta_Definicion);
			fields.Add("BODY_Niple_Punta_Definicion");
			names.Add(BODY_Niple_Base_Definicion);
			fields.Add("BODY_Niple_Base_Definicion");
			names.Add(BODY_VagLav_Ancho_Bajos);
			fields.Add("BODY_VagLav_Ancho_Bajos");
			names.Add(BODY_VagLav_Ancho_Medios);
			fields.Add("BODY_VagLav_Ancho_Medios");
			names.Add(BODY_VagLav_Ancho_Altos);
			fields.Add("BODY_VagLav_Ancho_Altos");
			names.Add(BODY_VagLav_Altura_p);
			fields.Add("BODY_VagLav_Altura_p");
			names.Add(BODY_VagLav_Altura_n);
			fields.Add("BODY_VagLav_Altura_n");
			names.Add(BODY_VagLav_Close_l);
			fields.Add("BODY_VagLav_Close_l");
			names.Add(BODY_VagLav_Close_r);
			fields.Add("BODY_VagLav_Close_r");
			names.Add(BODY_VagLav_Open_l);
			fields.Add("BODY_VagLav_Open_l");
			names.Add(BODY_VagLav_Open_r);
			fields.Add("BODY_VagLav_Open_r");
			names.Add(BODY_VagLav_AnchoDentro_Bajos);
			fields.Add("BODY_VagLav_AnchoDentro_Bajos");
			names.Add(BODY_VagLav_AnchoDentro_Medios);
			fields.Add("BODY_VagLav_AnchoDentro_Medios");
			names.Add(BODY_VagLav_AnchoDentro_Altos);
			fields.Add("BODY_VagLav_AnchoDentro_Altos");
			names.Add(BODY_VagLav_Irregularidad_a);
			fields.Add("BODY_VagLav_Irregularidad_a");
			names.Add(BODY_VagLav_Irregularidad_b);
			fields.Add("BODY_VagLav_Irregularidad_b");
			names.Add(BODY_VagLav_Irregularidad_c);
			fields.Add("BODY_VagLav_Irregularidad_c");
			names.Add(BODY_VagLav_Desgaste);
			fields.Add("BODY_VagLav_Desgaste");
			names.Add(BODY_VagHole_Contraste_p);
			fields.Add("BODY_VagHole_Contraste_p");
			names.Add(BODY_VagHole_Contraste_n);
			fields.Add("BODY_VagHole_Contraste_n");
			names.Add(BODY_VagHole_Irregularidad_a);
			fields.Add("BODY_VagHole_Irregularidad_a");
			names.Add(BODY_VagHole_Irregularidad_b);
			fields.Add("BODY_VagHole_Irregularidad_b");
			names.Add(BODY_VagHole_Irregularidad_c);
			fields.Add("BODY_VagHole_Irregularidad_c");
			names.Add(BODY_VagHole_Abierto);
			fields.Add("BODY_VagHole_Abierto");
			names.Add(BODY_VagHole_Cerrado);
			fields.Add("BODY_VagHole_Cerrado");
			names.Add(BODY_AnusHole_Irregularidad_a);
			fields.Add("BODY_AnusHole_Irregularidad_a");
			names.Add(BODY_AnusHole_Irregularidad_b);
			fields.Add("BODY_AnusHole_Irregularidad_b");
			names.Add(BODY_AnusHole_Irregularidad_c);
			fields.Add("BODY_AnusHole_Irregularidad_c");
			names.Add(BODY_AnusHole_Arrugas);
			fields.Add("BODY_AnusHole_Arrugas");
			names.Add(BODY_AnusHole_Irregularidad_d);
			fields.Add("BODY_AnusHole_Irregularidad_d");
			names.Add(BODY_AnusHole_Profundidad);
			fields.Add("BODY_AnusHole_Profundidad");
			names.Add(BODY_Vag_Anus_Coneccion);
			fields.Add("BODY_Vag_Anus_Coneccion");
			names.Add(BODY_Fat_p);
			fields.Add("BODY_Fat_p");
			names.Add(BODY_Fat_n);
			fields.Add("BODY_Fat_n");
			names.Add(FACE_Fente_Ancho_pn);
			fields.Add("FACE_Fente_Ancho_pn");
			names.Add(FACE_Fente_Adelante_pn);
			fields.Add("FACE_Fente_Adelante_pn");
			names.Add(PEZON_tipo_Zero);
			fields.Add("PEZON_tipo_Zero");
			names.Add(PEZON_tipo_A_Normales);
			fields.Add("PEZON_tipo_A_Normales");
			names.Add(PEZON_tipo_A);
			fields.Add("PEZON_tipo_A");
			names.Add(PEZON_tipo_A_Extra);
			fields.Add("PEZON_tipo_A_Extra");
			names.Add(PEZON_tipo_B);
			fields.Add("PEZON_tipo_B");
			names.Add(PEZON_tipo_B_Extra);
			fields.Add("PEZON_tipo_B_Extra");
			names.Add(PEZON_tipo_C);
			fields.Add("PEZON_tipo_C");
			names.Add(PEZON_tipo_D);
			fields.Add("PEZON_tipo_D");
			names.Add(PEZON_tipo_D_Extra);
			fields.Add("PEZON_tipo_D_Extra");
		}
	}
}
