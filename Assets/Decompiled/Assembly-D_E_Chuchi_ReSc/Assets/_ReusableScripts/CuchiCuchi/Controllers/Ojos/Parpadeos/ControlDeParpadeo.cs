using System;
using Assets._ReusableScripts.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Skins.ArmaduresSkins;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos
{
	public class ControlDeParpadeo : CustomUpdatedMonobehaviourBase, IControlDeParpadeo
	{
		public class EventosHolder
		{
			public Action comienza;

			public Action medio;

			public Action termina;
		}

		[Serializable]
		public class ModificablesDeValores
		{
			public ModificableDeFloat blinkSumable = new ModificableDeFloat(0f);

			public ModificableDeFloat winkLSumable = new ModificableDeFloat(0f);

			public ModificableDeFloat winkRSumable = new ModificableDeFloat(0f);

			public ModificableDeFloat enlargeSumable = new ModificableDeFloat(0f);

			public ModificableDeFloat squintSumable = new ModificableDeFloat(0f);

			public ModificableDeFloat blinkInvertido = new ModificableDeFloat(1f);

			public ModificableDeFloat winkLInvertido = new ModificableDeFloat(1f);

			public ModificableDeFloat winkRInvertido = new ModificableDeFloat(1f);

			public ModificableDeFloat enlargeInvertido = new ModificableDeFloat(1f);

			public ModificableDeFloat squintInvertido = new ModificableDeFloat(1f);

			public ModificableDeFloat blink = new ModificableDeFloat(1f);

			public ModificableDeFloat winkL = new ModificableDeFloat(1f);

			public ModificableDeFloat winkR = new ModificableDeFloat(1f);

			public ModificableDeFloat enlarge = new ModificableDeFloat(1f);

			public ModificableDeFloat squint = new ModificableDeFloat(1f);

			public ControlDeParpadeoValores Modificar(ControlDeParpadeoValores origen)
			{
				float num = ModificarInvertido(blinkSumable, blink, blinkInvertido, origen.blink);
				float num2 = ModificarInvertido(winkLSumable, winkL, winkLInvertido, origen.winkL);
				float num3 = ModificarInvertido(winkRSumable, winkR, winkRInvertido, origen.winkR);
				float num4 = ModificarInvertido(enlargeSumable, enlarge, enlargeInvertido, origen.enlarge);
				float num5 = ModificarInvertido(squintSumable, squint, squintInvertido, origen.squint);
				origen.blink = num;
				origen.winkL = num2;
				origen.winkR = num3;
				origen.enlarge = num4;
				origen.squint = num5;
				return origen;
			}

			private static float ModificarInvertido(ModificableDeFloat sumable, ModificableDeFloat directo, ModificableDeFloat invertido, float current)
			{
				float valor = current;
				valor = sumable.AdicinarValorIncluyendo(valor);
				valor = directo.ModificarValor(valor);
				float valor2 = 100f - valor;
				valor2 = invertido.ModificarValor(valor2);
				return 100f - valor2;
			}
		}

		[Serializable]
		public class ModsDeModificadoresHolder
		{
			public ModificadorDeFloat power;

			public ModificadorDeFloat tiempoIn;

			public ModificadorDeFloat tiempoOut;

			public void Init(ControlDeParpadeoModificablesHolder modificable, Component owner)
			{
				power = modificable.power.ObtenerModificadorNotNull(owner);
				tiempoIn = modificable.tiempoIn.ObtenerModificadorNotNull(owner);
				tiempoOut = modificable.tiempoOut.ObtenerModificadorNotNull(owner);
			}

			public void Reset()
			{
				power.valor.valor = 1f;
				tiempoIn.valor.valor = 1f;
				tiempoOut.valor.valor = 1f;
			}

			public void SetVelocidadMod(float mod)
			{
				if (mod < 1f)
				{
					power.valor.valor = mod;
					tiempoIn.valor.valor = 1f;
					tiempoOut.valor.valor = 1f;
				}
				else if (mod > 1f)
				{
					power.valor.valor = 1f;
					tiempoIn.valor.valor = 1f / mod;
					tiempoOut.valor.valor = 1f / mod;
				}
			}
		}

		[Serializable]
		public class Modificadores
		{
			public ModificadorDeFloat blinkLR;

			public ModificadorDeFloat blinkL;

			public ModificadorDeFloat blinkR;

			public ModificadorDeFloat enlarge;

			public ModificadorDeFloat squint;
		}

		[Serializable]
		public struct Index
		{
			public int blinkLR;

			public int blinkL;

			public int blinkR;

			public int enlarge;

			public int squint;
		}

		[Serializable]
		public struct IndexNoControladosAnimados
		{
			public int cheekRaiseR;

			public int cheekRaiseL;
		}

		[Serializable]
		public struct IndexNoControladosNoAnimados
		{
			public int eyesRound;

			public int eyesThin;

			public int eyesTopFlat;

			public int topInMin;

			public int topInMax;

			public int bottomOutMin;

			public int bottomOutMax;
		}

		[Serializable]
		public struct ValoresNoControlados
		{
			[Range(0f, 100f)]
			public float cheekRaiseR;

			[Range(0f, 100f)]
			public float cheekRaiseL;

			[Range(0f, 100f)]
			public float eyesRound;

			[Range(0f, 100f)]
			public float eyesThin;

			[Range(0f, 100f)]
			public float eyesTopFlat;

			[Range(0f, 100f)]
			public float topInMin;

			[Range(0f, 100f)]
			public float topInMax;

			[Range(0f, 100f)]
			public float bottomOutMin;

			[Range(0f, 100f)]
			public float bottomOutMax;
		}

		[Serializable]
		public class Config
		{
			[Serializable]
			public class ConfigDeAcion
			{
				public float tiempoIn;

				public float tiempoOut;

				public float power;

				public float modificadorMinimo;
			}

			[Serializable]
			public class ConfigsDeAcionGenerales
			{
				public ConfigDeAcion parpadeo = new ConfigDeAcion
				{
					modificadorMinimo = 1f,
					power = 1f,
					tiempoIn = 0.11f,
					tiempoOut = 0.15f
				};

				public ConfigDeAcion guiño = new ConfigDeAcion
				{
					modificadorMinimo = 1f,
					power = 1f,
					tiempoIn = 0.15f,
					tiempoOut = 0.22500001f
				};

				public ConfigDeAcion achiquitamiento = new ConfigDeAcion
				{
					modificadorMinimo = 1f,
					power = 1f,
					tiempoIn = 0.12f,
					tiempoOut = 0.17999999f
				};

				public ConfigDeAcion agrandamiento = new ConfigDeAcion
				{
					modificadorMinimo = 1f,
					power = 1f,
					tiempoIn = 0.2f,
					tiempoOut = 0.3f
				};
			}

			[Range(0f, 100f)]
			public float maxBlinkSiSquintMax = 78f;

			[Range(0f, 100f)]
			public float maxBlinkSiCheekRaiseMax = 81f;

			[Range(0f, 100f)]
			public float maxBlinkSiEyeThinMax = 67f;

			[Range(0f, 100f)]
			public float maxBlinkSiEyeTopFlatMax = 83f;

			[Range(0f, 100f)]
			public float maxBlinkSiTopInMax = 97f;

			[Range(0f, 100f)]
			public float maxBlinkSiBottomOutMax = 95f;

			public float blinkExtraNecesarioSiEnlargeMax = 27f;

			public float blinkExtraNecesarioSiBlinkMax;

			public float blinkExtraNecesarioSiEyeRoundMax = 29f;

			public float blinkExtraNecesarioSiTopInMin = 7f;

			public float blinkExtraNecesarioSiBottomOutMin = 8f;

			public ConfigDeAcion parpadeo = new ConfigDeAcion
			{
				modificadorMinimo = 0.075f,
				power = 3f,
				tiempoIn = 0.05f,
				tiempoOut = 0.0666f
			};

			public ConfigDeAcion guiño = new ConfigDeAcion
			{
				modificadorMinimo = 0.05f,
				power = 3f,
				tiempoIn = 0.13f,
				tiempoOut = 0.195f
			};

			public ConfigDeAcion achiquitamiento = new ConfigDeAcion
			{
				modificadorMinimo = 0.01f,
				power = 0.5f,
				tiempoIn = 0.1f,
				tiempoOut = 0.15f
			};

			public ConfigDeAcion agrandamiento = new ConfigDeAcion
			{
				modificadorMinimo = 0.05f,
				power = 0.75f,
				tiempoIn = 0.1f,
				tiempoOut = 0.15f
			};

			public ConfigsDeAcionGenerales generales = new ConfigsDeAcionGenerales();
		}

		public bool parpadearFlag;

		public bool guiñarRFlag;

		public bool guiñarLFlag;

		public bool achiquitarFlag;

		public bool agrandarFlag;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentCerraduraDeOjoLMod;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentCerraduraDeOjoRMod;

		public ControlDeParpadeoValores forceValues;

		[NonSerialized]
		private ControlDeParpadeoValores m_forceValuesLast;

		[SerializeField]
		private ControlDeParpadeoValores m_ValoresEnviadosASkin;

		[SerializeField]
		private ControlDeParpadeoValores m_ValoresDespuesDeAnimacion;

		[SerializeField]
		private ValoresNoControlados m_ValoresNoControladosDespuesDeAnimacion;

		[SerializeField]
		private ControlDeParpadeoValores m_ValoresDeCambio;

		[SerializeField]
		private ControlDeParpadeoValores m_valoresPermanentes;

		[ReadOnlyUI]
		[SerializeField]
		private ControlDeParpadeoValores m_ValoresPermanentesLast;

		[ReadOnlyUI]
		[SerializeField]
		private Index m_Index;

		[ReadOnlyUI]
		[SerializeField]
		private IndexNoControladosAnimados m_IndexNoControladosAnimados;

		[ReadOnlyUI]
		[SerializeField]
		private IndexNoControladosNoAnimados m_IndexNoControladosNoAnimados;

		[SerializeField]
		private Modificadores m_modificadores = new Modificadores();

		private SkinnedMeshRenderer m_body;

		private IControladorDeAnimationBlendShapes m_controllador;

		private float m_BlinkL;

		private float m_BlinkR;

		private float m_BlinkTarget;

		private float m_SquintTarget;

		private float m_Enlarge;

		public ModificablesDeValores modificadoresDeValoresForzados = new ModificablesDeValores();

		public ControlDeParpadeoModificablesHolder modificableGeneral = new ControlDeParpadeoModificablesHolder();

		public ControlDeParpadeoModificablesHolder modificableDeParpadeo = new ControlDeParpadeoModificablesHolder();

		public ControlDeParpadeoModificablesHolder modificableDeGuiñoR = new ControlDeParpadeoModificablesHolder();

		public ControlDeParpadeoModificablesHolder modificableDeGuiñoL = new ControlDeParpadeoModificablesHolder();

		public ControlDeParpadeoModificablesHolder modificableDeAchiquitamiento = new ControlDeParpadeoModificablesHolder();

		public ControlDeParpadeoModificablesHolder modificableDeAgrandamiento = new ControlDeParpadeoModificablesHolder();

		public ModsDeModificadoresHolder defaultModsGenerales = new ModsDeModificadoresHolder();

		public ModsDeModificadoresHolder nextModsDeParpadeo = new ModsDeModificadoresHolder();

		public ModsDeModificadoresHolder nextModsDeGuiñoR = new ModsDeModificadoresHolder();

		public ModsDeModificadoresHolder nextModsDeGuiñoL = new ModsDeModificadoresHolder();

		public ModsDeModificadoresHolder nextModsDeAchiquitamiento = new ModsDeModificadoresHolder();

		public ModsDeModificadoresHolder nextModsDeAgrandamiento = new ModsDeModificadoresHolder();

		public Config config = new Config();

		private EventosHolder m_parpadeoEventosHolder = new EventosHolder();

		private EventosHolder m_guiñarREventosHolder = new EventosHolder();

		private EventosHolder m_guiñarLEventosHolder = new EventosHolder();

		private EventosHolder m_achiquitamientoEventosHolder = new EventosHolder();

		private EventosHolder m_agrandamientoEventosHolder = new EventosHolder();

		public ControlDeParpadeoValores valoresEnviadosAControlladorDeSkin => m_ValoresEnviadosASkin;

		ControlDeParpadeoValores IControlDeParpadeo.targets
		{
			get
			{
				return m_valoresPermanentes;
			}
			set
			{
				m_valoresPermanentes = value;
			}
		}

		ControlDeParpadeoValores IControlDeParpadeo.currents => m_ValoresPermanentesLast;

		ControlDeParpadeoModificablesHolder IControlDeParpadeo.modificableDeParpadeo => modificableDeParpadeo;

		ControlDeParpadeoModificablesHolder IControlDeParpadeo.modificableDeGuiñoR => modificableDeGuiñoR;

		ControlDeParpadeoModificablesHolder IControlDeParpadeo.modificableDeGuiñoL => modificableDeGuiñoL;

		ControlDeParpadeoModificablesHolder IControlDeParpadeo.modificableDeAchiquitamiento => modificableDeAchiquitamiento;

		ControlDeParpadeoModificablesHolder IControlDeParpadeo.modificableDeAgrandamiento => modificableDeAgrandamiento;

		public float cerradoWeightL => m_currentCerraduraDeOjoLMod;

		public float cerradoWeightR => m_currentCerraduraDeOjoRMod;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_controllador = this.GetComponentEnRoot<IControladorDeAnimationBlendShapes>();
			if (m_controllador == null)
			{
				throw new ArgumentNullException("m_controllador", "m_controllador null reference.");
			}
			m_controllador.stared += OnControllerStared;
			defaultModsGenerales.Init(modificableGeneral, this);
			nextModsDeParpadeo.Init(modificableDeParpadeo, this);
			nextModsDeAchiquitamiento.Init(modificableDeAchiquitamiento, this);
			nextModsDeAgrandamiento.Init(modificableDeAgrandamiento, this);
			nextModsDeGuiñoR.Init(modificableDeGuiñoR, this);
			nextModsDeGuiñoL.Init(modificableDeGuiñoL, this);
			m_parpadeoEventosHolder.comienza = OnParpadeoComienza;
			m_parpadeoEventosHolder.medio = OnParpadeoMedio;
			m_parpadeoEventosHolder.termina = OnParpadeoTermina;
			m_guiñarREventosHolder.comienza = OnGuiñoRComienza;
			m_guiñarREventosHolder.medio = OnGuiñoRMedio;
			m_guiñarREventosHolder.termina = OnGuiñoRTermina;
			m_guiñarLEventosHolder.comienza = OnGuiñoLComienza;
			m_guiñarLEventosHolder.medio = OnGuiñoLMedio;
			m_guiñarLEventosHolder.termina = OnGuiñoLTermina;
			m_agrandamientoEventosHolder.comienza = OnAgrandamientoComienza;
			m_agrandamientoEventosHolder.medio = OnAgrandamientoMedio;
			m_agrandamientoEventosHolder.termina = OnAgrandamientoTermina;
			m_achiquitamientoEventosHolder.comienza = OnAchiquitamientoComienza;
			m_achiquitamientoEventosHolder.medio = OnAchiquitamientoMedio;
			m_achiquitamientoEventosHolder.termina = OnAchiquitamientoTermina;
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_forceValuesLast = default(ControlDeParpadeoValores);
			m_ValoresPermanentesLast = default(ControlDeParpadeoValores);
		}

		private void OnControllerStared(object obj)
		{
			ArmatureSkinsClasificada componentEnCharacter = this.GetComponentEnCharacter<ArmatureSkinsClasificada>();
			if (componentEnCharacter == null)
			{
				throw new ArgumentNullException("m_skins", "m_skins null reference.");
			}
			m_body = componentEnCharacter.skinPartes.body.skinnedMeshRenderer;
			if (m_body == null)
			{
				throw new ArgumentNullException("m_body", "m_body null reference.");
			}
			Mesh sharedMesh = m_body.sharedMesh;
			MapaDeFemaleBlendShapes instance = MapaSingleton<MapaDeFemaleBlendShapes>.instance;
			MapaDeCCAnimationBlendShapes instance2 = MapaSingleton<MapaDeCCAnimationBlendShapes>.instance;
			m_Index.blinkL = m_controllador.IndexDeKey(instance2.Expresion_Eye_Blink_L__RL_49__);
			if (m_Index.blinkL < 0)
			{
				throw new InvalidOperationException();
			}
			m_Index.blinkR = m_controllador.IndexDeKey(instance2.Expresion_Eye_Blink_R__RL_50__);
			if (m_Index.blinkR < 0)
			{
				throw new InvalidOperationException();
			}
			m_Index.blinkLR = m_controllador.IndexDeKey(instance2.Expresion_Eyes_Blink__RL_48__);
			if (m_Index.blinkLR < 0)
			{
				throw new InvalidOperationException();
			}
			m_Index.enlarge = m_controllador.IndexDeKey(instance2.Expresion_Eyelids_Enlarge__RL_42__);
			if (m_Index.enlarge < 0)
			{
				throw new InvalidOperationException();
			}
			m_Index.squint = m_controllador.IndexDeKey(instance2.Expresion_Eyes_Squint__RL_47__);
			if (m_Index.squint < 0)
			{
				throw new InvalidOperationException();
			}
			m_IndexNoControladosAnimados.cheekRaiseL = m_controllador.IndexDeKey(instance2.Expresion_Cheek_Raise_L__RL_24__);
			m_IndexNoControladosAnimados.cheekRaiseR = m_controllador.IndexDeKey(instance2.Expresion_Cheek_Raise_R__RL_25__);
			if (m_IndexNoControladosAnimados.cheekRaiseL < 0)
			{
				throw new InvalidOperationException();
			}
			if (m_IndexNoControladosAnimados.cheekRaiseR < 0)
			{
				throw new InvalidOperationException();
			}
			m_IndexNoControladosNoAnimados.eyesRound = sharedMesh.GetBlendShapeIndex(instance.FACE_Eye_Round);
			m_IndexNoControladosNoAnimados.eyesThin = sharedMesh.GetBlendShapeIndex(instance.FACE_Eye_Thin);
			m_IndexNoControladosNoAnimados.eyesTopFlat = sharedMesh.GetBlendShapeIndex(instance.FACE_Eyelid_Top_Flat);
			m_IndexNoControladosNoAnimados.topInMin = sharedMesh.GetBlendShapeIndex(instance.FACE_Eyelid_Top_In_Height_n);
			m_IndexNoControladosNoAnimados.topInMax = sharedMesh.GetBlendShapeIndex(instance.FACE_Eyelid_Top_In_Height_p);
			m_IndexNoControladosNoAnimados.bottomOutMax = sharedMesh.GetBlendShapeIndex(instance.FACE_Eyelid_Bottom_Out_Height_p);
			m_IndexNoControladosNoAnimados.bottomOutMin = sharedMesh.GetBlendShapeIndex(instance.FACE_Eyelid_Bottom_Out_Height_n);
			if (m_IndexNoControladosNoAnimados.eyesRound < 0)
			{
				throw new InvalidOperationException();
			}
			if (m_IndexNoControladosNoAnimados.eyesThin < 0)
			{
				throw new InvalidOperationException();
			}
			if (m_IndexNoControladosNoAnimados.eyesTopFlat < 0)
			{
				throw new InvalidOperationException();
			}
			if (m_IndexNoControladosNoAnimados.topInMin < 0)
			{
				throw new InvalidOperationException();
			}
			if (m_IndexNoControladosNoAnimados.topInMax < 0)
			{
				throw new InvalidOperationException();
			}
			if (m_IndexNoControladosNoAnimados.bottomOutMax < 0)
			{
				throw new InvalidOperationException();
			}
			if (m_IndexNoControladosNoAnimados.bottomOutMin < 0)
			{
				throw new InvalidOperationException();
			}
			m_modificadores.blinkL = m_controllador.ObtenerOrdenesDeID(m_Index.blinkL, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			m_modificadores.blinkR = m_controllador.ObtenerOrdenesDeID(m_Index.blinkR, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			m_modificadores.blinkLR = m_controllador.ObtenerOrdenesDeID(m_Index.blinkLR, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			m_modificadores.enlarge = m_controllador.ObtenerOrdenesDeID(m_Index.enlarge, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			m_modificadores.squint = m_controllador.ObtenerOrdenesDeID(m_Index.squint, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			m_controllador.updating += M_controllador_updating;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_controllador != null)
			{
				m_controllador.updating -= M_controllador_updating;
			}
		}

		private void M_controllador_updating(ControllerMultipleDirectoModificableDeUnSoloFloat obj)
		{
			DoUpdate();
		}

		public void Parpadear(float velocidadMod)
		{
			nextModsDeParpadeo.SetVelocidadMod(velocidadMod);
			parpadearFlag = true;
		}

		public void GuiñarR(float velocidadMod)
		{
			nextModsDeGuiñoR.SetVelocidadMod(velocidadMod);
			guiñarRFlag = true;
		}

		public void GuiñarL(float velocidadMod)
		{
			nextModsDeGuiñoL.SetVelocidadMod(velocidadMod);
			guiñarLFlag = true;
		}

		public void Achiquitar(float velocidadMod)
		{
			nextModsDeAchiquitamiento.SetVelocidadMod(velocidadMod);
			achiquitarFlag = true;
		}

		public void Agrandar(float velocidadMod)
		{
			nextModsDeAgrandamiento.SetVelocidadMod(velocidadMod);
			agrandarFlag = true;
		}

		private void DoUpdate()
		{
			if (m_controllador != null)
			{
				SetValues(ref m_ValoresDespuesDeAnimacion);
				SetValues(ref m_ValoresNoControladosDespuesDeAnimacion);
				UpdateParpadeo();
				UpdateGuiñoR();
				UpdateGuiñoL();
				UpdateAchiquitamiento();
				UpdateAgrandamiento();
				m_ValoresEnviadosASkin = m_ValoresDespuesDeAnimacion;
				ForzarValoresSmooth(ref m_forceValuesLast, ref m_ValoresEnviadosASkin, forceValues, modificadoresDeValoresForzados);
				ForzarValores(ref m_ValoresEnviadosASkin, m_ValoresDeCambio);
				ForzarValoresSmooth(ref m_ValoresPermanentesLast, m_valoresPermanentes);
				m_ValoresEnviadosASkin.AddValoresClamp(m_ValoresPermanentesLast);
				float num = 1f;
				num *= BlinkModSegunSquint(ref m_ValoresEnviadosASkin);
				num *= BlinkModSegunEyeThin(ref m_ValoresEnviadosASkin);
				num *= BlinkModSegunEyeTopFlat(ref m_ValoresEnviadosASkin);
				num *= BlinkModSegunEyeTopInMax(ref m_ValoresEnviadosASkin);
				num *= BlinkModSegunBottomOutMax(ref m_ValoresEnviadosASkin);
				float num2 = num;
				float num3 = num;
				float winkR_AddingOnMaxBlink;
				float winkL_AddingOnMaxBlink;
				float winkRMod;
				float winkLMod;
				float num4 = BlinkModSegunCheekRaise(ref m_ValoresEnviadosASkin, out winkR_AddingOnMaxBlink, out winkL_AddingOnMaxBlink, out winkRMod, out winkLMod);
				num2 *= winkLMod;
				num3 *= winkRMod;
				num *= num4;
				float num5 = Mathf.Clamp01(MathfExtension.InverseLerpUnclamped(0f, 100f, m_ValoresEnviadosASkin.blink));
				float winkRMod2 = Mathf.Clamp01(MathfExtension.InverseLerpUnclamped(0f, 100f, m_ValoresEnviadosASkin.winkR));
				float winkLMod2 = Mathf.Clamp01(MathfExtension.InverseLerpUnclamped(0f, 100f, m_ValoresEnviadosASkin.winkL));
				m_ValoresEnviadosASkin.blink *= num;
				m_ValoresEnviadosASkin.winkL = m_ValoresEnviadosASkin.winkL * num3 * (1f - num5);
				m_ValoresEnviadosASkin.winkR = m_ValoresEnviadosASkin.winkR * num2 * (1f - num5);
				m_ValoresEnviadosASkin.winkL += winkL_AddingOnMaxBlink * num5;
				m_ValoresEnviadosASkin.winkR += winkR_AddingOnMaxBlink * num5;
				BlinkExtraSegunEnlarge(ref m_ValoresEnviadosASkin, num5, winkLMod2, winkRMod2);
				BlinkExtraSegunEyesRound(ref m_ValoresEnviadosASkin, num5, winkLMod2, winkRMod2);
				BlinkExtraSegunTopInMin(ref m_ValoresEnviadosASkin, num5, winkLMod2, winkRMod2);
				BlinkExtraSegunBottomOutMin(ref m_ValoresEnviadosASkin, num5, winkLMod2, winkRMod2);
				m_modificadores.blinkL.valor.valor = m_ValoresEnviadosASkin.winkL;
				m_modificadores.blinkR.valor.valor = m_ValoresEnviadosASkin.winkR;
				m_modificadores.blinkLR.valor.valor = m_ValoresEnviadosASkin.blink;
				m_modificadores.enlarge.valor.valor = m_ValoresEnviadosASkin.enlarge;
				m_modificadores.squint.valor.valor = m_ValoresEnviadosASkin.squint;
				m_currentCerraduraDeOjoLMod = MathfExtension.InverseLerpUnclamped(0f, 100f, m_ValoresEnviadosASkin.winkL);
				m_currentCerraduraDeOjoRMod = MathfExtension.InverseLerpUnclamped(0f, 100f, m_ValoresEnviadosASkin.winkR);
				float num6 = MathfExtension.InverseLerpUnclamped(0f, 100f, m_ValoresEnviadosASkin.blink);
				m_currentCerraduraDeOjoLMod += num6;
				m_currentCerraduraDeOjoRMod += num6;
			}
		}

		private void UpdateCambio(ref bool flag, ref float cambioTarget, ref float resultado, float modificadorMinimoDeVelocidad, float power, float tiempoIn, float tiempoOut, Action startCallback = null, Action middleCallback = null, Action endCallback = null)
		{
			try
			{
				bool flag2 = false;
				if (flag)
				{
					cambioTarget = 100f;
					startCallback?.Invoke();
				}
				else if (resultado >= 100f)
				{
					resultado = 100f;
					middleCallback?.Invoke();
					cambioTarget = 0f;
				}
				else if (resultado > 0f)
				{
					flag2 = true;
				}
				MoveTowards(ref resultado, cambioTarget, modificadorMinimoDeVelocidad, power, tiempoIn, tiempoOut);
				if (flag2 && resultado <= 0f)
				{
					endCallback?.Invoke();
				}
			}
			finally
			{
				flag = false;
			}
		}

		private void UpdateGuiñoR()
		{
			float powerValor = config.guiño.power;
			float tiempoInValor = config.guiño.tiempoIn;
			float tiempoOutValor = config.guiño.tiempoOut;
			modificableDeGuiñoR.Modificar(ref powerValor, ref tiempoInValor, ref tiempoOutValor);
			UpdateCambio(ref guiñarRFlag, ref m_BlinkR, ref m_ValoresDeCambio.winkR, config.guiño.modificadorMinimo, powerValor, tiempoInValor, tiempoOutValor, m_guiñarREventosHolder.comienza, m_guiñarREventosHolder.medio, m_guiñarREventosHolder.termina);
		}

		private void UpdateGuiñoL()
		{
			float powerValor = config.guiño.power;
			float tiempoInValor = config.guiño.tiempoIn;
			float tiempoOutValor = config.guiño.tiempoOut;
			modificableDeGuiñoL.Modificar(ref powerValor, ref tiempoInValor, ref tiempoOutValor);
			UpdateCambio(ref guiñarLFlag, ref m_BlinkL, ref m_ValoresDeCambio.winkL, config.guiño.modificadorMinimo, powerValor, tiempoInValor, tiempoOutValor, m_guiñarLEventosHolder.comienza, m_guiñarLEventosHolder.medio, m_guiñarLEventosHolder.termina);
		}

		private void UpdateParpadeo()
		{
			float powerValor = config.parpadeo.power;
			float tiempoInValor = config.parpadeo.tiempoIn;
			float tiempoOutValor = config.parpadeo.tiempoOut;
			modificableDeParpadeo.Modificar(ref powerValor, ref tiempoInValor, ref tiempoOutValor);
			UpdateCambio(ref parpadearFlag, ref m_BlinkTarget, ref m_ValoresDeCambio.blink, config.parpadeo.modificadorMinimo, powerValor, tiempoInValor, tiempoOutValor, m_parpadeoEventosHolder.comienza, m_parpadeoEventosHolder.medio, m_parpadeoEventosHolder.termina);
		}

		private void UpdateAchiquitamiento()
		{
			float powerValor = config.achiquitamiento.power;
			float tiempoInValor = config.achiquitamiento.tiempoIn;
			float tiempoOutValor = config.achiquitamiento.tiempoOut;
			modificableDeAchiquitamiento.Modificar(ref powerValor, ref tiempoInValor, ref tiempoOutValor);
			UpdateCambio(ref achiquitarFlag, ref m_SquintTarget, ref m_ValoresDeCambio.squint, config.achiquitamiento.modificadorMinimo, powerValor, tiempoInValor, tiempoOutValor, m_achiquitamientoEventosHolder.comienza, m_achiquitamientoEventosHolder.medio, m_achiquitamientoEventosHolder.termina);
		}

		private void UpdateAgrandamiento()
		{
			float powerValor = config.agrandamiento.power;
			float tiempoInValor = config.agrandamiento.tiempoIn;
			float tiempoOutValor = config.agrandamiento.tiempoOut;
			modificableDeAgrandamiento.Modificar(ref powerValor, ref tiempoInValor, ref tiempoOutValor);
			UpdateCambio(ref agrandarFlag, ref m_Enlarge, ref m_ValoresDeCambio.enlarge, config.agrandamiento.modificadorMinimo, powerValor, tiempoInValor, tiempoOutValor, m_agrandamientoEventosHolder.comienza, m_agrandamientoEventosHolder.medio, m_agrandamientoEventosHolder.termina);
		}

		protected void OnParpadeoComienza()
		{
		}

		protected void OnParpadeoMedio()
		{
		}

		protected void OnParpadeoTermina()
		{
			nextModsDeParpadeo.Reset();
		}

		protected void OnGuiñoRComienza()
		{
		}

		protected void OnGuiñoRMedio()
		{
		}

		protected void OnGuiñoRTermina()
		{
			nextModsDeGuiñoR.Reset();
		}

		protected void OnGuiñoLComienza()
		{
		}

		protected void OnGuiñoLMedio()
		{
		}

		protected void OnGuiñoLTermina()
		{
			nextModsDeGuiñoL.Reset();
		}

		protected void OnAchiquitamientoComienza()
		{
		}

		protected void OnAchiquitamientoMedio()
		{
		}

		protected void OnAchiquitamientoTermina()
		{
			nextModsDeAchiquitamiento.Reset();
		}

		protected void OnAgrandamientoComienza()
		{
		}

		protected void OnAgrandamientoMedio()
		{
		}

		protected void OnAgrandamientoTermina()
		{
			nextModsDeAgrandamiento.Reset();
		}

		private void MoveTowards(ref float result, float target, float modificadorMinimoDeVelocidad, float power, float tiempoIn, float tiempoOut)
		{
			modificableGeneral.Modificar(ref power, ref tiempoIn, ref tiempoOut);
			float t = Mathf.InverseLerp(100f, 0f, result);
			t = Mathf.Lerp(modificadorMinimoDeVelocidad, 1f, t);
			t = t.OutPow(power);
			target = Mathf.Clamp(target, 0f, 100f);
			result = Mathf.MoveTowards(maxDelta: 100f / ((result > target) ? tiempoOut : ((!(result < target)) ? ((tiempoIn + tiempoOut) / 2f) : tiempoIn)) * Time.deltaTime * t, current: result, target: target);
		}

		private void BlinkExtraSegunEyesRound(ref ControlDeParpadeoValores valores, float blinkMod, float winkLMod, float winkRMod)
		{
			if (m_ValoresNoControladosDespuesDeAnimacion.eyesRound > 0f)
			{
				float num = Mathf.LerpUnclamped(0f, config.blinkExtraNecesarioSiEyeRoundMax, m_ValoresNoControladosDespuesDeAnimacion.eyesRound / 100f);
				valores.blink += num * blinkMod;
				valores.winkL += num * winkLMod;
				valores.winkR += num * winkRMod;
			}
		}

		private void BlinkExtraSegunTopInMin(ref ControlDeParpadeoValores valores, float blinkMod, float winkLMod, float winkRMod)
		{
			if (m_ValoresNoControladosDespuesDeAnimacion.topInMin > 0f)
			{
				float num = Mathf.LerpUnclamped(0f, config.blinkExtraNecesarioSiTopInMin, m_ValoresNoControladosDespuesDeAnimacion.topInMin / 100f);
				valores.blink += num * blinkMod;
				valores.winkL += num * winkLMod;
				valores.winkR += num * winkRMod;
			}
		}

		private void BlinkExtraSegunBottomOutMin(ref ControlDeParpadeoValores valores, float blinkMod, float winkLMod, float winkRMod)
		{
			if (m_ValoresNoControladosDespuesDeAnimacion.bottomOutMin > 0f)
			{
				float num = Mathf.LerpUnclamped(0f, config.blinkExtraNecesarioSiBottomOutMin, m_ValoresNoControladosDespuesDeAnimacion.bottomOutMin / 100f);
				valores.blink += num * blinkMod;
				valores.winkL += num * winkLMod;
				valores.winkR += num * winkRMod;
			}
		}

		private void BlinkExtraSegunEnlarge(ref ControlDeParpadeoValores valores, float blinkMod, float winkLMod, float winkRMod)
		{
			if (valores.enlarge > 0f)
			{
				float num = Mathf.LerpUnclamped(0f, config.blinkExtraNecesarioSiEnlargeMax, valores.enlarge / 100f);
				valores.blink += num * blinkMod;
				valores.winkL += num * winkLMod;
				valores.winkR += num * winkRMod;
			}
		}

		private float BlinkModSegunSquint(ref ControlDeParpadeoValores valores)
		{
			if (valores.squint > 0f)
			{
				return Mathf.LerpUnclamped(100f, config.maxBlinkSiSquintMax, valores.squint / 100f) / 100f;
			}
			return 1f;
		}

		private float BlinkModSegunCheekRaise(ref ControlDeParpadeoValores valores, out float winkR_AddingOnMaxBlink, out float winkL_AddingOnMaxBlink, out float winkRMod, out float winkLMod)
		{
			winkR_AddingOnMaxBlink = 0f;
			winkL_AddingOnMaxBlink = 0f;
			winkRMod = 1f;
			winkLMod = 1f;
			float cheekRaiseL = m_ValoresNoControladosDespuesDeAnimacion.cheekRaiseL;
			float cheekRaiseR = m_ValoresNoControladosDespuesDeAnimacion.cheekRaiseR;
			float num = Mathf.Min(cheekRaiseL, cheekRaiseR);
			if (num <= 0f)
			{
				return 1f;
			}
			cheekRaiseL -= num;
			cheekRaiseR -= num;
			if (Mathf.Approximately(cheekRaiseL, 0f))
			{
				cheekRaiseL = 0f;
			}
			if (Mathf.Approximately(cheekRaiseR, 0f))
			{
				cheekRaiseR = 0f;
			}
			float num2 = Mathf.LerpUnclamped(100f, config.maxBlinkSiCheekRaiseMax, num / 100f);
			winkRMod = num2 / 100f;
			winkLMod = num2 / 100f;
			if (cheekRaiseL > 0f)
			{
				float num3 = Mathf.LerpUnclamped(100f, config.maxBlinkSiCheekRaiseMax, cheekRaiseL / 100f);
				num2 = 100f - (100f - num3 + (100f - num2));
				winkR_AddingOnMaxBlink = 100f - num3;
				winkR_AddingOnMaxBlink = ((winkR_AddingOnMaxBlink < 0f) ? 0f : winkR_AddingOnMaxBlink);
				winkRMod = num2 / 100f;
			}
			if (cheekRaiseR > 0f)
			{
				float num4 = Mathf.LerpUnclamped(100f, config.maxBlinkSiCheekRaiseMax, cheekRaiseR / 100f);
				num2 = 100f - (100f - num4 + (100f - num2));
				winkL_AddingOnMaxBlink = 100f - num4;
				winkL_AddingOnMaxBlink = ((winkL_AddingOnMaxBlink < 0f) ? 0f : winkL_AddingOnMaxBlink);
				winkLMod = num2 / 100f;
			}
			return num2 / 100f;
		}

		private float BlinkModSegunEyeThin(ref ControlDeParpadeoValores valores)
		{
			if (m_ValoresNoControladosDespuesDeAnimacion.eyesThin > 0f)
			{
				return Mathf.LerpUnclamped(100f, config.maxBlinkSiEyeThinMax, m_ValoresNoControladosDespuesDeAnimacion.eyesThin / 100f) / 100f;
			}
			return 1f;
		}

		private float BlinkModSegunEyeTopFlat(ref ControlDeParpadeoValores valores)
		{
			if (m_ValoresNoControladosDespuesDeAnimacion.eyesTopFlat > 0f)
			{
				return Mathf.LerpUnclamped(100f, config.maxBlinkSiEyeTopFlatMax, m_ValoresNoControladosDespuesDeAnimacion.eyesTopFlat / 100f) / 100f;
			}
			return 1f;
		}

		private float BlinkModSegunEyeTopInMax(ref ControlDeParpadeoValores valores)
		{
			if (m_ValoresNoControladosDespuesDeAnimacion.topInMax > 0f)
			{
				return Mathf.LerpUnclamped(100f, config.maxBlinkSiTopInMax, m_ValoresNoControladosDespuesDeAnimacion.topInMax / 100f) / 100f;
			}
			return 1f;
		}

		private float BlinkModSegunBottomOutMax(ref ControlDeParpadeoValores valores)
		{
			if (m_ValoresNoControladosDespuesDeAnimacion.bottomOutMax > 0f)
			{
				return Mathf.LerpUnclamped(100f, config.maxBlinkSiBottomOutMax, m_ValoresNoControladosDespuesDeAnimacion.bottomOutMax / 100f) / 100f;
			}
			return 1f;
		}

		[Obsolete("", true)]
		private void RedireccionarBlink_LR_A_R_L(ref ControlDeParpadeoValores valores)
		{
			if (valores.blink > 0f)
			{
				valores.winkR += valores.blink;
				valores.winkL += valores.blink;
				valores.winkR = Mathf.Clamp(valores.winkR, 0f, 100f);
				valores.winkL = Mathf.Clamp(valores.winkL, 0f, 100f);
				valores.blink = 0f;
			}
		}

		private void SetValues(ref ControlDeParpadeoValores valores)
		{
			valores.blink = m_controllador.ObtenerValorActual(m_Index.blinkLR).valor;
			valores.winkL = m_controllador.ObtenerValorActual(m_Index.blinkL).valor;
			valores.winkR = m_controllador.ObtenerValorActual(m_Index.blinkR).valor;
			valores.enlarge = m_controllador.ObtenerValorActual(m_Index.enlarge).valor;
			valores.squint = m_controllador.ObtenerValorActual(m_Index.squint).valor;
		}

		private void SetValues(ref ValoresNoControlados valores)
		{
			valores.cheekRaiseL = m_controllador.ObtenerValorActual(m_IndexNoControladosAnimados.cheekRaiseL).valor;
			valores.cheekRaiseR = m_controllador.ObtenerValorActual(m_IndexNoControladosAnimados.cheekRaiseR).valor;
			valores.eyesRound = m_body.GetBlendShapeWeight(m_IndexNoControladosNoAnimados.eyesRound);
			valores.eyesThin = m_body.GetBlendShapeWeight(m_IndexNoControladosNoAnimados.eyesThin);
			valores.eyesTopFlat = m_body.GetBlendShapeWeight(m_IndexNoControladosNoAnimados.eyesTopFlat);
			valores.topInMin = m_body.GetBlendShapeWeight(m_IndexNoControladosNoAnimados.topInMin);
			valores.topInMax = m_body.GetBlendShapeWeight(m_IndexNoControladosNoAnimados.topInMax);
			valores.bottomOutMax = m_body.GetBlendShapeWeight(m_IndexNoControladosNoAnimados.bottomOutMax);
			valores.bottomOutMin = m_body.GetBlendShapeWeight(m_IndexNoControladosNoAnimados.bottomOutMin);
		}

		private void ForzarValores(ref ControlDeParpadeoValores valores, ControlDeParpadeoValores forzados)
		{
			valores.blink += forzados.blink;
			valores.winkL += forzados.winkL;
			valores.winkR += forzados.winkR;
			valores.enlarge += forzados.enlarge;
			valores.squint += forzados.squint;
		}

		private void ForzarValoresSmooth(ref ControlDeParpadeoValores last, ref ControlDeParpadeoValores targets, ControlDeParpadeoValores forzados, ModificablesDeValores mods = null)
		{
			if (mods != null)
			{
				forzados = mods.Modificar(forzados);
			}
			float powerValor = config.generales.parpadeo.power;
			float tiempoInValor = config.generales.parpadeo.tiempoIn;
			float tiempoOutValor = config.generales.parpadeo.tiempoOut;
			modificableDeParpadeo.Modificar(ref powerValor, ref tiempoInValor, ref tiempoOutValor);
			MoveTowards(ref last.blink, forzados.blink + targets.blink, config.generales.parpadeo.modificadorMinimo, powerValor, tiempoInValor, tiempoOutValor);
			float powerValor2 = config.generales.guiño.power;
			float tiempoInValor2 = config.generales.guiño.tiempoIn;
			float tiempoOutValor2 = config.generales.guiño.tiempoOut;
			modificableDeGuiñoL.Modificar(ref powerValor2, ref tiempoInValor2, ref tiempoOutValor2);
			MoveTowards(ref last.winkL, forzados.winkL + targets.winkL, config.generales.guiño.modificadorMinimo, powerValor2, tiempoInValor2, tiempoOutValor2);
			float powerValor3 = config.generales.guiño.power;
			float tiempoInValor3 = config.generales.guiño.tiempoIn;
			float tiempoOutValor3 = config.generales.guiño.tiempoOut;
			modificableDeGuiñoR.Modificar(ref powerValor3, ref tiempoInValor3, ref tiempoOutValor3);
			MoveTowards(ref last.winkR, forzados.winkR + targets.winkR, config.generales.guiño.modificadorMinimo, powerValor3, tiempoInValor3, tiempoOutValor3);
			float powerValor4 = config.generales.achiquitamiento.power;
			float tiempoInValor4 = config.generales.achiquitamiento.tiempoIn;
			float tiempoOutValor4 = config.generales.achiquitamiento.tiempoOut;
			modificableDeAchiquitamiento.Modificar(ref powerValor4, ref tiempoInValor4, ref tiempoOutValor4);
			MoveTowards(ref last.squint, forzados.squint + targets.squint, config.generales.achiquitamiento.modificadorMinimo, powerValor4, tiempoInValor4, tiempoOutValor4);
			float powerValor5 = config.generales.agrandamiento.power;
			float tiempoInValor5 = config.generales.agrandamiento.tiempoIn;
			float tiempoOutValor5 = config.generales.agrandamiento.tiempoOut;
			modificableDeAgrandamiento.Modificar(ref powerValor5, ref tiempoInValor5, ref tiempoOutValor5);
			MoveTowards(ref last.enlarge, forzados.enlarge + targets.enlarge, config.generales.agrandamiento.modificadorMinimo, powerValor5, tiempoInValor5, tiempoOutValor5);
			targets.blink = last.blink;
			targets.winkL = last.winkL;
			targets.winkR = last.winkR;
			targets.enlarge = last.enlarge;
			targets.squint = last.squint;
		}

		private void ForzarValoresSmooth(ref ControlDeParpadeoValores last, ControlDeParpadeoValores forzados, ModificablesDeValores mods = null)
		{
			if (mods != null)
			{
				forzados = mods.Modificar(forzados);
			}
			float powerValor = config.generales.parpadeo.power;
			float tiempoInValor = config.generales.parpadeo.tiempoIn;
			float tiempoOutValor = config.generales.parpadeo.tiempoOut;
			modificableDeParpadeo.Modificar(ref powerValor, ref tiempoInValor, ref tiempoOutValor);
			MoveTowards(ref last.blink, forzados.blink, config.generales.parpadeo.modificadorMinimo, powerValor, tiempoInValor, tiempoOutValor);
			float powerValor2 = config.generales.guiño.power;
			float tiempoInValor2 = config.generales.guiño.tiempoIn;
			float tiempoOutValor2 = config.generales.guiño.tiempoOut;
			modificableDeGuiñoL.Modificar(ref powerValor2, ref tiempoInValor2, ref tiempoOutValor2);
			MoveTowards(ref last.winkL, forzados.winkL, config.generales.guiño.modificadorMinimo, powerValor2, tiempoInValor2, tiempoOutValor2);
			float powerValor3 = config.generales.guiño.power;
			float tiempoInValor3 = config.generales.guiño.tiempoIn;
			float tiempoOutValor3 = config.generales.guiño.tiempoOut;
			modificableDeGuiñoR.Modificar(ref powerValor3, ref tiempoInValor3, ref tiempoOutValor3);
			MoveTowards(ref last.winkR, forzados.winkR, config.generales.guiño.modificadorMinimo, powerValor3, tiempoInValor3, tiempoOutValor3);
			float powerValor4 = config.generales.achiquitamiento.power;
			float tiempoInValor4 = config.generales.achiquitamiento.tiempoIn;
			float tiempoOutValor4 = config.generales.achiquitamiento.tiempoOut;
			modificableDeAchiquitamiento.Modificar(ref powerValor4, ref tiempoInValor4, ref tiempoOutValor4);
			MoveTowards(ref last.squint, forzados.squint, config.generales.achiquitamiento.modificadorMinimo, powerValor4, tiempoInValor4, tiempoOutValor4);
			float powerValor5 = config.generales.agrandamiento.power;
			float tiempoInValor5 = config.generales.agrandamiento.tiempoIn;
			float tiempoOutValor5 = config.generales.agrandamiento.tiempoOut;
			modificableDeAgrandamiento.Modificar(ref powerValor5, ref tiempoInValor5, ref tiempoOutValor5);
			MoveTowards(ref last.enlarge, forzados.enlarge, config.generales.agrandamiento.modificadorMinimo, powerValor5, tiempoInValor5, tiempoOutValor5);
		}
	}
}
