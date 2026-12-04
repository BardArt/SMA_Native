using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	[RequireComponent(typeof(Personalidad))]
	public class ConsentNecesario : CustomUpdatedMonobehaviourBase
	{
		[Flags]
		public enum Contextos
		{
			All = -1,
			None = 0,
			buff = 1,
			acuerdo = 2,
			contrato = 4,
			rol = 8
		}

		public enum Contexto
		{
			None,
			buff,
			acuerdo,
			contrato,
			rol
		}

		[Serializable]
		public class Modificaciones
		{
			public Dictionary<(TipoDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, DireccionDeEstimulo), Modificables> m_modificablesDeInteraccion = new Dictionary<(TipoDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, DireccionDeEstimulo), Modificables>();

			[SerializeField]
			public List<Modificables> m_modificablesDeInteraccionDEBUG = new List<Modificables>();
		}

		[Serializable]
		public class Modificables
		{
			public TipoDeEstimulo tipoDeEstimulo;

			public ParteDelCuerpoHumano parteDelCuerpoHumano;

			public ParteQuePuedeEstimular parteQuePuedeEstimular;

			public DireccionDeEstimulo direccionDeEstimulo;

			[SerializeField]
			private ModificableDeFloat m_modificable = new ModificableDeFloat(1f);

			[SerializeField]
			private ModificableDeFloat m_minimo = new ModificableDeFloat(float.MinValue);

			[SerializeField]
			private ModificableDeFloat m_maximo = new ModificableDeFloat(float.MaxValue);

			public ModificableDeFloat modificable => m_modificable;

			public ModificableDeFloat minimo => m_minimo;

			public ModificableDeFloat maximo => m_maximo;

			public Modificables(TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano parteDelCuerpoHumano, ParteQuePuedeEstimular parteQuePuedeEstimular, DireccionDeEstimulo direccionDeEstimulo)
			{
				this.tipoDeEstimulo = tipoDeEstimulo;
				this.parteDelCuerpoHumano = parteDelCuerpoHumano;
				this.parteQuePuedeEstimular = parteQuePuedeEstimular;
				this.direccionDeEstimulo = direccionDeEstimulo;
			}
		}

		private Personalidad m_Personalidad;

		private EmocionesFemeninas m_emos;

		[NonSerialized]
		[Obsolete("", true)]
		public float modTactilRecibido = 1f;

		[NonSerialized]
		[Obsolete("", true)]
		public float modCoitalRecibido = 1f;

		[NonSerialized]
		[Obsolete("", true)]
		public float modVisualRecibido = 1f;

		[NonSerialized]
		[Obsolete("", true)]
		public float modVisualDada = 1f;

		[SerializeField]
		private Modificaciones m_buff = new Modificaciones();

		[SerializeField]
		private Modificaciones m_acuerdo = new Modificaciones();

		[SerializeField]
		private Modificaciones m_contrato = new Modificaciones();

		[SerializeField]
		private Modificaciones m_rol = new Modificaciones();

		[Header("Desvestir")]
		public float modDesvestirRecibido = 1f;

		public float modPeticionDesvestirRecibido = 1f;

		[Header("Ejecutar Pose")]
		public float modEjecucionDePoseRecibido = 1f;

		public float modPeticionEjecucionDePoseRecibido = 1f;

		public Personalidad personalidad => m_Personalidad;

		public float consentActual => m_emos.consentToHero.value.total;

		public ConsentToHero consentToHero => m_emos.consentToHero;

		public EmocionesFemeninas emociones => m_emos;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetManualStart();
			this.GetComponentEnRoot<Character>().loadedAI += ConcentNecesario_loadedAI;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_emos = this.GetComponentEnRoot<EmocionesFemeninas>();
			if (m_emos == null)
			{
				throw new ArgumentNullException("m_emos", "m_emos null reference.");
			}
		}

		private void ConcentNecesario_loadedAI(Character obj)
		{
			m_Personalidad = GetComponent<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			ManualStart();
		}

		private Modificaciones GetModificaciones(Contexto contexto)
		{
			return contexto switch
			{
				Contexto.None => null, 
				Contexto.buff => m_buff, 
				Contexto.acuerdo => m_acuerdo, 
				Contexto.contrato => m_contrato, 
				Contexto.rol => m_rol, 
				_ => throw new ArgumentOutOfRangeException(contexto.ToString()), 
			};
		}

		public float Modificar(float original, Contextos contexto, TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano parteDelCuerpoHumano, ParteQuePuedeEstimular? parteQuePuedeEstimular, DireccionDeEstimulo direccionDeEstimulo)
		{
			float num = original;
			if ((contexto & Contextos.buff) != Contextos.None)
			{
				num = Modificar(GetModificador(Contexto.buff, tipoDeEstimulo, parteDelCuerpoHumano, parteQuePuedeEstimular, direccionDeEstimulo), num);
			}
			if ((contexto & Contextos.acuerdo) != Contextos.None)
			{
				num = Modificar(GetModificador(Contexto.acuerdo, tipoDeEstimulo, parteDelCuerpoHumano, parteQuePuedeEstimular, direccionDeEstimulo), num);
			}
			if ((contexto & Contextos.contrato) != Contextos.None)
			{
				num = Modificar(GetModificador(Contexto.contrato, tipoDeEstimulo, parteDelCuerpoHumano, parteQuePuedeEstimular, direccionDeEstimulo), num);
			}
			if ((contexto & Contextos.rol) != Contextos.None)
			{
				num = Modificar(GetModificador(Contexto.rol, tipoDeEstimulo, parteDelCuerpoHumano, parteQuePuedeEstimular, direccionDeEstimulo), num);
			}
			return num;
			static float Modificar(Modificables modificables, float num2)
			{
				if (modificables == null)
				{
					return num2;
				}
				float valor = modificables.modificable.ModificarValor(num2);
				valor = modificables.minimo.MaximoValorIncluyendo(valor);
				return modificables.maximo.MinimoValorIncluyendo(valor);
			}
		}

		public Modificables GetModificador(Contexto contexto, TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano parteDelCuerpoHumano, ParteQuePuedeEstimular? parteQuePuedeEstimular, DireccionDeEstimulo direccionDeEstimulo)
		{
			Modificaciones modificaciones = GetModificaciones(contexto);
			(TipoDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, DireccionDeEstimulo) key = (tipoDeEstimulo, parteDelCuerpoHumano, parteQuePuedeEstimular.HasValue ? parteQuePuedeEstimular.Value : ParteQuePuedeEstimular.None, direccionDeEstimulo);
			if (!modificaciones.m_modificablesDeInteraccion.TryGetValue(key, out var value))
			{
				return null;
			}
			return value;
		}

		public Modificables GetModificadorNotNull(Contexto contexto, TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano parteDelCuerpoHumano, ParteQuePuedeEstimular? parteQuePuedeEstimular, DireccionDeEstimulo direccionDeEstimulo)
		{
			Modificaciones modificaciones = GetModificaciones(contexto);
			(TipoDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, DireccionDeEstimulo) key = (tipoDeEstimulo, parteDelCuerpoHumano, parteQuePuedeEstimular.HasValue ? parteQuePuedeEstimular.Value : ParteQuePuedeEstimular.None, direccionDeEstimulo);
			if (!modificaciones.m_modificablesDeInteraccion.TryGetValue(key, out var value))
			{
				value = new Modificables(tipoDeEstimulo, parteDelCuerpoHumano, key.Item3, direccionDeEstimulo);
				modificaciones.m_modificablesDeInteraccion.Add(key, value);
			}
			return value;
		}

		public static float MinConcentPorSemenTocando()
		{
			return 10f;
		}

		private static float ParaVisual(DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ref EmocionesFemeninasValues emocionesValoresMods, ParteQuePuedeEstimular? estimulante, Personalidad m_Personalidad, float modVisualRecibido = 1f, float modVisualDada = 1f)
		{
			return direccion switch
			{
				DireccionDeEstimulo.recibida => NecesarioVisualRecibida(estimulada, m_Personalidad, ref emocionesValoresMods, 0f, estimulante) * modVisualRecibido, 
				DireccionDeEstimulo.dada => NecesarioVisualDada(estimulada, m_Personalidad, ref emocionesValoresMods, 0f, estimulante) * modVisualDada, 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			};
		}

		private static float ParaTactil(DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular? estimulante, bool esGolpe, ref EmocionesFemeninasValues emocionesValoresMods, Personalidad m_Personalidad, float modTactilRecibido = 1f)
		{
			if (direccion == DireccionDeEstimulo.dada)
			{
				return 0f;
			}
			if (esGolpe)
			{
				throw new NotSupportedException();
			}
			float minConcent = 0f;
			if (estimulante == ParteQuePuedeEstimular.semen)
			{
				minConcent = MinConcentPorSemenTocando();
			}
			return NecesarioTactilRecibida(estimulada, estimulante, m_Personalidad, ref emocionesValoresMods, minConcent) * modTactilRecibido;
		}

		[Obsolete("no admite modificadores", true)]
		private float MenorParaTactil(DireccionDeEstimulo direccion, bool esGolpe, ParteQuePuedeEstimular? parteEstimulante, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			if (esGolpe)
			{
				throw new NotSupportedException();
			}
			float minConcent = 0f;
			if (parteEstimulante.HasValue && parteEstimulante.Value == ParteQuePuedeEstimular.semen)
			{
				minConcent = MinConcentPorSemenTocando();
			}
			return direccion switch
			{
				DireccionDeEstimulo.recibida => MenorNecesarioTactilRecibida(m_Personalidad, ref emocionesValoresMods, minConcent, parteEstimulante), 
				DireccionDeEstimulo.dada => throw new NotSupportedException(), 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			};
		}

		[Obsolete("no admite modificadores", true)]
		private float MayorParaTactil(DireccionDeEstimulo direccion, bool esGolpe, ParteQuePuedeEstimular? parteEstimulante, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			if (esGolpe)
			{
				throw new NotSupportedException();
			}
			float minConcent = 0f;
			if (parteEstimulante.HasValue && parteEstimulante.Value == ParteQuePuedeEstimular.semen)
			{
				minConcent = MinConcentPorSemenTocando();
			}
			return direccion switch
			{
				DireccionDeEstimulo.recibida => MayorNecesarioTactilRecibida(m_Personalidad, ref emocionesValoresMods, minConcent, parteEstimulante), 
				DireccionDeEstimulo.dada => throw new NotSupportedException(), 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			};
		}

		private static float ParaCoital(DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular? estimulante, ref EmocionesFemeninasValues emocionesValoresMods, Personalidad m_Personalidad, float modCoitalRecibido = 1f)
		{
			if (direccion == DireccionDeEstimulo.dada)
			{
				return 0f;
			}
			return NecesarioCoitalRecibida(estimulada, estimulante, m_Personalidad, ref emocionesValoresMods, 0f) * modCoitalRecibido;
		}

		public static float NecesarioVisualRecibida(ParteDelCuerpoHumano parteEstimulada, Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent, ParteQuePuedeEstimular? parteEstimulante)
		{
			if (!parteEstimulante.HasValue && parteEstimulante.Value != ParteQuePuedeEstimular.ojos)
			{
				Debug.LogError("por ahora solo es compatible ver con los ojos, TODO: camara");
			}
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porSiendoVisto.concentRequeridoPorGrupo;
			ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porSiendoVisto.concentVsArousal;
			return NecesarioPorMapas(parteEstimulada, parteEstimulante, concentRequeridoPorGrupo, mapaDeEmociones.gruposDePartesHumanas.privacidadVisual, minConcent, concentVsArousal, emos.arousal, mapaDeEmociones.gruposDePartesEstimulantes.privacidad, mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porSiendoVisto.modificadorDeConcentRequeridoPorGrupoEstimulante);
		}

		public static float NecesarioVisualDada(ParteDelCuerpoHumano parteEstimulada, Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent, ParteQuePuedeEstimular? parteEstimulante)
		{
			if (parteEstimulada != ParteDelCuerpoHumano.ojos)
			{
				Debug.LogError("aun no se puede ver con algo direfente a ojos (DADA)");
				return 0f;
			}
			if (!parteEstimulante.HasValue)
			{
				Debug.LogError("debe tener parte estimulante (DADA)");
				return 0f;
			}
			ParteDelCuerpoHumano parteEstimulada2 = parteEstimulante.Value switch
			{
				ParteQuePuedeEstimular.pene => ParteDelCuerpoHumano.pene, 
				ParteQuePuedeEstimular.ojos => ParteDelCuerpoHumano.ojos, 
				ParteQuePuedeEstimular.semen => ParteDelCuerpoHumano.pene, 
				ParteQuePuedeEstimular.dedo => ParteDelCuerpoHumano.manos, 
				ParteQuePuedeEstimular.propSexToy => ParteDelCuerpoHumano.pene, 
				_ => throw new ArgumentOutOfRangeException(parteEstimulante.Value.ToString() + ", solo se puede ver partes de male... ojos,pene,dedo,semen"), 
			};
			if (parteEstimulada == ParteDelCuerpoHumano.ojos)
			{
				ParteQuePuedeEstimular value = ParteQuePuedeEstimular.ojos;
				MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
				FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porVer.concentRequeridoPorGrupo;
				ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porVer.concentVsArousal;
				return NecesarioPorMapas(parteEstimulada2, value, concentRequeridoPorGrupo, mapaDeEmociones.gruposDePartesHumanas.privacidadVisual, minConcent, concentVsArousal, emos.arousal, mapaDeEmociones.gruposDePartesEstimulantes.privacidad, mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porSiendoVisto.modificadorDeConcentRequeridoPorGrupoEstimulante);
			}
			throw new ArgumentOutOfRangeException(parteEstimulada.ToString());
		}

		public static float NecesarioVisualBaseRecibida(ParteDelCuerpoHumano parteEstimulada, Personalidad personalidad)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			return NecesarioVisualBaseRecibida(parteEstimulada, mapaDeEmociones);
		}

		public static float NecesarioVisualBaseRecibida(ParteDelCuerpoHumano parteEstimulada, MapaDeEmociones mapaDeEmociones)
		{
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porSiendoVisto.concentRequeridoPorGrupo;
			return NecesarioPorMapas(parteEstimulada, null, concentRequeridoPorGrupo, mapaDeEmociones.gruposDePartesHumanas.privacidadVisual, float.MinValue);
		}

		public static float NecesarioTactilRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular? parteEstimulante, Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.concentRequeridoPorGrupo;
			FloatPorGrupoDicc modificadorDeConcentRequeridoPorGrupoEstimulante = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.modificadorDeConcentRequeridoPorGrupoEstimulante;
			ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.concentVsArousal;
			PartesHumanasPorGrupo privacidad = mapaDeEmociones.gruposDePartesHumanas.privacidad;
			PartesEstimulantePorGrupo privacidad2 = mapaDeEmociones.gruposDePartesEstimulantes.privacidad;
			return NecesarioPorMapas(parteEstimulada, parteEstimulante, concentRequeridoPorGrupo, privacidad, minConcent, concentVsArousal, emos.arousal, privacidad2, modificadorDeConcentRequeridoPorGrupoEstimulante);
		}

		public static float NecesarioTactilBaseRecibida(ParteDelCuerpoHumano parteEstimulada, Personalidad personalidad)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			return NecesarioTactilBaseRecibida(parteEstimulada, mapaDeEmociones);
		}

		public static float NecesarioTactilBaseRecibida(ParteDelCuerpoHumano parteEstimulada, MapaDeEmociones mapaDeEmociones)
		{
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.concentRequeridoPorGrupo;
			return NecesarioPorMapas(parteEstimulada, null, concentRequeridoPorGrupo, mapaDeEmociones.gruposDePartesHumanas.privacidad, float.MinValue);
		}

		[Obsolete("no admite modificadores", true)]
		public static float MenorNecesarioTactilRecibida(Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent, ParteQuePuedeEstimular? parteEstimulante)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.concentRequeridoPorGrupo;
			FloatPorGrupoDicc modificadorDeConcentRequeridoPorGrupoEstimulante = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.modificadorDeConcentRequeridoPorGrupoEstimulante;
			ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.concentVsArousal;
			PartesEstimulantePorGrupo privacidad = mapaDeEmociones.gruposDePartesEstimulantes.privacidad;
			return MenorNecesarioPorMapas(concentRequeridoPorGrupo, minConcent, concentVsArousal, emos.arousal, privacidad, modificadorDeConcentRequeridoPorGrupoEstimulante, parteEstimulante);
		}

		[Obsolete("no admite modificadores", true)]
		public static float MayorNecesarioTactilRecibida(Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent, ParteQuePuedeEstimular? parteEstimulante)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.concentRequeridoPorGrupo;
			FloatPorGrupoDicc modificadorDeConcentRequeridoPorGrupoEstimulante = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.modificadorDeConcentRequeridoPorGrupoEstimulante;
			ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.concentVsArousal;
			PartesEstimulantePorGrupo privacidad = mapaDeEmociones.gruposDePartesEstimulantes.privacidad;
			return MayorNecesarioPorMapas(concentRequeridoPorGrupo, minConcent, concentVsArousal, emos.arousal, privacidad, modificadorDeConcentRequeridoPorGrupoEstimulante, parteEstimulante);
		}

		public static float NecesarioCoitalRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular? parteEstimulante, Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porPenetracion.concentRequeridoPorGrupo;
			FloatPorGrupoDicc modificadorDeConcentRequeridoPorGrupoEstimulante = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porPenetracion.modificadorDeConcentRequeridoPorGrupoEstimulante;
			ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porPenetracion.concentVsArousal;
			PartesHumanasPorGrupo privacidad = mapaDeEmociones.gruposDePartesHumanas.privacidad;
			PartesEstimulantePorGrupo privacidad2 = mapaDeEmociones.gruposDePartesEstimulantes.privacidad;
			return NecesarioPorMapas(parteEstimulada, parteEstimulante, concentRequeridoPorGrupo, privacidad, minConcent, concentVsArousal, emos.arousal, privacidad2, modificadorDeConcentRequeridoPorGrupoEstimulante);
		}

		public static float NecesarioCoitalBaseRecibida(ParteDelCuerpoHumano parteEstimulada, Personalidad personalidad)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			return NecesarioCoitalBaseRecibida(parteEstimulada, mapaDeEmociones);
		}

		public static float NecesarioCoitalBaseRecibida(ParteDelCuerpoHumano parteEstimulada, MapaDeEmociones mapaDeEmociones)
		{
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porPenetracion.concentRequeridoPorGrupo;
			return NecesarioPorMapas(parteEstimulada, null, concentRequeridoPorGrupo, mapaDeEmociones.gruposDePartesHumanas.privacidad, float.MinValue);
		}

		[Obsolete("no admite modificadores", true)]
		public static float MenorNecesarioCoitalRecibida(Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent, ParteQuePuedeEstimular? parteEstimulante)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porPenetracion.concentRequeridoPorGrupo;
			FloatPorGrupoDicc modificadorDeConcentRequeridoPorGrupoEstimulante = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porPenetracion.modificadorDeConcentRequeridoPorGrupoEstimulante;
			ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porPenetracion.concentVsArousal;
			PartesEstimulantePorGrupo privacidad = mapaDeEmociones.gruposDePartesEstimulantes.privacidad;
			return MenorNecesarioPorMapas(concentRequeridoPorGrupo, minConcent, concentVsArousal, emos.arousal, privacidad, modificadorDeConcentRequeridoPorGrupoEstimulante, parteEstimulante);
		}

		[Obsolete("no admite modificadores", true)]
		private float MenorParaPeticionDesvestir(DireccionDeEstimulo direccion, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			return direccion switch
			{
				DireccionDeEstimulo.recibida => MenorNecesarioPeticionDesvestirRecibida(m_Personalidad, ref emocionesValoresMods, 0f) * modPeticionDesvestirRecibido, 
				DireccionDeEstimulo.dada => throw new NotSupportedException(), 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			};
		}

		[Obsolete("no admite modificadores", true)]
		private float MayorParaPeticionDesvestir(DireccionDeEstimulo direccion, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			return direccion switch
			{
				DireccionDeEstimulo.recibida => MayorNecesarioPeticionDesvestirRecibida(m_Personalidad, ref emocionesValoresMods, 0f) * modPeticionDesvestirRecibido, 
				DireccionDeEstimulo.dada => throw new NotSupportedException(), 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			};
		}

		private static float ParaDesvestir(DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular? estimulante, ref EmocionesFemeninasValues emocionesValoresMods, Personalidad m_Personalidad, float modDesvestirRecibido = 1f)
		{
			return direccion switch
			{
				DireccionDeEstimulo.recibida => NecesarioDesvestirRecibida(estimulada, estimulante, m_Personalidad, ref emocionesValoresMods, 0f) * modDesvestirRecibido, 
				DireccionDeEstimulo.dada => throw new NotSupportedException(), 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			};
		}

		private static float ParaPeticionDesvestir(DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular? estimulante, ref EmocionesFemeninasValues emocionesValoresMods, Personalidad m_Personalidad, float modPeticionDesvestirRecibido = 1f)
		{
			return direccion switch
			{
				DireccionDeEstimulo.recibida => NecesarioPeticionDesvestirRecibida(estimulada, estimulante, m_Personalidad, ref emocionesValoresMods, 0f) * modPeticionDesvestirRecibido, 
				DireccionDeEstimulo.dada => throw new NotSupportedException(), 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			};
		}

		public static float NecesarioDesvestirRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular? parteEstimulante, Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porSerDesvestidoPorOtro.concentRequeridoPorGrupo;
			ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porSerDesvestidoPorOtro.concentVsArousal;
			return NecesarioPorMapas(parteEstimulada, parteEstimulante, concentRequeridoPorGrupo, mapaDeEmociones.gruposDePartesHumanas.privacidadVisual, minConcent, concentVsArousal, emos.arousal);
		}

		public static float NecesarioPeticionDesvestirRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular? parteEstimulante, Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porSerDesvestidoPorSiMismo.concentRequeridoPorGrupo;
			ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porSerDesvestidoPorSiMismo.concentVsArousal;
			return NecesarioPorMapas(parteEstimulada, parteEstimulante, concentRequeridoPorGrupo, mapaDeEmociones.gruposDePartesHumanas.privacidadVisual, minConcent, concentVsArousal, emos.arousal);
		}

		[Obsolete("no admite modificadores", true)]
		public static float MenorNecesarioPeticionDesvestirRecibida(Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porSerDesvestidoPorSiMismo.concentRequeridoPorGrupo;
			ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porSerDesvestidoPorSiMismo.concentVsArousal;
			return MenorNecesarioPorMapas(concentRequeridoPorGrupo, minConcent, concentVsArousal, emos.arousal);
		}

		[Obsolete("no admite modificadores", true)]
		public static float MayorNecesarioPeticionDesvestirRecibida(Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porSerDesvestidoPorSiMismo.concentRequeridoPorGrupo;
			ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porSerDesvestidoPorSiMismo.concentVsArousal;
			return MayorNecesarioPorMapas(concentRequeridoPorGrupo, minConcent, concentVsArousal, emos.arousal);
		}

		[Obsolete("no admite modificadores", true)]
		private float MenorParaPeticionEjecucionCambioDePose(DireccionDeEstimulo direccion, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			return direccion switch
			{
				DireccionDeEstimulo.recibida => MenorNecesarioPeticionEjecucionDePoseRecibida(m_Personalidad, ref emocionesValoresMods, 0f) * modPeticionEjecucionDePoseRecibido, 
				DireccionDeEstimulo.dada => throw new NotSupportedException(), 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			};
		}

		[Obsolete("no admite modificadores", true)]
		private float MayorParaPeticionEjecucionCambioDePose(DireccionDeEstimulo direccion, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			return direccion switch
			{
				DireccionDeEstimulo.recibida => MayorNecesarioPeticionEjecucionDePoseRecibida(m_Personalidad, ref emocionesValoresMods, 0f) * modPeticionEjecucionDePoseRecibido, 
				DireccionDeEstimulo.dada => throw new NotSupportedException(), 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			};
		}

		private static float ParaEjecutarPose(DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular? estimulante, ref EmocionesFemeninasValues emocionesValoresMods, Personalidad m_Personalidad, float modEjecucionDePoseRecibido = 1f)
		{
			return direccion switch
			{
				DireccionDeEstimulo.recibida => NecesarioEjecutarPoseRecibida(estimulada, estimulante, m_Personalidad, ref emocionesValoresMods, 0f) * modEjecucionDePoseRecibido, 
				DireccionDeEstimulo.dada => throw new NotSupportedException(), 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			};
		}

		private static float ParaPeticionEjecutarPose(DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular? estimulante, ref EmocionesFemeninasValues emocionesValoresMods, Personalidad m_Personalidad, float modPeticionEjecucionDePoseRecibido = 1f)
		{
			return direccion switch
			{
				DireccionDeEstimulo.recibida => NecesarioPeticionEjecutarPoseRecibida(estimulada, estimulante, m_Personalidad, ref emocionesValoresMods, 0f) * modPeticionEjecucionDePoseRecibido, 
				DireccionDeEstimulo.dada => throw new NotSupportedException(), 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			};
		}

		public static float NecesarioEjecutarPoseRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular? parteEstimulante, Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porEjecucionDePosePorOtro.concentRequeridoPorGrupo;
			ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porEjecucionDePosePorOtro.concentVsArousal;
			return NecesarioPorMapas(parteEstimulada, parteEstimulante, concentRequeridoPorGrupo, mapaDeEmociones.gruposDePartesHumanas.privacidadVisual, minConcent, concentVsArousal, emos.arousal);
		}

		public static float NecesarioPeticionEjecutarPoseRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular? parteEstimulante, Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porEjecucionDePosePorSiMismo.concentRequeridoPorGrupo;
			ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porEjecucionDePosePorSiMismo.concentVsArousal;
			return NecesarioPorMapas(parteEstimulada, parteEstimulante, concentRequeridoPorGrupo, mapaDeEmociones.gruposDePartesHumanas.privacidadVisual, minConcent, concentVsArousal, emos.arousal);
		}

		[Obsolete("no admite modificadores", true)]
		public static float MenorNecesarioPeticionEjecucionDePoseRecibida(Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porEjecucionDePosePorSiMismo.concentRequeridoPorGrupo;
			ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porEjecucionDePosePorSiMismo.concentVsArousal;
			return MenorNecesarioPorMapas(concentRequeridoPorGrupo, minConcent, concentVsArousal, emos.arousal);
		}

		[Obsolete("no admite modificadores", true)]
		public static float MayorNecesarioPeticionEjecucionDePoseRecibida(Personalidad personalidad, ref EmocionesFemeninasValues emos, float minConcent)
		{
			MapaDeEmociones mapaDeEmociones = personalidad.currentPersonalidad.emociones;
			FloatPorGrupoDicc concentRequeridoPorGrupo = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porEjecucionDePosePorSiMismo.concentRequeridoPorGrupo;
			ModifcadorDeIntervalo concentVsArousal = mapaDeEmociones.modificadoresDeIntervalosSegunEmocion.rage.porEjecucionDePosePorSiMismo.concentVsArousal;
			return MayorNecesarioPorMapas(concentRequeridoPorGrupo, minConcent, concentVsArousal, emos.arousal);
		}

		public static float ParaSinJerarquia(Contextos contextos, ConsentNecesario instancia, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, ref EmocionesFemeninasValues emocionesValoresMods, Personalidad Personalidad, string tag = null)
		{
			float original = ParaSinJerarquiaSinMods(tipo, direccion, estimulada, estimulante, ref emocionesValoresMods, Personalidad, tag);
			return instancia.Modificar(original, contextos, tipo, estimulada, estimulante, direccion);
		}

		public static float ParaSinJerarquiaSinMods(TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, ref EmocionesFemeninasValues emocionesValoresMods, Personalidad Personalidad, string tag = null)
		{
			switch (tipo)
			{
			case TipoDeEstimulo.tactil:
			{
				bool esGolpe = tag == "golpe";
				return ParaTactil(direccion, estimulada, estimulante, esGolpe, ref emocionesValoresMods, Personalidad);
			}
			case TipoDeEstimulo.visual:
				return ParaVisual(direccion, estimulada, ref emocionesValoresMods, estimulante, Personalidad);
			case TipoDeEstimulo.coital:
				return ParaCoital(direccion, estimulada, estimulante, ref emocionesValoresMods, Personalidad);
			case TipoDeEstimulo.desvestidura:
				return ParaDesvestir(direccion, estimulada, estimulante, ref emocionesValoresMods, Personalidad);
			case TipoDeEstimulo.peticionDesvestidura:
				return ParaPeticionDesvestir(direccion, estimulada, estimulante, ref emocionesValoresMods, Personalidad);
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.manipulandoBone:
				return ParaEjecutarPose(direccion, estimulada, estimulante, ref emocionesValoresMods, Personalidad);
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
				return ParaPeticionEjecutarPose(direccion, estimulada, estimulante, ref emocionesValoresMods, Personalidad);
			default:
				throw new NotSupportedException(tipo.ToString());
			}
		}

		public float ParaSinJerarquiaSinMods(TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			return ParaSinJerarquiaSinMods(tipo, direccion, estimulada, estimulante, ref emocionesValoresMods2, personalidad, tag);
		}

		public float ParaSinJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			return ParaSinJerarquia(contextos, this, tipo, direccion, estimulada, estimulante, ref emocionesValoresMods2, personalidad, tag);
		}

		public static float ParaConJerarquia(Contextos contextos, ConsentNecesario instancia, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, ref EmocionesFemeninasValues emocionesValoresMods, Personalidad Personalidad, string tag = null)
		{
			float num = ParaSinJerarquia(contextos, instancia, tipo, direccion, estimulada, estimulante, ref emocionesValoresMods, Personalidad, tag);
			IReadOnlyList<ConsensualTree.Data> readOnlyList = ConsensualTree.Overrides(tipo, direccion, estimulada, estimulante, tag);
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				ConsensualTree.Data data = readOnlyList[i];
				float b = ParaSinJerarquia(contextos, instancia, data.tipoDeEstimulo, data.direccion, data.parteEstimulada, data.parteEstimulante, ref emocionesValoresMods, Personalidad, data.tag);
				num = Mathf.Min(num, b);
			}
			return num;
		}

		public float ParaConJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			return ParaConJerarquia(contextos, this, tipo, direccion, estimulada, estimulante, ref emocionesValoresMods2, personalidad, tag);
		}

		public float MenorParaSinJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular? parteEstimulante, ref EmocionesFemeninasValues emocionesValoresMods, Personalidad Personalidad, out ParteDelCuerpoHumano menorRequerimiento, string tag = null)
		{
			IReadOnlyList<int> enumValoresInt = typeof(ParteDelCuerpoHumano).GetEnumValoresInt();
			ParteQuePuedeEstimular estimulante = (parteEstimulante.HasValue ? parteEstimulante.Value : ParteQuePuedeEstimular.None);
			ParteDelCuerpoHumano parteDelCuerpoHumano = ParteDelCuerpoHumano.pecho;
			float num = float.MaxValue;
			for (int i = 0; i < enumValoresInt.Count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano2 = (ParteDelCuerpoHumano)enumValoresInt[i];
				float num2 = ParaSinJerarquia(contextos, this, tipo, direccion, parteDelCuerpoHumano2, estimulante, ref emocionesValoresMods, Personalidad, tag);
				if (i == 0 || num > num2)
				{
					parteDelCuerpoHumano = parteDelCuerpoHumano2;
					num = num2;
				}
			}
			menorRequerimiento = parteDelCuerpoHumano;
			return num;
		}

		public float MayorParaSinJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular? parteEstimulante, ref EmocionesFemeninasValues emocionesValoresMods, Personalidad Personalidad, out ParteDelCuerpoHumano mayorRequerimiento, string tag = null)
		{
			IReadOnlyList<int> enumValoresInt = typeof(ParteDelCuerpoHumano).GetEnumValoresInt();
			ParteQuePuedeEstimular estimulante = (parteEstimulante.HasValue ? parteEstimulante.Value : ParteQuePuedeEstimular.None);
			ParteDelCuerpoHumano parteDelCuerpoHumano = ParteDelCuerpoHumano.pecho;
			float num = float.MinValue;
			for (int i = 0; i < enumValoresInt.Count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano2 = (ParteDelCuerpoHumano)enumValoresInt[i];
				float num2 = ParaSinJerarquia(contextos, this, tipo, direccion, parteDelCuerpoHumano2, estimulante, ref emocionesValoresMods, Personalidad, tag);
				if (i == 0 || num < num2)
				{
					parteDelCuerpoHumano = parteDelCuerpoHumano2;
					num = num2;
				}
			}
			mayorRequerimiento = parteDelCuerpoHumano;
			return num;
		}

		public float MenorParaSinJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular? parteEstimulante, out ParteDelCuerpoHumano menorRequerimiento, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			return MenorParaSinJerarquia(contextos, tipo, direccion, parteEstimulante, ref emocionesValoresMods2, personalidad, out menorRequerimiento, tag);
		}

		public float MayorParaSinJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular? parteEstimulante, out ParteDelCuerpoHumano mayorRequerimiento, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			return MayorParaSinJerarquia(contextos, tipo, direccion, parteEstimulante, ref emocionesValoresMods2, personalidad, out mayorRequerimiento, tag);
		}

		public bool EsConsentidoSinJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, out float offsetMod, out float necesario, float consentRequeridoMod = 1f, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			return EsConsentidoSinJerarquia(contextos, ref emocionesValoresMods2, personalidad, tipo, direccion, estimulada, estimulante, out offsetMod, out necesario, consentRequeridoMod, tag);
		}

		public bool EsConsentidoSinJerarquiaSinMods(TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, out float offsetMod, out float necesario, float consentRequeridoMod = 1f, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			return EsConsentidoSinJerarquiaSinMods(ref emocionesValoresMods2, personalidad, tipo, direccion, estimulada, estimulante, out offsetMod, out necesario, consentRequeridoMod, tag);
		}

		public bool EsConsentidoConJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, out float offsetMod, out float necesario, float consentRequeridoMod = 1f, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			return EsConsentidoConJerarquia(contextos, ref emocionesValoresMods2, personalidad, tipo, direccion, estimulada, estimulante, out offsetMod, out necesario, consentRequeridoMod, tag);
		}

		public bool EsConsentidoConJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante)
		{
			float offsetMod;
			float necesario;
			return EsConsentidoConJerarquia(contextos, tipo, direccion, estimulada, estimulante, out offsetMod, out necesario);
		}

		public bool EsConsentidoConJerarquia(Contextos contextos, ref EmocionesFemeninasValues emocionesValoresMods, Personalidad Personalidad, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, out float offsetMod, out float necesario, float consentRequeridoMod = 1f, string tag = null)
		{
			necesario = Mathf.Clamp(ParaConJerarquia(contextos, this, tipo, direccion, estimulada, estimulante, ref emocionesValoresMods, Personalidad, tag) * consentRequeridoMod, 0f, float.MaxValue);
			float num = Mathf.Clamp(emocionesValoresMods.consentToHero * 100f, 0f, float.MaxValue);
			offsetMod = CalcularOffset(num, necesario);
			return num >= necesario;
		}

		public bool EsConsentidoSinJerarquia(Contextos contextos, ref EmocionesFemeninasValues emocionesValoresMods, Personalidad Personalidad, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, out float offsetMod, out float necesario, float consentRequeridoMod = 1f, string tag = null)
		{
			necesario = Mathf.Clamp(ParaSinJerarquia(contextos, this, tipo, direccion, estimulada, estimulante, ref emocionesValoresMods, Personalidad, tag) * consentRequeridoMod, 0f, float.MaxValue);
			float num = Mathf.Clamp(emocionesValoresMods.consentToHero * 100f, 0f, float.MaxValue);
			offsetMod = CalcularOffset(num, necesario);
			return num >= necesario;
		}

		public bool EsConsentidoSinJerarquiaSinMods(ref EmocionesFemeninasValues emocionesValoresMods, Personalidad Personalidad, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, out float offsetMod, out float necesario, float consentRequeridoMod = 1f, string tag = null)
		{
			necesario = Mathf.Clamp(ParaSinJerarquiaSinMods(tipo, direccion, estimulada, estimulante, ref emocionesValoresMods, Personalidad, tag) * consentRequeridoMod, 0f, float.MaxValue);
			float num = Mathf.Clamp(emocionesValoresMods.consentToHero * 100f, 0f, float.MaxValue);
			offsetMod = CalcularOffset(num, necesario);
			return num >= necesario;
		}

		public bool EsConsentidoConJerarquia(ICalculoDeInteracionEstimulanteDeParteEstimulante calculo, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null)
		{
			float offsetMod;
			float necesario;
			return EsConsentidoConJerarquia(Contextos.All, calculo.estimuloBasico.tipoDeEstimulo, calculo.estimuloBasico.tipo, calculo.estimuloBasico.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor), calculo.estimulanteParte, out offsetMod, out necesario, 1f, emocionesValoresMods, Personalidad, calculo.tag);
		}

		public bool EsConsentidoConJerarquia(ICalculoDeInteracionEstimulanteDeParteEstimulante calculo, out float offsetMod, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null)
		{
			float necesario;
			return EsConsentidoConJerarquia(Contextos.All, calculo.estimuloBasico.tipoDeEstimulo, calculo.estimuloBasico.tipo, calculo.estimuloBasico.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor), calculo.estimulanteParte, out offsetMod, out necesario, 1f, emocionesValoresMods, Personalidad, calculo.tag);
		}

		public bool EsConsentidoMaximoConJerarquia(ICalculoDeInteracionEstimulanteDeParteEstimulante calculo, out float offsetMod, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null)
		{
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			return EsConsentidoMaximoConJerarquia(ref emocionesValoresMods2, personalidad, calculo, out offsetMod);
		}

		public bool EsConsentidoMaximoConJerarquia(ref EmocionesFemeninasValues emocionesValoresMods, Personalidad Personalidad, ICalculoDeInteracionEstimulanteDeParteEstimulante calculo, out float offsetMod)
		{
			float num = 0f;
			for (int i = 0; i < calculo.estimuloBasico.partesDelCuerpoHumanoEstimuladas.Count; i++)
			{
				ParteDelCuerpoHumano estimulada = calculo.estimuloBasico.partesDelCuerpoHumanoEstimuladas[i];
				if (EsConsentidoConJerarquia(Contextos.All, ref emocionesValoresMods, Personalidad, calculo.estimuloBasico.tipoDeEstimulo, calculo.estimuloBasico.tipo, estimulada, calculo.estimulanteParte, out var offsetMod2, out var _, 1f, calculo.tag) && offsetMod2 > num)
				{
					num = offsetMod2;
				}
			}
			offsetMod = num;
			return offsetMod >= 1f;
		}

		public void ObtenerConsentidosConJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante, IList<ParteDelCuerpoHumano> resultado, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			IReadOnlyList<int> enumValoresInt = typeof(ParteDelCuerpoHumano).GetEnumValoresInt();
			for (int i = 0; i < enumValoresInt.Count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano = (ParteDelCuerpoHumano)enumValoresInt[i];
				if (EsConsentidoConJerarquia(contextos, ref emocionesValoresMods2, personalidad, tipo, direccion, parteDelCuerpoHumano, estimulante, out var _, out var _, 1f, tag))
				{
					resultado.Add(parteDelCuerpoHumano);
				}
			}
		}

		public void ObtenerConsentidosConJerarquia(Contextos contextos, IReadOnlyList<ParteDelCuerpoHumano> aEvaluar, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante, IList<ParteDelCuerpoHumano> resultado, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			for (int i = 0; i < aEvaluar.Count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano = aEvaluar[i];
				if (EsConsentidoConJerarquia(contextos, ref emocionesValoresMods2, personalidad, tipo, direccion, parteDelCuerpoHumano, estimulante, out var _, out var _, 1f, tag))
				{
					resultado.Add(parteDelCuerpoHumano);
				}
			}
		}

		public bool AlgunoConsentidoSinJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			float menorConsentNecesario;
			return AlgunoConsentidoSinJerarquia(contextos, tipo, direccion, estimulante, out menorConsentNecesario, emocionesValoresMods, Personalidad, tag);
		}

		public bool AlgunoConsentidoSinJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			float menorConsentNecesario;
			return AlgunoConsentidoSinJerarquia(contextos, tipo, direccion, out menorConsentNecesario, emocionesValoresMods, Personalidad, tag);
		}

		public bool AlgunoConsentidoSinJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante, out float menorConsentNecesario, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			menorConsentNecesario = MenorParaSinJerarquia(contextos, tipo, direccion, estimulante, ref emocionesValoresMods2, personalidad, out var _, tag);
			return emocionesValoresMods2.consentToHero * 100f >= menorConsentNecesario;
		}

		public bool AlgunoConsentidoSinJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, out float menorConsentNecesario, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			menorConsentNecesario = MenorParaSinJerarquia(contextos, tipo, direccion, null, ref emocionesValoresMods2, personalidad, out var _, tag);
			return emocionesValoresMods2.consentToHero * 100f >= menorConsentNecesario;
		}

		public bool TodosConsentidosSinJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			ParteDelCuerpoHumano mayorRequerimiento;
			float num = MayorParaSinJerarquia(contextos, tipo, direccion, null, ref emocionesValoresMods2, personalidad, out mayorRequerimiento, tag);
			return emocionesValoresMods2.consentToHero * 100f >= num;
		}

		public bool TodosConsentidosSinJerarquia(Contextos contextos, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			ParteDelCuerpoHumano mayorRequerimiento;
			float num = MayorParaSinJerarquia(contextos, tipo, direccion, estimulante, ref emocionesValoresMods2, personalidad, out mayorRequerimiento, tag);
			return emocionesValoresMods2.consentToHero * 100f >= num;
		}

		public bool TodosConsentidosConJerarquia(Contextos contextos, IReadOnlyList<ParteDelCuerpoHumano> estimuladas, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante, out float menosOffsetMod, out ParteDelCuerpoHumano menosConsentidaParte, out float? masNoConsentidaOffsetMod, out ParteDelCuerpoHumano? masNoConsentida, float consentRequeridoMod = 1f, EmocionesFemeninasValues? emocionesValoresMods = null, Personalidad Personalidad = null, string tag = null)
		{
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emos.ObtenerModsFemeninos();
			Personalidad personalidad = Personalidad ?? m_Personalidad;
			menosOffsetMod = 0f;
			menosConsentidaParte = ParteDelCuerpoHumano.pecho;
			masNoConsentidaOffsetMod = null;
			masNoConsentida = null;
			if (estimuladas.Count == 0)
			{
				Debug.LogError("cantidad de partes estimuladas deben ser mayor a zero", this);
				return true;
			}
			menosOffsetMod = float.MaxValue;
			for (int i = 0; i < estimuladas.Count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano = estimuladas[i];
				EsConsentidoConJerarquia(contextos, ref emocionesValoresMods2, personalidad, tipo, direccion, estimuladas[i], estimulante, out var offsetMod, out var _, consentRequeridoMod, tag);
				if (offsetMod < menosOffsetMod)
				{
					menosOffsetMod = offsetMod;
					menosConsentidaParte = parteDelCuerpoHumano;
				}
				if (offsetMod < 1f && (!masNoConsentidaOffsetMod.HasValue || offsetMod > masNoConsentidaOffsetMod.Value))
				{
					masNoConsentidaOffsetMod = offsetMod;
					masNoConsentida = parteDelCuerpoHumano;
				}
			}
			bool num = menosOffsetMod >= 1f;
			if (!num && !masNoConsentida.HasValue)
			{
				throw new InvalidOperationException("si no es consentido, DEBE haber masNoConsentido");
			}
			return num;
		}

		public static float CalcularOffset(float current, float necesario)
		{
			if (current < 0f)
			{
				current = 0f;
			}
			if (necesario < 0f)
			{
				necesario = 0f;
			}
			if (current == 0f && necesario == 0f)
			{
				return 1f;
			}
			if (necesario == 0f)
			{
				return current / 0.01f;
			}
			return current / necesario;
		}

		public static float NecesarioPorMapas(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular? parteEstimulante, FloatPorGrupoDicc concentNecesarioPorGrupo, PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo, float minConcent, ModifcadorDeIntervalo concentVsArousal = null, float? arousalMod = null, PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo = null, FloatPorGrupoDicc modConcentNecesarioPorGrupoPorParteEstimulante = null)
		{
			GrupoQueCompartenValores grupoDeParte = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parteEstimulada);
			float num = concentNecesarioPorGrupo[grupoDeParte].valor;
			float num2 = 1f;
			GrupoQueCompartenValores grupoQueCompartenValores = GrupoQueCompartenValores.None;
			if (mapaDeParteEstimulanteGrupo != null && parteEstimulante.HasValue)
			{
				grupoQueCompartenValores = mapaDeParteEstimulanteGrupo.GetGrupoDeParte(parteEstimulante.Value);
				if (modConcentNecesarioPorGrupoPorParteEstimulante != null)
				{
					num2 = modConcentNecesarioPorGrupoPorParteEstimulante[grupoQueCompartenValores].valor;
				}
			}
			if (concentVsArousal != null && arousalMod.HasValue)
			{
				num = concentVsArousal.ModificarSingle(num, arousalMod.Value);
				if (minConcent > 0f)
				{
					minConcent = concentVsArousal.ModificarSingle(minConcent, arousalMod.Value);
				}
			}
			num *= num2;
			return Mathf.Max(minConcent, num);
		}

		[Obsolete("no admite modificadores", true)]
		public static float MenorNecesarioPorMapas(FloatPorGrupoDicc concentNecesarioPorGrupo, float minConcent, ModifcadorDeIntervalo concentVsArousal = null, float? arousalMod = null, PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo = null, FloatPorGrupoDicc modConcentNecesarioPorGrupoPorParteEstimulante = null, ParteQuePuedeEstimular? parteEstimulante = null)
		{
			float num = concentNecesarioPorGrupo.ObtenerMenorValor(1f);
			float num2 = 1f;
			if (mapaDeParteEstimulanteGrupo != null)
			{
				if (parteEstimulante.HasValue)
				{
					GrupoQueCompartenValores grupoDeParte = mapaDeParteEstimulanteGrupo.GetGrupoDeParte(parteEstimulante.Value);
					if (modConcentNecesarioPorGrupoPorParteEstimulante != null)
					{
						num2 = modConcentNecesarioPorGrupoPorParteEstimulante[grupoDeParte].valor;
					}
				}
				else if (modConcentNecesarioPorGrupoPorParteEstimulante != null)
				{
					num2 = modConcentNecesarioPorGrupoPorParteEstimulante.ObtenerMenorValor(1f);
				}
			}
			if (concentVsArousal != null && arousalMod.HasValue)
			{
				num = concentVsArousal.ModificarSingle(num, arousalMod.Value);
			}
			num *= num2;
			return Mathf.Max(minConcent, num);
		}

		[Obsolete("no admite modificadores", true)]
		public static float MayorNecesarioPorMapas(FloatPorGrupoDicc concentNecesarioPorGrupo, float minConcent, ModifcadorDeIntervalo concentVsArousal = null, float? arousalMod = null, PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo = null, FloatPorGrupoDicc modConcentNecesarioPorGrupoPorParteEstimulante = null, ParteQuePuedeEstimular? parteEstimulante = null)
		{
			float num = concentNecesarioPorGrupo.ObtenerMayorValor(1f);
			float num2 = 1f;
			if (mapaDeParteEstimulanteGrupo != null)
			{
				if (parteEstimulante.HasValue)
				{
					GrupoQueCompartenValores grupoDeParte = mapaDeParteEstimulanteGrupo.GetGrupoDeParte(parteEstimulante.Value);
					if (modConcentNecesarioPorGrupoPorParteEstimulante != null)
					{
						num2 = modConcentNecesarioPorGrupoPorParteEstimulante[grupoDeParte].valor;
					}
				}
				else if (modConcentNecesarioPorGrupoPorParteEstimulante != null)
				{
					num2 = modConcentNecesarioPorGrupoPorParteEstimulante.ObtenerMayorValor(1f);
				}
			}
			if (concentVsArousal != null && arousalMod.HasValue)
			{
				num = concentVsArousal.ModificarSingle(num, arousalMod.Value);
			}
			num *= num2;
			return Mathf.Max(minConcent, num);
		}
	}
}
