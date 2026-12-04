using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public class FearPorDesHielo : CalculoDeEstimuloEnFrame<FearPorDesHielo.Configuracion>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable
	{
		[Serializable]
		public class Configuracion
		{
			public float aumentoPorSegundoVisualDada = 3f;

			public float aumentoPorSegundoVisualRecibida = 10f;

			public float aumentoPorSegundoTactil = 40f;

			public float aumentoPorSegundoCoital = 80f;

			public float aumentoPorSegundoPeticion = 20f;

			public float aumentoPorSegundoForzamiento = 60f;

			public float aumentoPorVisualUnaVez = 15f;

			public float aumentoPorTactilUnaVez = 50f;

			public float aumentoPorCoitalUnaVez = 90f;

			public float aumentoPorPeticionUnaVez = 30f;

			public float aumentoPorForzamientoUnaVez = 70f;
		}

		[Serializable]
		public class DebugCorrupted
		{
			public TipoDeEstimulo tipoDeEstimulo;

			public DireccionDeEstimulo direccion;

			public ParteDelCuerpoHumano parteEstimulada;

			public ParteQuePuedeEstimular parteEstimulante;
		}

		protected Dictionary<ICalculadorDeEstimulo, ICalculoDeInteracionEstimulanteConEstado> m_resultadosSegunCalculadores = new Dictionary<ICalculadorDeEstimulo, ICalculoDeInteracionEstimulanteConEstado>();

		[SerializeReference]
		protected List<ICalculoDeInteracionEstimulanteConEstado> m_calculosEnFrameMasFuerteADebil = new List<ICalculoDeInteracionEstimulanteConEstado>();

		private DesHieloPorCambioDeEmociones m_DesHieloPorCambioDeEmociones;

		protected DesHielo m_deshielo;

		protected Fear m_Fear;

		protected ConsentNecesario m_ConsentNecesario;

		protected ConsentCorrupted m_ConsentCorrupted;

		protected ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio;

		private static readonly Dictionary<(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string), List<ConsensualTree.Data>> m_overridesInvertedMemFiltered = new Dictionary<(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string), List<ConsensualTree.Data>>();

		[Header("DEBUG")]
		[SerializeField]
		private DebugCorrupted m_debugCorruptedData = new DebugCorrupted();

		[Obsolete("ahora todos los resultado y estados de resultados deben ser registrados", true)]
		public override bool puedeSerUsadoPorAI
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		[Obsolete("", true)]
		public bool estimuloExisteEnFrame
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		[Obsolete("", true)]
		public ICalculoDeEstimulo calculoMasFuerteBase
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.None;

		public int cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil => m_calculosEnFrameMasFuerteADebil.Count;

		public int cantidadDeCalculosEnFrame => m_calculosEnFrameMasFuerteADebil.Count;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_deshielo = this.GetComponentEnRoot<DesHielo>();
			if (m_deshielo == null)
			{
				throw new ArgumentNullException("m_deshielo", "m_deshielo null reference.");
			}
			m_DesHieloPorCambioDeEmociones = m_deshielo.GetComponentInChildren<DesHieloPorCambioDeEmociones>();
			if (m_DesHieloPorCambioDeEmociones == null)
			{
				throw new ArgumentNullException("m_DesHieloPorCambioDeEmociones", "m_DesHieloPorCambioDeEmociones null reference.");
			}
			m_Fear = GetComponentInParent<Fear>();
			if (m_Fear == null)
			{
				throw new ArgumentNullException("m_Fear", "m_Fear null reference.");
			}
			m_ConsentNecesario = this.GetComponentEnRoot<ConsentNecesario>();
			if (m_ConsentNecesario == null)
			{
				throw new ArgumentNullException("m_ConsentNecesario", "m_ConsentNecesario null reference.");
			}
			m_ConsentCorrupted = this.GetComponentEnRoot<ConsentCorrupted>();
			if (m_ConsentCorrupted == null)
			{
				throw new ArgumentNullException("m_ConsentCorrupted", "m_ConsentCorrupted null reference.");
			}
			m_modificablesDeInteraccio = base.emo.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
		}

		public ICalculoDeEstimulo GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(int index)
		{
			return m_calculosEnFrameMasFuerteADebil[index];
		}

		public ICalculoDeEstimulo GetCalculoEnFrameBase(int index)
		{
			return m_calculosEnFrameMasFuerteADebil[index];
		}

		protected override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is Fear;
		}

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		protected override void Updating(float deltaTime)
		{
		}

		protected override void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, ref float cambiarValorDeEmocionDespuesDeTiempoMod, float deltaTime)
		{
			for (int i = 0; i < m_calculosEnFrameMasFuerteADebil.Count; i++)
			{
				(m_calculosEnFrameMasFuerteADebil[i] as IClearable)?.Clear();
			}
			m_calculosEnFrameMasFuerteADebil.Clear();
			float generadoNoLimitadoNested = 0f;
			float generadoLimitadoNested = 0f;
			ProcesarCalculosDeDeshielo(ref generadoNoLimitadoNested, ref generadoLimitadoNested);
			if (m_deshielo.value.total >= 100f)
			{
				generadoLimitadoNested = 0f;
			}
			generadoNoLimitado = generadoNoLimitadoNested;
			generadoLimitado = generadoLimitadoNested;
			m_calculosEnFrameMasFuerteADebil.SortMasFuerteAlMasDebil();
		}

		protected virtual void ProcesarCalculosDeDeshielo(ref float generadoNoLimitadoNested, ref float generadoLimitadoNested)
		{
			CalculateFear(this, m_DesHieloPorCambioDeEmociones, m_Fear, m_modificablesDeInteraccio, m_resultadosSegunCalculadores, m_calculosEnFrameMasFuerteADebil, m_deshielo, m_ConsentNecesario, m_ConsentCorrupted, config, ref generadoNoLimitadoNested, ref generadoLimitadoNested);
		}

		protected static void CalculateFear(ICalculadorDeEstimuloConCalculos calculador, ICalculadorDeEstimuloConCalculosDeHielo m_DesHieloPorCambioDeEmociones, Fear m_Fear, ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio, Dictionary<ICalculadorDeEstimulo, ICalculoDeInteracionEstimulanteConEstado> m_resultadosSegunCalculadores, List<ICalculoDeInteracionEstimulanteConEstado> m_calculosEnFrameMasFuerteADebil, DesHielo m_deshielo, ConsentNecesario m_ConsentNecesario, ConsentCorrupted m_ConsentCorrupted, Configuracion config, ref float generadoNoLimitadoNested, ref float generadoLimitadoNested)
		{
			for (int i = 0; i < m_DesHieloPorCambioDeEmociones.cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil; i++)
			{
				if (!(m_DesHieloPorCambioDeEmociones.GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(i) is ICalculoDeEstimuloCompleto calculoDeEstimuloCompleto))
				{
					continue;
				}
				bool flag = calculoDeEstimuloCompleto.tag == "golpe";
				if (calculoDeEstimuloCompleto.estimuloBasico.tipo == DireccionDeEstimulo.dada)
				{
					continue;
				}
				(int, int, int, int) key;
				float lastValue = m_DesHieloPorCambioDeEmociones.GetLastValue(calculoDeEstimuloCompleto, out key);
				if (lastValue >= 100f)
				{
					continue;
				}
				bool flag2 = !flag && m_ConsentNecesario.EsConsentidoConJerarquia(calculoDeEstimuloCompleto);
				bool flag3 = m_ConsentCorrupted.EsCorrupted(calculoDeEstimuloCompleto);
				DireccionDeEstimulo direccion = calculoDeEstimuloCompleto.estimuloBasico.tipo;
				if (flag2 || flag3)
				{
					continue;
				}
				TipoDeEstimulo num = calculoDeEstimuloCompleto.estimuloBasico.tipoDeEstimulo;
				ParteQuePuedeEstimular estimulanteParte = calculoDeEstimuloCompleto.estimulanteParte;
				ParteDelCuerpoHumano parteEstimulada = calculoDeEstimuloCompleto.estimuloBasico.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed);
				float p = ((flag3 || flag2) ? 6f : 2f);
				float num2 = 1f - (lastValue / 100f).OutPow(p);
				IReadOnlyList<ConsensualTree.Data> gerarquia = GetGerarquia(num, direccion, parteEstimulada, estimulanteParte);
				int num3 = Mathf.Min(15, gerarquia.Count);
				float num4 = 1f;
				float num5;
				if (estimulanteParte == ParteQuePuedeEstimular.semen)
				{
					if (calculoDeEstimuloCompleto.estimuloBasico is EstimuloTactilDeSemen)
					{
						EstimuloTactilDeSemen estimuloTactilDeSemen = (EstimuloTactilDeSemen)calculoDeEstimuloCompleto.estimuloBasico;
						num5 = estimuloTactilDeSemen.tipoDeSemen switch
						{
							TipoDeSemen.semen => 0.2f, 
							TipoDeSemen.water => 0.05f, 
							TipoDeSemen.orine => 0.5f, 
							TipoDeSemen.lubricante => 0.1f, 
							_ => throw new ArgumentOutOfRangeException(estimuloTactilDeSemen.tipoDeSemen.ToString()), 
						};
					}
					else
					{
						num5 = 0.2f;
					}
				}
				else
				{
					num5 = 1f;
				}
				float num7;
				if (num3 > 0)
				{
					for (int j = 1; j < num3; j++)
					{
						ConsensualTree.Data data = gerarquia[j];
						float num6 = m_deshielo.ObtenerValor(calculoDeEstimuloCompleto, data.parteEstimulante, data.parteEstimulada, data.tipoDeEstimulo, data.direccion, null);
						num4 += 1f - num6 / 100f;
					}
					num4 /= (float)num3;
					num7 = Mathf.Lerp(0.2f, 1f, num4.InPow(p));
				}
				else
				{
					num7 = 0.2f;
				}
				(ParteDelCuerpoHumano, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular) key2 = ((ParteDelCuerpoHumano)key.Item1, (TipoDeEstimulo)key.Item2, (DireccionDeEstimulo)key.Item3, calculoDeEstimuloCompleto.estimulanteParte);
				float num8 = GetGeneracion(calculoDeEstimuloCompleto, config, m_modificablesDeInteraccio, ref key2) * num2 * num7 * num5;
				if (num8 <= 0f)
				{
					continue;
				}
				generadoNoLimitadoNested += num8;
				generadoLimitadoNested += num8;
				if (TryGetCalculoResultSegunCalculador(m_resultadosSegunCalculadores, calculoDeEstimuloCompleto, out var resultado))
				{
					(calculoDeEstimuloCompleto as ICopiableA).CopiarA(resultado);
					for (int k = 0; k < calculoDeEstimuloCompleto.cantidadDeEstados; k++)
					{
						calculoDeEstimuloCompleto.GetEstadoCopia(k, out var estado);
						estado.SobreEscribirEstimulacionGeneradaEnFrame(num8, num8, 1f);
						resultado.SobreEscribirEstado(k, ref estado);
					}
					resultado.emocion = m_Fear;
					resultado.producidoPor = calculador;
					m_calculosEnFrameMasFuerteADebil.Add(resultado);
				}
			}
		}

		private static float GetGeneracion(ICalculoDeEstimuloCompleto calculo, Configuracion config, ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio, ref (ParteDelCuerpoHumano estimulado, TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulanteParte) key)
		{
			float num = GetGeneracion(calculo, key.estimulado, config);
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesMix modificador = m_modificablesDeInteraccio.GetModificador(calculo.estimuloBasico, key.estimulado, key.estimulanteParte);
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced advanced = modificador.advanced;
			if (advanced != null)
			{
				num *= advanced.gainModificable.ModificarValor(1f);
			}
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesTradicional tradicional = modificador.tradicional;
			if (tradicional != null)
			{
				num *= tradicional.gainModificable.ModificarValor(1f);
			}
			return num;
		}

		private static float GetGeneracion(ICalculoDeEstimuloCompleto calculo, ParteDelCuerpoHumano estimulada, Configuracion config)
		{
			switch (calculo.estimuloBasico.tipoDeEstimulo)
			{
			case TipoDeEstimulo.tactil:
			{
				float num7 = (calculo.estimuloBasico.esUnaVez ? config.aumentoPorTactilUnaVez : (config.aumentoPorSegundoTactil * Time.deltaTime));
				bool num8 = estimulada.EsPrivadaSocialmenteTactil();
				bool flag5 = estimulada.EsSemiPrivadaSocialmenteTactil();
				if (num8)
				{
					return num7;
				}
				if (flag5)
				{
					return num7 * 0.75f;
				}
				return num7 * 0.5625f;
			}
			case TipoDeEstimulo.visual:
			{
				float num9 = ((calculo.estimuloBasico.tipo == DireccionDeEstimulo.dada) ? config.aumentoPorSegundoVisualDada : config.aumentoPorSegundoVisualRecibida);
				float num10 = (calculo.estimuloBasico.esUnaVez ? config.aumentoPorVisualUnaVez : (num9 * Time.deltaTime));
				bool num11 = estimulada.EsMuyPrivadaSocialmenteVisual();
				bool flag6 = estimulada.EsPrivadaSocialmenteVisual();
				bool flag7 = estimulada.EsSemiPrivadaSocialmenteVisual();
				if (num11)
				{
					return num10;
				}
				if (flag6)
				{
					return num10 * 0.75f;
				}
				if (flag7)
				{
					return num10 * 0.5625f;
				}
				return num10 * (27f / 64f);
			}
			case TipoDeEstimulo.coital:
			{
				float num5 = (calculo.estimuloBasico.esUnaVez ? config.aumentoPorCoitalUnaVez : (config.aumentoPorSegundoCoital * Time.deltaTime));
				bool num6 = estimulada.EsPrivadaSocialmenteCoital();
				bool flag4 = estimulada.EsSemiPrivadaSocialmenteCoital();
				if (num6)
				{
					return num5;
				}
				if (flag4)
				{
					return num5 * 0.75f;
				}
				return num5 * 0.5625f;
			}
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.manipulandoBone:
			{
				float num3 = (calculo.estimuloBasico.esUnaVez ? config.aumentoPorForzamientoUnaVez : (config.aumentoPorSegundoForzamiento * Time.deltaTime));
				bool num4 = estimulada.EsPrivadaSocialmenteTactil();
				bool flag3 = estimulada.EsSemiPrivadaSocialmenteTactil();
				if (num4)
				{
					return num3;
				}
				if (flag3)
				{
					return num3 * 0.75f;
				}
				return num3 * 0.5625f;
			}
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
			{
				float num = (calculo.estimuloBasico.esUnaVez ? config.aumentoPorPeticionUnaVez : (config.aumentoPorSegundoPeticion * Time.deltaTime));
				bool num2 = estimulada.EsMuyPrivadaSocialmenteVisual();
				bool flag = estimulada.EsPrivadaSocialmenteVisual();
				bool flag2 = estimulada.EsSemiPrivadaSocialmenteVisual();
				if (num2)
				{
					return num;
				}
				if (flag)
				{
					return num * 0.75f;
				}
				if (flag2)
				{
					return num * 0.5625f;
				}
				return num * (27f / 64f);
			}
			default:
				throw new ArgumentOutOfRangeException(calculo.estimuloBasico.tipoDeEstimulo.ToString());
			}
		}

		private static IReadOnlyList<ConsensualTree.Data> GetGerarquia(TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante)
		{
			string item = null;
			(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string) key = (tipoDeEstimulo, direccion, parteEstimulada, parteEstimulante, item);
			if (!m_overridesInvertedMemFiltered.TryGetValue(key, out var value))
			{
				HashSet<TipoDeEstimulo> filtroValid1 = new HashSet<TipoDeEstimulo>();
				HashSet<ParteQuePuedeEstimular> filtroInvalid2 = new HashSet<ParteQuePuedeEstimular>();
				switch (tipoDeEstimulo)
				{
				case TipoDeEstimulo.visual:
					filtroValid1.Add(TipoDeEstimulo.visual);
					break;
				case TipoDeEstimulo.tactil:
					filtroValid1.Add(TipoDeEstimulo.visual);
					filtroValid1.Add(TipoDeEstimulo.tactil);
					break;
				case TipoDeEstimulo.coital:
					filtroValid1.Add(TipoDeEstimulo.visual);
					filtroValid1.Add(TipoDeEstimulo.tactil);
					filtroValid1.Add(TipoDeEstimulo.coital);
					filtroInvalid2.Add(ParteQuePuedeEstimular.semen);
					filtroInvalid2.UnionWith(ParteQuePuedeEstimularHelper.puedenPenetrar);
					filtroInvalid2.UnionWith(ParteQuePuedeEstimularHelper.puedenQueHacenHumping);
					break;
				case TipoDeEstimulo.desvestidura:
					filtroValid1.Add(TipoDeEstimulo.visual);
					filtroValid1.Add(TipoDeEstimulo.tactil);
					filtroValid1.Add(TipoDeEstimulo.peticionDesvestidura);
					break;
				case TipoDeEstimulo.peticionDesvestidura:
					filtroValid1.Add(TipoDeEstimulo.visual);
					filtroValid1.Add(TipoDeEstimulo.peticionDesvestidura);
					break;
				case TipoDeEstimulo.ejecucionDePose:
					filtroValid1.Add(TipoDeEstimulo.visual);
					filtroValid1.Add(TipoDeEstimulo.tactil);
					filtroValid1.Add(TipoDeEstimulo.peticionEjecucionDePose);
					break;
				case TipoDeEstimulo.peticionEjecucionDePose:
					filtroValid1.Add(TipoDeEstimulo.visual);
					filtroValid1.Add(TipoDeEstimulo.peticionEjecucionDePose);
					break;
				case TipoDeEstimulo.guiandoBone:
					filtroValid1.Add(TipoDeEstimulo.visual);
					filtroValid1.Add(TipoDeEstimulo.guiandoBone);
					break;
				case TipoDeEstimulo.manipulandoBone:
					filtroValid1.Add(TipoDeEstimulo.visual);
					filtroValid1.Add(TipoDeEstimulo.tactil);
					filtroValid1.Add(TipoDeEstimulo.guiandoBone);
					break;
				default:
					throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
				}
				value = (from o in ConsensualTree.OverridesInverted(tipoDeEstimulo, direccion, parteEstimulada, parteEstimulante, null)
					where o.tipoDeEstimulo != tipoDeEstimulo || o.direccion != direccion || o.parteEstimulada != parteEstimulada || o.parteEstimulante != parteEstimulante
					where !o.tipoDeEstimulo.EsIntercambioVerbal() || ParteQuePuedeEstimularHelper.puedenComunicarSet.Contains((int)o.parteEstimulante)
					where filtroValid1.Contains(o.tipoDeEstimulo)
					where !filtroInvalid2.Contains(o.parteEstimulante)
					orderby o.Getpriorida() descending
					select o).ToList();
				m_overridesInvertedMemFiltered.Add(key, value);
			}
			return value;
		}

		private static bool TryGetCalculoResultSegunCalculador(Dictionary<ICalculadorDeEstimulo, ICalculoDeInteracionEstimulanteConEstado> m_resultadosSegunCalculadores, ICalculoDeEstimulo calculoDeDesHielo, out ICalculoDeInteracionEstimulanteConEstado resultado)
		{
			ICalculadorDeEstimuloConCalculos calculadorDeEstimuloConCalculos = calculoDeDesHielo.producidoPorSegundario as ICalculadorDeEstimuloConCalculos;
			resultado = null;
			if (calculadorDeEstimuloConCalculos == null)
			{
				return false;
			}
			if (!m_resultadosSegunCalculadores.TryGetValue(calculadorDeEstimuloConCalculos, out resultado))
			{
				if (calculadorDeEstimuloConCalculos.TryInstantiateCalculoBase(out var calculo) && calculo is ICopiableA && calculo is ICalculoDeInteracionEstimulanteConEstado && calculo is IClearable)
				{
					resultado = (ICalculoDeInteracionEstimulanteConEstado)calculo;
					m_resultadosSegunCalculadores.Add(calculadorDeEstimuloConCalculos, resultado);
					((IClearable)resultado).Clear();
				}
				else
				{
					Debug.LogError("Todos los calculos deberian ser compatibles");
				}
			}
			return resultado != null;
		}

		public bool TryInstantiateCalculoBase(out ICalculoDeEstimulo calculo)
		{
			calculo = null;
			return false;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Test Gerarquia"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Debug.Log(GetGerarquia(m_debugCorruptedData.tipoDeEstimulo, m_debugCorruptedData.direccion, m_debugCorruptedData.parteEstimulada, m_debugCorruptedData.parteEstimulante));
		}

		bool ICalculadorDeEstimulo.isActiveAndEnabled => base.isActiveAndEnabled;

		bool ICalculadorDeEstimulo.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

		string ICalculadorDeEstimulo.name => base.name;

		bool IComponentAwakeable.isAwaken => base.isAwaken;

		void IComponentAwakeable.ManualAwake()
		{
			ManualAwake();
		}
	}
}
