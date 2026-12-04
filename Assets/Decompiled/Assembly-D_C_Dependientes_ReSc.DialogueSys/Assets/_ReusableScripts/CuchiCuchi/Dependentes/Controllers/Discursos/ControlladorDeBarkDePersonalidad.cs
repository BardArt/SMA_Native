using System;
using System.Collections.Generic;
using System.Text;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Textos;
using PixelCrushers.DialogueSystem;
using TMPro;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Discursos
{
	public sealed class ControlladorDeBarkDePersonalidad : ControllerColaDePrioridadBase<ControlladorDeBarkDePersonalidad.Estado, ControlladorDeBarkDePersonalidad.Orden, ControlladorDeBarkDePersonalidad.Cola, ControlladorDeBarkDePersonalidad, int>, IControlladorDeBark
	{
		private struct DelayedBarkData
		{
			public bool vocalizar;

			public string dialogoVocalizable;

			public string dialogoLocalizado;

			public int prioridad;

			public ControllerPrioridadConfig priConfig;

			public float duracionModPorLetra;

			public float duracionMod;
		}

		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			[NonSerialized]
			public ControladorDeLipSync.Orden slave;

			public bool vocalizar;

			public string dialogoVocalizable;

			public string dialogoLocalizado;

			public DialogoInfo dialogo;

			private bool m_puedeMutar;

			private RestriccionDeEdad? m_restriccion;

			private int m_lastPronunciadaCount;

			private static StringBuilder m_TEMP = new StringBuilder();

			private static StringBuilder m_TEMP2 = new StringBuilder();

			private Dictionary<TextoPronunciable.Palabra, string> m_textoDePalabra;

			[Obsolete("debe resivir string", true)]
			public Orden(DialogoInfo dialogo, int tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, bool puedeMutar, RestriccionDeEdad? restrccion)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				if (dialogo == null)
				{
					throw new ArgumentNullException("dialogo", "dialogo null reference.");
				}
				this.dialogo = dialogo;
				m_puedeMutar = puedeMutar;
				m_restriccion = restrccion;
			}

			public Orden(string dialogoVocalizable, string dialogoLocalizado, bool vocalizar, int tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				if (string.IsNullOrEmpty(dialogoVocalizable))
				{
					throw new ArgumentNullException("dialogo", "dialogo null reference.");
				}
				this.dialogoVocalizable = dialogoVocalizable;
				this.dialogoLocalizado = dialogoLocalizado;
				this.vocalizar = vocalizar;
			}

			private TextMeshProUGUI GetUIText(ControlladorDeBarkDePersonalidad dataUpdate)
			{
				if (!string.IsNullOrWhiteSpace(dialogoLocalizado))
				{
					return dataUpdate.m_barkUI.barkTextSegundario;
				}
				return dataUpdate.m_barkUI.barkText;
			}

			protected override void OnDetenidaPorUsuario(ControlladorDeBarkDePersonalidad dataUpdate)
			{
			}

			protected override bool OnTerminando(ControlladorDeBarkDePersonalidad dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				return true;
			}

			protected override void OnTerminada(ControlladorDeBarkDePersonalidad dataUpdate, bool abruptamente)
			{
				m_lastPronunciadaCount = 0;
				slave?.Detener();
				slave = null;
				dataUpdate.m_barkUI.Hide();
				m_textoDePalabra?.Clear();
			}

			protected override void OnStart(ControlladorDeBarkDePersonalidad dataUpdate)
			{
			}

			protected override bool UpdateOrden(ControlladorDeBarkDePersonalidad dataUpdate, bool esPrimerUpdate)
			{
				if (Termino() || dataUpdate.m_barkUI?.barkText == null)
				{
					return false;
				}
				if (!esPrimerUpdate && vocalizar && (slave == null || slave.Termino()))
				{
					return false;
				}
				if (dataUpdate.m_conversacionEnCurso || dataUpdate.m_barkUI == null)
				{
					return false;
				}
				if (!dataUpdate.PuedeHablar(out var duracionEsIndefinida))
				{
					if (duracionEsIndefinida)
					{
						return false;
					}
					ReducirPrioridad();
					EsperarFrame();
					return true;
				}
				if (!dataUpdate.m_barkUI.IsPlaying)
				{
					if (!string.IsNullOrWhiteSpace(dialogoLocalizado))
					{
						if (!dataUpdate.m_barkUI.BarkPermanente(dialogoLocalizado, dialogoVocalizable))
						{
							return false;
						}
					}
					else if (!dataUpdate.m_barkUI.BarkPermanente(dialogoVocalizable, string.Empty))
					{
						return false;
					}
				}
				if (esPrimerUpdate)
				{
					dataUpdate.m_barkUI.barkTextSegundario.color = dataUpdate.m_defaultColor;
					dataUpdate.m_barkUI.barkText.color = dataUpdate.m_defaultColor;
					TextMeshProUGUI uIText = GetUIText(dataUpdate);
					if (vocalizar)
					{
						uIText.text = string.Empty;
						Color color = uIText.color;
						color.a = dataUpdate.m_initialAlpha;
						uIText.color = color;
					}
					else
					{
						Color color2 = uIText.color;
						color2.a = 1f;
						uIText.color = color2;
					}
					if (vocalizar)
					{
						m_textoDePalabra = new Dictionary<TextoPronunciable.Palabra, string>();
						if (dataUpdate.m_LipSync == null)
						{
							return false;
						}
						slave = dataUpdate.m_LipSync.PronunciarTexto(dialogoVocalizable);
						if (slave == null)
						{
							return false;
						}
						float num = slave.duracion;
						if (num <= 0f)
						{
							return false;
						}
						if (num > base.duracion)
						{
							ChangeDuracion(num);
						}
					}
					return true;
				}
				ReducirPrioridad();
				UpdateText(dataUpdate);
				return true;
			}

			private void ReducirPrioridad()
			{
				if (base.permanente && base.currentTime > 3f)
				{
					DisminuirPrioridadAcumulativaDelta(0.999f);
				}
				else if (base.currentTimeMod > 0.2f)
				{
					DisminuirPrioridadAcumulativaDelta(0.999f);
				}
			}

			private void UpdateText(ControlladorDeBarkDePersonalidad dataUpdate)
			{
				if (!vocalizar)
				{
					return;
				}
				TextMeshProUGUI uIText = GetUIText(dataUpdate);
				if (m_lastPronunciadaCount == slave.pronunciadas.Count)
				{
					return;
				}
				m_lastPronunciadaCount = slave.pronunciadas.Count;
				try
				{
					if (slave.pronunciadas.Count > 0)
					{
						m_TEMP.Append("<color=");
						m_TEMP.Append(dataUpdate.m_colorDeLetrasPronunciadas);
						m_TEMP.Append(">");
					}
					for (int i = 0; i < slave.pronunciadas.Count; i++)
					{
						TextoPronunciable.Palabra palabra = slave.pronunciadas[i];
						if (!m_textoDePalabra.TryGetValue(palabra, out var value))
						{
							try
							{
								palabra.ObtenerTextoAlterado(m_TEMP2, dataUpdate.m_Gestuable.estadoDeBocaPorUser);
								value = m_TEMP2.ToString();
								m_textoDePalabra.Add(palabra, value);
							}
							finally
							{
								m_TEMP2.Clear();
							}
						}
						m_TEMP.Append(value);
					}
					if (slave.pronunciadas.Count > 0)
					{
						m_TEMP.Append("</color><alpha=#03>");
					}
					foreach (TextoPronunciable.Palabra item in slave.porPronunciar)
					{
						item.ObtenerTexto(m_TEMP);
					}
					uIText.text = m_TEMP.ToString();
				}
				finally
				{
					m_TEMP.Clear();
				}
			}
		}

		public sealed class Estado : StadoBase
		{
		}

		public sealed class Cola : ColasBase
		{
		}

		[NonSerialized]
		private string m_colorDeLetrasPronunciadas = "#BFBFBFff";

		[NonSerialized]
		private Color m_defaultColor = new Color(0.749f, 0.749f, 0.749f, 1f);

		[SerializeField]
		private float m_initialAlpha;

		[SerializeField]
		[ReadOnlyUI]
		private int m_minPrioridad = int.MinValue;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_conversacionEnCurso;

		private UnityUIBarkUITValle m_barkUI;

		[Obsolete("", true)]
		private ControladorDeLipSync m_ControladorDeLipSync;

		private ControladorDeLipSync m_LipSync;

		private ICharacterGestuable m_Gestuable;

		private ICharacterPuedeHablar[] m_puedeHablarDelegados;

		[Header("Editor Debug")]
		[SerializeField]
		private string m_debugBark = string.Empty;

		protected override int cantidadDeEstados => 1;

		protected sealed override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.update1;

		private bool PuedeHablar(out bool duracionEsIndefinida)
		{
			return m_puedeHablarDelegados.PuedeIntentarHablar(out duracionEsIndefinida);
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (!Singleton<MainDialogueSystemEvents>.IsInScene)
			{
				Debug.LogWarning("No hay MainDialogueSystemEvents en scena");
				return;
			}
			m_Gestuable = this.GetComponentEnRoot<ICharacterGestuable>();
			if (m_Gestuable == null)
			{
				throw new ArgumentNullException("m_Gestuable", "m_Gestuable null reference.");
			}
			m_barkUI = this.GetComponentEnCharacter<UnityUIBarkUITValle>();
			m_LipSync = this.GetComponentEnCharacter<ControladorDeLipSync>();
			DialogueSystemEvents dialogueSystemEvents = Singleton<MainDialogueSystemEvents>.instance.dialogueSystemEvents;
			dialogueSystemEvents.conversationEvents.onConversationStart.AddListener(onConversationStart);
			dialogueSystemEvents.conversationEvents.onConversationEnd.AddListener(onConversationEnds);
			m_initialAlpha = m_barkUI.barkText.color.a;
			UpdatePuedeHablarDelegados();
		}

		public void UpdatePuedeHablarDelegados()
		{
			m_puedeHablarDelegados = this.GetComponentsEnRoot<ICharacterPuedeHablar>();
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_conversacionEnCurso = false;
			if (Singleton<MainDialogueSystemEvents>.IsInScene)
			{
				DialogueSystemEvents dialogueSystemEvents = Singleton<MainDialogueSystemEvents>.instance.dialogueSystemEvents;
				dialogueSystemEvents.conversationEvents.onConversationStart.RemoveListener(onConversationStart);
				dialogueSystemEvents.conversationEvents.onConversationEnd.RemoveListener(onConversationEnds);
			}
		}

		private void onConversationStart(Transform actor)
		{
			m_conversacionEnCurso = true;
		}

		private void onConversationEnds(Transform actor)
		{
			m_conversacionEnCurso = false;
		}

		public bool PuedeMostrarBark(int prioridad, ControllerPrioridadConfig priConfig, ref bool puedePonerEnCola)
		{
			if (prioridad < m_minPrioridad)
			{
				return false;
			}
			if (m_conversacionEnCurso || !PuedeHablar(out var _) || m_barkUI == null || !m_barkUI.ShouldShowText())
			{
				return false;
			}
			if (!VerificarSiPuedeEjecutarse(out var _, out var _, 0, prioridad, priConfig, out var _, ref puedePonerEnCola))
			{
				return false;
			}
			return true;
		}

		public bool PuedeMostrarBark(int prioridad, ControllerPrioridadConfig priConfig, out Orden ordenOcupandoSlot, out bool librePorquePrioridadEsMayor, out bool entraraACola, ref bool puedePonerEnCola)
		{
			ordenOcupandoSlot = null;
			librePorquePrioridadEsMayor = false;
			entraraACola = false;
			if (prioridad < m_minPrioridad)
			{
				return false;
			}
			if (m_conversacionEnCurso || !PuedeHablar(out var _))
			{
				return false;
			}
			if (!VerificarSiPuedeEjecutarse(out ordenOcupandoSlot, out librePorquePrioridadEsMayor, 0, prioridad, priConfig, out entraraACola, ref puedePonerEnCola))
			{
				return false;
			}
			return true;
		}

		public bool MuteClearing(float duracion)
		{
			bool flag = ClearBark();
			if (m_puedeActualizarse)
			{
				m_puedeActualizarse = false;
				flag = GlobalUpdater.instancia.Invokar(delegate(ControlladorDeBarkDePersonalidad c)
				{
					c.m_puedeActualizarse = true;
				}, duracion, this) || flag;
			}
			return flag;
		}

		public void FlagMinPrioridad(int MinPrioridad, float duracion)
		{
			m_minPrioridad = MinPrioridad;
			Action<ControlladorDeBarkDePersonalidad> action = delegate(ControlladorDeBarkDePersonalidad c)
			{
				c.m_minPrioridad = int.MinValue;
			};
			GlobalUpdater.instancia.InvokarDeInmediato(action);
			GlobalUpdater.instancia.Invokar(action, duracion, this);
		}

		public bool DelayedBark<TData>(float delay, TData extradata, Action<TData, bool> callBack, string dialogoVocalizable, int prioridad, ControllerPrioridadConfig priConfig, bool vocalizar, string dialogoLocalizado, float duracionModPorLetra = 1f, float duracionMod = 1f)
		{
			if (delay <= 0f)
			{
				bool arg = Bark(dialogoVocalizable, vocalizar, dialogoLocalizado, prioridad, priConfig, duracionModPorLetra, duracionMod);
				callBack?.Invoke(extradata, arg);
				return true;
			}
			DelayedBarkData data = default(DelayedBarkData);
			data.vocalizar = vocalizar;
			data.dialogoVocalizable = dialogoVocalizable;
			data.dialogoLocalizado = dialogoLocalizado;
			data.prioridad = prioridad;
			data.priConfig = priConfig;
			data.duracionModPorLetra = duracionModPorLetra;
			data.duracionMod = duracionMod;
			return GlobalUpdater.instancia.Invokar(delegate
			{
				bool arg2 = Bark(data.dialogoVocalizable, data.vocalizar, data.dialogoLocalizado, data.prioridad, data.priConfig, data.duracionModPorLetra, data.duracionMod);
				callBack?.Invoke(extradata, arg2);
			}, delay);
		}

		public bool ClearBark()
		{
			bool flag = base.currentStado.AlgunaEjecutandose();
			flag = base.currentCola.RemoverTodas() || flag;
			ForzarDetenerOrdenes();
			return flag;
		}

		public bool Bark(string dialogoVocalizable, bool vocalizar, string dialogoLocalizado, int prioridad, ControllerPrioridadConfig priConfig, float duracionModPorLetra = 1f, float duracionMod = 1f)
		{
			if (dialogoVocalizable == null || dialogoVocalizable.Length == 0)
			{
				throw new ArgumentNullException("dialogo", "dialogo null reference.");
			}
			bool puedePonerEnCola = true;
			if (!PuedeMostrarBark(prioridad, priConfig, out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, out var entraraACola, ref puedePonerEnCola))
			{
				return false;
			}
			float num = 5f * duracionMod + (float)dialogoVocalizable.Length * 0.2f * duracionModPorLetra;
			if (PuedeAcumularse(ordenOcupandoSlot, priConfig, 0) && ordenOcupandoSlot.dialogoVocalizable == dialogoVocalizable && ordenOcupandoSlot.dialogoLocalizado == dialogoLocalizado)
			{
				if (!vocalizar)
				{
					ResusarOrden(ordenOcupandoSlot, num, prioridad);
				}
				return true;
			}
			if (entraraACola && !puedePonerEnCola)
			{
				return false;
			}
			Orden o = new Orden(dialogoVocalizable, dialogoLocalizado, vocalizar, 0, prioridad, num, priConfig);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, o, interrumpirOrdenAbrutamente: true);
			return true;
		}

		public override int ParseIndexToTipoId(int index)
		{
			return index;
		}

		public override int ParseTipoIdToindex(int tipoId)
		{
			return tipoId;
		}

		protected override ControlladorDeBarkDePersonalidad ObtenerUpdateData()
		{
			return this;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			if (string.IsNullOrWhiteSpace(m_debugBark))
			{
				return base.Boton2();
			}
			return new CustomMonobehaviourBotonConfig
			{
				text = "Pronunciar Debug",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Bark(m_debugBark, vocalizar: true, null, 0, ControllerPrioridadConfig.prioridad);
		}
	}
}
