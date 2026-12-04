using System;
using System.Collections.Generic;
using System.Text;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos
{
	public sealed class ControladorDeLipSync : ControllerColaDePrioridadBase<ControladorDeLipSync.Stado, ControladorDeLipSync.Orden, ControladorDeLipSync.Colas, ControladorDeLipSync, int>, ICharacterHablador, IControladorDeLipSync, IControllerColaDePrioridad
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public TextoPronunciable texto;

			public Queue<TextoPronunciable.Palabra> porPronunciar;

			public List<TextoPronunciable.Palabra> pronunciadas;

			public string porPronunciarDebug;

			public string pronunciadoDebug;

			private TextoPronunciable.Palabra m_LastPalabra;

			private float m_esperandoTerminarTime;

			private static StringBuilder m_TEMP = new StringBuilder();

			public Orden(TextoPronunciable texto, int tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed: true)
			{
				if (texto == null)
				{
					throw new ArgumentNullException("texto", "texto null reference.");
				}
				if (texto.duracionTotal <= 0f)
				{
					throw new InvalidOperationException();
				}
				this.texto = texto;
			}

			protected override void OnDetenidaPorUsuario(ControladorDeLipSync dataUpdate)
			{
			}

			protected override bool OnTerminando(ControladorDeLipSync dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				return true;
			}

			protected override void OnTerminada(ControladorDeLipSync dataUpdate, bool abruptamente)
			{
				m_esperandoTerminarTime = 0f;
				dataUpdate.targets.SetAllToZero();
				dataUpdate.m_poolDeTextoPronunciable.ReturnItem(texto);
				texto = null;
				porPronunciar?.Clear();
				pronunciadas?.Clear();
			}

			protected override void OnStart(ControladorDeLipSync dataUpdate)
			{
				porPronunciar = new Queue<TextoPronunciable.Palabra>(texto.palabras.Count);
				pronunciadas = new List<TextoPronunciable.Palabra>(texto.palabras.Count);
				for (int i = 0; i < texto.palabras.Count; i++)
				{
					TextoPronunciable.Palabra item = texto.palabras[i];
					porPronunciar.Enqueue(item);
				}
				if (porPronunciar.Count == 0)
				{
					throw new InvalidOperationException();
				}
				if (!Application.isEditor && !Debug.isDebugBuild)
				{
					return;
				}
				try
				{
					foreach (TextoPronunciable.Palabra item2 in porPronunciar)
					{
						item2.ObtenerTexto(m_TEMP);
					}
					porPronunciarDebug = m_TEMP.ToString();
				}
				finally
				{
					m_TEMP.Clear();
				}
			}

			private void OnNuevaPalabraPronunciada()
			{
				TextoPronunciable.Palabra palabra;
				do
				{
					palabra = porPronunciar.Dequeue();
					pronunciadas.Add(palabra);
				}
				while (porPronunciar.Count > 0 && m_LastPalabra != palabra);
				if (!Application.isEditor && !Debug.isDebugBuild)
				{
					return;
				}
				try
				{
					foreach (TextoPronunciable.Palabra item in porPronunciar)
					{
						item.ObtenerTexto(m_TEMP);
					}
					porPronunciarDebug = m_TEMP.ToString();
				}
				finally
				{
					m_TEMP.Clear();
				}
				try
				{
					foreach (TextoPronunciable.Palabra pronunciada in pronunciadas)
					{
						pronunciada.ObtenerTexto(m_TEMP);
					}
					pronunciadoDebug = m_TEMP.ToString();
				}
				finally
				{
					m_TEMP.Clear();
				}
			}

			protected override bool UpdateOrden(ControladorDeLipSync dataUpdate, bool esPrimerUpdate)
			{
				if (Termino())
				{
					return false;
				}
				Config config = dataUpdate.config;
				float num = ObtenerCurrentTimeMod(config.duracionDePausaAlFinal);
				if (!texto.Dequeue(num, out var palabra, out var _, out var casilla, out var casillaRange, out var PronunciandoSegunda, out var segundaCasilla, out var segundoRange, out var primeraEsVocal, out var segundaEsVocal))
				{
					m_esperandoTerminarTime += base.estadoDeltaTime;
					if (m_esperandoTerminarTime >= config.duracionDePausaAlFinal)
					{
						return false;
					}
				}
				if (palabra != null && palabra != m_LastPalabra)
				{
					m_LastPalabra = palabra;
					OnNuevaPalabraPronunciada();
				}
				if (dataUpdate.debugLog)
				{
					Debug.Log("Pass:");
				}
				if (casilla.tipo != TipoDeCasillaPronunciable.extencion)
				{
					dataUpdate.targets.SetAllToZero();
				}
				else
				{
					dataUpdate.targets.MoveAllTowards(0f, Time.deltaTime * config.pronunciarOutVelocity * 0.3f);
				}
				if (primeraEsVocal)
				{
					PronunciarCasilla(dataUpdate, num, ref casilla, casillaRange, config.vocalMinMedioMod, config.vocalMaxMedioMod, config.vocalEntrandoOutPower, config.vocalSaliendoInPower);
				}
				else
				{
					PronunciarCasilla(dataUpdate, num, ref casilla, casillaRange, config.silabaMinMedioMod, config.silabaMaxMedioMod, config.silabaEntrandoOutPower, config.silabaSaliendoInPower);
				}
				if (PronunciandoSegunda)
				{
					if (segundaEsVocal)
					{
						PronunciarCasilla(dataUpdate, num, ref segundaCasilla, segundoRange, config.vocalMinMedioMod, config.vocalMaxMedioMod, config.vocalEntrandoOutPower, config.vocalSaliendoInPower);
					}
					else
					{
						PronunciarCasilla(dataUpdate, num, ref segundaCasilla, segundoRange, config.silabaMinMedioMod, config.silabaMaxMedioMod, config.silabaEntrandoOutPower, config.silabaSaliendoInPower);
					}
				}
				return true;
			}

			private void PronunciarCasilla(ControladorDeLipSync dataUpdate, float timeMod, ref CasillaPronunciable casilla, RangeValueV2 range, float minMedioMod, float maxMedioMod, float entrandoOutPower, float saliendoInPower)
			{
				switch (casilla.tipo)
				{
				case TipoDeCasillaPronunciable.None:
					if (dataUpdate.debugLog)
					{
						Debug.Log("Pronunciando |" + ((casilla.casilla.tipo == TipoDeCasilla.simple) ? casilla.casilla.primer.@char.ToString() : (casilla.casilla.primer.@char.ToString() + casilla.casilla.segundo.@char)) + "| con Stop");
					}
					break;
				case TipoDeCasillaPronunciable.Phoneme:
				{
					float num = texto.TimepotranscurridoModABuscandoTime(timeMod);
					if (num > range.max || num < range.min)
					{
						throw new InvalidOperationException("se esta generando mal el range");
					}
					float num2 = range.InverseLerpAlMedio(num, minMedioMod, maxMedioMod, entrandoOutPower, saliendoInPower);
					switch (casilla.phenome)
					{
					case Phoneme.A1:
						dataUpdate.targets.A1 = num2;
						break;
					case Phoneme.A2:
						dataUpdate.targets.A2 = num2;
						break;
					case Phoneme.A3:
						dataUpdate.targets.A3 = num2;
						break;
					case Phoneme.B1:
						dataUpdate.targets.B1 = num2;
						break;
					case Phoneme.B2:
						dataUpdate.targets.B2 = num2;
						break;
					case Phoneme.B3:
						dataUpdate.targets.B3 = num2;
						break;
					case Phoneme.C1:
						dataUpdate.targets.C1 = num2;
						break;
					case Phoneme.C2:
						dataUpdate.targets.C2 = num2;
						break;
					case Phoneme.D1:
						dataUpdate.targets.D1 = num2;
						break;
					case Phoneme.D2:
						dataUpdate.targets.D2 = num2;
						break;
					default:
						throw new ArgumentOutOfRangeException(casilla.phenome.ToString());
					case Phoneme.None:
						break;
					}
					if (dataUpdate.debugLog)
					{
						Debug.Log("Pronunciando |" + ((casilla.casilla.tipo == TipoDeCasilla.simple) ? casilla.casilla.primer.@char.ToString() : (casilla.casilla.primer.@char.ToString() + casilla.casilla.segundo.@char)) + "| con Phoneme: " + casilla.phenome);
					}
					break;
				}
				case TipoDeCasillaPronunciable.extencion:
					if (dataUpdate.debugLog)
					{
						Debug.Log("Pronunciando |" + ((casilla.casilla.tipo == TipoDeCasilla.simple) ? casilla.casilla.primer.@char.ToString() : (casilla.casilla.primer.@char.ToString() + casilla.casilla.segundo.@char)) + "| Extendiendo ");
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(casilla.tipo.ToString());
				}
			}
		}

		public sealed class Colas : ColasBase
		{
		}

		public sealed class Stado : StadoBase
		{
		}

		[Serializable]
		public class Config
		{
			public float duracionDePausaAlFinal = 3f;

			public float duracionPorLetra = 0.1f;

			public float pronunciarInVelocity = 15f;

			public float pronunciarOutVelocity = 15f;

			[Header("silabas")]
			public float silabaMinMedioMod;

			public float silabaMaxMedioMod = 0.5f;

			public float silabaEntrandoOutPower = 3f;

			public float silabaSaliendoInPower = 1f;

			[Header("vacales")]
			public float vocalMinMedioMod = 0.5f;

			public float vocalMaxMedioMod = 1f;

			public float vocalEntrandoOutPower = 1f;

			public float vocalSaliendoInPower = 3f;
		}

		[Serializable]
		public class Valores
		{
			public float A1 = 1f;

			public float A2 = 1f;

			public float A3 = 1f;

			public float B1 = 1f;

			public float B2 = 1f;

			public float B3 = 1f;

			public float C1 = 1f;

			public float C2 = 1f;

			public float D1 = 1f;

			public float D2 = 1f;

			public void SetAllToZero()
			{
				A1 = (A2 = (A3 = (B1 = (B2 = (B3 = (C1 = (C2 = (D1 = (D2 = 0f)))))))));
			}

			public void MoveAllTowards(float target, float delta)
			{
				A1 = Mathf.MoveTowards(A1, target, delta);
				A2 = Mathf.MoveTowards(A2, target, delta);
				A3 = Mathf.MoveTowards(A3, target, delta);
				B1 = Mathf.MoveTowards(B1, target, delta);
				B2 = Mathf.MoveTowards(B2, target, delta);
				B3 = Mathf.MoveTowards(B3, target, delta);
				C1 = Mathf.MoveTowards(C1, target, delta);
				C2 = Mathf.MoveTowards(C2, target, delta);
				D1 = Mathf.MoveTowards(D1, target, delta);
				D2 = Mathf.MoveTowards(D2, target, delta);
			}

			public void SetAllToOne()
			{
				A1 = (A2 = (A3 = (B1 = (B2 = (B3 = (C1 = (C2 = (D1 = (D2 = 1f)))))))));
			}

			public float Suma()
			{
				return A1 + A2 + A3 + B1 + B2 + B3 + C1 + C2 + D1 + D2;
			}
		}

		private ICharacterPuedeHablar[] m_puedeHablarDelegados;

		public bool estaHablando;

		private SimplePoolDeClearables<TextoPronunciable> m_poolDeTextoPronunciable = new SimplePoolDeClearables<TextoPronunciable>();

		public bool aplicarWeightsADelegados = true;

		public bool debugLog;

		public Valores targets = new Valores();

		public Valores currents = new Valores();

		public Config config = new Config();

		public PhonemeDelegados delegados = new PhonemeDelegados();

		private Animator m_Animator;

		private SmoothFloats m_bufferDeWs = new SmoothFloats(25);

		[Header("Editor Debug")]
		[SerializeField]
		private string m_debugPronunciar = string.Empty;

		[Obsolete("", true)]
		public ICharacterPuedeHablar puedeHablarModificador => null;

		public bool puedeBalcusear
		{
			get
			{
				bool duracionEsIndefinida;
				if (!estaHablando)
				{
					return m_puedeHablarDelegados.PuedeIntentarHablar(out duracionEsIndefinida);
				}
				return false;
			}
		}

		public bool puedeHablarConClaridad
		{
			get
			{
				bool duracionEsIndefinida;
				if (!estaHablando)
				{
					return m_puedeHablarDelegados.PuedeHablarConClaridad(out duracionEsIndefinida);
				}
				return false;
			}
		}

		bool ICharacterHablador.estaHablando => estaHablando;

		protected override int cantidadDeEstados => 1;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.update1;

		public bool Hablar(string texto)
		{
			if (!puedeBalcusear && !puedeHablarConClaridad)
			{
				return false;
			}
			return Pronunciar(texto);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_puedeHablarDelegados = this.GetComponentsEnRoot<ICharacterPuedeHablar>();
			m_Animator = GetComponentInParent<Character>().headAnimator;
			if (m_Animator == null)
			{
				throw new ArgumentNullException("m_Animator", "m_Animator null reference.");
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_bufferDeWs.Clear();
			estaHablando = false;
		}

		protected override void ControllerUpdated()
		{
			currents.A1 = MoveTowards(delegados.A1.weight, targets.A1);
			currents.A2 = MoveTowards(delegados.A2.weight, targets.A2);
			currents.A3 = MoveTowards(delegados.A3.weight, targets.A3);
			currents.B1 = MoveTowards(delegados.B1.weight, targets.B1);
			currents.B2 = MoveTowards(delegados.B2.weight, targets.B2);
			currents.B3 = MoveTowards(delegados.B3.weight, targets.B3);
			currents.C1 = MoveTowards(delegados.C1.weight, targets.C1);
			currents.C2 = MoveTowards(delegados.C2.weight, targets.C2);
			currents.D1 = MoveTowards(delegados.D1.weight, targets.D1);
			currents.D2 = MoveTowards(delegados.D2.weight, targets.D2);
			float num = 0f;
			if (aplicarWeightsADelegados)
			{
				delegados.A1.weight = currents.A1;
				delegados.A2.weight = currents.A2;
				delegados.A3.weight = currents.A3;
				delegados.B1.weight = currents.B1;
				delegados.B2.weight = currents.B2;
				delegados.B3.weight = currents.B3;
				delegados.C1.weight = currents.C1;
				delegados.C2.weight = currents.C2;
				delegados.D1.weight = currents.D1;
				delegados.D2.weight = currents.D2;
				m_bufferDeWs.Add((currents.Suma() > 0f) ? 1 : 0);
			}
			else
			{
				num = delegados.A1.weight + delegados.A2.weight + delegados.A3.weight + delegados.B1.weight + delegados.B2.weight + delegados.B3.weight + delegados.C1.weight + delegados.C2.weight + delegados.D1.weight + delegados.D2.weight;
				m_bufferDeWs.Add((currents.Suma() > 0f) ? 1 : 0);
			}
			m_Animator.SetFloat(AnimatorParamsDicc.bocaDiscursoHash, Mathf.Clamp01(m_bufferDeWs.suavizado));
			estaHablando = base.currentStado.AlgunaEjecutandose() || num > 0f;
		}

		private float MoveTowards(float current, float target)
		{
			if (current > target)
			{
				return Mathf.MoveTowards(current, target, Time.deltaTime * config.pronunciarOutVelocity);
			}
			if (current < target)
			{
				return Mathf.MoveTowards(current, target, Time.deltaTime * config.pronunciarInVelocity);
			}
			return target;
		}

		public bool PronunciarForzar(string texto)
		{
			Orden orden;
			return Pronunciar(texto, forzar: true, out orden);
		}

		public bool Pronunciar(string texto)
		{
			Orden orden;
			return Pronunciar(texto, forzar: false, out orden);
		}

		public Orden PronunciarTexto(string texto)
		{
			if (Pronunciar(texto, forzar: false, out var orden))
			{
				return orden;
			}
			return null;
		}

		public IOrdenDeController PronunciarTexto2(string texto)
		{
			return PronunciarTexto(texto);
		}

		private bool Pronunciar(string texto, bool forzar, out Orden orden)
		{
			orden = null;
			if (string.IsNullOrWhiteSpace(texto))
			{
				return false;
			}
			bool puedePonerEnCola = false;
			int tipoId = 0;
			int prioridad = 0;
			ControllerPrioridadConfig priConfig = (forzar ? ControllerPrioridadConfig.interrumpir : ControllerPrioridadConfig.baja);
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, tipoId, prioridad, priConfig, out var entraraACola, ref puedePonerEnCola))
			{
				return false;
			}
			if (!puedePonerEnCola && entraraACola)
			{
				return false;
			}
			TextoPronunciable textoPronunciable = DecoDeTexto.Decodificar(texto, m_poolDeTextoPronunciable);
			if (textoPronunciable == null || textoPronunciable.duracionTotal <= 0f)
			{
				return false;
			}
			orden = new Orden(textoPronunciable, tipoId, prioridad, textoPronunciable.duracionTotal * config.duracionPorLetra + config.duracionDePausaAlFinal, priConfig);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, orden, interrumpirOrdenAbrutamente: true);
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

		protected override ControladorDeLipSync ObtenerUpdateData()
		{
			return this;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			if (string.IsNullOrWhiteSpace(m_debugPronunciar))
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
			Pronunciar(m_debugPronunciar);
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			if (string.IsNullOrWhiteSpace(m_debugPronunciar))
			{
				return base.Boton3();
			}
			return new CustomMonobehaviourBotonConfig
			{
				text = "Test Decodificacion",
				playTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			TextoPronunciable textoPronunciable = DecoDeTexto.Decodificar(m_debugPronunciar, null);
			Debug.Log(textoPronunciable.ObtenerTexto());
			Debug.Log(textoPronunciable.ObtenerPronunciacion(isDebug: true));
			HandleTextFile.WriteTextFile(GameFolders.GameDebugPrintPath("TextLipSyncDeco"), JsonUtility.ToJson(textoPronunciable, prettyPrint: true));
		}
	}
}
