using System;
using System.Globalization;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.Pro.Entrevista.Runtime.Controlladores.Gestos;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje
{
	[RequireComponent(typeof(GenericFlotanteUserPanel))]
	public class PanelDeEditarGestosFaciales : PanelBaseSingleModel<GestosFacialesShapesToEdit>
	{
		[SerializeField]
		[ReadOnlyUI]
		private FemaleChar m_target;

		[SerializeField]
		[ReadOnlyUI]
		private CustomGestosDeModelaje m_CustomGestosDeModelaje;

		[SerializeField]
		[ReadOnlyUI]
		private TrasnformCopier m_follower;

		public void SetTarget(FemaleChar Target)
		{
			if (Target == null)
			{
				throw new ArgumentNullException("Target", "Target null reference.");
			}
			m_target = Target;
		}

		protected override void OnBinding()
		{
			base.OnBinding();
			m_CustomGestosDeModelaje = m_target.GetComponentEnRoot<CustomGestosDeModelaje>();
			if (m_CustomGestosDeModelaje == null)
			{
				throw new ArgumentNullException("m_CustomGestosDeModelaje", "m_CustomGestosDeModelaje null reference.");
			}
			DatosDeHumanBone head = m_target.bones.head;
			base.transform.SetPositionAndRotation(head.posicionFinal, head.rotacionFinal * head.offSetToForward);
			m_follower = base.gameObject.AddComponent<TrasnformCopier>();
			m_follower.Init(copyScale: false, base.transform, m_target.bones.head.transform, head.offSetToForward.eulerAngles);
			m_CustomGestosDeModelaje.StartGestos();
			LoadValoresAModelo();
			m_model.onModelChanged += M_model_onModelChanged;
			m_model.accion1 += M_model_accion1;
		}

		private void M_model_onModelChanged(IUIElementoConValor obj, IUIPanel panel)
		{
			float valor = Convert.ToSingle(obj.GetValor(), CultureInfo.InvariantCulture);
			m_CustomGestosDeModelaje.ChangeGesto(obj.modelName, valor);
			if (panel.modelType == m_model.jaw.GetType())
			{
				ActualizarValoresDeModelo();
				m_CustomGestosDeModelaje.ChangeGesto("ExpresionTongue_Curl_U__RL_14__", m_model.tongue.ExpresionTongue_Curl_U__RL_14__);
				m_CustomGestosDeModelaje.ChangeGesto("ExpresionTongue_Curl_D__RL_15__", m_model.tongue.ExpresionTongue_Curl_D__RL_15__);
				m_CustomGestosDeModelaje.ChangeGesto("ExpresionTongue_up__RL_9__", m_model.tongue.ExpresionTongue_up__RL_9__);
				m_CustomGestosDeModelaje.ChangeGesto("ExpresionTongue_Narrow__RL_12__", m_model.tongue.ExpresionTongue_Narrow__RL_12__);
				m_CustomGestosDeModelaje.ChangeGesto("ExpresionTongue_Out__RL_11__", m_model.tongue.ExpresionTongue_Out__RL_11__);
				m_CustomGestosDeModelaje.ChangeGesto("ExpresionTongue_Raise__RL_10__", m_model.tongue.ExpresionTongue_Raise__RL_10__);
				m_CustomGestosDeModelaje.ChangeGesto("ExpresionTongue_Lower__RL_13__", m_model.tongue.ExpresionTongue_Lower__RL_13__);
			}
		}

		private void M_model_accion1()
		{
			Clear();
		}

		protected override void OnCleared()
		{
			base.OnCleared();
			m_model.onModelChanged -= M_model_onModelChanged;
			m_model.accion1 -= M_model_accion1;
			m_target = null;
			m_CustomGestosDeModelaje = null;
			if (m_follower != null)
			{
				UnityEngine.Object.Destroy(m_follower);
			}
			m_follower = null;
		}

		private void LoadValoresAModelo()
		{
			m_model.mouth.Expresion_Mouth_Open__RL_44__ = m_CustomGestosDeModelaje.Expresion_Mouth_Open__RL_44__Mod.valor.valor;
			m_model.mouth.Expresion_Open__RL_1__ = m_CustomGestosDeModelaje.Expresion_Open__RL_1__Mod.valor.valor;
			m_model.mouth.Expresion_Explosive__RL_2__ = m_CustomGestosDeModelaje.Expresion_Explosive__RL_2__Mod.valor.valor;
			m_model.mouth.Expresion_Tight_O__RL_4__ = m_CustomGestosDeModelaje.Expresion_Tight_O__RL_4__Mod.valor.valor;
			m_model.mouth.Expresion_Wide__RL_6__ = m_CustomGestosDeModelaje.Expresion_Wide__RL_6__Mod.valor.valor;
			m_model.mouth.Expresion_Tight__RL_5__ = m_CustomGestosDeModelaje.Expresion_Tight__RL_5__Mod.valor.valor;
			m_model.mouth.Expresion_Affricate__RL_7__ = m_CustomGestosDeModelaje.Expresion_Affricate__RL_7__Mod.valor.valor;
			m_model.lips.Expresion_Lips_Drop_L_Side__RL_36__ = m_CustomGestosDeModelaje.Expresion_Lips_Drop_L_Side__RL_36__Mod.valor.valor;
			m_model.lips.Expresion_Lips_Drop__RL_26__ = m_CustomGestosDeModelaje.Expresion_Lips_Drop__RL_26__Mod.valor.valor;
			m_model.lips.Expresion_Lip_Raise_Top__RL_45__ = m_CustomGestosDeModelaje.Expresion_Lip_Raise_Top__RL_45__Mod.valor.valor;
			m_model.lips.Expresion_Lip_Open__RL_8__ = m_CustomGestosDeModelaje.Expresion_Lip_Open__RL_8__Mod.valor.valor;
			m_model.lips.Expresion_Lips_Smirk_R__RL_33__ = m_CustomGestosDeModelaje.Expresion_Lips_Smirk_R__RL_33__Mod.valor.valor;
			m_model.lips.Expresion_Lips_Open__RL_51__ = m_CustomGestosDeModelaje.Expresion_Lips_Open__RL_51__Mod.valor.valor;
			m_model.lips.Expresion_Dental_Lip__RL_3__ = m_CustomGestosDeModelaje.Expresion_Dental_Lip__RL_3__Mod.valor.valor;
			m_model.lips.Expresion_Lips_Widen__RL_40__ = m_CustomGestosDeModelaje.Expresion_Lips_Widen__RL_40__Mod.valor.valor;
			m_model.lips.Expresion_Lips_Smirk_L__RL_32__ = m_CustomGestosDeModelaje.Expresion_Lips_Smirk_L__RL_32__Mod.valor.valor;
			m_model.lips.Expresion_Lips_Drop_Sides__RL_35__ = m_CustomGestosDeModelaje.Expresion_Lips_Drop_Sides__RL_35__Mod.valor.valor;
			m_model.lips.Expresion_Lips_Smirk__RL_31__ = m_CustomGestosDeModelaje.Expresion_Lips_Smirk__RL_31__Mod.valor.valor;
			m_model.lips.Expresion_Lips_Puckered_Open__RL_41__ = m_CustomGestosDeModelaje.Expresion_Lips_Puckered_Open__RL_41__Mod.valor.valor;
			m_model.lips.Expresion_Lips_Jut_Open__RL_39__ = m_CustomGestosDeModelaje.Expresion_Lips_Jut_Open__RL_39__Mod.valor.valor;
			m_model.lips.Expresion_Lips_Zipped_Tight__RL_43__ = m_CustomGestosDeModelaje.Expresion_Lips_Zipped_Tight__RL_43__Mod.valor.valor;
			m_model.lips.Expresion_Lips_Drop_R_Side__RL_37__ = m_CustomGestosDeModelaje.Expresion_Lips_Drop_R_Side__RL_37__Mod.valor.valor;
			m_model.lips.Expresion_Lips_Widen_Sides__RL_34__ = m_CustomGestosDeModelaje.Expresion_Lips_Widen_Sides__RL_34__Mod.valor.valor;
			m_model.lips.Expresion_Lips_Tuck__RL_46__ = m_CustomGestosDeModelaje.Expresion_Lips_Tuck__RL_46__Mod.valor.valor;
			m_model.eyes.Expresion_Eye_Blink_L__RL_49__ = m_CustomGestosDeModelaje.Expresion_Eye_Blink_L__RL_49__Mod.valor.valor;
			m_model.eyes.Expresion_Eyes_Blink__RL_48__ = m_CustomGestosDeModelaje.Expresion_Eyes_Blink__RL_48__Mod.valor.valor;
			m_model.eyes.Expresion_Eyelids_Enlarge__RL_42__ = m_CustomGestosDeModelaje.Expresion_Eyelids_Enlarge__RL_42__Mod.valor.valor;
			m_model.eyes.Expresion_Eye_Blink_R__RL_50__ = m_CustomGestosDeModelaje.Expresion_Eye_Blink_R__RL_50__Mod.valor.valor;
			m_model.eyes.Expresion_Eyes_Squint__RL_47__ = m_CustomGestosDeModelaje.Expresion_Eyes_Squint__RL_47__Mod.valor.valor;
			m_model.nose.Expresion_Nose_Flank_Raise__RL_30__ = m_CustomGestosDeModelaje.Expresion_Nose_Flank_Raise__RL_30__Mod.valor.valor;
			m_model.nose.Expresion_Nose_Flank_Raise_L__RL_28__ = m_CustomGestosDeModelaje.Expresion_Nose_Flank_Raise_L__RL_28__Mod.valor.valor;
			m_model.nose.Expresion_Nose_Scrunch__RL_27__ = m_CustomGestosDeModelaje.Expresion_Nose_Scrunch__RL_27__Mod.valor.valor;
			m_model.nose.Expresion_Nose_Flank_Raise_R__RL_29__ = m_CustomGestosDeModelaje.Expresion_Nose_Flank_Raise_R__RL_29__Mod.valor.valor;
			m_model.cheeksAndChin.Expresion_Cheek_Raise_L__RL_24__ = m_CustomGestosDeModelaje.Expresion_Cheek_Raise_L__RL_24__Mod.valor.valor;
			m_model.cheeksAndChin.Expresion_Cheek_Raise_R__RL_25__ = m_CustomGestosDeModelaje.Expresion_Cheek_Raise_R__RL_25__Mod.valor.valor;
			m_model.cheeksAndChin.Expresion_Chin_Raise__RL_38__ = m_CustomGestosDeModelaje.Expresion_Chin_Raise__RL_38__Mod.valor.valor;
			m_model.jaw.Expresion_Jaw_Move_D__RL_61__Exprecion = m_CustomGestosDeModelaje.Expresion_Jaw_Move_D__RL_61__ExprecionMod.valor.valor;
			m_model.jaw.Expresion_Jaw_Rotate_D__RL_58__ = m_CustomGestosDeModelaje.Expresion_Jaw_Rotate_D__RL_58__Mod.valor.valor;
			m_model.jaw.x = m_CustomGestosDeModelaje.JawXMod.valor.valor;
			m_model.eyeBrows.Expresion_Brow_Raise_R__RL_23__ = m_CustomGestosDeModelaje.Expresion_Brow_Raise_R__RL_23__Mod.valor.valor;
			m_model.eyeBrows.Expresion_Brow_Raise_Outer_L__RL_18__ = m_CustomGestosDeModelaje.Expresion_Brow_Raise_Outer_L__RL_18__Mod.valor.valor;
			m_model.eyeBrows.Expresion_Brow_Raise_Inner_R__RL_17__ = m_CustomGestosDeModelaje.Expresion_Brow_Raise_Inner_R__RL_17__Mod.valor.valor;
			m_model.eyeBrows.Expresion_Brow_Raise_Outer_R__RL_19__ = m_CustomGestosDeModelaje.Expresion_Brow_Raise_Outer_R__RL_19__Mod.valor.valor;
			m_model.eyeBrows.Expresion_Brow_Drop_R__RL_21__ = m_CustomGestosDeModelaje.Expresion_Brow_Drop_R__RL_21__Mod.valor.valor;
			m_model.eyeBrows.Expresion_Brow_Raise_Inner_L__RL_16__ = m_CustomGestosDeModelaje.Expresion_Brow_Raise_Inner_L__RL_16__Mod.valor.valor;
			m_model.eyeBrows.Expresion_Brow_Raise_L__RL_22__ = m_CustomGestosDeModelaje.Expresion_Brow_Raise_L__RL_22__Mod.valor.valor;
			m_model.eyeBrows.Expresion_Brow_Drop_L__RL_20__ = m_CustomGestosDeModelaje.Expresion_Brow_Drop_L__RL_20__Mod.valor.valor;
			m_model.tongue.ExpresionTongue_Curl_U__RL_14__ = m_CustomGestosDeModelaje.ExpresionTongue_Curl_U__RL_14__Mod.valor.valor;
			m_model.tongue.ExpresionTongue_Curl_D__RL_15__ = m_CustomGestosDeModelaje.ExpresionTongue_Curl_D__RL_15__Mod.valor.valor;
			m_model.tongue.ExpresionTongue_up__RL_9__ = m_CustomGestosDeModelaje.ExpresionTongue_up__RL_9__Mod.valor.valor;
			m_model.tongue.ExpresionTongue_Narrow__RL_12__ = m_CustomGestosDeModelaje.ExpresionTongue_Narrow__RL_12__Mod.valor.valor;
			m_model.tongue.ExpresionTongue_Out__RL_11__ = m_CustomGestosDeModelaje.ExpresionTongue_Out__RL_11__Mod.valor.valor;
			m_model.tongue.ExpresionTongue_Raise__RL_10__ = m_CustomGestosDeModelaje.ExpresionTongue_Raise__RL_10__Mod.valor.valor;
			m_model.tongue.ExpresionTongue_Lower__RL_13__ = m_CustomGestosDeModelaje.ExpresionTongue_Lower__RL_13__Mod.valor.valor;
		}
	}
}
