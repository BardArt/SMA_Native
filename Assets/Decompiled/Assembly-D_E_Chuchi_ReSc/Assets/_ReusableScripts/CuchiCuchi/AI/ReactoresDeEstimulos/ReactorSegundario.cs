using System;
using System.Collections;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public abstract class ReactorSegundario : AplicableCustomMonobehaviour
	{
		[Serializable]
		public class BaseConfig
		{
			public float minCoolDownGeneral;

			[Tooltip("si ya algun calculo no fue valido, ya no se intentara reaccionar mas en el current frame")]
			public bool unIntentoDeReaccionPorFrame;

			public UnIntentoEnFrameTipo unIntentoEnFrameTipo;

			[Tooltip("solo puede reaccionar una vez en un frame? false para varias reacciones en un mismo frame")]
			public bool unaSolaReaccionPorFrame = true;

			public float coolDownGeneral = 0.1f;

			[Header("Probabilidad")]
			[Range(0f, 100f)]
			public float probabilidadPorSegundo = 10f;

			[Tooltip("Util para reactores q solo tienen un chance de reaccionar ej session termina/comienza")]
			public bool probabilidadEsSoloUnoFrame;

			[Tooltip("si se cumple el segundo de probabilidad y no ha sido proc, se usa probabilidad cruda, hace la porbabilidad por segundo mas acertada")]
			public bool probabilidadUsarNuevoMetodo;

			[Header("Prioridad")]
			public Prioridad prioridad;

			[Tooltip("entre la Prioridad, se organizan segun este numero, mayor es primero")]
			public int prioridadEspecifica;
		}

		public enum UnIntentoEnFrameTipo
		{
			despuesDeArgumentoValido,
			antesDeArgumentoValido
		}

		public enum Prioridad
		{
			normal,
			baja,
			alta,
			muyBaja,
			muyAlta,
			extraBaja,
			extraAlta
		}

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastCoolDownMod = 1f;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastProbabilidadPorSegundoMod = 1f;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastProcTimeChance;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastTickChance = 1f;

		[ReadOnlyUI]
		[SerializeField]
		protected bool m_lastReaccionResult;

		[ReadOnlyUI]
		[SerializeField]
		protected int m_lastReaccionFrame;

		private float m_ultimaReaccionTiempo = float.MinValue;

		protected float nextCoolDownMod = 1f;

		private ForcedUpdateId m_lastUpdate;

		public bool debugLog;

		public bool debugLogReaccionado;

		public BaseConfig baseConfig = new BaseConfig();

		protected CoolDown m_CoolDownGeneral;

		protected CoolDown m_MinCoolDownGeneral;

		public const double maxMod = 100000.0;

		public const double maxPrioridad = 1000000000.0;

		public const double maxPrioridadTotal = 100000000000000.0;

		public float tiempoDesdeLaUltimaReaccion => Time.time - m_ultimaReaccionTiempo;

		public int lastReaccionFrame => m_lastReaccionFrame;

		public bool lastReaccionResult => m_lastReaccionResult;

		public static void GetEstadoConMasEstimuloTotal(ICalculoDeEstimulo calculo, out UmbralBasico.Estado estado)
		{
			if (calculo is ICalculoDeEstimuloConEstado { cantidadDeEstados: not 0 } calculoDeEstimuloConEstado)
			{
				if (calculoDeEstimuloConEstado.esSingleEstado)
				{
					calculoDeEstimuloConEstado.GetSingleEstado(out estado);
					return;
				}
				int index = -1;
				float num = float.MinValue;
				for (int i = 0; i < calculoDeEstimuloConEstado.cantidadDeEstados; i++)
				{
					calculoDeEstimuloConEstado.GetEstadoCopia(i, out var estado2);
					float estimulacionGeneradaTotal = estado2.estimulacionGeneradaTotal;
					if (estimulacionGeneradaTotal > num)
					{
						index = i;
						num = estimulacionGeneradaTotal;
					}
				}
				calculoDeEstimuloConEstado.GetEstadoCopia(index, out estado);
			}
			else
			{
				estado = default(UmbralBasico.Estado);
			}
		}

		public static void GetEstadoConMasEstimuloEnFrame(ICalculoDeEstimulo calculo, out UmbralBasico.Estado estado)
		{
			if (calculo is ICalculoDeEstimuloConEstado { cantidadDeEstados: not 0 } calculoDeEstimuloConEstado)
			{
				if (calculoDeEstimuloConEstado.esSingleEstado)
				{
					calculoDeEstimuloConEstado.GetSingleEstado(out estado);
					return;
				}
				int index = -1;
				float num = float.MinValue;
				for (int i = 0; i < calculoDeEstimuloConEstado.cantidadDeEstados; i++)
				{
					calculoDeEstimuloConEstado.GetEstadoCopia(i, out var estado2);
					float estimulacionGeneradaEnFrame = estado2.estimulacionGeneradaEnFrame;
					if (estimulacionGeneradaEnFrame > num)
					{
						index = i;
						num = estimulacionGeneradaEnFrame;
					}
				}
				calculoDeEstimuloConEstado.GetEstadoCopia(index, out estado);
			}
			else
			{
				estado = default(UmbralBasico.Estado);
			}
		}

		public static ParteDelCuerpoHumano PartePrincipalEstimulada(ICalculoDeInteracionEstimulante calculo, bool usarInvertido)
		{
			return calculo.PartePrincipalEstimulada(usarInvertido);
		}

		public static ParteDelCuerpoHumano PartePrincipalEstimulada(ICalculoDeEstimulo calculo, InteracionEstimulanteBasica estimulo)
		{
			return calculo.PartePrincipalEstimulada(estimulo);
		}

		public static PrioridadDeParteDelCuerpoHumanoContexto PrioridadContexto(ICalculoDeEstimulo calculo)
		{
			return calculo.PrioridadContexto();
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_CoolDownGeneral = new CoolDown(baseConfig.coolDownGeneral, 0.05f);
			m_MinCoolDownGeneral = new CoolDown(baseConfig.minCoolDownGeneral);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Prioridad prioridad = baseConfig.prioridad;
			if ((uint)prioridad > 6u)
			{
				Debug.LogError("Prioridad mal configurada: " + baseConfig.prioridad.ToString() + " no es una prioridad valida.", this);
			}
		}

		protected bool proc(float mod = 1f)
		{
			if (baseConfig.probabilidadEsSoloUnoFrame && baseConfig.probabilidadUsarNuevoMetodo)
			{
				Debug.LogException(new NotSupportedException("No se puede usar nuevo metodo y ademas probabilidad por un solo frame"), this);
				baseConfig.probabilidadUsarNuevoMetodo = false;
			}
			float num = (m_lastTickChance = Mathf.Clamp(baseConfig.probabilidadPorSegundo * mod, 0f, 100f));
			if (num >= 100f)
			{
				return true;
			}
			if (!baseConfig.probabilidadEsSoloUnoFrame)
			{
				if (baseConfig.probabilidadUsarNuevoMetodo)
				{
					float value = Time.time - m_lastProcTimeChance;
					float num2 = ((baseConfig.coolDownGeneral < 1f) ? baseConfig.coolDownGeneral : 1f);
					if (Mathf.Clamp(value, 0f, num2) == num2)
					{
						m_lastTickChance = num * num2;
						m_lastProcTimeChance = Time.time;
					}
					else
					{
						m_lastTickChance *= Time.deltaTime;
					}
				}
				else
				{
					m_lastTickChance *= Time.deltaTime;
				}
			}
			if (m_lastTickChance >= 100f)
			{
				return true;
			}
			if (m_lastTickChance <= 0f)
			{
				return false;
			}
			float num3 = UnityEngine.Random.value * 100f;
			return m_lastTickChance > num3;
		}

		public abstract bool ReactorPadrePuedeReaccionar(ReactorPadre padre, object arg, out bool negarTodos);

		public static int PrioridadParcer(ICalculoDeEstimulo calculo, Prioridad prioridadDeReacctor, double mod = 1.0)
		{
			double num = 1.0;
			switch (prioridadDeReacctor)
			{
			case Prioridad.baja:
				num = 0.800000011920929;
				break;
			case Prioridad.alta:
				num = 1.2000000476837158;
				break;
			case Prioridad.muyBaja:
				num = 0.6000000238418579;
				break;
			case Prioridad.muyAlta:
				num = 1.399999976158142;
				break;
			case Prioridad.extraBaja:
				num = 0.4000000059604645;
				break;
			case Prioridad.extraAlta:
				num = 1.600000023841858;
				break;
			default:
				throw new ArgumentOutOfRangeException(prioridadDeReacctor.ToString());
			case Prioridad.normal:
				break;
			}
			return PrioridadParcer(calculo, num * mod);
		}

		public static int PrioridadParcer(ICalculoDeEstimulo calculo, double mod = 1.0)
		{
			if (calculo == null)
			{
				return 0;
			}
			mod = calculo.tipo switch
			{
				TipoDeCalculoDeEstimulo.None => mod * 0.0, 
				TipoDeCalculoDeEstimulo.frame => mod * 1.0, 
				TipoDeCalculoDeEstimulo.sesionComienza => mod * 1.2, 
				TipoDeCalculoDeEstimulo.sesionEnCurso => mod * 1.1, 
				TipoDeCalculoDeEstimulo.sesionTermina => mod * 1.3, 
				_ => throw new ArgumentOutOfRangeException(calculo.tipo.ToString()), 
			};
			if (calculo.producidoPor == null)
			{
				return PrioridadParcer(calculo.prioridad, mod);
			}
			mod = calculo.producidoPor.tipo switch
			{
				TipoDeCalculadorDeEstimulo.None => mod * 0.0, 
				TipoDeCalculadorDeEstimulo.frame => mod * 1.0, 
				TipoDeCalculadorDeEstimulo.sesionEspecifica => mod * 1.25, 
				TipoDeCalculadorDeEstimulo.sesionEspecificaDe => mod * 1.5, 
				TipoDeCalculadorDeEstimulo.sesionGeneral => mod * 1.1, 
				TipoDeCalculadorDeEstimulo.sesionGeneralDe => mod * 1.2, 
				TipoDeCalculadorDeEstimulo.sesionGeneralDeTipoDeCualquierEmocion => mod * 1.05, 
				_ => throw new ArgumentOutOfRangeException(calculo.producidoPor.tipo.ToString()), 
			};
			return PrioridadParcer(calculo.prioridad * calculo.producidoPor.prioridad, mod);
		}

		private static int PrioridadParcer(double prioridad, double mod = 1.0)
		{
			if (mod > 100000.0)
			{
				Debug.LogWarning("Mod de prioridad es demaciado alto");
			}
			if (prioridad > 1000000000.0)
			{
				Debug.LogWarning("Prioridad es demaciado alto");
			}
			double value = MathfExtension.InverseLerp(0.0, 100000000000000.0, prioridad * mod);
			value = MathfExtension.Clamp01(value);
			return (int)MathfExtension.Lerp(0.0, 1234567890.0, value);
		}

		public virtual bool Reaccionar(object arg)
		{
			OnArgumentoReaccionando(arg);
			bool flag = false;
			try
			{
				if (arg is IList list)
				{
					for (int i = 0; i < list.Count; i++)
					{
						object arg2 = list[i];
						if (PuedeReaccionar(arg2))
						{
							flag = Reacc(arg2);
							return flag;
						}
					}
					return flag;
				}
				if (PuedeReaccionar(arg))
				{
					flag = Reacc(arg);
					return flag;
				}
				return flag;
			}
			finally
			{
				m_lastReaccionFrame = Time.frameCount;
				m_lastReaccionResult = flag;
				OnArgumentoReaccionado(arg, flag);
			}
		}

		protected virtual void OnArgumentoReaccionando(object arg)
		{
		}

		protected virtual void OnArgumentoReaccionado(object arg, bool resultado)
		{
		}

		protected bool PuedeReaccionar(object arg)
		{
			if (debugLog)
			{
				MonoBehaviour.print("********Reaccionando: " + base.name + " de type: " + GetType().Name + " a calculo de tipo: " + ((arg != null) ? arg.GetType().Name : "NULL"));
				MonoBehaviour.print("DataDeArgumento:\n" + JsonUtility.ToJson(arg, prettyPrint: true));
			}
			if (!base.isActiveAndEnabled || !base.gameObject.activeInHierarchy)
			{
				if (debugLog)
				{
					MonoBehaviour.print("Sin Reaccion: deshabilidato***");
				}
				return false;
			}
			if (baseConfig.unIntentoDeReaccionPorFrame && m_lastUpdate.IsCurrent())
			{
				if (debugLog)
				{
					MonoBehaviour.print("Sin Reaccion: solo un intento por frame***");
				}
				return false;
			}
			if (baseConfig.unIntentoEnFrameTipo == UnIntentoEnFrameTipo.antesDeArgumentoValido)
			{
				m_lastUpdate = ForcedUpdateId.current;
			}
			if (!ArgumentoEsValido(arg))
			{
				if (debugLog)
				{
					MonoBehaviour.print("Sin Reaccion: argumento no fue valido********");
				}
				return false;
			}
			if (baseConfig.unIntentoEnFrameTipo == UnIntentoEnFrameTipo.despuesDeArgumentoValido)
			{
				m_lastUpdate = ForcedUpdateId.current;
			}
			if (!IsProcReactor(arg))
			{
				if (debugLog)
				{
					MonoBehaviour.print("Sin Reaccion: no hubo suerte no proc***");
				}
				return false;
			}
			if (IsOnCoolDown(arg))
			{
				if (debugLog)
				{
					MonoBehaviour.print("Sin Reaccion: en CoolDown***");
				}
				return false;
			}
			return true;
		}

		protected bool Reacc(object arg)
		{
			bool flag = ReaccionarArgumento(arg);
			if (debugLog)
			{
				MonoBehaviour.print("Reaccion termino, resultado fue : " + flag + "********");
				MonoBehaviour.print("DataDeArgumento:\n" + JsonUtility.ToJson(arg, prettyPrint: true));
				MonoBehaviour.print("********");
			}
			PostReaccion(flag, arg);
			return flag;
		}

		protected void PostReaccion(bool resultado, object arg)
		{
			if (resultado)
			{
				m_ultimaReaccionTiempo = Time.time;
				m_CoolDownGeneral.ApplyNextModed(baseConfig.coolDownGeneral, nextCoolDownMod);
				m_MinCoolDownGeneral.ApplyNext(baseConfig.minCoolDownGeneral);
				nextCoolDownMod = 1f;
				if (debugLogReaccionado)
				{
					Debug.Log(base.name + ": Reacciono\n" + JsonUtility.ToJson(arg, prettyPrint: true), this);
				}
			}
			Reaccionado(resultado);
		}

		public virtual void ApplyCoolDown()
		{
			m_CoolDownGeneral.ApplyNextModed(baseConfig.coolDownGeneral, nextCoolDownMod);
			m_MinCoolDownGeneral.ApplyNext(baseConfig.minCoolDownGeneral);
			nextCoolDownMod = 1f;
		}

		protected virtual void Reaccionado(bool resultado)
		{
		}

		protected abstract bool ArgumentoEsValido(object arg);

		protected abstract bool ReaccionarArgumento(object arg);

		protected abstract float CoolDownModificador(object arg);

		protected abstract float ProbabilidadPorSegundoModificador(object arg);

		protected virtual bool IsOnCoolDown(object arg)
		{
			if (m_MinCoolDownGeneral.IsOn())
			{
				return true;
			}
			float mod = (m_lastCoolDownMod = CoolDownModificador(arg));
			return m_CoolDownGeneral.IsOn(mod);
		}

		protected bool IsProcReactor(object arg)
		{
			if (proc(m_lastProbabilidadPorSegundoMod = ProbabilidadPorSegundoModificador(arg)))
			{
				m_lastProcTimeChance = Time.time;
				return true;
			}
			return false;
		}
	}
}
