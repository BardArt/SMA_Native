using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers
{
	public sealed class ControlladorDeGestosFacialesEmocionales : ControllerColaDePrioridadBase<ControlladorDeGestosFacialesEmocionales.Estado, ControlladorDeGestosFacialesEmocionales.Orden, ControlladorDeGestosFacialesEmocionales.Cola, ControlladorDeGestosFacialesEmocionales, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion>
	{
		[Serializable]
		public class IntKeyDictionaryTipoDeExpresionCoolDownParWeighted : SerializableDictionary<int, TipoDeExpresionCoolDownParWeighted>
		{
		}

		[Serializable]
		public class IntKeyDictionaryTipoDeExpresionCoolDownParWeightedMinValued : SerializableDictionary<int, TipoDeExpresionCoolDownParWeightedMinValued>
		{
		}

		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public float weight;

			public bool usarBoca;

			public bool flagToUpdateUsarBoca;

			public bool altaPrioridad;

			public Orden(TipoDeExpresion tipoId, float duracion, float weight, bool usarBoca, bool altaPrioridad)
				: base(tipoId, duracion)
			{
				this.weight = weight;
				this.usarBoca = usarBoca;
				altaPrioridad = altaPrioridad;
			}

			private ExpresionsValues.Valor GetValor(ControlladorDeGestosFacialesEmocionales controller)
			{
				return controller.m_UserValues.GetValor(base.tipoId);
			}

			protected override void OnDetenidaPorUsuario(ControlladorDeGestosFacialesEmocionales dataUpdate)
			{
				GetValor(dataUpdate).valor = 0f;
			}

			protected override bool UpdateOrden(ControlladorDeGestosFacialesEmocionales dataUpdate, bool esPrimerUpdate)
			{
				ExpresionsValues.Valor valor = GetValor(dataUpdate);
				if (Termino())
				{
					valor.valor = 0f;
					return false;
				}
				if (esPrimerUpdate || flagToUpdateUsarBoca)
				{
					dataUpdate.m_ExpresionsValuesBoca.SetUsoDeBoca(base.tipoId, usarBoca, base.permanente ? dataUpdate.m_ExpresionsValuesBoca.GenerateNewDuration() : base.tiempoRestante);
				}
				valor.valor = weight;
				flagToUpdateUsarBoca = false;
				return true;
			}

			protected override void OnTerminada(ControlladorDeGestosFacialesEmocionales dataUpdate, bool abruptamente)
			{
			}

			protected override bool OnTerminando(ControlladorDeGestosFacialesEmocionales dataUpdate, bool primerUpdate, Orden esperandoDetencion)
			{
				return true;
			}

			protected override void OnStart(ControlladorDeGestosFacialesEmocionales dataUpdate)
			{
			}
		}

		public sealed class Estado : StadoBase
		{
		}

		public sealed class Cola : ColasBase
		{
		}

		[Serializable]
		public class TipoDeExpresionCoolDownPar
		{
			public TipoDeExpresion tipo;

			[SerializeField]
			private CoolDown m_coolDown = new CoolDown();

			[SerializeField]
			private bool m_isOnLast;

			public bool isOn
			{
				get
				{
					m_isOnLast = m_coolDown.isOn;
					return m_isOnLast;
				}
			}

			public void ApplyNext(float duracion)
			{
				m_coolDown.ApplyNext(duracion);
				m_isOnLast = m_coolDown.isOn;
			}
		}

		[Serializable]
		public class TipoDeExpresionCoolDownParWeighted : TipoDeExpresionCoolDownPar
		{
			[SerializeField]
			private float m_weight = 1f;

			public float weight
			{
				get
				{
					return m_weight;
				}
				set
				{
					m_weight = Mathf.Clamp01(value);
				}
			}
		}

		[Serializable]
		public class TipoDeExpresionCoolDownParWeightedMinValued : TipoDeExpresionCoolDownParWeighted
		{
			[SerializeField]
			private float m_minValue;

			public float minValue
			{
				get
				{
					return m_minValue;
				}
				set
				{
					m_minValue = Mathf.Clamp01(value);
				}
			}
		}

		[Serializable]
		public class ExpresionsValuesResultado : ExpresionsValues
		{
			[ReadOnlyUI]
			[SerializeField]
			private ExpresionsValues m_enviados = new ExpresionsValues();

			public static bool alertado;

			public static bool alertado2;

			public ExpresionsValues enviados => m_enviados;

			public override void Init(ControlladorDeGestosFacialesEmocionales controlladorDeGestosFaciales)
			{
				base.Init(controlladorDeGestosFaciales);
				m_enviados.Init(controlladorDeGestosFaciales);
			}

			public void OutPow(float p)
			{
				for (int i = 0; i < m_valores.Count; i++)
				{
					m_valores[i].valor.OutPow(p);
				}
			}

			public void Normalizar()
			{
				float num = 0f;
				for (int i = 0; i < m_valores.Count; i++)
				{
					num += m_valores[i].valor;
				}
				if (!(num <= 0f))
				{
					for (int j = 0; j < m_valores.Count; j++)
					{
						m_valores[j].valor /= num;
					}
				}
			}

			public void Convinar(ExpresionsValues defaultValues, ExpresionsValues usarValues)
			{
				if (defaultValues == this)
				{
					throw new InvalidOperationException();
				}
				if (usarValues == this)
				{
					throw new InvalidOperationException();
				}
				float num = 0f;
				for (int i = 0; i < m_valores.Count; i++)
				{
					Valor valor = m_valores[i];
					float value = defaultValues.GetValue(valor.tipo);
					float value2 = usarValues.GetValue(valor.tipo);
					float num2 = Mathf.Clamp01(value + value2);
					SetValue(valor.tipo, num2);
					if (num2 > num)
					{
						num = num2;
					}
				}
				if (!m_ControlladorDeGestosFaciales.m_ExageradorCoolDown.isOn)
				{
					return;
				}
				for (int j = 0; j < m_valores.Count; j++)
				{
					Valor valor2 = m_valores[j];
					float p = m_ControlladorDeGestosFaciales.m_Config.exagerarPower * m_ControlladorDeGestosFaciales.m_Config.modDeExagerarPower;
					if (valor2.valor >= num)
					{
						valor2.valor = valor2.valor.OutPow(p);
					}
					else
					{
						valor2.valor = valor2.valor.InPow(p);
					}
				}
			}

			public void SendValueToAnimatorSmooth(IDictionary<int, TipoDeExpresionCoolDownParWeighted> suprimidos, IDictionary<int, TipoDeExpresionCoolDownParWeightedMinValued> exagerados)
			{
				for (int i = 0; i < m_valores.Count; i++)
				{
					Valor valor = m_valores[i];
					if (valor.tipo == TipoDeExpresion.sorpresa)
					{
						if (!alertado)
						{
							alertado = true;
							if (Application.isEditor)
							{
								Debug.LogWarning("TipoDeExpresion.sorpresa no esta desarrollada");
							}
						}
						continue;
					}
					if (valor.tipo == TipoDeExpresion.aburrimiento)
					{
						if (!alertado2)
						{
							alertado2 = true;
							if (Application.isEditor)
							{
								Debug.LogWarning("TipoDeExpresion.aburrimiento no esta desarrollada");
							}
						}
						continue;
					}
					float num;
					if (!ExpresionsValues.EstaEnCoolDown(valor.tipo, exagerados, out var weight, out var minvalue))
					{
						num = valor.valor;
					}
					else
					{
						num = Mathf.LerpUnclamped(valor.valor, valor.valor.OutPow(m_ControlladorDeGestosFaciales.m_Config.exagerarPower * m_ControlladorDeGestosFaciales.m_Config.modDeExagerarPower), weight);
						num = Mathf.Max(minvalue, num);
					}
					if (ExpresionsValues.EstaEnCoolDown(valor.tipo, suprimidos, out var weight2))
					{
						num = Mathf.LerpUnclamped(num, 0f, weight2);
					}
					num = Mathf.Clamp01(num);
					m_enviados.SetValue(valor.tipo, num);
					int id = valor.tipo.Hash();
					float num2 = m_ControlladorDeGestosFaciales.m_Animator.GetFloat(id);
					m_ControlladorDeGestosFaciales.m_Animator.SetFloat(id, num, (num2 < num) ? m_ControlladorDeGestosFaciales.m_Config.timeToSmoothIncreasing : m_ControlladorDeGestosFaciales.m_Config.timeToSmoothDecreasing, Time.deltaTime);
				}
			}
		}

		[Serializable]
		public class ExpresionsValues
		{
			[Serializable]
			public class Valor
			{
				[SerializeField]
				[ReadOnlyUI]
				private TipoDeExpresion m_tipo;

				public float valor;

				public TipoDeExpresion tipo => m_tipo;

				public Valor(TipoDeExpresion tipo)
				{
					m_tipo = tipo;
				}
			}

			[SerializeField]
			protected List<Valor> m_valores;

			protected ControlladorDeGestosFacialesEmocionales m_ControlladorDeGestosFaciales;

			public IReadOnlyList<Valor> valores => m_valores;

			public virtual void Init(ControlladorDeGestosFacialesEmocionales controlladorDeGestosFaciales)
			{
				m_ControlladorDeGestosFaciales = controlladorDeGestosFaciales;
				IEnumerable<TipoDeExpresion> enumerable = typeof(TipoDeExpresion).GetEnumValoresInt().Cast<TipoDeExpresion>();
				m_valores = new List<Valor>();
				foreach (TipoDeExpresion item in enumerable)
				{
					m_valores.Add(new Valor(item)
					{
						valor = 0f
					});
				}
			}

			public void SetValue(TipoDeExpresion tipo, float val)
			{
				try
				{
					val = Mathf.Clamp01(val);
					m_valores[(int)tipo].valor = val;
				}
				catch (Exception ex)
				{
					Debug.LogWarning("e ahead", m_ControlladorDeGestosFaciales);
					throw ex;
				}
			}

			public Valor GetValor(TipoDeExpresion tipo)
			{
				try
				{
					return m_valores[(int)tipo];
				}
				catch (Exception ex)
				{
					Debug.LogWarning("e ahead", m_ControlladorDeGestosFaciales);
					throw ex;
				}
			}

			public float GetValue(TipoDeExpresion tipo)
			{
				try
				{
					return m_valores[(int)tipo].valor;
				}
				catch (Exception ex)
				{
					Debug.LogWarning("e ahead", m_ControlladorDeGestosFaciales);
					throw ex;
				}
			}

			public Valor GetMaxValue()
			{
				Valor valor = null;
				for (int i = 0; i < m_valores.Count; i++)
				{
					Valor valor2 = m_valores[i];
					if (valor == null || valor2.valor > valor.valor)
					{
						valor = valor2;
					}
				}
				return valor;
			}

			public static bool EstaEnCoolDown(TipoDeExpresion tipo, IDictionary<int, TipoDeExpresionCoolDownParWeighted> coolDowns, out float weight)
			{
				weight = 0f;
				if (coolDowns == null)
				{
					return false;
				}
				if (!coolDowns.TryGetValue((int)tipo, out var value))
				{
					return false;
				}
				weight = value.weight;
				return value.isOn;
			}

			public static bool EstaEnCoolDown(TipoDeExpresion tipo, IDictionary<int, TipoDeExpresionCoolDownParWeightedMinValued> coolDowns, out float weight, out float minvalue)
			{
				minvalue = (weight = 0f);
				if (coolDowns == null)
				{
					return false;
				}
				if (!coolDowns.TryGetValue((int)tipo, out var value))
				{
					return false;
				}
				minvalue = value.minValue;
				weight = value.weight;
				return value.isOn;
			}

			public void SendValueToAnimator()
			{
				for (int i = 0; i < m_valores.Count; i++)
				{
					Valor valor = m_valores[i];
					if (valor.tipo == TipoDeExpresion.sorpresa)
					{
						if (!ExpresionsValuesResultado.alertado)
						{
							ExpresionsValuesResultado.alertado = true;
							Debug.LogWarning("TipoDeExpresion.sorpresa no esta desarrollada");
						}
					}
					else
					{
						m_ControlladorDeGestosFaciales.m_Animator.SetFloat(valor.tipo.Hash(), valor.valor);
					}
				}
			}

			public void Normalizar(IList<float> result)
			{
				float num = 0f;
				for (int i = 0; i < m_valores.Count; i++)
				{
					num += m_valores[i].valor;
				}
				for (int j = 0; j < m_valores.Count; j++)
				{
					result[j] = m_valores[j].valor / num;
				}
			}
		}

		[Serializable]
		public class ExpresionsValuesBoca
		{
			public bool flagUpdateBocaCloseTime;

			public float durationOverride = -1f;

			[SerializeField]
			private IntKeyBooleanValueDictionary m_usandoBoca = new IntKeyBooleanValueDictionary();

			[SerializeField]
			private IntKeyFloatValueDictionary m_usandoBocaCloseTime = new IntKeyFloatValueDictionary();

			[SerializeField]
			private float[] m_enviadosNormalizados;

			[ReadOnlyUI]
			[SerializeField]
			private float m_value;

			[SerializeField]
			private float m_targetValueByOrders;

			[SerializeField]
			private float m_targetValueByOverrride;

			[SerializeField]
			private float m_left;

			private float? closeTimeByOverride;

			private float? closeTimeByOrders;

			private float vel;

			private ControlladorDeGestosFacialesEmocionales m_controllador;

			public float value => m_value;

			public float targetValueByOrders
			{
				get
				{
					return m_targetValueByOrders;
				}
				set
				{
					m_targetValueByOrders = Mathf.Clamp01(value);
				}
			}

			public float targetValueByOverrride
			{
				get
				{
					return m_targetValueByOverrride;
				}
				set
				{
					m_targetValueByOverrride = Mathf.Clamp01(value);
				}
			}

			public void Init(ControlladorDeGestosFacialesEmocionales controllador)
			{
				m_controllador = controllador;
				IReadOnlyList<int> enumValoresInt = typeof(TipoDeExpresion).GetEnumValoresInt();
				foreach (int item in enumValoresInt)
				{
					m_usandoBoca.Add(item, value: false);
					m_usandoBocaCloseTime.Add(item, 0f);
				}
				m_enviadosNormalizados = new float[enumValoresInt.Count];
			}

			public void SendValueToAnimator()
			{
				float num = m_controllador.m_Animator.GetFloat(AnimatorParamsDicc.bocaDiscursoHash);
				num = Mathf.Clamp01(num);
				m_controllador.m_Animator.SetFloat(AnimatorParamsDicc.bocaEmoHash, Mathf.Lerp(Mathf.Clamp01(m_value), 0f, Mathf.Clamp(num, 0f, 0.6666f)));
			}

			public void DejarDeUsar()
			{
				closeTimeByOverride = null;
				closeTimeByOrders = null;
				m_targetValueByOrders = 0f;
				m_targetValueByOverrride = 0f;
				durationOverride = 0f;
			}

			public void Update(ExpresionsValuesResultado expresionsValuesResultado)
			{
				try
				{
					if (m_controllador.m_AnimatorValues.GetMaxValue().valor > 0f)
					{
						expresionsValuesResultado.enviados.Normalizar(m_enviadosNormalizados);
						float num = 0f;
						IReadOnlyList<int> enumValoresInt = typeof(TipoDeExpresion).GetEnumValoresInt();
						for (int i = 0; i < enumValoresInt.Count; i++)
						{
							float num2 = m_enviadosNormalizados[i];
							bool flag = m_usandoBoca[i];
							num += num2 * (flag ? 1f : (-1f));
						}
						targetValueByOrders = num;
						if (flagUpdateBocaCloseTime)
						{
							flagUpdateBocaCloseTime = false;
							float num3 = 0f;
							for (int j = 0; j < enumValoresInt.Count; j++)
							{
								float num4 = m_enviadosNormalizados[j];
								bool num5 = m_usandoBoca[j];
								float num6 = m_usandoBocaCloseTime[j] - Time.time;
								if (num5 && num6 > 0f)
								{
									num3 += num4 * num6;
								}
							}
							closeTimeByOrders = Time.time + num3;
						}
					}
					UpdateCloseTime();
				}
				finally
				{
					float left;
					bool num7 = TimeIsOut(ref closeTimeByOrders, out left);
					float left2;
					bool flag2 = TimeIsOut(ref closeTimeByOverride, out left2);
					if (num7)
					{
						m_targetValueByOrders = 0f;
					}
					if (flag2)
					{
						m_targetValueByOverrride = 0f;
					}
					float target = Mathf.Max(m_targetValueByOrders, m_targetValueByOverrride);
					m_left = Mathf.Max(left, left2);
					m_value = MathfExtension.SmoothDamp(m_value, target, ref vel, m_controllador.m_Config.timeToSmoothIncreasing, m_controllador.m_Config.timeToSmoothDecreasing);
				}
			}

			private static bool TimeIsOut(ref float? closeTime, out float left)
			{
				if (closeTime.HasValue && closeTime.Value <= Time.time)
				{
					left = 0f;
					closeTime = null;
					return true;
				}
				if (!closeTime.HasValue)
				{
					left = 0f;
					return true;
				}
				left = closeTime.Value - Time.time;
				return false;
			}

			public void SetUsoDeBoca(TipoDeExpresion tipo, bool usar, float duration)
			{
				m_usandoBoca[(int)tipo] = usar;
				m_usandoBocaCloseTime[(int)tipo] = duration + Time.time;
				flagUpdateBocaCloseTime = true;
			}

			public float GenerateNewDuration()
			{
				return m_controllador.m_BocaConfig.avarageTimeOpen * UnityEngine.Random.Range(0.25f, 1.75f);
			}

			private void UpdateCloseTime()
			{
				if (durationOverride > 0f)
				{
					closeTimeByOverride = Time.time + durationOverride;
					durationOverride = 0f;
				}
			}
		}

		[Serializable]
		public class ExpresionsXYValues
		{
			private ControlladorDeGestosFacialesEmocionales m_controllador;

			private Vector2 m_userTargetFacialDirection;

			private Vector2 m_userTargetBocalDirection;

			public float flagChanceToRotateFacialXYParamsMod = 1f;

			[SerializeField]
			private Vector2 m_targetFacialDirection;

			[SerializeField]
			private Vector2 m_targetBocalDirection;

			[SerializeField]
			private float m_targetFacialDirectionLastAxis;

			[SerializeField]
			private float m_targetBocalDirectionLastAxis;

			public bool flagNextUpdateToProc;

			[ReadOnlyUI]
			[SerializeField]
			private Vector2 m_currentFacialDirection;

			[ReadOnlyUI]
			[SerializeField]
			private Vector2 m_currentBocalDirection;

			private Vector2 facialVel;

			private Vector2 bocaVel;

			public Vector2 userTargetFacialDirection
			{
				get
				{
					return m_userTargetFacialDirection;
				}
				set
				{
					m_userTargetFacialDirection = (m_targetFacialDirection = value);
				}
			}

			public Vector2 userTargetBocalDirection
			{
				get
				{
					return m_userTargetBocalDirection;
				}
				set
				{
					m_userTargetBocalDirection = (m_targetBocalDirection = value);
				}
			}

			public Vector2 currentFacialDirection
			{
				get
				{
					return m_currentFacialDirection;
				}
				set
				{
					m_currentFacialDirection = value;
				}
			}

			public Vector2 currentBocalDirection
			{
				get
				{
					return m_currentBocalDirection;
				}
				set
				{
					m_currentBocalDirection = value;
				}
			}

			public void Init(ControlladorDeGestosFacialesEmocionales controllador)
			{
				m_controllador = controllador;
				CorrectDirections(ref m_targetFacialDirection);
				CorrectDirections(ref m_targetBocalDirection);
			}

			private static void CorrectDirections(ref Vector2 vec)
			{
				if (vec.sqrMagnitude == 0f)
				{
					vec = UnityEngine.Random.insideUnitCircle.normalized;
				}
				if (vec.sqrMagnitude != 1f)
				{
					vec = vec.normalized;
				}
			}

			public void ProcChance()
			{
				float mod = flagChanceToRotateFacialXYParamsMod;
				flagChanceToRotateFacialXYParamsMod = 1f;
				flagNextUpdateToProc = false;
				if (ExtendedMonoBehaviour.IsProc(m_controllador.m_Config.chanceToRotateFacialXYParams, mod))
				{
					procOn(userTargetFacialDirection, ref m_targetFacialDirection, ref m_targetFacialDirectionLastAxis);
					procOn(userTargetBocalDirection, ref m_targetBocalDirection, ref m_targetBocalDirectionLastAxis);
				}
			}

			private static void procOn(Vector2 userTarget, ref Vector2 targetResult, ref float lastAngleOffset)
			{
				float num = UnityEngine.Random.Range(-30f, 30f);
				lastAngleOffset += num;
				if (Mathf.Abs(lastAngleOffset) > 30f)
				{
					lastAngleOffset = 0f;
				}
				targetResult = userTarget.Rotate(lastAngleOffset);
			}

			public void UpdateAndSendValuesToAnimator()
			{
				CorrectDirections(ref m_targetFacialDirection);
				CorrectDirections(ref m_targetBocalDirection);
				if (flagNextUpdateToProc)
				{
					ProcChance();
				}
				if (m_currentFacialDirection != m_targetFacialDirection)
				{
					m_currentFacialDirection = Vector2.SmoothDamp(m_currentFacialDirection, m_targetFacialDirection, ref facialVel, 0.25f, 9999f, Time.deltaTime).normalized;
				}
				if (m_currentBocalDirection != m_targetBocalDirection)
				{
					m_currentBocalDirection = Vector2.SmoothDamp(m_currentBocalDirection, m_targetBocalDirection, ref bocaVel, 0.25f, 9999f, Time.deltaTime).normalized;
				}
				m_controllador.m_Animator.SetFloat(AnimatorParamsDicc.faceXHash, m_currentFacialDirection.x);
				m_controllador.m_Animator.SetFloat(AnimatorParamsDicc.faceYHash, m_currentFacialDirection.y);
				m_controllador.m_Animator.SetFloat(AnimatorParamsDicc.bocaXHash, m_currentBocalDirection.x);
				m_controllador.m_Animator.SetFloat(AnimatorParamsDicc.bocaYHash, m_currentBocalDirection.y);
			}
		}

		[Serializable]
		public class Config
		{
			[Range(0f, 100f)]
			public float chanceToRotateFacialXYParams = 2f;

			public float timeToSmoothIncreasing = 0.11f;

			public float timeToSmoothDecreasing = 0.3333f;

			public float exagerarPower = 4f;

			public float modDeExagerarPower = 1f;
		}

		[Serializable]
		public class BocaConfig
		{
			public float avarageTimeOpen = 8f;

			[Obsolete("", true)]
			[Range(0f, 100f)]
			public float chanceToOpenPorSegundo = 10f;

			[Obsolete("", true)]
			[Range(0f, 100f)]
			public float chanceRestartTimeOpenPorSegundo = 1f;
		}

		public enum TipoDeExpresion
		{
			alegria,
			placer,
			dolor,
			rabia,
			sorpresa,
			aburrimiento,
			miedo
		}

		private int? m_cantidadDeEstados;

		[SerializeField]
		private Config m_Config = new Config();

		[SerializeField]
		private BocaConfig m_BocaConfig = new BocaConfig();

		[ReadOnlyUI]
		[SerializeField]
		private ExpresionsValuesResultado m_AnimatorValues = new ExpresionsValuesResultado();

		[SerializeField]
		private ExpresionsValues m_DefaultValues = new ExpresionsValues();

		[ReadOnlyUI]
		[SerializeField]
		private ExpresionsValues m_UserValues = new ExpresionsValues();

		[SerializeField]
		private ExpresionsValuesBoca m_ExpresionsValuesBoca = new ExpresionsValuesBoca();

		[SerializeField]
		private ExpresionsXYValues m_ExpresionsXYValues = new ExpresionsXYValues();

		private Animator m_Animator;

		[SerializeField]
		private CoolDown m_ExageradorCoolDown = new CoolDown();

		[Obsolete("", true)]
		[SerializeField]
		private float m_currentModDeGestosFaciales = 1f;

		private CoolDown m_usaraBocaPorPersonalidadCoolDown = new CoolDown(1f);

		[ReadOnlyUI]
		[SerializeField]
		private bool m_usaraBocaPorPersonalidad;

		private float m_lastBocaTickChance;

		private float m_lastBocaProcTimeChance;

		[ReadOnlyUI]
		[SerializeField]
		private IntKeyDictionaryTipoDeExpresionCoolDownParWeighted m_suprimidos = new IntKeyDictionaryTipoDeExpresionCoolDownParWeighted();

		[ReadOnlyUI]
		[SerializeField]
		private IntKeyDictionaryTipoDeExpresionCoolDownParWeightedMinValued m_exagerados = new IntKeyDictionaryTipoDeExpresionCoolDownParWeightedMinValued();

		private ICharacterHablador m_CharacterHablador;

		private IControladorDeGestosDeBoca m_IControladorDeGestosDeBoca;

		private Personalidad m_Personalidad;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.lateUpdate1;

		public override int updateEvent2Index => 8;

		public BocaConfig bocaConfig => m_BocaConfig;

		public Config config => m_Config;

		protected override int cantidadDeEstados
		{
			get
			{
				if (!m_cantidadDeEstados.HasValue)
				{
					m_cantidadDeEstados = typeof(TipoDeExpresion).GetEnumCount();
				}
				return m_cantidadDeEstados.Value;
			}
		}

		public ExpresionsXYValues expresionsXYValues => m_ExpresionsXYValues;

		public ExpresionsValuesBoca expresionsValuesBoca => m_ExpresionsValuesBoca;

		public float usarBocaProcMod
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.muecas);
				return traitScore switch
				{
					HumanTraitScore.normal => 33f, 
					HumanTraitScore.alto => 49.5f, 
					HumanTraitScore.muyAlto => 66f, 
					HumanTraitScore.bajo => 22f, 
					HumanTraitScore.muyBajo => 16.5f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Personalidad = this.GetComponentEnCharacter<Personalidad>();
			m_suprimidos.Clear();
			m_exagerados.Clear();
			foreach (int item in typeof(TipoDeExpresion).GetEnumValoresInt())
			{
				m_suprimidos.Add(item, new TipoDeExpresionCoolDownParWeighted
				{
					tipo = (TipoDeExpresion)item,
					weight = 0f
				});
				m_exagerados.Add(item, new TipoDeExpresionCoolDownParWeightedMinValued
				{
					tipo = (TipoDeExpresion)item,
					weight = 0f,
					minValue = 0f
				});
			}
			m_CharacterHablador = this.GetComponentEnRoot<ICharacterHablador>();
			if (m_CharacterHablador == null)
			{
				throw new ArgumentNullException("m_CharacterHablador", "m_CharacterHablador null reference.");
			}
			m_IControladorDeGestosDeBoca = this.GetComponentEnRoot<IControladorDeGestosDeBoca>();
			if (m_IControladorDeGestosDeBoca == null)
			{
				throw new ArgumentNullException("m_IControladorDeGestosDeBoca", "m_IControladorDeGestosDeBoca null reference.");
			}
			m_Animator = GetComponentInParent<Character>().headAnimator;
			m_AnimatorValues.Init(this);
			m_DefaultValues.Init(this);
			m_UserValues.Init(this);
			m_ExpresionsValuesBoca.Init(this);
			m_ExpresionsXYValues.Init(this);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				m_DefaultValues.SendValueToAnimator();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_DefaultValues.SendValueToAnimator();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		public override void OnUpdateEvent2()
		{
			if (!m_usaraBocaPorPersonalidadCoolDown.isOn)
			{
				m_usaraBocaPorPersonalidad = usarBocaProcMod.ProcPorSegundoV2(ref m_lastBocaTickChance, ref m_lastBocaProcTimeChance, m_usaraBocaPorPersonalidadCoolDown.current);
				m_usaraBocaPorPersonalidadCoolDown.Apply();
			}
			m_AnimatorValues.Convinar(m_DefaultValues, m_UserValues);
			m_AnimatorValues.SendValueToAnimatorSmooth(m_suprimidos, m_exagerados);
			m_ExpresionsValuesBoca.Update(m_AnimatorValues);
			m_ExpresionsValuesBoca.SendValueToAnimator();
			m_ExpresionsXYValues.UpdateAndSendValuesToAnimator();
		}

		protected override void OnOrderBeforePrimerUpdate(Orden orden)
		{
			base.OnOrderBeforePrimerUpdate(orden);
			m_ExpresionsXYValues.ProcChance();
		}

		public void ExagerarTipoDeExpresionPor(TipoDeExpresion tipo, float time, float weight = 1f, float minValue = 0f)
		{
			try
			{
				DejarDeSuprimirTipoDeExpresion(tipo);
				TipoDeExpresionCoolDownParWeightedMinValued tipoDeExpresionCoolDownParWeightedMinValued = m_exagerados[(int)tipo];
				tipoDeExpresionCoolDownParWeightedMinValued.ApplyNext(time);
				tipoDeExpresionCoolDownParWeightedMinValued.weight = weight;
				tipoDeExpresionCoolDownParWeightedMinValued.minValue = minValue;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void DejarDeExagerarTipoDeExpresion(TipoDeExpresion tipo)
		{
			try
			{
				TipoDeExpresionCoolDownParWeightedMinValued tipoDeExpresionCoolDownParWeightedMinValued = m_exagerados[(int)tipo];
				tipoDeExpresionCoolDownParWeightedMinValued.ApplyNext(-1f);
				tipoDeExpresionCoolDownParWeightedMinValued.weight = 0f;
				tipoDeExpresionCoolDownParWeightedMinValued.minValue = 0f;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void SuprimirTipoDeExpresionPor(TipoDeExpresion tipo, float time, float weight = 1f)
		{
			try
			{
				DejarDeExagerarTipoDeExpresion(tipo);
				TipoDeExpresionCoolDownParWeighted tipoDeExpresionCoolDownParWeighted = m_suprimidos[(int)tipo];
				tipoDeExpresionCoolDownParWeighted.ApplyNext(time);
				tipoDeExpresionCoolDownParWeighted.weight = weight;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void DejarDeSuprimirTipoDeExpresion(TipoDeExpresion tipo)
		{
			try
			{
				TipoDeExpresionCoolDownParWeighted tipoDeExpresionCoolDownParWeighted = m_suprimidos[(int)tipo];
				tipoDeExpresionCoolDownParWeighted.ApplyNext(-1f);
				tipoDeExpresionCoolDownParWeighted.weight = 0f;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void ExagerarPor(float time)
		{
			if (m_ExageradorCoolDown.left < time)
			{
				m_ExageradorCoolDown.ApplyNext(time);
			}
		}

		public void DejarDeExagerar()
		{
			m_ExageradorCoolDown.ApplyNext(0f);
		}

		public bool TryExagerarYSuprimirOtros(ReaccionHumana reaccion, float duracion, float exageracion = 1f, float supresion = 0.666f, float minValue = 0f, float? chanceToChangeFacialDirectionsMod = null)
		{
			if (!reaccion.TryParceAExpresion(out var tipoDeExpresion))
			{
				return false;
			}
			ExagerarYSuprimirOtros(tipoDeExpresion, duracion, exageracion, supresion, minValue, chanceToChangeFacialDirectionsMod);
			return true;
		}

		public void ExagerarYSuprimirOtros(TipoDeExpresion tipo, float duracion, float exageracion = 1f, float supresion = 0.666f, float exageracionMinValue = 0f, float? chanceToChangeFacialDirectionsMod = null)
		{
			int enumCount = typeof(TipoDeExpresion).GetEnumCount();
			IReadOnlyList<int> enumValoresInt = typeof(TipoDeExpresion).GetEnumValoresInt();
			DejarDeSuprimirTipoDeExpresion(tipo);
			ExagerarTipoDeExpresionPor(tipo, duracion, exageracion, exageracionMinValue);
			if (chanceToChangeFacialDirectionsMod.HasValue)
			{
				m_ExpresionsXYValues.flagNextUpdateToProc = true;
				m_ExpresionsXYValues.flagChanceToRotateFacialXYParamsMod = chanceToChangeFacialDirectionsMod.Value;
			}
			for (int i = 0; i < enumCount; i++)
			{
				TipoDeExpresion tipoDeExpresion = (TipoDeExpresion)enumValoresInt[i];
				if (tipo != tipoDeExpresion)
				{
					DejarDeExagerarTipoDeExpresion(tipoDeExpresion);
					SuprimirTipoDeExpresionPor(tipoDeExpresion, duracion, supresion);
				}
			}
		}

		public void ExagerarYSuprimirOtros(TipoDeExpresion tipoA, TipoDeExpresion tipoB, float duracion, float exageracionA = 1f, float exageracionB = 1f, float supresion = 0.666f, float exageracionMinValue = 0f, float? chanceToChangeFacialDirectionsMod = null)
		{
			int enumCount = typeof(TipoDeExpresion).GetEnumCount();
			IReadOnlyList<int> enumValoresInt = typeof(TipoDeExpresion).GetEnumValoresInt();
			DejarDeSuprimirTipoDeExpresion(tipoA);
			ExagerarTipoDeExpresionPor(tipoA, duracion, exageracionA, exageracionMinValue);
			DejarDeSuprimirTipoDeExpresion(tipoB);
			ExagerarTipoDeExpresionPor(tipoB, duracion, exageracionB, exageracionMinValue);
			if (chanceToChangeFacialDirectionsMod.HasValue)
			{
				m_ExpresionsXYValues.flagNextUpdateToProc = true;
				m_ExpresionsXYValues.flagChanceToRotateFacialXYParamsMod = chanceToChangeFacialDirectionsMod.Value;
			}
			for (int i = 0; i < enumCount; i++)
			{
				TipoDeExpresion tipoDeExpresion = (TipoDeExpresion)enumValoresInt[i];
				if (tipoA != tipoDeExpresion && tipoB != tipoDeExpresion)
				{
					DejarDeExagerarTipoDeExpresion(tipoDeExpresion);
					SuprimirTipoDeExpresionPor(tipoDeExpresion, duracion, supresion);
				}
			}
		}

		public bool Cambiar(TipoDeExpresion tipo, float duracion, float weight, bool altaPrioridad = true, bool? usarBoca = null, float? chanceToChangeFacialDirectionsMod = null)
		{
			weight = Mathf.Clamp01(weight);
			Orden orden;
			bool flag = TipoDeOrdenEstaLibre(tipo, out orden);
			if (!flag && orden.altaPrioridad && !altaPrioridad)
			{
				return false;
			}
			if (orden != null && weight < orden.weight)
			{
				return false;
			}
			bool flag2 = (usarBoca.HasValue ? usarBoca.Value : m_usaraBocaPorPersonalidad);
			ControllerPrioridadConfig priConfig = (altaPrioridad ? ControllerPrioridadConfig.prioridad : ControllerPrioridadConfig.baja);
			if (chanceToChangeFacialDirectionsMod.HasValue)
			{
				m_ExpresionsXYValues.flagNextUpdateToProc = true;
				m_ExpresionsXYValues.flagChanceToRotateFacialXYParamsMod = chanceToChangeFacialDirectionsMod.Value;
			}
			if (!flag)
			{
				orden.priConfig = priConfig;
				orden.weight = weight;
				orden.altaPrioridad = altaPrioridad;
				if (flag2 != orden.usarBoca)
				{
					orden.usarBoca = flag2;
					orden.flagToUpdateUsarBoca = true;
				}
				ResusarOrden(orden, duracion, -1);
				return true;
			}
			Orden orden2 = new Orden(tipo, duracion, weight, flag2, altaPrioridad);
			orden2.priConfig = priConfig;
			Inyectar(orden2, interrumpirOrdenAbrutamente: true);
			return true;
		}

		public override TipoDeExpresion ParseIndexToTipoId(int index)
		{
			return (TipoDeExpresion)index;
		}

		public override int ParseTipoIdToindex(TipoDeExpresion tipoid)
		{
			return (int)tipoid;
		}

		protected override ControlladorDeGestosFacialesEmocionales ObtenerUpdateData()
		{
			return this;
		}
	}
}
