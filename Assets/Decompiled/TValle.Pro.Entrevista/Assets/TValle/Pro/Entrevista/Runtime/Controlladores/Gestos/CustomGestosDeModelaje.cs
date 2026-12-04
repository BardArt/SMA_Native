using System.Collections.Generic;
using Assets.Base.Behaviours.Runtime.Characters;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Controllers;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Controlladores.Gestos
{
	public class CustomGestosDeModelaje : AplicableBehaviour
	{
		private Dictionary<string, ModificadorDeFloat> modificables = new Dictionary<string, ModificadorDeFloat>();

		private HashSet<string> m_tongueFields = new HashSet<string>();

		private ControladorDeCCAnimationBlendShapes controller;

		private ControladorDeJawV2 jawController;

		private ICharacterGestuable m_CharacterGestuable;

		private GenericCharacterPuedeHablar genericCharacterPuedeHabla;

		private ControlDeParpadeo controlDeParpadeo;

		[SerializeField]
		private ModificadorDeBool m_puedeHablarConClaridad;

		[SerializeField]
		private ModificadorDeBool m_bocaAbierta;

		[SerializeField]
		private ModificadorDeBool m_bocaSellada;

		public ModificadorDeFloat Expresion_Mouth_Open__RL_44__Mod;

		public ModificadorDeFloat Expresion_Open__RL_1__Mod;

		public ModificadorDeFloat Expresion_Explosive__RL_2__Mod;

		public ModificadorDeFloat Expresion_Tight_O__RL_4__Mod;

		public ModificadorDeFloat Expresion_Wide__RL_6__Mod;

		public ModificadorDeFloat Expresion_Tight__RL_5__Mod;

		public ModificadorDeFloat Expresion_Affricate__RL_7__Mod;

		public ModificadorDeFloat Expresion_Lips_Drop_L_Side__RL_36__Mod;

		public ModificadorDeFloat Expresion_Lips_Drop__RL_26__Mod;

		public ModificadorDeFloat Expresion_Lip_Raise_Top__RL_45__Mod;

		public ModificadorDeFloat Expresion_Lip_Open__RL_8__Mod;

		public ModificadorDeFloat Expresion_Lips_Smirk_R__RL_33__Mod;

		public ModificadorDeFloat Expresion_Lips_Open__RL_51__Mod;

		public ModificadorDeFloat Expresion_Dental_Lip__RL_3__Mod;

		public ModificadorDeFloat Expresion_Lips_Widen__RL_40__Mod;

		public ModificadorDeFloat Expresion_Lips_Smirk_L__RL_32__Mod;

		public ModificadorDeFloat Expresion_Lips_Drop_Sides__RL_35__Mod;

		public ModificadorDeFloat Expresion_Lips_Smirk__RL_31__Mod;

		public ModificadorDeFloat Expresion_Lips_Puckered_Open__RL_41__Mod;

		public ModificadorDeFloat Expresion_Lips_Jut_Open__RL_39__Mod;

		public ModificadorDeFloat Expresion_Lips_Zipped_Tight__RL_43__Mod;

		public ModificadorDeFloat Expresion_Lips_Drop_R_Side__RL_37__Mod;

		public ModificadorDeFloat Expresion_Lips_Widen_Sides__RL_34__Mod;

		public ModificadorDeFloat Expresion_Lips_Tuck__RL_46__Mod;

		public ModificadorDeFloat Expresion_Eye_Blink_L__RL_49__Mod;

		public ModificadorDeFloat Expresion_Eyes_Blink__RL_48__Mod;

		public ModificadorDeFloat Expresion_Eyelids_Enlarge__RL_42__Mod;

		public ModificadorDeFloat Expresion_Eye_Blink_R__RL_50__Mod;

		public ModificadorDeFloat Expresion_Eyes_Squint__RL_47__Mod;

		public ModificadorDeFloat Expresion_Nose_Flank_Raise__RL_30__Mod;

		public ModificadorDeFloat Expresion_Nose_Flank_Raise_L__RL_28__Mod;

		public ModificadorDeFloat Expresion_Nose_Scrunch__RL_27__Mod;

		public ModificadorDeFloat Expresion_Nose_Flank_Raise_R__RL_29__Mod;

		public ModificadorDeFloat Expresion_Cheek_Raise_L__RL_24__Mod;

		public ModificadorDeFloat Expresion_Cheek_Raise_R__RL_25__Mod;

		public ModificadorDeFloat Expresion_Chin_Raise__RL_38__Mod;

		public ModificadorDeFloat Expresion_Jaw_Move_D__RL_61__ExprecionMod;

		public ModificadorDeFloat Expresion_Jaw_Rotate_D__RL_58__Mod;

		public ModificadorDeFloat JawXMod;

		public ModificadorDeFloat Expresion_Brow_Raise_R__RL_23__Mod;

		public ModificadorDeFloat Expresion_Brow_Raise_Outer_L__RL_18__Mod;

		public ModificadorDeFloat Expresion_Brow_Raise_Inner_R__RL_17__Mod;

		public ModificadorDeFloat Expresion_Brow_Raise_Outer_R__RL_19__Mod;

		public ModificadorDeFloat Expresion_Brow_Drop_R__RL_21__Mod;

		public ModificadorDeFloat Expresion_Brow_Raise_Inner_L__RL_16__Mod;

		public ModificadorDeFloat Expresion_Brow_Raise_L__RL_22__Mod;

		public ModificadorDeFloat Expresion_Brow_Drop_L__RL_20__Mod;

		public ModificadorDeFloat ExpresionTongue_Curl_U__RL_14__Mod;

		public ModificadorDeFloat ExpresionTongue_Curl_D__RL_15__Mod;

		public ModificadorDeFloat ExpresionTongue_up__RL_9__Mod;

		public ModificadorDeFloat ExpresionTongue_Narrow__RL_12__Mod;

		public ModificadorDeFloat ExpresionTongue_Out__RL_11__Mod;

		public ModificadorDeFloat ExpresionTongue_Raise__RL_10__Mod;

		public ModificadorDeFloat ExpresionTongue_Lower__RL_13__Mod;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			controller = this.GetComponentEnRoot<ControladorDeCCAnimationBlendShapes>();
			jawController = this.GetComponentEnRoot<ControladorDeJawV2>();
			genericCharacterPuedeHabla = this.GetComponentEnRoot<GenericCharacterPuedeHablar>();
			m_CharacterGestuable = this.GetComponentEnRoot<ICharacterGestuable>();
			controlDeParpadeo = this.GetComponentEnRoot<ControlDeParpadeo>();
		}

		public override void OnUpdateEvent1()
		{
			if (modificables != null && modificables.Count != 0)
			{
				bool num = JawXMod.valor.valor > 3f;
				bool flag = ExpresionTongue_Curl_U__RL_14__Mod.valor.valor > 33f || ExpresionTongue_Curl_D__RL_15__Mod.valor.valor > 33f || ExpresionTongue_Out__RL_11__Mod.valor.valor > 33f || ExpresionTongue_Raise__RL_10__Mod.valor.valor > 33f || ExpresionTongue_Lower__RL_13__Mod.valor.valor > 33f;
				if (num)
				{
					m_puedeHablarConClaridad.valor.valor = false;
					m_bocaAbierta.valor.valor = true;
					m_bocaSellada.valor.valor = false;
				}
				else if (flag)
				{
					m_puedeHablarConClaridad.valor.valor = false;
					m_bocaAbierta.valor.valor = false;
					m_bocaSellada.valor.valor = true;
				}
				else
				{
					m_puedeHablarConClaridad.valor.valor = false;
					m_bocaAbierta.valor.valor = false;
					m_bocaSellada.valor.valor = false;
				}
			}
		}

		public void ChangeGesto(string field, float valor)
		{
			if (m_tongueFields.Contains(field))
			{
				float num = Mathf.InverseLerp(0f, 10f, JawXMod.valor.valor).InPow(2f);
				valor *= num;
			}
			if (modificables.TryGetValue(field, out var value))
			{
				value.valor.valor = valor;
			}
		}

		public void StartGestos()
		{
			modificables.Clear();
			m_puedeHablarConClaridad = genericCharacterPuedeHabla.puedeHablarConClaridad.ObtenerModificadorNotNull(this);
			m_bocaAbierta = m_CharacterGestuable.bocaAbiertaOverrideOR.ObtenerModificadorNotNull(this);
			m_bocaSellada = m_CharacterGestuable.bocaSelladaOverrideOR.ObtenerModificadorNotNull(this);
			Expresion_Mouth_Open__RL_44__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Mouth_Open__RL_44__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Open__RL_1__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Open__RL_1__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Explosive__RL_2__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Explosive__RL_2__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Tight_O__RL_4__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Tight_O__RL_4__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Wide__RL_6__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Wide__RL_6__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Tight__RL_5__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Tight__RL_5__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Affricate__RL_7__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Affricate__RL_7__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			modificables.Add("Expresion_Mouth_Open__RL_44__", Expresion_Mouth_Open__RL_44__Mod);
			modificables.Add("Expresion_Open__RL_1__", Expresion_Open__RL_1__Mod);
			modificables.Add("Expresion_Explosive__RL_2__", Expresion_Explosive__RL_2__Mod);
			modificables.Add("Expresion_Tight_O__RL_4__", Expresion_Tight_O__RL_4__Mod);
			modificables.Add("Expresion_Wide__RL_6__", Expresion_Wide__RL_6__Mod);
			modificables.Add("Expresion_Tight__RL_5__", Expresion_Tight__RL_5__Mod);
			modificables.Add("Expresion_Affricate__RL_7__", Expresion_Affricate__RL_7__Mod);
			Expresion_Lips_Drop_L_Side__RL_36__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lips_Drop_L_Side__RL_36__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lips_Drop__RL_26__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lips_Drop__RL_26__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lip_Raise_Top__RL_45__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lip_Raise_Top__RL_45__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lip_Open__RL_8__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lip_Open__RL_8__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lips_Smirk_R__RL_33__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lips_Smirk_R__RL_33__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lips_Open__RL_51__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lips_Open__RL_51__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Dental_Lip__RL_3__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Dental_Lip__RL_3__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lips_Widen__RL_40__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lips_Widen__RL_40__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lips_Smirk_L__RL_32__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lips_Smirk_L__RL_32__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lips_Drop_Sides__RL_35__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lips_Drop_Sides__RL_35__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lips_Smirk__RL_31__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lips_Smirk__RL_31__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lips_Puckered_Open__RL_41__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lips_Puckered_Open__RL_41__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lips_Jut_Open__RL_39__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lips_Jut_Open__RL_39__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lips_Zipped_Tight__RL_43__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lips_Zipped_Tight__RL_43__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lips_Drop_R_Side__RL_37__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lips_Drop_R_Side__RL_37__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lips_Widen_Sides__RL_34__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lips_Widen_Sides__RL_34__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Lips_Tuck__RL_46__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Lips_Tuck__RL_46__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			modificables.Add("Expresion_Lips_Drop_L_Side__RL_36__", Expresion_Lips_Drop_L_Side__RL_36__Mod);
			modificables.Add("Expresion_Lips_Drop__RL_26__", Expresion_Lips_Drop__RL_26__Mod);
			modificables.Add("Expresion_Lip_Raise_Top__RL_45__", Expresion_Lip_Raise_Top__RL_45__Mod);
			modificables.Add("Expresion_Lip_Open__RL_8__", Expresion_Lip_Open__RL_8__Mod);
			modificables.Add("Expresion_Lips_Smirk_R__RL_33__", Expresion_Lips_Smirk_R__RL_33__Mod);
			modificables.Add("Expresion_Lips_Open__RL_51__", Expresion_Lips_Open__RL_51__Mod);
			modificables.Add("Expresion_Dental_Lip__RL_3__", Expresion_Dental_Lip__RL_3__Mod);
			modificables.Add("Expresion_Lips_Widen__RL_40__", Expresion_Lips_Widen__RL_40__Mod);
			modificables.Add("Expresion_Lips_Smirk_L__RL_32__", Expresion_Lips_Smirk_L__RL_32__Mod);
			modificables.Add("Expresion_Lips_Drop_Sides__RL_35__", Expresion_Lips_Drop_Sides__RL_35__Mod);
			modificables.Add("Expresion_Lips_Smirk__RL_31__", Expresion_Lips_Smirk__RL_31__Mod);
			modificables.Add("Expresion_Lips_Puckered_Open__RL_41__", Expresion_Lips_Puckered_Open__RL_41__Mod);
			modificables.Add("Expresion_Lips_Jut_Open__RL_39__", Expresion_Lips_Jut_Open__RL_39__Mod);
			modificables.Add("Expresion_Lips_Zipped_Tight__RL_43__", Expresion_Lips_Zipped_Tight__RL_43__Mod);
			modificables.Add("Expresion_Lips_Drop_R_Side__RL_37__", Expresion_Lips_Drop_R_Side__RL_37__Mod);
			modificables.Add("Expresion_Lips_Widen_Sides__RL_34__", Expresion_Lips_Widen_Sides__RL_34__Mod);
			modificables.Add("Expresion_Lips_Tuck__RL_46__", Expresion_Lips_Tuck__RL_46__Mod);
			Expresion_Eye_Blink_L__RL_49__Mod = controlDeParpadeo.modificadoresDeValoresForzados.winkLSumable.ObtenerModificadorNotNull(this);
			Expresion_Eyes_Blink__RL_48__Mod = controlDeParpadeo.modificadoresDeValoresForzados.blinkSumable.ObtenerModificadorNotNull(this);
			Expresion_Eyelids_Enlarge__RL_42__Mod = controlDeParpadeo.modificadoresDeValoresForzados.enlargeSumable.ObtenerModificadorNotNull(this);
			Expresion_Eye_Blink_R__RL_50__Mod = controlDeParpadeo.modificadoresDeValoresForzados.winkRSumable.ObtenerModificadorNotNull(this);
			Expresion_Eyes_Squint__RL_47__Mod = controlDeParpadeo.modificadoresDeValoresForzados.squintSumable.ObtenerModificadorNotNull(this);
			modificables.Add("Expresion_Eye_Blink_L__RL_49__", Expresion_Eye_Blink_L__RL_49__Mod);
			modificables.Add("Expresion_Eyes_Blink__RL_48__", Expresion_Eyes_Blink__RL_48__Mod);
			modificables.Add("Expresion_Eyelids_Enlarge__RL_42__", Expresion_Eyelids_Enlarge__RL_42__Mod);
			modificables.Add("Expresion_Eye_Blink_R__RL_50__", Expresion_Eye_Blink_R__RL_50__Mod);
			modificables.Add("Expresion_Eyes_Squint__RL_47__", Expresion_Eyes_Squint__RL_47__Mod);
			Expresion_Nose_Flank_Raise__RL_30__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Nose_Flank_Raise__RL_30__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Nose_Flank_Raise_L__RL_28__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Nose_Flank_Raise_L__RL_28__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Nose_Scrunch__RL_27__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Nose_Scrunch__RL_27__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Nose_Flank_Raise_R__RL_29__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Nose_Flank_Raise_R__RL_29__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			modificables.Add("Expresion_Nose_Flank_Raise__RL_30__", Expresion_Nose_Flank_Raise__RL_30__Mod);
			modificables.Add("Expresion_Nose_Flank_Raise_L__RL_28__", Expresion_Nose_Flank_Raise_L__RL_28__Mod);
			modificables.Add("Expresion_Nose_Scrunch__RL_27__", Expresion_Nose_Scrunch__RL_27__Mod);
			modificables.Add("Expresion_Nose_Flank_Raise_R__RL_29__", Expresion_Nose_Flank_Raise_R__RL_29__Mod);
			Expresion_Cheek_Raise_L__RL_24__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Cheek_Raise_L__RL_24__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Cheek_Raise_R__RL_25__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Cheek_Raise_R__RL_25__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Chin_Raise__RL_38__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Chin_Raise__RL_38__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			modificables.Add("Expresion_Cheek_Raise_L__RL_24__", Expresion_Cheek_Raise_L__RL_24__Mod);
			modificables.Add("Expresion_Cheek_Raise_R__RL_25__", Expresion_Cheek_Raise_R__RL_25__Mod);
			modificables.Add("Expresion_Chin_Raise__RL_38__", Expresion_Chin_Raise__RL_38__Mod);
			Expresion_Jaw_Move_D__RL_61__ExprecionMod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Jaw_Move_D__RL_61__Exprecion"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Jaw_Rotate_D__RL_58__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Jaw_Rotate_D__RL_58__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			JawXMod = jawController.ObtenerOrdenesDeID(0, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			modificables.Add("Expresion_Jaw_Move_D__RL_61__Exprecion", Expresion_Jaw_Move_D__RL_61__ExprecionMod);
			modificables.Add("Expresion_Jaw_Rotate_D__RL_58__", Expresion_Jaw_Rotate_D__RL_58__Mod);
			modificables.Add("x", JawXMod);
			Expresion_Brow_Raise_R__RL_23__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Brow_Raise_R__RL_23__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Brow_Raise_Outer_L__RL_18__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Brow_Raise_Outer_L__RL_18__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Brow_Raise_Inner_R__RL_17__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Brow_Raise_Inner_R__RL_17__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Brow_Raise_Outer_R__RL_19__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Brow_Raise_Outer_R__RL_19__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Brow_Drop_R__RL_21__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Brow_Drop_R__RL_21__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Brow_Raise_Inner_L__RL_16__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Brow_Raise_Inner_L__RL_16__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Brow_Raise_L__RL_22__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Brow_Raise_L__RL_22__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			Expresion_Brow_Drop_L__RL_20__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("Expresion_Brow_Drop_L__RL_20__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			modificables.Add("Expresion_Brow_Raise_R__RL_23__", Expresion_Brow_Raise_R__RL_23__Mod);
			modificables.Add("Expresion_Brow_Raise_Outer_L__RL_18__", Expresion_Brow_Raise_Outer_L__RL_18__Mod);
			modificables.Add("Expresion_Brow_Raise_Inner_R__RL_17__", Expresion_Brow_Raise_Inner_R__RL_17__Mod);
			modificables.Add("Expresion_Brow_Raise_Outer_R__RL_19__", Expresion_Brow_Raise_Outer_R__RL_19__Mod);
			modificables.Add("Expresion_Brow_Drop_R__RL_21__", Expresion_Brow_Drop_R__RL_21__Mod);
			modificables.Add("Expresion_Brow_Raise_Inner_L__RL_16__", Expresion_Brow_Raise_Inner_L__RL_16__Mod);
			modificables.Add("Expresion_Brow_Raise_L__RL_22__", Expresion_Brow_Raise_L__RL_22__Mod);
			modificables.Add("Expresion_Brow_Drop_L__RL_20__", Expresion_Brow_Drop_L__RL_20__Mod);
			ExpresionTongue_Curl_U__RL_14__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("ExpresionTongue_Curl_U__RL_14__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			ExpresionTongue_Curl_D__RL_15__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("ExpresionTongue_Curl_D__RL_15__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			ExpresionTongue_up__RL_9__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("ExpresionTongue_up__RL_9__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			ExpresionTongue_Narrow__RL_12__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("ExpresionTongue_Narrow__RL_12__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			ExpresionTongue_Out__RL_11__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("ExpresionTongue_Out__RL_11__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			ExpresionTongue_Raise__RL_10__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("ExpresionTongue_Raise__RL_10__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			ExpresionTongue_Lower__RL_13__Mod = controller.ObtenerOrdenesDeID(MapaSingleton<MapaDeCCAnimationBlendShapes>.instance.ObtenerValorDeField("ExpresionTongue_Lower__RL_13__"), ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			modificables.Add("ExpresionTongue_Curl_U__RL_14__", ExpresionTongue_Curl_U__RL_14__Mod);
			modificables.Add("ExpresionTongue_Curl_D__RL_15__", ExpresionTongue_Curl_D__RL_15__Mod);
			modificables.Add("ExpresionTongue_up__RL_9__", ExpresionTongue_up__RL_9__Mod);
			modificables.Add("ExpresionTongue_Narrow__RL_12__", ExpresionTongue_Narrow__RL_12__Mod);
			modificables.Add("ExpresionTongue_Out__RL_11__", ExpresionTongue_Out__RL_11__Mod);
			modificables.Add("ExpresionTongue_Raise__RL_10__", ExpresionTongue_Raise__RL_10__Mod);
			modificables.Add("ExpresionTongue_Lower__RL_13__", ExpresionTongue_Lower__RL_13__Mod);
			m_tongueFields.Add("ExpresionTongue_Curl_U__RL_14__");
			m_tongueFields.Add("ExpresionTongue_Curl_D__RL_15__");
			m_tongueFields.Add("ExpresionTongue_up__RL_9__");
			m_tongueFields.Add("ExpresionTongue_Narrow__RL_12__");
			m_tongueFields.Add("ExpresionTongue_Out__RL_11__");
			m_tongueFields.Add("ExpresionTongue_Raise__RL_10__");
			m_tongueFields.Add("ExpresionTongue_Lower__RL_13__");
		}

		public void EndGestos()
		{
			modificables.Clear();
			m_tongueFields.Clear();
			m_puedeHablarConClaridad?.TryRemoverDeOwner();
			m_puedeHablarConClaridad = null;
			m_bocaAbierta?.TryRemoverDeOwner();
			m_bocaAbierta = null;
			m_bocaSellada?.TryRemoverDeOwner();
			m_bocaSellada = null;
			Expresion_Mouth_Open__RL_44__Mod?.TryRemoverDeOwner();
			Expresion_Open__RL_1__Mod?.TryRemoverDeOwner();
			Expresion_Explosive__RL_2__Mod?.TryRemoverDeOwner();
			Expresion_Tight_O__RL_4__Mod?.TryRemoverDeOwner();
			Expresion_Wide__RL_6__Mod?.TryRemoverDeOwner();
			Expresion_Tight__RL_5__Mod?.TryRemoverDeOwner();
			Expresion_Affricate__RL_7__Mod?.TryRemoverDeOwner();
			Expresion_Lips_Drop_L_Side__RL_36__Mod?.TryRemoverDeOwner();
			Expresion_Lips_Drop__RL_26__Mod?.TryRemoverDeOwner();
			Expresion_Lip_Raise_Top__RL_45__Mod?.TryRemoverDeOwner();
			Expresion_Lip_Open__RL_8__Mod?.TryRemoverDeOwner();
			Expresion_Lips_Smirk_R__RL_33__Mod?.TryRemoverDeOwner();
			Expresion_Lips_Open__RL_51__Mod?.TryRemoverDeOwner();
			Expresion_Dental_Lip__RL_3__Mod?.TryRemoverDeOwner();
			Expresion_Lips_Widen__RL_40__Mod?.TryRemoverDeOwner();
			Expresion_Lips_Smirk_L__RL_32__Mod?.TryRemoverDeOwner();
			Expresion_Lips_Drop_Sides__RL_35__Mod?.TryRemoverDeOwner();
			Expresion_Lips_Smirk__RL_31__Mod?.TryRemoverDeOwner();
			Expresion_Lips_Puckered_Open__RL_41__Mod?.TryRemoverDeOwner();
			Expresion_Lips_Jut_Open__RL_39__Mod?.TryRemoverDeOwner();
			Expresion_Lips_Zipped_Tight__RL_43__Mod?.TryRemoverDeOwner();
			Expresion_Lips_Drop_R_Side__RL_37__Mod?.TryRemoverDeOwner();
			Expresion_Lips_Widen_Sides__RL_34__Mod?.TryRemoverDeOwner();
			Expresion_Lips_Tuck__RL_46__Mod?.TryRemoverDeOwner();
			Expresion_Eye_Blink_L__RL_49__Mod?.TryRemoverDeOwner();
			Expresion_Eyes_Blink__RL_48__Mod?.TryRemoverDeOwner();
			Expresion_Eyelids_Enlarge__RL_42__Mod?.TryRemoverDeOwner();
			Expresion_Eye_Blink_R__RL_50__Mod?.TryRemoverDeOwner();
			Expresion_Eyes_Squint__RL_47__Mod?.TryRemoverDeOwner();
			Expresion_Nose_Flank_Raise__RL_30__Mod?.TryRemoverDeOwner();
			Expresion_Nose_Flank_Raise_L__RL_28__Mod?.TryRemoverDeOwner();
			Expresion_Nose_Scrunch__RL_27__Mod?.TryRemoverDeOwner();
			Expresion_Nose_Flank_Raise_R__RL_29__Mod?.TryRemoverDeOwner();
			Expresion_Cheek_Raise_L__RL_24__Mod?.TryRemoverDeOwner();
			Expresion_Cheek_Raise_R__RL_25__Mod?.TryRemoverDeOwner();
			Expresion_Chin_Raise__RL_38__Mod?.TryRemoverDeOwner();
			Expresion_Jaw_Move_D__RL_61__ExprecionMod?.TryRemoverDeOwner();
			Expresion_Jaw_Rotate_D__RL_58__Mod?.TryRemoverDeOwner();
			JawXMod?.TryRemoverDeOwner();
			Expresion_Brow_Raise_R__RL_23__Mod?.TryRemoverDeOwner();
			Expresion_Brow_Raise_Outer_L__RL_18__Mod?.TryRemoverDeOwner();
			Expresion_Brow_Raise_Inner_R__RL_17__Mod?.TryRemoverDeOwner();
			Expresion_Brow_Raise_Outer_R__RL_19__Mod?.TryRemoverDeOwner();
			Expresion_Brow_Drop_R__RL_21__Mod?.TryRemoverDeOwner();
			Expresion_Brow_Raise_Inner_L__RL_16__Mod?.TryRemoverDeOwner();
			Expresion_Brow_Raise_L__RL_22__Mod?.TryRemoverDeOwner();
			Expresion_Brow_Drop_L__RL_20__Mod?.TryRemoverDeOwner();
			ExpresionTongue_Curl_U__RL_14__Mod?.TryRemoverDeOwner();
			ExpresionTongue_Curl_D__RL_15__Mod?.TryRemoverDeOwner();
			ExpresionTongue_up__RL_9__Mod?.TryRemoverDeOwner();
			ExpresionTongue_Narrow__RL_12__Mod?.TryRemoverDeOwner();
			ExpresionTongue_Out__RL_11__Mod?.TryRemoverDeOwner();
			ExpresionTongue_Raise__RL_10__Mod?.TryRemoverDeOwner();
			ExpresionTongue_Lower__RL_13__Mod?.TryRemoverDeOwner();
		}
	}
}
