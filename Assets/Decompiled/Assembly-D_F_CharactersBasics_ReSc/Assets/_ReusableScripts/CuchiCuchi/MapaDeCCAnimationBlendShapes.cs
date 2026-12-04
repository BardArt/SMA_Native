using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[CreateAssetMenu(fileName = "MapaDeCCAnimationBlendShapes", menuName = "Objetos/Mapas/Mapa De CC Animation Blend Shapes")]
	public sealed class MapaDeCCAnimationBlendShapes : MapaSingletonDeValoresUnicos<MapaDeCCAnimationBlendShapes>, IMapaDeCCAnimationBlendShapes<string>
	{
		public string Expresion_Jaw_Move_D__RL_61__Exprecion = "Jaw_Move_D$$RL_61$$";

		public string Expresion_Brow_Raise_R__RL_23__ = "Brow_Raise_R$$RL_23$$";

		public string Expresion_Jaw_Rotate_D__RL_58__ = "Jaw_Rotate_D$$RL_58$$";

		public string Expresion_Lips_Drop_L_Side__RL_36__ = "Lips_Drop_L_Side$$RL_36$$";

		public string Expresion_Lips_Drop__RL_26__ = "Lips_Drop$$RL_26$$";

		public string Expresion_Cheek_Raise_L__RL_24__ = "Cheek_Raise_L$$RL_24$$";

		public string Expresion_Brow_Raise_Outer_L__RL_18__ = "Brow_Raise_Outer_L$$RL_18$$";

		public string Expresion_Brow_Raise_Inner_R__RL_17__ = "Brow_Raise_Inner_R$$RL_17$$";

		public string Expresion_Brow_Raise_Outer_R__RL_19__ = "Brow_Raise_Outer_R$$RL_19$$";

		public string Expresion_Nose_Flank_Raise__RL_30__ = "Nose_Flank_Raise$$RL_30$$";

		public string Expresion_Open__RL_1__ = "Open$$RL_1$$";

		public string Expresion_Brow_Drop_R__RL_21__ = "Brow_Drop_R$$RL_21$$";

		public string Expresion_Eye_Blink_L__RL_49__ = "Eye_Blink_L$$RL_49$$";

		public string Expresion_Lip_Raise_Top__RL_45__ = "Lip_Raise_Top$$RL_45$$";

		public string Expresion_Lip_Open__RL_8__ = "Lip Open$$RL_8$$";

		public string Expresion_Mouth_Open__RL_44__ = "Mouth_Open$$RL_44$$";

		public string Expresion_Cheek_Raise_R__RL_25__ = "Cheek_Raise_R$$RL_25$$";

		public string Expresion_Explosive__RL_2__ = "Explosive$$RL_2$$";

		public string Expresion_Eyes_Blink__RL_48__ = "Eyes_Blink$$RL_48$$";

		public string Expresion_Lips_Smirk_R__RL_33__ = "Lips_Smirk_R$$RL_33$$";

		public string Expresion_Lips_Open__RL_51__ = "Lips_Open$$RL_51$$";

		public string Expresion_Dental_Lip__RL_3__ = "Dental Lip$$RL_3$$";

		public string Expresion_Lips_Widen__RL_40__ = "Lips_Widen$$RL_40$$";

		public string Expresion_Eyelids_Enlarge__RL_42__ = "Eyelids_Enlarge$$RL_42$$";

		public string Expresion_Lips_Smirk_L__RL_32__ = "Lips_Smirk_L$$RL_32$$";

		public string Expresion_Eye_Blink_R__RL_50__ = "Eye_Blink_R$$RL_50$$";

		public string Expresion_Tight_O__RL_4__ = "Tight-O$$RL_4$$";

		public string Expresion_Brow_Raise_Inner_L__RL_16__ = "Brow_Raise_Inner_L$$RL_16$$";

		public string Expresion_Nose_Flank_Raise_L__RL_28__ = "Nose_Flank_Raise_L$$RL_28$$";

		public string Expresion_Lips_Drop_Sides__RL_35__ = "Lips_Drop_Sides$$RL_35$$";

		public string Expresion_Lips_Smirk__RL_31__ = "Lips_Smirk$$RL_31$$";

		public string Expresion_Lips_Puckered_Open__RL_41__ = "Lips_Puckered_Open$$RL_41$$";

		public string Expresion_Wide__RL_6__ = "Wide$$RL_6$$";

		public string Expresion_Brow_Raise_L__RL_22__ = "Brow_Raise_L$$RL_22$$";

		public string Expresion_Lips_Jut_Open__RL_39__ = "Lips_Jut_Open$$RL_39$$";

		public string Expresion_Nose_Scrunch__RL_27__ = "Nose_Scrunch$$RL_27$$";

		public string Expresion_Lips_Zipped_Tight__RL_43__ = "Lips_Zipped_Tight$$RL_43$$";

		public string Expresion_Lips_Drop_R_Side__RL_37__ = "Lips_Drop_R_Side$$RL_37$$";

		public string Expresion_Chin_Raise__RL_38__ = "Chin_Raise$$RL_38$$";

		public string Expresion_Lips_Widen_Sides__RL_34__ = "Lips_Widen_Sides$$RL_34$$";

		public string Expresion_Lips_Tuck__RL_46__ = "Lips_Tuck$$RL_46$$";

		public string Expresion_Tight__RL_5__ = "Tight$$RL_5$$";

		public string Expresion_Eyes_Squint__RL_47__ = "Eyes_Squint$$RL_47$$";

		public string Expresion_Brow_Drop_L__RL_20__ = "Brow_Drop_L$$RL_20$$";

		public string Expresion_Nose_Flank_Raise_R__RL_29__ = "Nose_Flank_Raise_R$$RL_29$$";

		public string Expresion_Affricate__RL_7__ = "Affricate$$RL_7$$";

		public string ExpresionTongue_Curl_U__RL_14__ = "Tongue_Curl-U$$RL_14$$";

		public string ExpresionTongue_Curl_D__RL_15__ = "Tongue_Curl-D$$RL_15$$";

		public string ExpresionTongue_up__RL_9__ = "Tongue_up$$RL_9$$";

		public string ExpresionTongue_Narrow__RL_12__ = "Tongue_Narrow$$RL_12$$";

		public string ExpresionTongue_Out__RL_11__ = "Tongue_Out$$RL_11$$";

		public string ExpresionTongue_Raise__RL_10__ = "Tongue_Raise$$RL_10$$";

		public string ExpresionTongue_Lower__RL_13__ = "Tongue_Lower$$RL_13$$";

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Jaw_Move_D__RL_61__Exprecion => Expresion_Jaw_Move_D__RL_61__Exprecion;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Brow_Raise_R__RL_23__ => Expresion_Brow_Raise_R__RL_23__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Jaw_Rotate_D__RL_58__ => Expresion_Jaw_Rotate_D__RL_58__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lips_Drop_L_Side__RL_36__ => Expresion_Lips_Drop_L_Side__RL_36__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lips_Drop__RL_26__ => Expresion_Lips_Drop__RL_26__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Cheek_Raise_L__RL_24__ => Expresion_Cheek_Raise_L__RL_24__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Brow_Raise_Outer_L__RL_18__ => Expresion_Brow_Raise_Outer_L__RL_18__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Brow_Raise_Inner_R__RL_17__ => Expresion_Brow_Raise_Inner_R__RL_17__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Brow_Raise_Outer_R__RL_19__ => Expresion_Brow_Raise_Outer_R__RL_19__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Nose_Flank_Raise__RL_30__ => Expresion_Nose_Flank_Raise__RL_30__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Open__RL_1__ => Expresion_Open__RL_1__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Brow_Drop_R__RL_21__ => Expresion_Brow_Drop_R__RL_21__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Eye_Blink_L__RL_49__ => Expresion_Eye_Blink_L__RL_49__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lip_Raise_Top__RL_45__ => Expresion_Lip_Raise_Top__RL_45__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lip_Open__RL_8__ => Expresion_Lip_Open__RL_8__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Mouth_Open__RL_44__ => Expresion_Mouth_Open__RL_44__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Cheek_Raise_R__RL_25__ => Expresion_Cheek_Raise_R__RL_25__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Explosive__RL_2__ => Expresion_Explosive__RL_2__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Eyes_Blink__RL_48__ => Expresion_Eyes_Blink__RL_48__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lips_Smirk_R__RL_33__ => Expresion_Lips_Smirk_R__RL_33__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lips_Open__RL_51__ => Expresion_Lips_Open__RL_51__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Dental_Lip__RL_3__ => Expresion_Dental_Lip__RL_3__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lips_Widen__RL_40__ => Expresion_Lips_Widen__RL_40__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Eyelids_Enlarge__RL_42__ => Expresion_Eyelids_Enlarge__RL_42__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lips_Smirk_L__RL_32__ => Expresion_Lips_Smirk_L__RL_32__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Eye_Blink_R__RL_50__ => Expresion_Eye_Blink_R__RL_50__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Tight_O__RL_4__ => Expresion_Tight_O__RL_4__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Brow_Raise_Inner_L__RL_16__ => Expresion_Brow_Raise_Inner_L__RL_16__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Nose_Flank_Raise_L__RL_28__ => Expresion_Nose_Flank_Raise_L__RL_28__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lips_Drop_Sides__RL_35__ => Expresion_Lips_Drop_Sides__RL_35__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lips_Smirk__RL_31__ => Expresion_Lips_Smirk__RL_31__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lips_Puckered_Open__RL_41__ => Expresion_Lips_Puckered_Open__RL_41__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Wide__RL_6__ => Expresion_Wide__RL_6__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Brow_Raise_L__RL_22__ => Expresion_Brow_Raise_L__RL_22__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lips_Jut_Open__RL_39__ => Expresion_Lips_Jut_Open__RL_39__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Nose_Scrunch__RL_27__ => Expresion_Nose_Scrunch__RL_27__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lips_Zipped_Tight__RL_43__ => Expresion_Lips_Zipped_Tight__RL_43__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lips_Drop_R_Side__RL_37__ => Expresion_Lips_Drop_R_Side__RL_37__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Chin_Raise__RL_38__ => Expresion_Chin_Raise__RL_38__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lips_Widen_Sides__RL_34__ => Expresion_Lips_Widen_Sides__RL_34__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Lips_Tuck__RL_46__ => Expresion_Lips_Tuck__RL_46__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Tight__RL_5__ => Expresion_Tight__RL_5__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Eyes_Squint__RL_47__ => Expresion_Eyes_Squint__RL_47__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Brow_Drop_L__RL_20__ => Expresion_Brow_Drop_L__RL_20__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Nose_Flank_Raise_R__RL_29__ => Expresion_Nose_Flank_Raise_R__RL_29__;

		string IMapaDeCCAnimationBlendShapes<string>.Expresion_Affricate__RL_7__ => Expresion_Affricate__RL_7__;

		string IMapaDeCCAnimationBlendShapes<string>.ExpresionTongue_Curl_U__RL_14__ => ExpresionTongue_Curl_U__RL_14__;

		string IMapaDeCCAnimationBlendShapes<string>.ExpresionTongue_Curl_D__RL_15__ => ExpresionTongue_Curl_D__RL_15__;

		string IMapaDeCCAnimationBlendShapes<string>.ExpresionTongue_up__RL_9__ => ExpresionTongue_up__RL_9__;

		string IMapaDeCCAnimationBlendShapes<string>.ExpresionTongue_Narrow__RL_12__ => ExpresionTongue_Narrow__RL_12__;

		string IMapaDeCCAnimationBlendShapes<string>.ExpresionTongue_Out__RL_11__ => ExpresionTongue_Out__RL_11__;

		string IMapaDeCCAnimationBlendShapes<string>.ExpresionTongue_Raise__RL_10__ => ExpresionTongue_Raise__RL_10__;

		string IMapaDeCCAnimationBlendShapes<string>.ExpresionTongue_Lower__RL_13__ => ExpresionTongue_Lower__RL_13__;

		protected override void OnJuegoLanzadoValoresUnicos()
		{
		}

		protected override void LoadValores(List<string> names, List<string> fields)
		{
			names.Add(Expresion_Jaw_Move_D__RL_61__Exprecion);
			fields.Add("Expresion_Jaw_Move_D__RL_61__Exprecion");
			names.Add(Expresion_Brow_Raise_R__RL_23__);
			fields.Add("Expresion_Brow_Raise_R__RL_23__");
			names.Add(Expresion_Jaw_Rotate_D__RL_58__);
			fields.Add("Expresion_Jaw_Rotate_D__RL_58__");
			names.Add(Expresion_Lips_Drop_L_Side__RL_36__);
			fields.Add("Expresion_Lips_Drop_L_Side__RL_36__");
			names.Add(Expresion_Lips_Drop__RL_26__);
			fields.Add("Expresion_Lips_Drop__RL_26__");
			names.Add(Expresion_Cheek_Raise_L__RL_24__);
			fields.Add("Expresion_Cheek_Raise_L__RL_24__");
			names.Add(Expresion_Brow_Raise_Outer_L__RL_18__);
			fields.Add("Expresion_Brow_Raise_Outer_L__RL_18__");
			names.Add(Expresion_Brow_Raise_Inner_R__RL_17__);
			fields.Add("Expresion_Brow_Raise_Inner_R__RL_17__");
			names.Add(Expresion_Brow_Raise_Outer_R__RL_19__);
			fields.Add("Expresion_Brow_Raise_Outer_R__RL_19__");
			names.Add(Expresion_Nose_Flank_Raise__RL_30__);
			fields.Add("Expresion_Nose_Flank_Raise__RL_30__");
			names.Add(Expresion_Open__RL_1__);
			fields.Add("Expresion_Open__RL_1__");
			names.Add(Expresion_Brow_Drop_R__RL_21__);
			fields.Add("Expresion_Brow_Drop_R__RL_21__");
			names.Add(Expresion_Eye_Blink_L__RL_49__);
			fields.Add("Expresion_Eye_Blink_L__RL_49__");
			names.Add(Expresion_Lip_Raise_Top__RL_45__);
			fields.Add("Expresion_Lip_Raise_Top__RL_45__");
			names.Add(Expresion_Lip_Open__RL_8__);
			fields.Add("Expresion_Lip_Open__RL_8__");
			names.Add(Expresion_Mouth_Open__RL_44__);
			fields.Add("Expresion_Mouth_Open__RL_44__");
			names.Add(Expresion_Cheek_Raise_R__RL_25__);
			fields.Add("Expresion_Cheek_Raise_R__RL_25__");
			names.Add(Expresion_Explosive__RL_2__);
			fields.Add("Expresion_Explosive__RL_2__");
			names.Add(Expresion_Eyes_Blink__RL_48__);
			fields.Add("Expresion_Eyes_Blink__RL_48__");
			names.Add(Expresion_Lips_Smirk_R__RL_33__);
			fields.Add("Expresion_Lips_Smirk_R__RL_33__");
			names.Add(Expresion_Lips_Open__RL_51__);
			fields.Add("Expresion_Lips_Open__RL_51__");
			names.Add(Expresion_Dental_Lip__RL_3__);
			fields.Add("Expresion_Dental_Lip__RL_3__");
			names.Add(Expresion_Lips_Widen__RL_40__);
			fields.Add("Expresion_Lips_Widen__RL_40__");
			names.Add(Expresion_Eyelids_Enlarge__RL_42__);
			fields.Add("Expresion_Eyelids_Enlarge__RL_42__");
			names.Add(Expresion_Lips_Smirk_L__RL_32__);
			fields.Add("Expresion_Lips_Smirk_L__RL_32__");
			names.Add(Expresion_Eye_Blink_R__RL_50__);
			fields.Add("Expresion_Eye_Blink_R__RL_50__");
			names.Add(Expresion_Tight_O__RL_4__);
			fields.Add("Expresion_Tight_O__RL_4__");
			names.Add(Expresion_Brow_Raise_Inner_L__RL_16__);
			fields.Add("Expresion_Brow_Raise_Inner_L__RL_16__");
			names.Add(Expresion_Nose_Flank_Raise_L__RL_28__);
			fields.Add("Expresion_Nose_Flank_Raise_L__RL_28__");
			names.Add(Expresion_Lips_Drop_Sides__RL_35__);
			fields.Add("Expresion_Lips_Drop_Sides__RL_35__");
			names.Add(Expresion_Lips_Smirk__RL_31__);
			fields.Add("Expresion_Lips_Smirk__RL_31__");
			names.Add(Expresion_Lips_Puckered_Open__RL_41__);
			fields.Add("Expresion_Lips_Puckered_Open__RL_41__");
			names.Add(Expresion_Wide__RL_6__);
			fields.Add("Expresion_Wide__RL_6__");
			names.Add(Expresion_Brow_Raise_L__RL_22__);
			fields.Add("Expresion_Brow_Raise_L__RL_22__");
			names.Add(Expresion_Lips_Jut_Open__RL_39__);
			fields.Add("Expresion_Lips_Jut_Open__RL_39__");
			names.Add(Expresion_Nose_Scrunch__RL_27__);
			fields.Add("Expresion_Nose_Scrunch__RL_27__");
			names.Add(Expresion_Lips_Zipped_Tight__RL_43__);
			fields.Add("Expresion_Lips_Zipped_Tight__RL_43__");
			names.Add(Expresion_Lips_Drop_R_Side__RL_37__);
			fields.Add("Expresion_Lips_Drop_R_Side__RL_37__");
			names.Add(Expresion_Chin_Raise__RL_38__);
			fields.Add("Expresion_Chin_Raise__RL_38__");
			names.Add(Expresion_Lips_Widen_Sides__RL_34__);
			fields.Add("Expresion_Lips_Widen_Sides__RL_34__");
			names.Add(Expresion_Lips_Tuck__RL_46__);
			fields.Add("Expresion_Lips_Tuck__RL_46__");
			names.Add(Expresion_Tight__RL_5__);
			fields.Add("Expresion_Tight__RL_5__");
			names.Add(Expresion_Eyes_Squint__RL_47__);
			fields.Add("Expresion_Eyes_Squint__RL_47__");
			names.Add(Expresion_Brow_Drop_L__RL_20__);
			fields.Add("Expresion_Brow_Drop_L__RL_20__");
			names.Add(Expresion_Nose_Flank_Raise_R__RL_29__);
			fields.Add("Expresion_Nose_Flank_Raise_R__RL_29__");
			names.Add(Expresion_Affricate__RL_7__);
			fields.Add("Expresion_Affricate__RL_7__");
			names.Add(ExpresionTongue_Curl_U__RL_14__);
			fields.Add("ExpresionTongue_Curl_U__RL_14__");
			names.Add(ExpresionTongue_Curl_D__RL_15__);
			fields.Add("ExpresionTongue_Curl_D__RL_15__");
			names.Add(ExpresionTongue_up__RL_9__);
			fields.Add("ExpresionTongue_up__RL_9__");
			names.Add(ExpresionTongue_Narrow__RL_12__);
			fields.Add("ExpresionTongue_Narrow__RL_12__");
			names.Add(ExpresionTongue_Out__RL_11__);
			fields.Add("ExpresionTongue_Out__RL_11__");
			names.Add(ExpresionTongue_Raise__RL_10__);
			fields.Add("ExpresionTongue_Raise__RL_10__");
			names.Add(ExpresionTongue_Lower__RL_13__);
			fields.Add("ExpresionTongue_Lower__RL_13__");
		}
	}
}
