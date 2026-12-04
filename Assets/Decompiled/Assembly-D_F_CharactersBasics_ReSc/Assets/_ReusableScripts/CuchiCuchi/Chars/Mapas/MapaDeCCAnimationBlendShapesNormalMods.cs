using System.Collections.Generic;
using System.Reflection;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Mapas
{
	[CreateAssetMenu(fileName = "MapaDeCCAnimationBlendShapesNormalMods", menuName = "Objetos/Mapas/Singletones/Mapa De CC Animation BlendShapes Normal Mods")]
	public sealed class MapaDeCCAnimationBlendShapesNormalMods : MapaSingletonDeValores<MapaDeCCAnimationBlendShapesNormalMods, float>, IMapaDeCCAnimationBlendShapes<float>
	{
		[Range(0f, 1f)]
		public float Expresion_Jaw_Move_D__RL_61__Exprecion;

		[Range(0f, 1f)]
		public float Expresion_Brow_Raise_R__RL_23__;

		[Range(0f, 1f)]
		public float Expresion_Jaw_Rotate_D__RL_58__;

		[Range(0f, 1f)]
		public float Expresion_Lips_Drop_L_Side__RL_36__;

		[Range(0f, 1f)]
		public float Expresion_Lips_Drop__RL_26__;

		[Range(0f, 1f)]
		public float Expresion_Cheek_Raise_L__RL_24__;

		[Range(0f, 1f)]
		public float Expresion_Brow_Raise_Outer_L__RL_18__;

		[Range(0f, 1f)]
		public float Expresion_Brow_Raise_Inner_R__RL_17__;

		[Range(0f, 1f)]
		public float Expresion_Brow_Raise_Outer_R__RL_19__;

		[Range(0f, 1f)]
		public float Expresion_Nose_Flank_Raise__RL_30__;

		[Range(0f, 1f)]
		public float Expresion_Open__RL_1__;

		[Range(0f, 1f)]
		public float Expresion_Brow_Drop_R__RL_21__;

		[Range(0f, 1f)]
		public float Expresion_Eye_Blink_L__RL_49__;

		[Range(0f, 1f)]
		public float Expresion_Lip_Raise_Top__RL_45__;

		[Range(0f, 1f)]
		public float Expresion_Lip_Open__RL_8__;

		[Range(0f, 1f)]
		public float Expresion_Mouth_Open__RL_44__;

		[Range(0f, 1f)]
		public float Expresion_Cheek_Raise_R__RL_25__;

		[Range(0f, 1f)]
		public float Expresion_Explosive__RL_2__;

		[Range(0f, 1f)]
		public float Expresion_Eyes_Blink__RL_48__;

		[Range(0f, 1f)]
		public float Expresion_Lips_Smirk_R__RL_33__;

		[Range(0f, 1f)]
		public float Expresion_Lips_Open__RL_51__;

		[Range(0f, 1f)]
		public float Expresion_Dental_Lip__RL_3__;

		[Range(0f, 1f)]
		public float Expresion_Lips_Widen__RL_40__;

		[Range(0f, 1f)]
		public float Expresion_Eyelids_Enlarge__RL_42__;

		[Range(0f, 1f)]
		public float Expresion_Lips_Smirk_L__RL_32__;

		[Range(0f, 1f)]
		public float Expresion_Eye_Blink_R__RL_50__;

		[Range(0f, 1f)]
		public float Expresion_Tight_O__RL_4__;

		[Range(0f, 1f)]
		public float Expresion_Brow_Raise_Inner_L__RL_16__;

		[Range(0f, 1f)]
		public float Expresion_Nose_Flank_Raise_L__RL_28__;

		[Range(0f, 1f)]
		public float Expresion_Lips_Drop_Sides__RL_35__;

		[Range(0f, 1f)]
		public float Expresion_Lips_Smirk__RL_31__;

		[Range(0f, 1f)]
		public float Expresion_Lips_Puckered_Open__RL_41__;

		[Range(0f, 1f)]
		public float Expresion_Wide__RL_6__;

		[Range(0f, 1f)]
		public float Expresion_Brow_Raise_L__RL_22__;

		[Range(0f, 1f)]
		public float Expresion_Lips_Jut_Open__RL_39__;

		[Range(0f, 1f)]
		public float Expresion_Nose_Scrunch__RL_27__;

		[Range(0f, 1f)]
		public float Expresion_Lips_Zipped_Tight__RL_43__;

		[Range(0f, 1f)]
		public float Expresion_Lips_Drop_R_Side__RL_37__;

		[Range(0f, 1f)]
		public float Expresion_Chin_Raise__RL_38__;

		[Range(0f, 1f)]
		public float Expresion_Lips_Widen_Sides__RL_34__;

		[Range(0f, 1f)]
		public float Expresion_Lips_Tuck__RL_46__;

		[Range(0f, 1f)]
		public float Expresion_Tight__RL_5__;

		[Range(0f, 1f)]
		public float Expresion_Eyes_Squint__RL_47__;

		[Range(0f, 1f)]
		public float Expresion_Brow_Drop_L__RL_20__;

		[Range(0f, 1f)]
		public float Expresion_Nose_Flank_Raise_R__RL_29__;

		[Range(0f, 1f)]
		public float Expresion_Affricate__RL_7__;

		[Range(0f, 1f)]
		public float ExpresionTongue_Curl_U__RL_14__;

		[Range(0f, 1f)]
		public float ExpresionTongue_Curl_D__RL_15__;

		[Range(0f, 1f)]
		public float ExpresionTongue_up__RL_9__;

		[Range(0f, 1f)]
		public float ExpresionTongue_Narrow__RL_12__;

		[Range(0f, 1f)]
		public float ExpresionTongue_Out__RL_11__;

		[Range(0f, 1f)]
		public float ExpresionTongue_Raise__RL_10__;

		[Range(0f, 1f)]
		public float ExpresionTongue_Lower__RL_13__;

		[SerializeField]
		[Range(0f, 1f)]
		private float m_valorParaReemplazarTodos;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Jaw_Move_D__RL_61__Exprecion => Expresion_Jaw_Move_D__RL_61__Exprecion;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Brow_Raise_R__RL_23__ => Expresion_Brow_Raise_R__RL_23__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Jaw_Rotate_D__RL_58__ => Expresion_Jaw_Rotate_D__RL_58__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lips_Drop_L_Side__RL_36__ => Expresion_Lips_Drop_L_Side__RL_36__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lips_Drop__RL_26__ => Expresion_Lips_Drop__RL_26__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Cheek_Raise_L__RL_24__ => Expresion_Cheek_Raise_L__RL_24__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Brow_Raise_Outer_L__RL_18__ => Expresion_Brow_Raise_Outer_L__RL_18__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Brow_Raise_Inner_R__RL_17__ => Expresion_Brow_Raise_Inner_R__RL_17__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Brow_Raise_Outer_R__RL_19__ => Expresion_Brow_Raise_Outer_R__RL_19__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Nose_Flank_Raise__RL_30__ => Expresion_Nose_Flank_Raise__RL_30__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Open__RL_1__ => Expresion_Open__RL_1__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Brow_Drop_R__RL_21__ => Expresion_Brow_Drop_R__RL_21__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Eye_Blink_L__RL_49__ => Expresion_Eye_Blink_L__RL_49__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lip_Raise_Top__RL_45__ => Expresion_Lip_Raise_Top__RL_45__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lip_Open__RL_8__ => Expresion_Lip_Open__RL_8__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Mouth_Open__RL_44__ => Expresion_Mouth_Open__RL_44__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Cheek_Raise_R__RL_25__ => Expresion_Cheek_Raise_R__RL_25__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Explosive__RL_2__ => Expresion_Explosive__RL_2__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Eyes_Blink__RL_48__ => Expresion_Eyes_Blink__RL_48__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lips_Smirk_R__RL_33__ => Expresion_Lips_Smirk_R__RL_33__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lips_Open__RL_51__ => Expresion_Lips_Open__RL_51__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Dental_Lip__RL_3__ => Expresion_Dental_Lip__RL_3__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lips_Widen__RL_40__ => Expresion_Lips_Widen__RL_40__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Eyelids_Enlarge__RL_42__ => Expresion_Eyelids_Enlarge__RL_42__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lips_Smirk_L__RL_32__ => Expresion_Lips_Smirk_L__RL_32__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Eye_Blink_R__RL_50__ => Expresion_Eye_Blink_R__RL_50__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Tight_O__RL_4__ => Expresion_Tight_O__RL_4__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Brow_Raise_Inner_L__RL_16__ => Expresion_Brow_Raise_Inner_L__RL_16__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Nose_Flank_Raise_L__RL_28__ => Expresion_Nose_Flank_Raise_L__RL_28__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lips_Drop_Sides__RL_35__ => Expresion_Lips_Drop_Sides__RL_35__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lips_Smirk__RL_31__ => Expresion_Lips_Smirk__RL_31__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lips_Puckered_Open__RL_41__ => Expresion_Lips_Puckered_Open__RL_41__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Wide__RL_6__ => Expresion_Wide__RL_6__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Brow_Raise_L__RL_22__ => Expresion_Brow_Raise_L__RL_22__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lips_Jut_Open__RL_39__ => Expresion_Lips_Jut_Open__RL_39__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Nose_Scrunch__RL_27__ => Expresion_Nose_Scrunch__RL_27__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lips_Zipped_Tight__RL_43__ => Expresion_Lips_Zipped_Tight__RL_43__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lips_Drop_R_Side__RL_37__ => Expresion_Lips_Drop_R_Side__RL_37__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Chin_Raise__RL_38__ => Expresion_Chin_Raise__RL_38__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lips_Widen_Sides__RL_34__ => Expresion_Lips_Widen_Sides__RL_34__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Lips_Tuck__RL_46__ => Expresion_Lips_Tuck__RL_46__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Tight__RL_5__ => Expresion_Tight__RL_5__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Eyes_Squint__RL_47__ => Expresion_Eyes_Squint__RL_47__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Brow_Drop_L__RL_20__ => Expresion_Brow_Drop_L__RL_20__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Nose_Flank_Raise_R__RL_29__ => Expresion_Nose_Flank_Raise_R__RL_29__;

		float IMapaDeCCAnimationBlendShapes<float>.Expresion_Affricate__RL_7__ => Expresion_Affricate__RL_7__;

		float IMapaDeCCAnimationBlendShapes<float>.ExpresionTongue_Curl_U__RL_14__ => ExpresionTongue_Curl_U__RL_14__;

		float IMapaDeCCAnimationBlendShapes<float>.ExpresionTongue_Curl_D__RL_15__ => ExpresionTongue_Curl_D__RL_15__;

		float IMapaDeCCAnimationBlendShapes<float>.ExpresionTongue_up__RL_9__ => ExpresionTongue_up__RL_9__;

		float IMapaDeCCAnimationBlendShapes<float>.ExpresionTongue_Narrow__RL_12__ => ExpresionTongue_Narrow__RL_12__;

		float IMapaDeCCAnimationBlendShapes<float>.ExpresionTongue_Out__RL_11__ => ExpresionTongue_Out__RL_11__;

		float IMapaDeCCAnimationBlendShapes<float>.ExpresionTongue_Raise__RL_10__ => ExpresionTongue_Raise__RL_10__;

		float IMapaDeCCAnimationBlendShapes<float>.ExpresionTongue_Lower__RL_13__ => ExpresionTongue_Lower__RL_13__;

		protected override void OnJuegoHaSidoLanzado()
		{
		}

		protected override void LoadValores(List<float> valores, List<string> fields)
		{
			fields.Add("Expresion_Jaw_Move_D__RL_61__Exprecion");
			fields.Add("Expresion_Brow_Raise_R__RL_23__");
			fields.Add("Expresion_Jaw_Rotate_D__RL_58__");
			fields.Add("Expresion_Lips_Drop_L_Side__RL_36__");
			fields.Add("Expresion_Lips_Drop__RL_26__");
			fields.Add("Expresion_Cheek_Raise_L__RL_24__");
			fields.Add("Expresion_Brow_Raise_Outer_L__RL_18__");
			fields.Add("Expresion_Brow_Raise_Inner_R__RL_17__");
			fields.Add("Expresion_Brow_Raise_Outer_R__RL_19__");
			fields.Add("Expresion_Nose_Flank_Raise__RL_30__");
			fields.Add("Expresion_Open__RL_1__");
			fields.Add("Expresion_Brow_Drop_R__RL_21__");
			fields.Add("Expresion_Eye_Blink_L__RL_49__");
			fields.Add("Expresion_Lip_Raise_Top__RL_45__");
			fields.Add("Expresion_Lip_Open__RL_8__");
			fields.Add("Expresion_Mouth_Open__RL_44__");
			fields.Add("Expresion_Cheek_Raise_R__RL_25__");
			fields.Add("Expresion_Explosive__RL_2__");
			fields.Add("Expresion_Eyes_Blink__RL_48__");
			fields.Add("Expresion_Lips_Smirk_R__RL_33__");
			fields.Add("Expresion_Lips_Open__RL_51__");
			fields.Add("Expresion_Dental_Lip__RL_3__");
			fields.Add("Expresion_Lips_Widen__RL_40__");
			fields.Add("Expresion_Eyelids_Enlarge__RL_42__");
			fields.Add("Expresion_Lips_Smirk_L__RL_32__");
			fields.Add("Expresion_Eye_Blink_R__RL_50__");
			fields.Add("Expresion_Tight_O__RL_4__");
			fields.Add("Expresion_Brow_Raise_Inner_L__RL_16__");
			fields.Add("Expresion_Nose_Flank_Raise_L__RL_28__");
			fields.Add("Expresion_Lips_Drop_Sides__RL_35__");
			fields.Add("Expresion_Lips_Smirk__RL_31__");
			fields.Add("Expresion_Lips_Puckered_Open__RL_41__");
			fields.Add("Expresion_Wide__RL_6__");
			fields.Add("Expresion_Brow_Raise_L__RL_22__");
			fields.Add("Expresion_Lips_Jut_Open__RL_39__");
			fields.Add("Expresion_Nose_Scrunch__RL_27__");
			fields.Add("Expresion_Lips_Zipped_Tight__RL_43__");
			fields.Add("Expresion_Lips_Drop_R_Side__RL_37__");
			fields.Add("Expresion_Chin_Raise__RL_38__");
			fields.Add("Expresion_Lips_Widen_Sides__RL_34__");
			fields.Add("Expresion_Lips_Tuck__RL_46__");
			fields.Add("Expresion_Tight__RL_5__");
			fields.Add("Expresion_Eyes_Squint__RL_47__");
			fields.Add("Expresion_Brow_Drop_L__RL_20__");
			fields.Add("Expresion_Nose_Flank_Raise_R__RL_29__");
			fields.Add("Expresion_Affricate__RL_7__");
			fields.Add("ExpresionTongue_Curl_U__RL_14__");
			fields.Add("ExpresionTongue_Curl_D__RL_15__");
			fields.Add("ExpresionTongue_up__RL_9__");
			fields.Add("ExpresionTongue_Narrow__RL_12__");
			fields.Add("ExpresionTongue_Out__RL_11__");
			fields.Add("ExpresionTongue_Raise__RL_10__");
			fields.Add("ExpresionTongue_Lower__RL_13__");
			valores.Add(Expresion_Jaw_Move_D__RL_61__Exprecion);
			valores.Add(Expresion_Brow_Raise_R__RL_23__);
			valores.Add(Expresion_Jaw_Rotate_D__RL_58__);
			valores.Add(Expresion_Lips_Drop_L_Side__RL_36__);
			valores.Add(Expresion_Lips_Drop__RL_26__);
			valores.Add(Expresion_Cheek_Raise_L__RL_24__);
			valores.Add(Expresion_Brow_Raise_Outer_L__RL_18__);
			valores.Add(Expresion_Brow_Raise_Inner_R__RL_17__);
			valores.Add(Expresion_Brow_Raise_Outer_R__RL_19__);
			valores.Add(Expresion_Nose_Flank_Raise__RL_30__);
			valores.Add(Expresion_Open__RL_1__);
			valores.Add(Expresion_Brow_Drop_R__RL_21__);
			valores.Add(Expresion_Eye_Blink_L__RL_49__);
			valores.Add(Expresion_Lip_Raise_Top__RL_45__);
			valores.Add(Expresion_Lip_Open__RL_8__);
			valores.Add(Expresion_Mouth_Open__RL_44__);
			valores.Add(Expresion_Cheek_Raise_R__RL_25__);
			valores.Add(Expresion_Explosive__RL_2__);
			valores.Add(Expresion_Eyes_Blink__RL_48__);
			valores.Add(Expresion_Lips_Smirk_R__RL_33__);
			valores.Add(Expresion_Lips_Open__RL_51__);
			valores.Add(Expresion_Dental_Lip__RL_3__);
			valores.Add(Expresion_Lips_Widen__RL_40__);
			valores.Add(Expresion_Eyelids_Enlarge__RL_42__);
			valores.Add(Expresion_Lips_Smirk_L__RL_32__);
			valores.Add(Expresion_Eye_Blink_R__RL_50__);
			valores.Add(Expresion_Tight_O__RL_4__);
			valores.Add(Expresion_Brow_Raise_Inner_L__RL_16__);
			valores.Add(Expresion_Nose_Flank_Raise_L__RL_28__);
			valores.Add(Expresion_Lips_Drop_Sides__RL_35__);
			valores.Add(Expresion_Lips_Smirk__RL_31__);
			valores.Add(Expresion_Lips_Puckered_Open__RL_41__);
			valores.Add(Expresion_Wide__RL_6__);
			valores.Add(Expresion_Brow_Raise_L__RL_22__);
			valores.Add(Expresion_Lips_Jut_Open__RL_39__);
			valores.Add(Expresion_Nose_Scrunch__RL_27__);
			valores.Add(Expresion_Lips_Zipped_Tight__RL_43__);
			valores.Add(Expresion_Lips_Drop_R_Side__RL_37__);
			valores.Add(Expresion_Chin_Raise__RL_38__);
			valores.Add(Expresion_Lips_Widen_Sides__RL_34__);
			valores.Add(Expresion_Lips_Tuck__RL_46__);
			valores.Add(Expresion_Tight__RL_5__);
			valores.Add(Expresion_Eyes_Squint__RL_47__);
			valores.Add(Expresion_Brow_Drop_L__RL_20__);
			valores.Add(Expresion_Nose_Flank_Raise_R__RL_29__);
			valores.Add(Expresion_Affricate__RL_7__);
			valores.Add(ExpresionTongue_Curl_U__RL_14__);
			valores.Add(ExpresionTongue_Curl_D__RL_15__);
			valores.Add(ExpresionTongue_up__RL_9__);
			valores.Add(ExpresionTongue_Narrow__RL_12__);
			valores.Add(ExpresionTongue_Out__RL_11__);
			valores.Add(ExpresionTongue_Raise__RL_10__);
			valores.Add(ExpresionTongue_Lower__RL_13__);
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
			FieldInfo[] array = typeof(MapaDeCCAnimationBlendShapesNormalMods).GetFields(BindingFlags.Instance | BindingFlags.Public);
			foreach (FieldInfo fieldInfo in array)
			{
				if (!(fieldInfo.FieldType != typeof(float)))
				{
					fieldInfo.SetValue(this, m_valorParaReemplazarTodos);
				}
			}
		}
	}
}
