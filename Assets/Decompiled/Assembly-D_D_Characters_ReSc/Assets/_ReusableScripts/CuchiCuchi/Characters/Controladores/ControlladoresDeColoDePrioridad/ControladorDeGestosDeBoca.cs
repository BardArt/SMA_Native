using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets._ReusableScripts.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.ControlladoresDeColoDePrioridad
{
	public class ControladorDeGestosDeBoca : ControllerColaDePrioridadBase<ControladorDeGestosDeBoca.Stado, ControladorDeGestosDeBoca.Orden, ControladorDeGestosDeBoca.Colas, ControladorDeGestosDeBoca, int>, IControladorDeGestosDeBoca, IControllerColaDePrioridad
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public Func<bool> puedeContinuarEjecutandose;

			public readonly TiposDeGestosDeBoca tipoDeGesto;

			[ReadOnlyUI]
			[SerializeField]
			private TiposDeGestosDeBoca m_tipoDeGestoDebug;

			public float weight;

			public float inVelocityMod = 1f;

			public float outVelocityMod = 1f;

			[SerializeField]
			[ReadOnlyUI]
			private List<string> m_enUso = new List<string>();

			[NonSerialized]
			private HashSet<string> m_enUsoSet = new HashSet<string>();

			private List<string> enNoUso = new List<string>();

			private Configuraciones.Par m_config;

			public IReadOnlyCollection<string> enUso => m_enUsoSet;

			public Orden(TiposDeGestosDeBoca tipoDeGesto, float weight, Func<bool> puedeContinuarEjecutandose, float InVelocityMod, float OutVelocityMod, int tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				m_tipoDeGestoDebug = (this.tipoDeGesto = tipoDeGesto);
				this.weight = weight;
				inVelocityMod = InVelocityMod;
				outVelocityMod = OutVelocityMod;
				this.puedeContinuarEjecutandose = puedeContinuarEjecutandose;
			}

			protected override void OnDetenidaPorUsuario(ControladorDeGestosDeBoca dataUpdate)
			{
			}

			protected override bool OnTerminando(ControladorDeGestosDeBoca dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				return UpdateModificadores(dataUpdate, 0f, aumentando: false);
			}

			protected override void OnTerminada(ControladorDeGestosDeBoca dataUpdate, bool abruptamente)
			{
				m_config = null;
				m_enUso.Clear();
				m_enUsoSet.Clear();
				enNoUso.Clear();
			}

			protected override void OnStart(ControladorDeGestosDeBoca dataUpdate)
			{
				m_config = dataUpdate.m_config.pares.FirstOrDefault((Configuraciones.Par c) => c.tipo == tipoDeGesto);
				if (m_config == null)
				{
					Debug.LogException(new ArgumentNullException("config", "config null reference."), dataUpdate);
					return;
				}
				foreach (KeyValuePair<string, Func<ModificadoresBase<float>, float>> item in ModificadoresBase<float>.getterDeField)
				{
					if (item.Value(m_config.config) != 0f && m_enUsoSet.Add(item.Key))
					{
						m_enUso.Add(item.Key);
					}
					else
					{
						enNoUso.Add(item.Key);
					}
				}
			}

			protected override bool UpdateOrden(ControladorDeGestosDeBoca dataUpdate, bool esPrimerUpdate)
			{
				if (m_enUso == null || m_enUso.Count == 0)
				{
					return false;
				}
				if (Termino() || (puedeContinuarEjecutandose != null && !puedeContinuarEjecutandose()))
				{
					return false;
				}
				DisminuirPrioridadAcumulativaDelta(0.02f);
				UpdateModificadores(dataUpdate, weight, aumentando: true);
				return true;
			}

			private bool UpdateModificadores(ControladorDeGestosDeBoca dataUpdate, float w, bool aumentando)
			{
				try
				{
					bool r = true;
					if (m_enUso.Count == 0)
					{
						return r;
					}
					float velocidad = (aumentando ? (dataUpdate.m_modificableDeVelocidadDeEjeccion.ModificarValor(dataUpdate.defaultVelocidadDeEjecucion) * inVelocityMod) : (dataUpdate.m_modificableDeVelocidadDeDetencion.ModificarValor(dataUpdate.defaultVelocidadDeDetencion) * outVelocityMod));
					float outPower = (aumentando ? dataUpdate.defaultSmoothOutPowerDeEjecucion : dataUpdate.defaultSmoothOutPowerDetencion);
					float smoothStartMod = (aumentando ? dataUpdate.defaultStartSmoothEjecucionMod : dataUpdate.defaultStartSmoothDetencionMod);
					for (int i = 0; i < m_enUso.Count; i++)
					{
						string key = m_enUso[i];
						float configTarget = ModificadoresBase<float>.getterDeField[key](m_config.config);
						LerpToV2(ModificadoresBase<ModificadorDeFloat>.getterDeField[key](dataUpdate.m_Modificadores), configTarget, w, aumentando, velocidad, outPower, smoothStartMod, ref r);
					}
					return r;
				}
				finally
				{
					bool r2 = true;
					for (int j = 0; j < enNoUso.Count; j++)
					{
						string key2 = enNoUso[j];
						LerpToV2(ModificadoresBase<ModificadorDeFloat>.getterDeField[key2](dataUpdate.m_Modificadores), 100f, 0f, aumentando: false, dataUpdate.defaultVelocidadDeEjecucion * inVelocityMod, dataUpdate.defaultSmoothOutPowerDeEjecucion, dataUpdate.defaultStartSmoothEjecucionMod, ref r2);
					}
				}
			}

			public static void LerpToV2(ModificadorDeFloat modificador, float configTarget, float w, bool aumentando, float velocidad, float outPower, float smoothStartMod, ref bool r)
			{
				float valor = modificador.valor.valor;
				float num = configTarget * w;
				float value = (aumentando ? (num - valor) : (valor - num));
				float a = (aumentando ? 0f : configTarget);
				float b = (aumentando ? num : 0f);
				float f = MathfExtension.InverseLerpUnclamped(a, b, value);
				f = Mathf.Clamp01(Mathf.Abs(f));
				f = (aumentando ? f : (1f - f));
				float x = Mathf.InverseLerp(0f, smoothStartMod, f);
				x = x.OutPow(outPower);
				x = Mathf.Max(0.01f, x);
				float num2 = Mathf.MoveTowards(valor, num, velocidad * Mathf.Abs(configTarget) * Time.deltaTime * x);
				r = r && Mathf.Approximately(num2, num);
				modificador.valor.valor = num2;
			}

			[Obsolete]
			private static float LerpTo(float startSmooth, float target, float current, float velocidad)
			{
				float value = Mathf.Abs(current - target);
				float b = Mathf.InverseLerp(0f, startSmooth, value).OutPow(3f);
				MonoBehaviour.print("sM:" + b);
				b = Mathf.Max(0.01f, b);
				return Mathf.MoveTowards(current, target, velocidad * b * Time.deltaTime);
			}
		}

		public sealed class Colas : ColasBase
		{
		}

		public sealed class Stado : StadoBase
		{
		}

		[Serializable]
		public abstract class ModificadoresBase<T>
		{
			private static Func<ModificadoresBase<T>, T>[] m_getters;

			private static Dictionary<string, Func<ModificadoresBase<T>, T>> m_getterDeField;

			[SerializeField]
			protected T m_modificadorAperturaDeJaw;

			[SerializeField]
			protected T m_modificadorRotationDeBaseDeLengua;

			[SerializeField]
			protected T m_modificadorShapeMouthOpen;

			[SerializeField]
			protected T m_modificadorShapeJawMoveD;

			[SerializeField]
			protected T m_modificadorShapeExplosive;

			[SerializeField]
			protected T m_modificadorShapeLipsOpen;

			[SerializeField]
			protected T m_modificadorShapeLipsWiden;

			[SerializeField]
			protected T m_modificadorShapeTight;

			[SerializeField]
			protected T m_modificadorShapeTongueOut;

			[SerializeField]
			protected T m_modificadorShapeTongueNarrow;

			[SerializeField]
			protected T m_modificadorDentalLip;

			[SerializeField]
			protected T m_modificadorSuckPose;

			public static IReadOnlyList<Func<ModificadoresBase<T>, T>> getters => m_getters;

			public static IReadOnlyDictionary<string, Func<ModificadoresBase<T>, T>> getterDeField => m_getterDeField;

			public T modificadorAperturaDeJaw
			{
				get
				{
					return m_modificadorAperturaDeJaw;
				}
				set
				{
					m_modificadorAperturaDeJaw = value;
				}
			}

			public T modificadorRotationDeBaseDeLengua
			{
				get
				{
					return m_modificadorRotationDeBaseDeLengua;
				}
				set
				{
					m_modificadorRotationDeBaseDeLengua = value;
				}
			}

			public T modificadorShapeMouthOpen
			{
				get
				{
					return m_modificadorShapeMouthOpen;
				}
				set
				{
					m_modificadorShapeMouthOpen = value;
				}
			}

			public T modificadorShapeJawMoveD
			{
				get
				{
					return m_modificadorShapeJawMoveD;
				}
				set
				{
					m_modificadorShapeJawMoveD = value;
				}
			}

			public T modificadorShapeExplosive
			{
				get
				{
					return m_modificadorShapeExplosive;
				}
				set
				{
					m_modificadorShapeExplosive = value;
				}
			}

			public T modificadorShapeLipsOpen
			{
				get
				{
					return m_modificadorShapeLipsOpen;
				}
				set
				{
					m_modificadorShapeLipsOpen = value;
				}
			}

			public T modificadorShapeLipsWiden
			{
				get
				{
					return m_modificadorShapeLipsWiden;
				}
				set
				{
					m_modificadorShapeLipsWiden = value;
				}
			}

			public T modificadorShapeTight
			{
				get
				{
					return m_modificadorShapeTight;
				}
				set
				{
					m_modificadorShapeTight = value;
				}
			}

			public T modificadorShapeTongueOut
			{
				get
				{
					return m_modificadorShapeTongueOut;
				}
				set
				{
					m_modificadorShapeTongueOut = value;
				}
			}

			public T modificadorShapeTongueNarrow
			{
				get
				{
					return m_modificadorShapeTongueNarrow;
				}
				set
				{
					m_modificadorShapeTongueNarrow = value;
				}
			}

			public T modificadorDentalLip
			{
				get
				{
					return m_modificadorDentalLip;
				}
				set
				{
					m_modificadorDentalLip = value;
				}
			}

			public T modificadorSuckPose
			{
				get
				{
					return m_modificadorSuckPose;
				}
				set
				{
					m_modificadorSuckPose = value;
				}
			}

			static ModificadoresBase()
			{
				PropertyInfo[] properties = typeof(ModificadoresBase<T>).GetProperties(BindingFlags.Instance | BindingFlags.Public);
				if (properties.Length == 0)
				{
					Debug.LogError("No se encontrador porpiedades en " + typeof(ModificadoresBase<T>).Name);
				}
				m_getters = new Func<ModificadoresBase<T>, T>[properties.Length];
				m_getterDeField = new Dictionary<string, Func<ModificadoresBase<T>, T>>(properties.Length);
				for (int i = 0; i < properties.Length; i++)
				{
					PropertyInfo propertyInfo = properties[i];
					Func<ModificadoresBase<T>, T> func = (Func<ModificadoresBase<T>, T>)Delegate.CreateDelegate(typeof(Func<ModificadoresBase<T>, T>), propertyInfo.GetMethod);
					m_getters[i] = func;
					m_getterDeField.Add(propertyInfo.Name, func);
				}
			}
		}

		[Serializable]
		public class Modificadores : ModificadoresBase<ModificadorDeFloat>
		{
		}

		[Serializable]
		public class Configuraciones
		{
			[Serializable]
			public class Par
			{
				public TiposDeGestosDeBoca tipo;

				public ConfigDeTipo config;
			}

			[Serializable]
			public class ConfigDeTipo : ModificadoresBase<float>
			{
			}

			[Serializable]
			public class MaxValues : ModificadoresBase<float>
			{
			}

			[CoolArrayItem]
			[SerializeField]
			private Par[] m_pares;

			public IReadOnlyList<Par> pares => m_pares;

			public Configuraciones()
			{
				m_pares = new Par[17]
				{
					new Par
					{
						tipo = TiposDeGestosDeBoca.sorprender,
						config = new ConfigDeTipo
						{
							modificadorAperturaDeJaw = 10f,
							modificadorShapeMouthOpen = 100f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.aplanarApretando,
						config = new ConfigDeTipo
						{
							modificadorShapeJawMoveD = 90f,
							modificadorShapeExplosive = 90f,
							modificadorShapeLipsWiden = 30f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.morderLabio,
						config = new ConfigDeTipo
						{
							modificadorDentalLip = 100f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.pico,
						config = new ConfigDeTipo
						{
							modificadorShapeTight = 80f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.sorpresaConLengua,
						config = new ConfigDeTipo
						{
							modificadorAperturaDeJaw = 9f,
							modificadorRotationDeBaseDeLengua = -5f,
							modificadorShapeMouthOpen = 100f,
							modificadorShapeTongueOut = 150f,
							modificadorShapeTongueNarrow = -80f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.sorpresaConLenguaExtrema,
						config = new ConfigDeTipo
						{
							modificadorAperturaDeJaw = 15f,
							modificadorRotationDeBaseDeLengua = -6f,
							modificadorShapeMouthOpen = 120f,
							modificadorShapeTongueOut = 200f,
							modificadorShapeTongueNarrow = -70f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.deseoOralSmall,
						config = new ConfigDeTipo
						{
							modificadorAperturaDeJaw = 8f,
							modificadorSuckPose = 0.6f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.deseoOralNormal,
						config = new ConfigDeTipo
						{
							modificadorAperturaDeJaw = 15f,
							modificadorSuckPose = 0.25f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.deseoOralBig,
						config = new ConfigDeTipo
						{
							modificadorAperturaDeJaw = 25f,
							modificadorSuckPose = 0.15f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.deseoOralMoster,
						config = new ConfigDeTipo
						{
							modificadorAperturaDeJaw = 37f,
							modificadorSuckPose = 0.1f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.suck,
						config = new ConfigDeTipo
						{
							modificadorSuckPose = 1f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.abrirLabios,
						config = new ConfigDeTipo
						{
							modificadorAperturaDeJaw = 2f,
							modificadorShapeLipsOpen = 50f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.exclamar_A,
						config = new ConfigDeTipo
						{
							modificadorAperturaDeJaw = 4f,
							modificadorShapeLipsOpen = 10f,
							modificadorShapeTight = 30f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.exclamar_O,
						config = new ConfigDeTipo
						{
							modificadorAperturaDeJaw = 4f,
							modificadorShapeTight = 60f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.exclamar_A_Extrema,
						config = new ConfigDeTipo
						{
							modificadorAperturaDeJaw = 8f,
							modificadorShapeLipsOpen = 15f,
							modificadorShapeTight = 40f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.exclamar_O_Extrema,
						config = new ConfigDeTipo
						{
							modificadorAperturaDeJaw = 9f,
							modificadorShapeTight = 65f
						}
					},
					new Par
					{
						tipo = TiposDeGestosDeBoca.examinarBoca,
						config = new ConfigDeTipo
						{
							modificadorAperturaDeJaw = 30f,
							modificadorRotationDeBaseDeLengua = -9f,
							modificadorShapeMouthOpen = 50f,
							modificadorShapeTongueOut = 200f,
							modificadorShapeTongueNarrow = -25f
						}
					}
				};
			}
		}

		public bool ignorarOrdenes;

		public float defaultVelocidadDeEjecucion = 8f;

		public float defaultVelocidadDeDetencion = 5f;

		public float defaultSmoothOutPowerDeEjecucion = 0.75f;

		public float defaultSmoothOutPowerDetencion = 3f;

		[Range(0f, 1f)]
		public float defaultStartSmoothEjecucionMod = 0.666f;

		[Range(0f, 1f)]
		public float defaultStartSmoothDetencionMod = 1f;

		[SerializeField]
		private Modificadores m_Modificadores = new Modificadores();

		[SerializeField]
		private Configuraciones m_config = new Configuraciones();

		[ReadOnlyUI]
		[SerializeField]
		private string[] m_todosLosMods;

		private ModificableDeFloat m_modificableDeVelocidadDeEjeccion = new ModificableDeFloat(1f);

		private ModificableDeFloat m_modificableDeVelocidadDeDetencion = new ModificableDeFloat(1f);

		private ModificableDeBool m_modificableIgnorarOrdenes = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		[Header("***Debbuging")]
		[SerializeField]
		private TiposDeGestosDeBoca m_gestuarDebug;

		[SerializeField]
		private float m_duracionDebug = 3f;

		[SerializeField]
		private float m_weightDebug = 1f;

		[SerializeField]
		private float m_inVelModDebug = 1f;

		[SerializeField]
		private float m_outVelModDebug = 1f;

		protected override int cantidadDeEstados => 1;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.lateUpdate3;

		public ModificableDeFloat modificableDeVelocidadDeEjeccion => m_modificableDeVelocidadDeEjeccion;

		public ModificableDeFloat modificableDeVelocidadDeDetencion => m_modificableDeVelocidadDeDetencion;

		public ModificableDeBool modificableIgnorarOrdenes => m_modificableIgnorarOrdenes;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			ControladorDeJawV2 componentEnRoot = this.GetComponentEnRoot<ControladorDeJawV2>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("m_controlladorDeJaw", "m_controlladorDeJaw null reference.");
			}
			if (componentEnRoot.isStared)
			{
				throw new InvalidOperationException();
			}
			componentEnRoot.stared += M_controlladorDeJaw_stared;
			IControladorDeAnimationBlendShapes obj = this.GetComponentEnRoot<IControladorDeAnimationBlendShapes>() ?? throw new ArgumentNullException("m_controlladorDeShapes", "m_controlladorDeShapes null reference.");
			if (obj.isStared)
			{
				throw new InvalidOperationException();
			}
			obj.stared += M_controlladorDeShapes_stared;
			IControladorDeBaseDeLengua obj2 = this.GetComponentEnRoot<IControladorDeBaseDeLengua>() ?? throw new ArgumentNullException("m_IControladorDeBaseDeLengua", "m_IControladorDeBaseDeLengua null reference.");
			if (obj2.isStared)
			{
				throw new InvalidOperationException();
			}
			obj2.stared += M_IControladorDeBaseDeLengua_stared;
			LabiosSuckPose componentEnRoot2 = this.GetComponentEnRoot<LabiosSuckPose>();
			if (componentEnRoot2 == null)
			{
				throw new ArgumentNullException("labiosSuckPose", "labiosSuckPose null reference.");
			}
			componentEnRoot2.stared += LabiosSuckPose_stared;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_todosLosMods = ModificadoresBase<float>.getterDeField.Select((KeyValuePair<string, Func<ModificadoresBase<float>, float>> i) => i.Key).ToArray();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			for (int i = 0; i < ModificadoresBase<ModificadorDeFloat>.getters.Count; i++)
			{
				ModificadoresBase<ModificadorDeFloat>.getters[i](m_Modificadores)?.TryRemoverDeOwner();
			}
		}

		private void M_IControladorDeBaseDeLengua_stared(object sender)
		{
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID = ((IControladorDeBaseDeLengua)sender).ObtenerOrdenesDeID(0, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto);
			m_Modificadores.modificadorRotationDeBaseDeLengua = ordenesDeID.modificable.ObtenerModificadorNotNull(this);
		}

		private void M_controlladorDeShapes_stared(object sender)
		{
			MapaDeCCAnimationBlendShapes instance = MapaSingleton<MapaDeCCAnimationBlendShapes>.instance;
			m_Modificadores.modificadorShapeExplosive = ((IControladorDeAnimationBlendShapes)sender).ObtenerOrdenesDeID(instance.Expresion_Explosive__RL_2__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			m_Modificadores.modificadorShapeJawMoveD = ((IControladorDeAnimationBlendShapes)sender).ObtenerOrdenesDeID(instance.Expresion_Jaw_Move_D__RL_61__Exprecion, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			m_Modificadores.modificadorShapeLipsOpen = ((IControladorDeAnimationBlendShapes)sender).ObtenerOrdenesDeID(instance.Expresion_Lips_Open__RL_51__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			m_Modificadores.modificadorShapeLipsWiden = ((IControladorDeAnimationBlendShapes)sender).ObtenerOrdenesDeID(instance.Expresion_Lips_Widen__RL_40__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			m_Modificadores.modificadorShapeMouthOpen = ((IControladorDeAnimationBlendShapes)sender).ObtenerOrdenesDeID(instance.Expresion_Mouth_Open__RL_44__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			m_Modificadores.modificadorShapeTight = ((IControladorDeAnimationBlendShapes)sender).ObtenerOrdenesDeID(instance.Expresion_Tight__RL_5__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			m_Modificadores.modificadorShapeTongueOut = ((IControladorDeAnimationBlendShapes)sender).ObtenerOrdenesDeID(instance.ExpresionTongue_Out__RL_11__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			m_Modificadores.modificadorShapeTongueNarrow = ((IControladorDeAnimationBlendShapes)sender).ObtenerOrdenesDeID(instance.ExpresionTongue_Narrow__RL_12__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
			m_Modificadores.modificadorDentalLip = ((IControladorDeAnimationBlendShapes)sender).ObtenerOrdenesDeID(instance.Expresion_Dental_Lip__RL_3__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto).modificable.ObtenerModificadorNotNull(this);
		}

		private void M_controlladorDeJaw_stared(object obj)
		{
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID = ((ControladorDeJawV2)obj).ObtenerOrdenesDeID(0, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto);
			m_Modificadores.modificadorAperturaDeJaw = ordenesDeID.modificable.ObtenerModificadorNotNull(this);
		}

		private void LabiosSuckPose_stared(object sender)
		{
			m_Modificadores.modificadorSuckPose = ((LabiosSuckPose)sender).minValorModificable.ObtenerModificadorNotNull(this);
		}

		protected override void ControllerUpdated()
		{
			if (base.currentStado.FirstOrDefaultEjecutandose() == null)
			{
				float num = m_modificableDeVelocidadDeDetencion.ModificarValor(defaultVelocidadDeDetencion);
				bool r = true;
				for (int i = 0; i < m_todosLosMods.Length; i++)
				{
					string key = m_todosLosMods[i];
					Orden.LerpToV2(ModificadoresBase<ModificadorDeFloat>.getterDeField[key](m_Modificadores), 100f, 0f, aumentando: false, num * 0.333f, defaultSmoothOutPowerDetencion, defaultStartSmoothDetencionMod, ref r);
				}
			}
		}

		public bool DetenerGesto(TiposDeGestosDeBoca tipoDeGesto)
		{
			int num = 0;
			Orden orden = base.currentStado.ordenes[num];
			if (orden != null && orden.tipoDeGesto == tipoDeGesto)
			{
				return base.currentStado.DetenerOrdenEnSlot(num);
			}
			return false;
		}

		public bool DetenerGestos()
		{
			int num = 0;
			if (base.currentStado.ordenes[num] != null)
			{
				return base.currentStado.DetenerOrdenEnSlot(num);
			}
			return false;
		}

		public TiposDeGestosDeBoca Gestuandose()
		{
			int index = 0;
			return base.currentStado.ordenes[index]?.tipoDeGesto ?? TiposDeGestosDeBoca.None;
		}

		public bool PuedeGestuar(TiposDeGestosDeBoca tipoDeGesto, int prioridad, ControllerPrioridadConfig priConfig, out Orden ordenOcupandoSlot, out bool librePorquePrioridadEsMayor, out bool entraraACola, ref bool puedePonerEnCola, Func<bool> puedeContinuarEjecutandose)
		{
			ordenOcupandoSlot = null;
			librePorquePrioridadEsMayor = false;
			entraraACola = false;
			if (!VerificarSiPuedeEjecutarse(out ordenOcupandoSlot, out librePorquePrioridadEsMayor, 0, prioridad, priConfig, out entraraACola, ref puedePonerEnCola, inclusive: true))
			{
				return false;
			}
			if (m_modificableIgnorarOrdenes.Or(ignorarOrdenes))
			{
				return false;
			}
			if (puedeContinuarEjecutandose != null && !puedeContinuarEjecutandose())
			{
				return false;
			}
			return true;
		}

		public bool Gestuar(TiposDeGestosDeBoca tipoDeGesto, float weight, int prioridad, ControllerPrioridadConfig priConfig, float duracion, bool puedePonerEnCola, Func<bool> puedeContinuarEjecutandose = null, float InVelocityMod = 1f, float OutVelocityMod = 1f)
		{
			if (tipoDeGesto == TiposDeGestosDeBoca.None)
			{
				return false;
			}
			if (!PuedeGestuar(tipoDeGesto, prioridad, priConfig, out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, out var entraraACola, ref puedePonerEnCola, puedeContinuarEjecutandose))
			{
				return false;
			}
			if (PuedeAcumularse(ordenOcupandoSlot, priConfig, 0) && ordenOcupandoSlot.tipoDeGesto == tipoDeGesto)
			{
				ordenOcupandoSlot.weight = weight;
				ordenOcupandoSlot.puedeContinuarEjecutandose = puedeContinuarEjecutandose;
				ordenOcupandoSlot.inVelocityMod = InVelocityMod;
				ordenOcupandoSlot.outVelocityMod = OutVelocityMod;
				ResusarOrden(ordenOcupandoSlot, duracion, prioridad);
				return true;
			}
			if (entraraACola && !puedePonerEnCola)
			{
				return false;
			}
			Orden o = new Orden(tipoDeGesto, weight, puedeContinuarEjecutandose, InVelocityMod, OutVelocityMod, 0, prioridad, duracion, priConfig);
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

		protected override ControladorDeGestosDeBoca ObtenerUpdateData()
		{
			return this;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			if (m_gestuarDebug == TiposDeGestosDeBoca.None || m_duracionDebug <= 0f)
			{
				return base.Boton2();
			}
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "GestuarDebug"
			};
		}

		protected override void OnAplicar2()
		{
			Gestuar(m_gestuarDebug, m_weightDebug, int.MaxValue, ControllerPrioridadConfig.prioridad, m_duracionDebug, puedePonerEnCola: false, null, m_inVelModDebug, m_outVelModDebug);
		}
	}
}
