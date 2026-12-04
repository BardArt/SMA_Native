using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Personalidades.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public class Deseos : AplicableCustomMonobehaviour
	{
		[Serializable]
		public class Modificadores
		{
			private Deseos m_owner;

			public void Init(Deseos owner)
			{
				m_owner = owner;
			}
		}

		[Serializable]
		public class Valores
		{
			private Deseos m_owner;

			private ForcedUpdateId m_updateID_labios;

			private ForcedUpdateId m_updateID_senos;

			private ForcedUpdateId m_updateID_entrepierna;

			private ForcedUpdateId m_updateID_trasero;

			[SerializeField]
			[ReadOnlyUI]
			private float m_labios;

			[SerializeField]
			[ReadOnlyUI]
			private float m_senos;

			[SerializeField]
			[ReadOnlyUI]
			private float m_entrepierna;

			[SerializeField]
			[ReadOnlyUI]
			private float m_trasero;

			[SerializeField]
			[ReadOnlyUI]
			private float m_labiosNoLimit;

			[SerializeField]
			[ReadOnlyUI]
			private float m_senosNoLimit;

			[SerializeField]
			[ReadOnlyUI]
			private float m_entrepiernaNoLimit;

			[SerializeField]
			[ReadOnlyUI]
			private float m_traseroNoLimit;

			[SerializeField]
			[ReadOnlyUI]
			private float m_labiosMax;

			[SerializeField]
			[ReadOnlyUI]
			private float m_senosMax;

			[SerializeField]
			[ReadOnlyUI]
			private float m_entrepiernaMax;

			[SerializeField]
			[ReadOnlyUI]
			private float m_traseroMax;

			public float labiosModBySexThresholds => Mathf.Lerp(-1f, 1f, MathfExtension.InverseLerpConMedio(m_owner.thresholdsNegativo.labios.deseoParaRechazarSex, 0f, m_owner.thresholdsPositivos.labios.deseoParaSex, labiosPercentage));

			public float senosModBySexThresholds => Mathf.Lerp(-1f, 1f, MathfExtension.InverseLerpConMedio(m_owner.thresholdsNegativo.senos.deseoParaRechazarSex, 0f, m_owner.thresholdsPositivos.senos.deseoParaSex, senosPercentage));

			public float entrepiernaModBySexThresholds => Mathf.Lerp(-1f, 1f, MathfExtension.InverseLerpConMedio(m_owner.thresholdsNegativo.entrepierna.deseoParaRechazarSex, 0f, m_owner.thresholdsPositivos.entrepierna.deseoParaSex, entrepiernaPercentage));

			public float traseroModBySexThresholds => Mathf.Lerp(-1f, 1f, MathfExtension.InverseLerpConMedio(m_owner.thresholdsNegativo.trasero.deseoParaRechazarSex, 0f, m_owner.thresholdsPositivos.trasero.deseoParaSex, traseroPercentage));

			public float labiosModByTeasingThresholds => Mathf.Lerp(-1f, 1f, MathfExtension.InverseLerpConMedio(m_owner.thresholdsNegativo.labios.deseoParaRechazarTeasing, 0f, m_owner.thresholdsPositivos.labios.deseoParaTeasing, labiosPercentage));

			public float senosModByTeasingThresholds => Mathf.Lerp(-1f, 1f, MathfExtension.InverseLerpConMedio(m_owner.thresholdsNegativo.senos.deseoParaRechazarTeasing, 0f, m_owner.thresholdsPositivos.senos.deseoParaTeasing, senosPercentage));

			public float entrepiernaModByTeasingThresholds => Mathf.Lerp(-1f, 1f, MathfExtension.InverseLerpConMedio(m_owner.thresholdsNegativo.entrepierna.deseoParaRechazarTeasing, 0f, m_owner.thresholdsPositivos.entrepierna.deseoParaTeasing, entrepiernaPercentage));

			public float traseroModByTeasingThresholds => Mathf.Lerp(-1f, 1f, MathfExtension.InverseLerpConMedio(m_owner.thresholdsNegativo.trasero.deseoParaRechazarTeasing, 0f, m_owner.thresholdsPositivos.trasero.deseoParaTeasing, traseroPercentage));

			public float labiosMod => labiosPercentage / 100f;

			public float senosMod => senosPercentage / 100f;

			public float entrepiernaMod => entrepiernaPercentage / 100f;

			public float traseroMod => traseroPercentage / 100f;

			public float labiosMax => m_labiosMax;

			public float senosMax => m_senosMax;

			public float entrepiernaMax => m_entrepiernaMax;

			public float traseroMax => m_traseroMax;

			public float labiosMaxASMod => labiosMax / 100f;

			public float senosMaxASMod => senosMax / 100f;

			public float entrepiernaMaxASMod => entrepiernaMax / 100f;

			public float traseroMaxASMod => traseroMax / 100f;

			public float labiosMaxASModBySexThresholds => Mathf.Lerp(0f, 1f, Mathf.InverseLerp(0f, m_owner.thresholdsPositivos.labios.deseoParaSex, labiosMax));

			public float senosMaxASModBySexThresholds => Mathf.Lerp(0f, 1f, Mathf.InverseLerp(0f, m_owner.thresholdsPositivos.senos.deseoParaSex, senosMax));

			public float entrepiernaMaxASModBySexThresholds => Mathf.Lerp(0f, 1f, Mathf.InverseLerp(0f, m_owner.thresholdsPositivos.entrepierna.deseoParaSex, entrepiernaMax));

			public float traseroMaxASModBySexThresholds => Mathf.Lerp(0f, 1f, Mathf.InverseLerp(0f, m_owner.thresholdsPositivos.trasero.deseoParaSex, traseroMax));

			public float labiosPercentageNoLimit
			{
				get
				{
					_ = labiosPercentage;
					return m_labiosNoLimit;
				}
			}

			public float senosPercentageNoLimit
			{
				get
				{
					_ = senosPercentage;
					return m_senosNoLimit;
				}
			}

			public float entrepiernaPercentageNoLimit
			{
				get
				{
					_ = entrepiernaPercentage;
					return m_entrepiernaNoLimit;
				}
			}

			public float traseroPercentageNoLimit
			{
				get
				{
					_ = traseroPercentage;
					return m_traseroNoLimit;
				}
			}

			public float labiosPercentage
			{
				get
				{
					if (m_updateID_labios.IsCurrent())
					{
						return m_labios;
					}
					m_updateID_labios = ForcedUpdateId.current;
					m_labios = GetDeseoPercentage(ref m_labiosMax, out m_labiosNoLimit, m_owner.m_sumablePercentage.labios, m_owner.m_modificablesPercentage.labios, m_owner.m_valoresMaximosSumablePercentage.labios, m_owner.m_valoresMaximosModificablePercentage.labios, m_owner.m_Personalidad.currentPersonalidad.deseos.valoresIniciales.labios, m_owner.m_addingValores.labios, m_owner.m_addingMaxValores.labios, m_owner.m_Personalidad.currentPersonalidad.deseos.maximosIniciales.labios);
					return m_labios;
				}
			}

			public float senosPercentage
			{
				get
				{
					if (m_updateID_senos.IsCurrent())
					{
						return m_senos;
					}
					m_updateID_senos = ForcedUpdateId.current;
					m_senos = GetDeseoPercentage(ref m_senosMax, out m_senosNoLimit, m_owner.m_sumablePercentage.senos, m_owner.m_modificablesPercentage.senos, m_owner.m_valoresMaximosSumablePercentage.senos, m_owner.m_valoresMaximosModificablePercentage.senos, m_owner.m_Personalidad.currentPersonalidad.deseos.valoresIniciales.senos, m_owner.m_addingValores.senos, m_owner.m_addingMaxValores.senos, m_owner.m_Personalidad.currentPersonalidad.deseos.maximosIniciales.senos);
					return m_senos;
				}
			}

			public float entrepiernaPercentage
			{
				get
				{
					if (m_updateID_entrepierna.IsCurrent())
					{
						return m_entrepierna;
					}
					m_updateID_entrepierna = ForcedUpdateId.current;
					m_entrepierna = GetDeseoPercentage(ref m_entrepiernaMax, out m_entrepiernaNoLimit, m_owner.m_sumablePercentage.entrepierna, m_owner.m_modificablesPercentage.entrepierna, m_owner.m_valoresMaximosSumablePercentage.entrepierna, m_owner.m_valoresMaximosModificablePercentage.entrepierna, m_owner.m_Personalidad.currentPersonalidad.deseos.valoresIniciales.entrepierna, m_owner.m_addingValores.entrepierna, m_owner.m_addingMaxValores.entrepierna, m_owner.m_Personalidad.currentPersonalidad.deseos.maximosIniciales.entrepierna);
					return m_entrepierna;
				}
			}

			public float traseroPercentage
			{
				get
				{
					if (m_updateID_trasero.IsCurrent())
					{
						return m_trasero;
					}
					m_updateID_trasero = ForcedUpdateId.current;
					m_trasero = GetDeseoPercentage(ref m_traseroMax, out m_traseroNoLimit, m_owner.m_sumablePercentage.trasero, m_owner.m_modificablesPercentage.trasero, m_owner.m_valoresMaximosSumablePercentage.trasero, m_owner.m_valoresMaximosModificablePercentage.trasero, m_owner.m_Personalidad.currentPersonalidad.deseos.valoresIniciales.trasero, m_owner.m_addingValores.trasero, m_owner.m_addingMaxValores.trasero, m_owner.m_Personalidad.currentPersonalidad.deseos.maximosIniciales.trasero);
					return m_trasero;
				}
			}

			public void Init(Deseos owner)
			{
				m_owner = owner;
			}

			private static float GetDeseoPercentage(ref float maxValor, out float percentageNoLimitado, ModificableDeFloat sumador, ModificableDeFloat modificador, ModificableDeFloat maxValoresSumador, ModificableDeFloat maxValoresModificador, float valorInicial, float valorAdded, float maximoValorAdded, float maximoInicial)
			{
				maxValor = maxValoresSumador.AdicinarValorIncluyendo(maximoInicial + maximoValorAdded);
				maxValor = maxValoresModificador.ModificarValor(maxValor);
				percentageNoLimitado = modificador.ModificarValor(sumador.AdicinarValorIncluyendo(valorInicial + valorAdded));
				return Mathf.Clamp(percentageNoLimitado, -100f, maxValor);
			}
		}

		[Serializable]
		public abstract class DeseoThresholds<T_Threshold>
		{
			protected Deseos m_owner;

			protected ForcedUpdateId m_updateID_Thresholds_labios;

			protected ForcedUpdateId m_updateID_Thresholds_senos;

			protected ForcedUpdateId m_updateID_Thresholds_entrepierna;

			protected ForcedUpdateId m_updateID_Thresholds_trasero;

			[SerializeField]
			[ReadOnlyUI]
			protected T_Threshold m_labiosThreshold;

			[SerializeField]
			[ReadOnlyUI]
			protected T_Threshold m_senosThreshold;

			[SerializeField]
			[ReadOnlyUI]
			protected T_Threshold m_entrepiernaThreshold;

			[SerializeField]
			[ReadOnlyUI]
			protected T_Threshold m_traseroThreshold;

			public void Init(Deseos owner)
			{
				m_owner = owner;
			}
		}

		[Serializable]
		public class DeseoThresholdsPositivos : DeseoThresholds<ThresholdPositivo>
		{
			public ThresholdPositivo labios
			{
				get
				{
					if (m_updateID_Thresholds_labios.IsCurrent())
					{
						return m_labiosThreshold;
					}
					m_updateID_Thresholds_labios = ForcedUpdateId.current;
					m_labiosThreshold = ThresholdPositivo.Producir(m_owner.m_Personalidad.GetTraitScore(TraitHumano.leGustaChupar));
					return m_labiosThreshold;
				}
			}

			public ThresholdPositivo senos
			{
				get
				{
					if (m_updateID_Thresholds_senos.IsCurrent())
					{
						return m_senosThreshold;
					}
					m_updateID_Thresholds_senos = ForcedUpdateId.current;
					m_senosThreshold = ThresholdPositivo.Producir(m_owner.m_Personalidad.GetTraitScore(TraitHumano.leGustaChupar));
					return m_senosThreshold;
				}
			}

			public ThresholdPositivo entrepierna
			{
				get
				{
					if (m_updateID_Thresholds_entrepierna.IsCurrent())
					{
						return m_entrepiernaThreshold;
					}
					m_updateID_Thresholds_entrepierna = ForcedUpdateId.current;
					m_entrepiernaThreshold = ThresholdPositivo.Producir(m_owner.m_Personalidad.GetTraitScore(TraitHumano.leGustaHacerEjercicio));
					return m_entrepiernaThreshold;
				}
			}

			public ThresholdPositivo trasero
			{
				get
				{
					if (m_updateID_Thresholds_trasero.IsCurrent())
					{
						return m_traseroThreshold;
					}
					m_updateID_Thresholds_trasero = ForcedUpdateId.current;
					m_traseroThreshold = ThresholdPositivo.Producir(m_owner.m_Personalidad.GetTraitScore(TraitHumano.leGustaHacerEjercicioNoNatural));
					return m_traseroThreshold;
				}
			}
		}

		[Serializable]
		public class DeseoThresholdsNegativo : DeseoThresholds<ThresholdNegativo>
		{
			public ThresholdNegativo labios
			{
				get
				{
					if (m_updateID_Thresholds_labios.IsCurrent())
					{
						return m_labiosThreshold;
					}
					m_updateID_Thresholds_labios = ForcedUpdateId.current;
					m_labiosThreshold = ThresholdNegativo.Producir(m_owner.m_Personalidad.GetTraitScore(TraitHumano.leGustaChupar));
					return m_labiosThreshold;
				}
			}

			public ThresholdNegativo senos
			{
				get
				{
					if (m_updateID_Thresholds_senos.IsCurrent())
					{
						return m_senosThreshold;
					}
					m_updateID_Thresholds_senos = ForcedUpdateId.current;
					m_senosThreshold = ThresholdNegativo.Producir(m_owner.m_Personalidad.GetTraitScore(TraitHumano.leGustaChupar));
					return m_senosThreshold;
				}
			}

			public ThresholdNegativo entrepierna
			{
				get
				{
					if (m_updateID_Thresholds_entrepierna.IsCurrent())
					{
						return m_entrepiernaThreshold;
					}
					m_updateID_Thresholds_entrepierna = ForcedUpdateId.current;
					m_entrepiernaThreshold = ThresholdNegativo.Producir(m_owner.m_Personalidad.GetTraitScore(TraitHumano.leGustaHacerEjercicio));
					return m_entrepiernaThreshold;
				}
			}

			public ThresholdNegativo trasero
			{
				get
				{
					if (m_updateID_Thresholds_trasero.IsCurrent())
					{
						return m_traseroThreshold;
					}
					m_updateID_Thresholds_trasero = ForcedUpdateId.current;
					m_traseroThreshold = ThresholdNegativo.Producir(m_owner.m_Personalidad.GetTraitScore(TraitHumano.leGustaHacerEjercicioNoNatural));
					return m_traseroThreshold;
				}
			}
		}

		[Serializable]
		public class Config
		{
			[NonSerialized]
			[Tooltip("De zero a uno, osea q se multiplca por 100 al subir deseos")]
			public float unidadDeAumentoLabiosMin = 0.0011109998f;

			[NonSerialized]
			[Tooltip("De zero a uno, osea q se multiplca por 100 al subir deseos")]
			public float unidadDeAumentoSenosMin = 0.0009998998f;

			[NonSerialized]
			[Tooltip("De zero a uno, osea q se multiplca por 100 al subir deseos")]
			public float unidadDeAumentoEntrepiernaMin = 0.0008887999f;

			[NonSerialized]
			[Tooltip("De zero a uno, osea q se multiplca por 100 al subir deseos")]
			public float unidadDeAumentoTraseroMin = 0.00077769987f;

			[NonSerialized]
			[Tooltip("De zero a uno, osea q se multiplca por 100 al subir deseos")]
			public float unidadDeAumentoLabiosMax = 0.003333333f;

			[NonSerialized]
			[Tooltip("De zero a uno, osea q se multiplca por 100 al subir deseos")]
			public float unidadDeAumentoSenosMax = 0.003333333f;

			[NonSerialized]
			[Tooltip("De zero a uno, osea q se multiplca por 100 al subir deseos")]
			public float unidadDeAumentoEntrepiernaMax = 0.003333333f;

			[NonSerialized]
			[Tooltip("De zero a uno, osea q se multiplca por 100 al subir deseos")]
			public float unidadDeAumentoTraseroMax = 0.003333333f;

			public float modPorPlacer = 1f;

			public float modPorDolorV2 = 0.75f;

			public float modPorRabiaV2 = 0.5f;

			public float modPorOtherEmocionV2 = 0.25f;
		}

		[Serializable]
		public class Sumables : MapaDeDeseos.Valores<ModificableDeFloat>
		{
			public Sumables()
			{
				entrepierna = new ModificableDeFloat(0f);
				trasero = new ModificableDeFloat(0f);
				senos = new ModificableDeFloat(0f);
				labios = new ModificableDeFloat(0f);
			}
		}

		[Serializable]
		public class Modificables : MapaDeDeseos.Valores<ModificableDeFloat>
		{
			public Modificables()
			{
				entrepierna = new ModificableDeFloat(1f);
				trasero = new ModificableDeFloat(1f);
				senos = new ModificableDeFloat(1f);
				labios = new ModificableDeFloat(1f);
			}
		}

		[Serializable]
		public class MaxValues : MapaDeDeseos.Valores<ModificableDeFloat>
		{
			public MaxValues()
			{
				entrepierna = new ModificableDeFloat(0f);
				trasero = new ModificableDeFloat(0f);
				senos = new ModificableDeFloat(0f);
				labios = new ModificableDeFloat(0f);
			}
		}

		[Serializable]
		public struct ThresholdPositivo
		{
			private static ThresholdPositivo muyAlto = new ThresholdPositivo
			{
				deseoParaTeasing = 20f,
				deseoParaSex = 60f
			};

			private static ThresholdPositivo alto = new ThresholdPositivo
			{
				deseoParaTeasing = 30f,
				deseoParaSex = 70f
			};

			private static ThresholdPositivo normal = new ThresholdPositivo
			{
				deseoParaTeasing = 40f,
				deseoParaSex = 80f
			};

			private static ThresholdPositivo bajo = new ThresholdPositivo
			{
				deseoParaTeasing = 50f,
				deseoParaSex = 90f
			};

			private static ThresholdPositivo muyBajo = new ThresholdPositivo
			{
				deseoParaTeasing = 60f,
				deseoParaSex = 100f
			};

			public float deseoParaTeasing;

			public float deseoParaSex;

			public static ThresholdPositivo Producir(HumanTraitScore trait)
			{
				return trait switch
				{
					HumanTraitScore.normal => normal, 
					HumanTraitScore.alto => alto, 
					HumanTraitScore.muyAlto => muyAlto, 
					HumanTraitScore.bajo => bajo, 
					HumanTraitScore.muyBajo => muyBajo, 
					_ => throw new ArgumentOutOfRangeException(trait.ToString()), 
				};
			}
		}

		[Serializable]
		public struct ThresholdNegativo
		{
			private static ThresholdNegativo muyAlto = new ThresholdNegativo
			{
				deseoParaRechazarTeasing = -100f,
				deseoParaRechazarSex = -60f
			};

			private static ThresholdNegativo alto = new ThresholdNegativo
			{
				deseoParaRechazarTeasing = -90f,
				deseoParaRechazarSex = -50f
			};

			private static ThresholdNegativo normal = new ThresholdNegativo
			{
				deseoParaRechazarTeasing = -80f,
				deseoParaRechazarSex = -40f
			};

			private static ThresholdNegativo bajo = new ThresholdNegativo
			{
				deseoParaRechazarTeasing = -70f,
				deseoParaRechazarSex = -30f
			};

			private static ThresholdNegativo muyBajo = new ThresholdNegativo
			{
				deseoParaRechazarTeasing = -60f,
				deseoParaRechazarSex = -20f
			};

			public float deseoParaRechazarTeasing;

			public float deseoParaRechazarSex;

			public static ThresholdNegativo Producir(HumanTraitScore trait)
			{
				return trait switch
				{
					HumanTraitScore.normal => normal, 
					HumanTraitScore.alto => alto, 
					HumanTraitScore.muyAlto => muyAlto, 
					HumanTraitScore.bajo => bajo, 
					HumanTraitScore.muyBajo => muyBajo, 
					_ => throw new ArgumentOutOfRangeException(trait.ToString()), 
				};
			}
		}

		private Personalidad m_Personalidad;

		[SerializeField]
		private Config m_devConfig = new Config();

		[SerializeField]
		private ModificableDeFloat m_reduccionDeDeseosPorOrgasmosSumable = new ModificableDeFloat(0f);

		[SerializeField]
		private Modificables m_modificablesGains = new Modificables();

		[SerializeField]
		private Sumables m_sumablePercentage = new Sumables();

		[SerializeField]
		private Modificables m_modificablesPercentage = new Modificables();

		[SerializeField]
		private MaxValues m_valoresMaximosSumablePercentage = new MaxValues();

		[SerializeField]
		private Modificables m_valoresMaximosModificablePercentage = new Modificables();

		[SerializeField]
		private MapaDeDeseos.ValoresFloat m_addingValores = new MapaDeDeseos.ValoresFloat();

		[SerializeField]
		private MapaDeDeseos.ValoresFloat m_addingMaxValores = new MapaDeDeseos.ValoresFloat();

		[SerializeField]
		private Valores m_valores = new Valores();

		[SerializeField]
		private DeseoThresholdsPositivos m_thresholdsPositivos = new DeseoThresholdsPositivos();

		[SerializeField]
		private DeseoThresholdsNegativo m_thresholdsNegativo = new DeseoThresholdsNegativo();

		private Placer m_placer;

		private IFemaleCharacterIdleable m_FemaleCharacterIdleable;

		private float DeseoGananciaPrimario;

		private float DeseoGananciaSegundario;

		private float DeseoGananciaTerciario;

		private float DeseoGananciaPositvos;

		private float DeseoGananciaNegativos;

		private float aumentoLabiosNext;

		private float aumentoSenosNext;

		private float aumentoTraseroNext;

		private float aumentoEntrepiernaNext;

		private float currentPlacerW;

		private static List<ICalculoDeInteracionEstimulanteConEstado> calculosDeOrgasmoTEMP = new List<ICalculoDeInteracionEstimulanteConEstado>();

		public ModificableDeFloat reduccionDeDeseosPorOrgasmosSumable => m_reduccionDeDeseosPorOrgasmosSumable;

		public Modificables modificablesGains => m_modificablesGains;

		public Modificables modificablesPercentage => m_modificablesPercentage;

		public Sumables sumablePercentage => m_sumablePercentage;

		public MaxValues valoresMaximosSumablePercentage => m_valoresMaximosSumablePercentage;

		public Modificables valoresMaximosModificablePercentage => m_valoresMaximosModificablePercentage;

		public Valores valores => m_valores;

		public DeseoThresholdsPositivos thresholdsPositivos => m_thresholdsPositivos;

		public DeseoThresholdsNegativo thresholdsNegativo => m_thresholdsNegativo;

		public float deseoGananciaPrimario
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.deseoGananciaPrimario);
				return traitScore switch
				{
					HumanTraitScore.normal => 1f, 
					HumanTraitScore.alto => 1.1111f, 
					HumanTraitScore.muyAlto => 1.25f, 
					HumanTraitScore.bajo => 0.9f, 
					HumanTraitScore.muyBajo => 0.8f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float deseoGananciaSegundario
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.deseoGananciaSegundario);
				return traitScore switch
				{
					HumanTraitScore.normal => 0.5f, 
					HumanTraitScore.alto => 0.75f, 
					HumanTraitScore.muyAlto => 1f, 
					HumanTraitScore.bajo => 0.3333f, 
					HumanTraitScore.muyBajo => 0.25f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float deseoGananciaTerciario
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.deseoGananciaTerciario);
				return traitScore switch
				{
					HumanTraitScore.normal => 0.25f, 
					HumanTraitScore.alto => 0.375f, 
					HumanTraitScore.muyAlto => 0.5f, 
					HumanTraitScore.bajo => 0.16666f, 
					HumanTraitScore.muyBajo => 0.125f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float deseoGananciaPositvos
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.deseoGananciaPorEstimulosPositivos);
				return traitScore switch
				{
					HumanTraitScore.normal => 1f, 
					HumanTraitScore.alto => 1.5f, 
					HumanTraitScore.muyAlto => 2f, 
					HumanTraitScore.bajo => 0.666f, 
					HumanTraitScore.muyBajo => 0.5f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float deseoGananciaNegativos
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.deseoGananciaPorEstimulosNegativos);
				return traitScore switch
				{
					HumanTraitScore.normal => -0.333f, 
					HumanTraitScore.alto => -0.0001f, 
					HumanTraitScore.muyAlto => 0.1f, 
					HumanTraitScore.bajo => -0.666f, 
					HumanTraitScore.muyBajo => -1f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_placer = this.GetComponentEnRoot<Placer>();
			if (m_placer == null)
			{
				throw new ArgumentNullException("m_placer", "m_placer null reference.");
			}
			m_FemaleCharacterIdleable = this.GetComponentEnRoot<IFemaleCharacterIdleable>();
			if (m_FemaleCharacterIdleable == null)
			{
				throw new ArgumentNullException("m_FemaleCharacterIdleable", "m_FemaleCharacterIdleable null reference.");
			}
			m_thresholdsPositivos.Init(this);
			m_thresholdsNegativo.Init(this);
			m_valores.Init(this);
		}

		public void PreProcesado()
		{
			DeseoGananciaPrimario = deseoGananciaPrimario;
			DeseoGananciaSegundario = deseoGananciaSegundario;
			DeseoGananciaTerciario = deseoGananciaTerciario;
			DeseoGananciaPositvos = deseoGananciaPositvos;
			DeseoGananciaNegativos = deseoGananciaNegativos;
			currentPlacerW = m_placer.value.mod;
			float t = currentPlacerW.InInOutOutPow(3f, 1f, 0.9f);
			aumentoLabiosNext = Mathf.Lerp(m_devConfig.unidadDeAumentoLabiosMin, m_devConfig.unidadDeAumentoLabiosMax, t);
			aumentoSenosNext = Mathf.Lerp(m_devConfig.unidadDeAumentoSenosMin, m_devConfig.unidadDeAumentoSenosMax, t);
			aumentoTraseroNext = Mathf.Lerp(m_devConfig.unidadDeAumentoTraseroMin, m_devConfig.unidadDeAumentoTraseroMax, t);
			aumentoEntrepiernaNext = Mathf.Lerp(m_devConfig.unidadDeAumentoEntrepiernaMin, m_devConfig.unidadDeAumentoEntrepiernaMax, t);
		}

		public void RegistrarEstimuloV2(ICalculoDeInteracionEstimulanteConEstado calculo)
		{
			if (calculo.EsOrgasmo())
			{
				calculosDeOrgasmoTEMP.Add(calculo);
			}
			if (!(currentPlacerW < 1f))
			{
				return;
			}
			for (int i = 0; i < calculo.estimuloBasico.partesDelCuerpoHumanoEstimuladas.Count; i++)
			{
				RegistrarEstimulo(calculo.estimuloBasico.partesDelCuerpoHumanoEstimuladas[i], calculo, DeseoGananciaPrimario, DeseoGananciaSegundario, DeseoGananciaTerciario, DeseoGananciaPositvos, DeseoGananciaNegativos);
			}
			if (calculo.EstimuloInvertidoEsValido())
			{
				for (int j = 0; j < calculo.estimuloInvertidoBasico.partesDelCuerpoHumanoEstimuladas.Count; j++)
				{
					RegistrarEstimuloInv(calculo.estimuloInvertidoBasico.partesDelCuerpoHumanoEstimuladas[j], calculo, DeseoGananciaPrimario, DeseoGananciaSegundario, DeseoGananciaTerciario, DeseoGananciaPositvos, DeseoGananciaNegativos);
				}
			}
		}

		private void RegistrarEstimulo(ParteDelCuerpoHumano parteEstimulada, ICalculoDeInteracionEstimulanteConEstado calculo, float DeseoGananciaPrimario, float DeseoGananciaSegundario, float DeseoGananciaTerciario, float DeseoGananciaPositvos, float DeseoGananciaNegativos)
		{
			switch (parteEstimulada)
			{
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.lengua:
				AumentarDeseoLabios(aumentoLabiosNext * 100f * Time.deltaTime * DeseoGananciaPrimario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo));
				break;
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
				AumentarDeseoLabios(aumentoLabiosNext * 100f * Time.deltaTime * DeseoGananciaSegundario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo));
				break;
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.orejas:
				AumentarDeseoLabios(aumentoLabiosNext * 100f * Time.deltaTime * DeseoGananciaTerciario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo));
				break;
			case ParteDelCuerpoHumano.pezones:
				AumentarDeseoSenos(aumentoSenosNext * 100f * Time.deltaTime * DeseoGananciaPrimario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo));
				break;
			case ParteDelCuerpoHumano.senos:
				AumentarDeseoSenos(aumentoSenosNext * 100f * Time.deltaTime * DeseoGananciaSegundario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo));
				break;
			case ParteDelCuerpoHumano.pecho:
				AumentarDeseoSenos(aumentoSenosNext * 100f * Time.deltaTime * DeseoGananciaTerciario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo));
				break;
			case ParteDelCuerpoHumano.ano:
				AumentarDeseoNalgas(aumentoTraseroNext * 100f * Time.deltaTime * DeseoGananciaPrimario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo));
				break;
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.nalgas:
				AumentarDeseoNalgas(aumentoTraseroNext * 100f * Time.deltaTime * DeseoGananciaSegundario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo));
				break;
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.piernas:
			{
				float amount2 = (aumentoEntrepiernaNext + aumentoTraseroNext) / 2f * 100f * Time.deltaTime * DeseoGananciaTerciario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo);
				AumentarDeseoNalgas(amount2);
				AumentarDeseoEntrepierna(amount2);
				break;
			}
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.vag:
				AumentarDeseoEntrepierna(aumentoEntrepiernaNext * 100f * Time.deltaTime * DeseoGananciaPrimario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo));
				break;
			case ParteDelCuerpoHumano.vientreBajo:
				AumentarDeseoEntrepierna(aumentoEntrepiernaNext * 100f * Time.deltaTime * DeseoGananciaSegundario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo));
				break;
			case ParteDelCuerpoHumano.vientre:
				AumentarDeseoEntrepierna(aumentoEntrepiernaNext * 100f * Time.deltaTime * DeseoGananciaTerciario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo));
				break;
			case ParteDelCuerpoHumano.perineo:
			{
				float amount = (aumentoEntrepiernaNext + aumentoTraseroNext) / 2f * 100f * Time.deltaTime * DeseoGananciaSegundario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo);
				AumentarDeseoNalgas(amount);
				AumentarDeseoEntrepierna(amount);
				break;
			}
			case ParteDelCuerpoHumano.pene:
			{
				float num2 = 100f * Time.deltaTime * DeseoGananciaPrimario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo);
				AumentarDeseoLabios(aumentoLabiosNext * num2);
				AumentarDeseoSenos(aumentoSenosNext * num2);
				AumentarDeseoNalgas(aumentoTraseroNext * num2);
				AumentarDeseoEntrepierna(aumentoEntrepiernaNext * num2);
				break;
			}
			case ParteDelCuerpoHumano.testiculos:
			{
				float num = 100f * Time.deltaTime * DeseoGananciaPrimario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo);
				AumentarDeseoLabios(aumentoLabiosNext * num);
				AumentarDeseoSenos(aumentoSenosNext * num);
				AumentarDeseoNalgas(aumentoTraseroNext * num);
				AumentarDeseoEntrepierna(aumentoEntrepiernaNext * num);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(parteEstimulada.ToString());
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
				break;
			}
		}

		private void RegistrarEstimuloInv(ParteDelCuerpoHumano parteEstimuladaInv, ICalculoDeInteracionEstimulanteConEstado calculo, float DeseoGananciaPrimario, float DeseoGananciaSegundario, float DeseoGananciaTerciario, float DeseoGananciaPositvos, float DeseoGananciaNegativos)
		{
			switch (parteEstimuladaInv)
			{
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
			{
				float num3 = 100f * Time.deltaTime * DeseoGananciaPrimario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo);
				AumentarDeseoLabios(aumentoLabiosNext * num3);
				AumentarDeseoSenos(aumentoSenosNext * num3);
				AumentarDeseoNalgas(aumentoTraseroNext * num3);
				AumentarDeseoEntrepierna(aumentoEntrepiernaNext * num3);
				break;
			}
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.vientre:
			{
				float num2 = 100f * Time.deltaTime * DeseoGananciaSegundario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo);
				AumentarDeseoLabios(aumentoLabiosNext * num2);
				AumentarDeseoSenos(aumentoSenosNext * num2);
				AumentarDeseoNalgas(aumentoTraseroNext * num2);
				AumentarDeseoEntrepierna(aumentoEntrepiernaNext * num2);
				break;
			}
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.lengua:
			{
				float num = 100f * Time.deltaTime * DeseoGananciaTerciario * ModPorEmocion(calculo, m_devConfig, DeseoGananciaPositvos, DeseoGananciaNegativos) * ModPorTipoDeInteraccion(calculo);
				AumentarDeseoLabios(aumentoLabiosNext * num);
				AumentarDeseoSenos(aumentoSenosNext * num);
				AumentarDeseoNalgas(aumentoTraseroNext * num);
				AumentarDeseoEntrepierna(aumentoEntrepiernaNext * num);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(parteEstimuladaInv.ToString());
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.orejas:
				break;
			}
		}

		public void PostProcesado()
		{
			try
			{
				if (calculosDeOrgasmoTEMP.Count > 0)
				{
					float trasero = 0f;
					float entrepierna = 0f;
					float senos = 0f;
					float boca = 0f;
					bool enAutoInteraccionCoitalHead = m_FemaleCharacterIdleable.enAutoInteraccionCoitalHead;
					bool enAutoInteraccionCoitalHips = m_FemaleCharacterIdleable.enAutoInteraccionCoitalHips;
					foreach (ICalculoDeInteracionEstimulanteConEstado item in calculosDeOrgasmoTEMP)
					{
						float estimuloGeneradoEnFrame = item.estimuloGeneradoEnFrame;
						for (int i = 0; i < item.estimuloBasico.partesDelCuerpoHumanoEstimuladas.Count; i++)
						{
							AddAGenerado(item.estimuloBasico.partesDelCuerpoHumanoEstimuladas[i], estimuloGeneradoEnFrame, ref trasero, ref entrepierna, ref senos, ref boca, DeseoGananciaPrimario, DeseoGananciaSegundario, DeseoGananciaTerciario);
						}
						if (item.EstimuloInvertidoEsValido())
						{
							for (int j = 0; j < item.estimuloInvertidoBasico.partesDelCuerpoHumanoEstimuladas.Count; j++)
							{
								AddAGenerado(item.estimuloInvertidoBasico.partesDelCuerpoHumanoEstimuladas[j], estimuloGeneradoEnFrame, ref trasero, ref entrepierna, ref senos, ref boca, DeseoGananciaPrimario, DeseoGananciaSegundario, DeseoGananciaTerciario);
							}
						}
					}
					float disminucionNoAuto;
					float disminucionAutoSex;
					switch (m_Personalidad.GetTraitScore(TraitHumano.deseosResiliance))
					{
					case HumanTraitScore.muyAlto:
						disminucionNoAuto = 0.1f;
						disminucionAutoSex = 0.3f;
						break;
					case HumanTraitScore.alto:
						disminucionNoAuto = 0.2f;
						disminucionAutoSex = 0.35f;
						break;
					case HumanTraitScore.normal:
						disminucionNoAuto = 0.3f;
						disminucionAutoSex = 0.4f;
						break;
					case HumanTraitScore.bajo:
						disminucionNoAuto = 0.4f;
						disminucionAutoSex = 0.45f;
						break;
					case HumanTraitScore.muyBajo:
						disminucionNoAuto = 0.5f;
						disminucionAutoSex = 0.5f;
						break;
					default:
						throw new ArgumentOutOfRangeException(m_Personalidad.GetTraitScore(TraitHumano.deseosResiliance).ToString());
					}
					float dismunicionModificado = m_reduccionDeDeseosPorOrgasmosSumable.AdicinarValorIncluyendo(0f);
					if (entrepierna >= trasero && entrepierna >= senos && entrepierna >= boca)
					{
						float entrepiernaPercentageNoLimit = m_valores.entrepiernaPercentageNoLimit;
						if (!enAutoInteraccionCoitalHips)
						{
							disminucionAutoSex = 1f;
						}
						m_addingValores.entrepierna -= GetReduccion(entrepiernaPercentageNoLimit, disminucionNoAuto, disminucionAutoSex, dismunicionModificado);
					}
					if (trasero >= entrepierna && trasero >= senos && trasero >= boca)
					{
						float traseroPercentageNoLimit = m_valores.traseroPercentageNoLimit;
						if (!enAutoInteraccionCoitalHips)
						{
							disminucionAutoSex = 1f;
						}
						m_addingValores.trasero -= GetReduccion(traseroPercentageNoLimit, disminucionNoAuto, disminucionAutoSex, dismunicionModificado);
					}
					if (boca >= trasero && boca >= senos && boca >= entrepierna)
					{
						float labiosPercentageNoLimit = m_valores.labiosPercentageNoLimit;
						if (!enAutoInteraccionCoitalHead)
						{
							disminucionAutoSex = 1f;
						}
						m_addingValores.labios -= GetReduccion(labiosPercentageNoLimit, disminucionNoAuto, disminucionAutoSex, dismunicionModificado);
					}
					if (senos >= trasero && senos >= entrepierna && senos >= boca)
					{
						float senosPercentageNoLimit = m_valores.senosPercentageNoLimit;
						m_addingValores.senos -= GetReduccion(senosPercentageNoLimit, disminucionNoAuto, disminucionAutoSex, dismunicionModificado);
					}
				}
				m_addingValores.ClampAll(-9999f, 9999f);
				m_addingMaxValores.ClampAll(-999f, 999f);
			}
			finally
			{
				calculosDeOrgasmoTEMP.Clear();
			}
			static float GetReduccion(float currentPercent, float num, float num2, float num3)
			{
				if (currentPercent <= 33f)
				{
					currentPercent = 33f;
				}
				return Mathf.Clamp(currentPercent * num + currentPercent * num2 + currentPercent * num3, 0f, currentPercent);
			}
		}

		private void AddAGenerado(ParteDelCuerpoHumano parteEstimulada, float generado, ref float trasero, ref float entrepierna, ref float senos, ref float boca, float DeseoGananciaPrimario, float DeseoGananciaSegundario, float DeseoGananciaTerciario)
		{
			switch (parteEstimulada)
			{
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.lengua:
				boca += generado * DeseoGananciaPrimario;
				break;
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
				boca += generado * DeseoGananciaSegundario;
				break;
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.orejas:
				boca += generado * DeseoGananciaTerciario;
				break;
			case ParteDelCuerpoHumano.pezones:
				senos += generado * DeseoGananciaPrimario;
				break;
			case ParteDelCuerpoHumano.senos:
				senos += generado * DeseoGananciaSegundario;
				break;
			case ParteDelCuerpoHumano.pecho:
				senos += generado * DeseoGananciaTerciario;
				break;
			case ParteDelCuerpoHumano.ano:
				trasero += generado * DeseoGananciaPrimario;
				break;
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.nalgas:
				trasero += generado * DeseoGananciaSegundario;
				break;
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.piernas:
				trasero += generado * DeseoGananciaTerciario;
				entrepierna += generado * DeseoGananciaTerciario;
				break;
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.vag:
				entrepierna += generado * DeseoGananciaPrimario;
				break;
			case ParteDelCuerpoHumano.vientreBajo:
				entrepierna += generado * DeseoGananciaSegundario;
				break;
			case ParteDelCuerpoHumano.vientre:
				entrepierna += generado * DeseoGananciaTerciario;
				break;
			case ParteDelCuerpoHumano.perineo:
				trasero += generado * DeseoGananciaSegundario;
				entrepierna += generado * DeseoGananciaSegundario;
				break;
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
				break;
			}
		}

		public void AumentarDeseoLabios(float amount, bool modificar = true, float addingMaxValorMod = 0.05f)
		{
			float num = (modificar ? GetGainDeLabios() : 1f);
			m_addingValores.labios = Mathf.Clamp(m_addingValores.labios + amount * num, float.MinValue, float.MaxValue);
			m_addingMaxValores.labios = Mathf.Clamp(m_addingMaxValores.labios + amount * num * addingMaxValorMod, float.MinValue, float.MaxValue);
		}

		public float GetGainDeLabios()
		{
			MapaDeDeseos.AumentosMod initialAumentoMods = m_Personalidad.currentPersonalidad.deseos.initialAumentoMods;
			return m_modificablesGains.labios.ModificarValor(initialAumentoMods.labios);
		}

		public void AumentarDeseoSenos(float amount, bool modificar = true, float addingMaxValorMod = 0.05f)
		{
			float num = (modificar ? GetGainDeSenos() : 1f);
			m_addingValores.senos = Mathf.Clamp(m_addingValores.senos + amount * num, float.MinValue, float.MaxValue);
			m_addingMaxValores.senos = Mathf.Clamp(m_addingMaxValores.senos + amount * num * addingMaxValorMod, float.MinValue, float.MaxValue);
		}

		public float GetGainDeSenos()
		{
			MapaDeDeseos.AumentosMod initialAumentoMods = m_Personalidad.currentPersonalidad.deseos.initialAumentoMods;
			return m_modificablesGains.senos.ModificarValor(initialAumentoMods.senos);
		}

		public void AumentarDeseoNalgas(float amount, bool modificar = true, float addingMaxValorMod = 0.05f)
		{
			float num = (modificar ? GetGainDeNalgas() : 1f);
			m_addingValores.trasero = Mathf.Clamp(m_addingValores.trasero + amount * num, float.MinValue, float.MaxValue);
			m_addingMaxValores.trasero = Mathf.Clamp(m_addingMaxValores.trasero + amount * num * addingMaxValorMod, float.MinValue, float.MaxValue);
		}

		public float GetGainDeNalgas()
		{
			MapaDeDeseos.AumentosMod initialAumentoMods = m_Personalidad.currentPersonalidad.deseos.initialAumentoMods;
			return m_modificablesGains.trasero.ModificarValor(initialAumentoMods.trasero);
		}

		public void AumentarDeseoEntrepierna(float amount, bool modificar = true, float addingMaxValorMod = 0.05f)
		{
			float num = (modificar ? GetGainDeEntrepierna() : 1f);
			m_addingValores.entrepierna = Mathf.Clamp(m_addingValores.entrepierna + amount * num, float.MinValue, float.MaxValue);
			m_addingMaxValores.entrepierna = Mathf.Clamp(m_addingMaxValores.entrepierna + amount * num * addingMaxValorMod, float.MinValue, float.MaxValue);
		}

		public float GetGainDeEntrepierna()
		{
			MapaDeDeseos.AumentosMod initialAumentoMods = m_Personalidad.currentPersonalidad.deseos.initialAumentoMods;
			return m_modificablesGains.entrepierna.ModificarValor(initialAumentoMods.entrepierna);
		}

		public void ResetDeseos()
		{
			m_addingValores.entrepierna = (m_addingValores.trasero = (m_addingValores.senos = (m_addingValores.labios = 0f)));
		}

		private static float ModPorEmocion(ICalculoDeEstimulo calculo, Config m_devConfig, float deseoGananciaPositvos, float deseoGananciaNegativos)
		{
			ReaccionHumana reaccion = calculo.emocion.reaccion;
			float num = ((!reaccion.EsPositiva()) ? deseoGananciaNegativos : deseoGananciaPositvos);
			return reaccion switch
			{
				ReaccionHumana.dolor => num * m_devConfig.modPorDolorV2, 
				ReaccionHumana.rabia => num * m_devConfig.modPorRabiaV2, 
				ReaccionHumana.placer => num * m_devConfig.modPorPlacer, 
				_ => num * m_devConfig.modPorOtherEmocionV2, 
			};
		}

		private float ModPorTipoDeInteraccion(ICalculoDeInteracionEstimulante calculo)
		{
			TipoDeEstimulo tipoDeEstimulo = calculo.estimuloBasico.tipoDeEstimulo;
			MapaDeDeseos.SensibilidadesPorTiposDeInteraccion initialSensibilidades = m_Personalidad.currentPersonalidad.deseos.initialSensibilidades;
			switch (tipoDeEstimulo)
			{
			case TipoDeEstimulo.visual:
				return initialSensibilidades.visuales;
			case TipoDeEstimulo.auditiva:
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
				return initialSensibilidades.verbales;
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.agarrante:
			case TipoDeEstimulo.empujante:
			case TipoDeEstimulo.manipulandoBone:
				return initialSensibilidades.tactiles;
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.ejecucionDePose:
				return initialSensibilidades.exposicion;
			case TipoDeEstimulo.coital:
				return initialSensibilidades.coitales;
			default:
				throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
			}
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			_ = valores.entrepiernaPercentage;
			_ = valores.traseroPercentage;
			_ = valores.labiosPercentage;
			_ = valores.senosPercentage;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Simular Pedir Valores",
				editorTimeVisible = false
			};
		}
	}
}
