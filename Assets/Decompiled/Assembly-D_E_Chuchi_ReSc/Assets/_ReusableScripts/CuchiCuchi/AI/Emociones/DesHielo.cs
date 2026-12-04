using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	public sealed class DesHielo : Emocion
	{
		[Serializable]
		public class DesHieloMovimientoDeBone : DesHieloBase
		{
			public DesHieloMovimientoDeBone(ParteDelCuerpoHumano estimuladaParte, TipoDeEstimulo tipo, DireccionDeEstimulo direccion)
				: base(estimuladaParte, tipo, direccion)
			{
			}

			public static (int, int, int, int) Key(ParteDelCuerpoHumano estimuladaParte, TipoDeEstimulo tipo, DireccionDeEstimulo direccion)
			{
				return ((int)estimuladaParte, (int)tipo, (int)direccion, 0);
			}

			public override (int, int, int, int) GetKey()
			{
				return ((int)base.estimulada, (int)base.tipoDeEstimulo, (int)base.direccionDeEstimulo, 0);
			}
		}

		[Serializable]
		public class DesHieloCambioDePose : DesHieloBase
		{
			[SerializeField]
			[ReadOnlyUI]
			private TipoDeEstimuloCambiarPose m_subTipo;

			public TipoDeEstimuloCambiarPose subTipo => m_subTipo;

			public DesHieloCambioDePose(ParteDelCuerpoHumano estimuladaParte, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, TipoDeEstimuloCambiarPose SubTipo)
				: base(estimuladaParte, tipo, direccion)
			{
				m_subTipo = SubTipo;
			}

			public static (int, int, int, int) Key(ParteDelCuerpoHumano estimuladaParte, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, TipoDeEstimuloCambiarPose tipoCoital)
			{
				return ((int)estimuladaParte, (int)tipo, (int)direccion, (int)tipoCoital);
			}

			public override (int, int, int, int) GetKey()
			{
				return ((int)base.estimulada, (int)base.tipoDeEstimulo, (int)base.direccionDeEstimulo, (int)m_subTipo);
			}
		}

		[Serializable]
		public class DesHieloDesvestidura : DesHieloBase
		{
			[SerializeField]
			[ReadOnlyUI]
			private int m_subTipo;

			public int subTipo => m_subTipo;

			public DesHieloDesvestidura(ParteDelCuerpoHumano estimuladaParte, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, int SubTipo)
				: base(estimuladaParte, tipo, direccion)
			{
				m_subTipo = SubTipo;
			}

			public static (int, int, int, int) Key(ParteDelCuerpoHumano estimuladaParte, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, int subTipo)
			{
				return ((int)estimuladaParte, (int)tipo, (int)direccion, subTipo);
			}

			public override (int, int, int, int) GetKey()
			{
				return ((int)base.estimulada, (int)base.tipoDeEstimulo, (int)base.direccionDeEstimulo, m_subTipo);
			}
		}

		[Serializable]
		public class DesHieloCoital : DesHieloBase
		{
			[SerializeField]
			[ReadOnlyUI]
			private TipoDeEstimuloCoital m_tipoCoital;

			public TipoDeEstimuloCoital tipoDeEstimuloCoital => m_tipoCoital;

			public DesHieloCoital(ParteDelCuerpoHumano estimuladaParte, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, TipoDeEstimuloCoital tipoCoital)
				: base(estimuladaParte, tipo, direccion)
			{
				m_tipoCoital = tipoCoital;
			}

			public static (int, int, int, int) Key(ParteDelCuerpoHumano estimuladaParte, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, TipoDeEstimuloCoital tipoCoital)
			{
				return ((int)estimuladaParte, (int)tipo, (int)direccion, (int)tipoCoital);
			}

			public override (int, int, int, int) GetKey()
			{
				return ((int)base.estimulada, (int)base.tipoDeEstimulo, (int)base.direccionDeEstimulo, (int)m_tipoCoital);
			}
		}

		[Serializable]
		public class DesHieloTactil : DesHieloBase
		{
			[SerializeField]
			[ReadOnlyUI]
			private TipoDeEstimuloTactil m_tipoTactil;

			public TipoDeEstimuloTactil tipoDeEstimuloTactil => m_tipoTactil;

			public DesHieloTactil(ParteDelCuerpoHumano estimuladaParte, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, TipoDeEstimuloTactil tipoTactil)
				: base(estimuladaParte, tipo, direccion)
			{
				m_tipoTactil = tipoTactil;
			}

			public static (int, int, int, int) Key(ParteDelCuerpoHumano estimuladaParte, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, TipoDeEstimuloTactil tipoTactil)
			{
				return ((int)estimuladaParte, (int)tipo, (int)direccion, (int)tipoTactil);
			}

			public override (int, int, int, int) GetKey()
			{
				return ((int)base.estimulada, (int)base.tipoDeEstimulo, (int)base.direccionDeEstimulo, (int)m_tipoTactil);
			}
		}

		[Serializable]
		public class DesHieloVisual : DesHieloBase
		{
			[SerializeField]
			[ReadOnlyUI]
			private TipoDeEstimuloVisual m_tipoVisual;

			public TipoDeEstimuloVisual tipoDeEstimuloVisual => m_tipoVisual;

			public DesHieloVisual(ParteDelCuerpoHumano estimuladaParte, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, TipoDeEstimuloVisual tipoVisual)
				: base(estimuladaParte, tipo, direccion)
			{
				m_tipoVisual = tipoVisual;
			}

			public static (int, int, int, int) Key(ParteDelCuerpoHumano estimuladaParte, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, TipoDeEstimuloVisual tipoVisual)
			{
				return ((int)estimuladaParte, (int)tipo, (int)direccion, (int)tipoVisual);
			}

			public override (int, int, int, int) GetKey()
			{
				return ((int)base.estimulada, (int)base.tipoDeEstimulo, (int)base.direccionDeEstimulo, (int)m_tipoVisual);
			}
		}

		public abstract class DesHieloBase
		{
			public bool debugPrintVelocity;

			public PorcentageModificable value;

			[SerializeField]
			[ReadOnlyUI]
			private ParteDelCuerpoHumano m_estimulada;

			[SerializeField]
			[ReadOnlyUI]
			private TipoDeEstimulo m_tipoDeEstimulo;

			[SerializeField]
			[ReadOnlyUI]
			private DireccionDeEstimulo m_direccionDeEstimulo;

			public ParteDelCuerpoHumano estimulada => m_estimulada;

			public TipoDeEstimulo tipoDeEstimulo => m_tipoDeEstimulo;

			public DireccionDeEstimulo direccionDeEstimulo => m_direccionDeEstimulo;

			protected DesHieloBase(ParteDelCuerpoHumano estimuladaParte, TipoDeEstimulo tipo, DireccionDeEstimulo direccion)
			{
				if (tipo == TipoDeEstimulo.None)
				{
					throw new NotSupportedException();
				}
				m_tipoDeEstimulo = tipo;
				m_direccionDeEstimulo = direccion;
				m_estimulada = estimuladaParte;
			}

			public abstract (int, int, int, int) GetKey();
		}

		public enum Forzar
		{
			None,
			conHielo,
			sinHielo
		}

		private Dictionary<(int, int, int, int), DesHieloBase> m_DesHieloDeTiposDeEstimulo = new Dictionary<(int, int, int, int), DesHieloBase>();

		[SerializeField]
		private List<DesHieloCoital> m_Coitales = new List<DesHieloCoital>();

		[SerializeField]
		private List<DesHieloTactil> m_Tactiles = new List<DesHieloTactil>();

		[SerializeField]
		private List<DesHieloVisual> m_Visuales = new List<DesHieloVisual>();

		[SerializeField]
		private List<DesHieloCambioDePose> m_PeticionCambioDePose = new List<DesHieloCambioDePose>();

		[SerializeField]
		private List<DesHieloCambioDePose> m_CambioDePose = new List<DesHieloCambioDePose>();

		[SerializeField]
		private List<DesHieloMovimientoDeBone> m_PeticionMovimientoDeBone = new List<DesHieloMovimientoDeBone>();

		[SerializeField]
		private List<DesHieloMovimientoDeBone> m_MovimientoDeBone = new List<DesHieloMovimientoDeBone>();

		[SerializeField]
		private List<DesHieloDesvestidura> m_PeticionDesvestidura = new List<DesHieloDesvestidura>();

		[SerializeField]
		private List<DesHieloDesvestidura> m_Desvestidura = new List<DesHieloDesvestidura>();

		protected override bool modificadoresPuedenSubirHastaMaxValue => true;

		protected override bool limiteMinimoPuedeAlcanzar100 => false;

		public override float prioridad => 1f;

		public override ReaccionHumana reaccion => ReaccionHumana.desHielo;

		protected override float modificadorDeAumentoDeEmocionPorPersonalidad => m_Personalidad.desHieloGananciaPorPersonalidad * (1f / m_Personalidad.miedoGananciaPorPersonalidad);

		protected override float modificadorDeDisminucionEmocionPorPersonalidad => 1f / modificadorDeAumentoDeEmocionPorPersonalidad * m_Personalidad.miedoGananciaPorPersonalidad;

		protected override void UpdateValue(ref float aumento, ref float aumentoCrudo, ref float valorACambiar)
		{
			aumentoCrudo = aumento;
		}

		public float ObtenerValor(ICalculoDeInteracionEstimulante calculo)
		{
			(int, int, int, int) key;
			return ObtenerValor(calculo, out key);
		}

		public float ObtenerValor(ICalculoDeInteracionEstimulante calculo, out (int estimulado, int tipoDeEstimulo, int direccion, int subTipoDeEstimulo) key)
		{
			key = default((int, int, int, int));
			if (calculo?.estimuloBasico == null)
			{
				return 0f;
			}
			switch (calculo.estimuloBasico.tipoDeEstimulo)
			{
			case TipoDeEstimulo.tactil:
				return Mathf.Clamp(ObtenerValor(calculo.estimuloBasico as EstimuloTactil, out key), 0f, 100f);
			case TipoDeEstimulo.visual:
				return Mathf.Clamp(ObtenerValor(calculo.estimuloBasico as EstimuloVisual, out key), 0f, 100f);
			case TipoDeEstimulo.coital:
				return Mathf.Clamp(ObtenerValor(calculo.estimuloBasico as EstimuloPenetrante, out key), 0f, 100f);
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.peticionEjecucionDePose:
				return Mathf.Clamp(ObtenerValor(calculo.estimuloBasico as IEstimuloPorCambiarPose, out key), 0f, 100f);
			case TipoDeEstimulo.guiandoBone:
			case TipoDeEstimulo.manipulandoBone:
				return Mathf.Clamp(ObtenerValor(calculo.estimuloBasico as IEstimuloPorMovimientoDeBone, out key), 0f, 100f);
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.peticionDesvestidura:
				return Mathf.Clamp(ObtenerValor(calculo.estimuloBasico as EstimuloPorDesvestir, out key), 0f, 100f);
			default:
				Debug.LogWarning("No hay valores de deshielo para " + calculo.estimuloBasico.tipoDeEstimulo, this);
				return 100f;
			}
		}

		public float ObtenerValor(ICalculoDeInteracionEstimulanteDeParteEstimulante calculo, ParteQuePuedeEstimular? estimulante, ParteDelCuerpoHumano? estimulado, TipoDeEstimulo? tipoDeEstimulo, DireccionDeEstimulo? direccion, int? subTipoDeEstimulo)
		{
			(int, int, int, int) key;
			return ObtenerValor(calculo, out key, estimulante, estimulado, tipoDeEstimulo, direccion, subTipoDeEstimulo);
		}

		public float ObtenerValor(ICalculoDeInteracionEstimulanteDeParteEstimulante calculo, out (int estimulado, int tipoDeEstimulo, int direccion, int subTipoDeEstimulo) key, ParteQuePuedeEstimular? estimulante, ParteDelCuerpoHumano? estimulado, TipoDeEstimulo? tipoDeEstimulo, DireccionDeEstimulo? direccion, int? subTipoDeEstimulo)
		{
			key = default((int, int, int, int));
			if (calculo?.estimuloBasico == null)
			{
				return 0f;
			}
			ParteDelCuerpoHumano parteDelCuerpoHumano = estimulado ?? calculo.estimuloBasico.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed);
			TipoDeEstimulo tipoDeEstimulo2 = tipoDeEstimulo ?? calculo.estimuloBasico.tipoDeEstimulo;
			DireccionDeEstimulo direccion2 = direccion ?? calculo.estimuloBasico.tipo;
			int subTipoDeEstimulo2 = subTipoDeEstimulo ?? (estimulante ?? calculo.estimulanteParte).ObtenerTipoDeEstimulo(tipoDeEstimulo2, parteDelCuerpoHumano, calculo.tag == "golpe", calculo.estimuloBasico);
			return Mathf.Clamp(ObtenerValor(parteDelCuerpoHumano, tipoDeEstimulo2, direccion2, subTipoDeEstimulo2, out key), 0f, 100f);
		}

		public float ObtenerValor(ParteDelCuerpoHumano estimulado, TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, int subTipoDeEstimulo, out (int estimulado, int tipoDeEstimulo, int direccion, int subTipoDeEstimulo) key)
		{
			key = (estimulado: (int)estimulado, tipoDeEstimulo: (int)tipoDeEstimulo, direccion: (int)direccion, subTipoDeEstimulo: subTipoDeEstimulo);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				return 0f;
			}
			return desHieloBase.value.total;
		}

		private float ObtenerValor(EstimuloTactil estimulo, out (int, int, int, int) key)
		{
			key = default((int, int, int, int));
			if (estimulo == null)
			{
				return 0f;
			}
			key = ((int)estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), (int)estimulo.tipoDeEstimulo, (int)estimulo.tipo, (int)estimulo.tipoDeEstimuloTactil);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				return 0f;
			}
			return desHieloBase.value.total;
		}

		private float ObtenerValor(EstimuloVisual estimulo, out (int, int, int, int) key)
		{
			key = default((int, int, int, int));
			if (estimulo == null)
			{
				return 0f;
			}
			key = ((int)estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), (int)estimulo.tipoDeEstimulo, (int)estimulo.tipo, (int)estimulo.tipoDeEstimuloVisual);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				return 0f;
			}
			return desHieloBase.value.total;
		}

		private float ObtenerValor(EstimuloPenetrante estimulo, out (int, int, int, int) key)
		{
			key = default((int, int, int, int));
			if (estimulo == null)
			{
				return 0f;
			}
			key = ((int)estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), (int)estimulo.tipoDeEstimulo, (int)estimulo.tipo, (int)estimulo.tipoDeEstimuloCoital);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				return 0f;
			}
			return desHieloBase.value.total;
		}

		private float ObtenerValor(EstimuloPorDesvestir estimulo, out (int, int, int, int) key)
		{
			key = default((int, int, int, int));
			if (estimulo == null)
			{
				return 0f;
			}
			key = ((int)estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), (int)estimulo.tipoDeEstimulo, (int)estimulo.tipo, 0);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				return 0f;
			}
			return desHieloBase.value.total;
		}

		private float ObtenerValor(IEstimuloPorCambiarPose estimulo, out (int, int, int, int) key)
		{
			key = default((int, int, int, int));
			if (estimulo == null)
			{
				return 0f;
			}
			key = ((int)estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), (int)estimulo.tipoDeEstimulo, (int)estimulo.tipo, (int)estimulo.tipoDeEstimuloCambiarPose);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				return 0f;
			}
			return desHieloBase.value.total;
		}

		private float ObtenerValor(IEstimuloPorMovimientoDeBone estimulo, out (int, int, int, int) key)
		{
			key = default((int, int, int, int));
			if (estimulo == null)
			{
				return 0f;
			}
			key = ((int)estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), (int)estimulo.tipoDeEstimulo, (int)estimulo.tipo, 0);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				return 0f;
			}
			return desHieloBase.value.total;
		}

		public void RegistrarEstimuloGenerico(IInteracionEstimulanteBasica estimulo, float value, float desHieloGlobalMod, ref float generadoNoLimitado, ref float generadoLimitado)
		{
			if (!(estimulo is EstimuloVisual estimulo2))
			{
				if (!(estimulo is EstimuloTactil estimulo3))
				{
					if (!(estimulo is EstimuloPenetrante estimulo4))
					{
						if (!(estimulo is IEstimuloPorMovimientoDeBone estimulo5))
						{
							if (!(estimulo is IEstimuloPorCambiarPose estimulo6))
							{
								if (!(estimulo is EstimuloPorDesvestir estimulo7))
								{
									throw new ArgumentOutOfRangeException(estimulo.ToString());
								}
								RegistrarEstimulo(estimulo7, value, desHieloGlobalMod, ref generadoNoLimitado, ref generadoLimitado);
							}
							else
							{
								RegistrarEstimulo(estimulo6, value, desHieloGlobalMod, ref generadoNoLimitado, ref generadoLimitado);
							}
						}
						else
						{
							RegistrarEstimulo(estimulo5, value, desHieloGlobalMod, ref generadoNoLimitado, ref generadoLimitado);
						}
					}
					else
					{
						RegistrarEstimulo(estimulo4, value, desHieloGlobalMod, ref generadoNoLimitado, ref generadoLimitado);
					}
				}
				else
				{
					RegistrarEstimulo(estimulo3, value, desHieloGlobalMod, ref generadoNoLimitado, ref generadoLimitado);
				}
			}
			else
			{
				RegistrarEstimulo(estimulo2, value, desHieloGlobalMod, ref generadoNoLimitado, ref generadoLimitado);
			}
		}

		public void RegistrarEstimulo(IEstimuloPorCambiarPose estimulo, float value, float desHieloGlobalMod, ref float generadoNoLimitado, ref float generadoLimitado)
		{
			DesHieloCambioDePose desHieloCambioDePose = estimulo.tipoDeEstimulo switch
			{
				TipoDeEstimulo.ejecucionDePose => GetNotNullCambioDePose(estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), estimulo.tipo, estimulo.tipoDeEstimuloCambiarPose), 
				TipoDeEstimulo.peticionEjecucionDePose => GetNotNullPeticionCambioDePose(estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), estimulo.tipo, estimulo.tipoDeEstimuloCambiarPose), 
				_ => throw new ArgumentOutOfRangeException(estimulo.tipoDeEstimulo.ToString()), 
			};
			if (desHieloCambioDePose.value.total < 100f)
			{
				desHieloCambioDePose.value.moded += value;
				if (desHieloCambioDePose.debugPrintVelocity)
				{
					Debug.LogWarning(value / Time.deltaTime + " por segundo deshielo aumentando: " + estimulo.tipoDeEstimulo);
				}
			}
			else
			{
				desHieloGlobalMod *= 0.1f;
			}
			generadoLimitado += value * desHieloGlobalMod;
			generadoNoLimitado += value * desHieloGlobalMod;
		}

		public void RegistrarEstimulo(IEstimuloPorMovimientoDeBone estimulo, float value, float desHieloGlobalMod, ref float generadoNoLimitado, ref float generadoLimitado)
		{
			DesHieloMovimientoDeBone desHieloMovimientoDeBone = estimulo.tipoDeEstimulo switch
			{
				TipoDeEstimulo.manipulandoBone => GetNotNullMovimientoDeBone(estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), estimulo.tipo), 
				TipoDeEstimulo.guiandoBone => GetNotNullPeticionMovimientoDeBone(estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), estimulo.tipo), 
				_ => throw new ArgumentOutOfRangeException(estimulo.tipoDeEstimulo.ToString()), 
			};
			if (desHieloMovimientoDeBone.value.total < 100f)
			{
				desHieloMovimientoDeBone.value.moded += value;
				if (desHieloMovimientoDeBone.debugPrintVelocity)
				{
					Debug.LogWarning(value / Time.deltaTime + " por segundo deshielo aumentando: " + estimulo.tipoDeEstimulo);
				}
			}
			else
			{
				desHieloGlobalMod *= 0.1f;
			}
			generadoLimitado += value * desHieloGlobalMod;
			generadoNoLimitado += value * desHieloGlobalMod;
		}

		public void RegistrarEstimulo(EstimuloPorDesvestir estimulo, float value, float desHieloGlobalMod, ref float generadoNoLimitado, ref float generadoLimitado)
		{
			DesHieloDesvestidura desHieloDesvestidura = estimulo.tipoDeEstimulo switch
			{
				TipoDeEstimulo.peticionDesvestidura => GetNotNullPeticionDesvestir(estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), estimulo.tipo, 0), 
				TipoDeEstimulo.desvestidura => GetNotNullDesvestir(estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), estimulo.tipo, 0), 
				_ => throw new ArgumentOutOfRangeException(estimulo.tipoDeEstimulo.ToString()), 
			};
			if (desHieloDesvestidura.value.total < 100f)
			{
				desHieloDesvestidura.value.moded += value;
				if (desHieloDesvestidura.debugPrintVelocity)
				{
					Debug.LogWarning(value / Time.deltaTime + " por segundo deshielo aumentando: " + estimulo.tipoDeEstimulo);
				}
			}
			else
			{
				desHieloGlobalMod *= 0.1f;
			}
			generadoLimitado += value * desHieloGlobalMod;
			generadoNoLimitado += value * desHieloGlobalMod;
		}

		public void RegistrarEstimulo(EstimuloTactil estimulo, float value, float desHieloGlobalMod, ref float generadoNoLimitado, ref float generadoLimitado)
		{
			DesHieloTactil notNullTactil = GetNotNullTactil(estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), estimulo.tipo, estimulo.tipoDeEstimuloTactil);
			if (notNullTactil.value.total < 100f)
			{
				notNullTactil.value.moded += value;
				if (notNullTactil.debugPrintVelocity)
				{
					Debug.LogWarning(value / Time.deltaTime + " por segundo deshielo aumentando: " + estimulo.tipoDeEstimulo);
				}
			}
			else
			{
				desHieloGlobalMod *= 0.1f;
			}
			generadoLimitado += value * desHieloGlobalMod;
			generadoNoLimitado += value * desHieloGlobalMod;
		}

		public void RegistrarEstimulo(EstimuloPenetrante estimulo, float value, float desHieloGlobalMod, ref float generadoNoLimitado, ref float generadoLimitado)
		{
			DesHieloCoital notNullCoital = GetNotNullCoital(estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), estimulo.tipo, estimulo.tipoDeEstimuloCoital);
			if (notNullCoital.value.total < 100f)
			{
				notNullCoital.value.moded += value;
				if (notNullCoital.debugPrintVelocity)
				{
					Debug.LogWarning(value / Time.deltaTime + " por segundo deshielo aumentando: " + estimulo.tipoDeEstimulo);
				}
			}
			else
			{
				desHieloGlobalMod *= 0.1f;
			}
			generadoLimitado += value * desHieloGlobalMod;
			generadoNoLimitado += value * desHieloGlobalMod;
		}

		public void RegistrarEstimulo(EstimuloVisual estimulo, float value, float desHieloGlobalMod, ref float generadoNoLimitado, ref float generadoLimitado)
		{
			DesHieloVisual notNullVisual = GetNotNullVisual(estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), estimulo.tipo, estimulo.tipoDeEstimuloVisual);
			if (notNullVisual.value.total < 100f)
			{
				notNullVisual.value.moded += value;
				if (notNullVisual.debugPrintVelocity)
				{
					Debug.LogWarning(value / Time.deltaTime + " por segundo deshielo aumentando: " + estimulo.tipoDeEstimulo);
				}
			}
			else
			{
				desHieloGlobalMod *= 0.1f;
			}
			generadoLimitado += value * desHieloGlobalMod;
			generadoNoLimitado += value * desHieloGlobalMod;
		}

		public void SetTo(float value, TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante)
		{
			switch (tipoDeEstimulo)
			{
			case TipoDeEstimulo.tactil:
				SetTactilTo(value, estimulada, direccion, estimulante.ObtenerTipoDeEstimuloTactil(esGolpe: false, estimulada));
				break;
			case TipoDeEstimulo.visual:
				SetVisualTo(value, estimulada, direccion, estimulante.ObtenerTipoDeEstimuloVisual());
				break;
			case TipoDeEstimulo.coital:
				SetCoitalTo(value, estimulada, direccion, estimulante.ObtenerTipoDeEstimuloCoital());
				break;
			case TipoDeEstimulo.peticionDesvestidura:
				SetPeticionDesvestiduraTo(value, estimulada, direccion, 0);
				break;
			case TipoDeEstimulo.desvestidura:
				SetDesvestiduraTo(value, estimulada, direccion, 0);
				break;
			case TipoDeEstimulo.peticionEjecucionDePose:
				SetPeticionCambioDePoseTo(value, estimulada, direccion, TipoDeEstimuloCambiarPose.None);
				break;
			case TipoDeEstimulo.ejecucionDePose:
				SetCambioDePoseTo(value, estimulada, direccion, TipoDeEstimuloCambiarPose.None);
				break;
			case TipoDeEstimulo.guiandoBone:
				SetGuiandoDeBoneTo(value, estimulada, direccion);
				break;
			case TipoDeEstimulo.manipulandoBone:
				SetManipulacionDeBoneTo(value, estimulada, direccion);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
			}
		}

		public void SetCoitalTo(float value, ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, TipoDeEstimuloCoital subtipo)
		{
			GetNotNullCoital(estimulada, direccion, subtipo).value.moded += value;
		}

		public void SetTactilTo(float value, ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, TipoDeEstimuloTactil subtipo)
		{
			GetNotNullTactil(estimulada, direccion, subtipo).value.moded += value;
		}

		public void SetVisualTo(float value, ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, TipoDeEstimuloVisual subtipo)
		{
			GetNotNullVisual(estimulada, direccion, subtipo).value.moded += value;
		}

		public void SetPeticionCambioDePoseTo(float value, ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, TipoDeEstimuloCambiarPose subtipo)
		{
			GetNotNullPeticionCambioDePose(estimulada, direccion, subtipo).value.moded += value;
		}

		public void SetCambioDePoseTo(float value, ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, TipoDeEstimuloCambiarPose subtipo)
		{
			GetNotNullCambioDePose(estimulada, direccion, subtipo).value.moded += value;
		}

		public void SetPeticionDesvestiduraTo(float value, ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, int subtipo)
		{
			GetNotNullPeticionDesvestir(estimulada, direccion, subtipo).value.moded += value;
		}

		public void SetDesvestiduraTo(float value, ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, int subtipo)
		{
			GetNotNullDesvestir(estimulada, direccion, subtipo).value.moded += value;
		}

		public void SetGuiandoDeBoneTo(float value, ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion)
		{
			GetNotNullPeticionMovimientoDeBone(estimulada, direccion).value.moded += value;
		}

		public void SetManipulacionDeBoneTo(float value, ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion)
		{
			GetNotNullMovimientoDeBone(estimulada, direccion).value.moded += value;
		}

		private DesHieloVisual GetNotNullVisual(ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, TipoDeEstimuloVisual subtipo)
		{
			(int, int, int, int) key = DesHieloVisual.Key(estimulada, TipoDeEstimulo.visual, direccion, subtipo);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				desHieloBase = new DesHieloVisual(estimulada, TipoDeEstimulo.visual, direccion, subtipo);
				m_DesHieloDeTiposDeEstimulo.Add(key, desHieloBase);
				m_Visuales.Add((DesHieloVisual)desHieloBase);
			}
			return (DesHieloVisual)desHieloBase;
		}

		private DesHieloCoital GetNotNullCoital(ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, TipoDeEstimuloCoital subtipo)
		{
			(int, int, int, int) key = DesHieloCoital.Key(estimulada, TipoDeEstimulo.coital, direccion, subtipo);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				desHieloBase = new DesHieloCoital(estimulada, TipoDeEstimulo.coital, direccion, subtipo);
				m_DesHieloDeTiposDeEstimulo.Add(key, desHieloBase);
				m_Coitales.Add((DesHieloCoital)desHieloBase);
			}
			return (DesHieloCoital)desHieloBase;
		}

		private DesHieloTactil GetNotNullTactil(ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, TipoDeEstimuloTactil subtipo)
		{
			(int, int, int, int) key = DesHieloTactil.Key(estimulada, TipoDeEstimulo.tactil, direccion, subtipo);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				desHieloBase = new DesHieloTactil(estimulada, TipoDeEstimulo.tactil, direccion, subtipo);
				m_DesHieloDeTiposDeEstimulo.Add(key, desHieloBase);
				m_Tactiles.Add((DesHieloTactil)desHieloBase);
			}
			return (DesHieloTactil)desHieloBase;
		}

		private DesHieloCambioDePose GetNotNullCambioDePose(ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, TipoDeEstimuloCambiarPose subtipo)
		{
			(int, int, int, int) key = DesHieloCambioDePose.Key(estimulada, TipoDeEstimulo.ejecucionDePose, direccion, subtipo);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				desHieloBase = new DesHieloCambioDePose(estimulada, TipoDeEstimulo.ejecucionDePose, direccion, subtipo);
				m_DesHieloDeTiposDeEstimulo.Add(key, desHieloBase);
				m_CambioDePose.Add((DesHieloCambioDePose)desHieloBase);
			}
			return (DesHieloCambioDePose)desHieloBase;
		}

		private DesHieloCambioDePose GetNotNullPeticionCambioDePose(ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, TipoDeEstimuloCambiarPose subtipo)
		{
			(int, int, int, int) key = DesHieloCambioDePose.Key(estimulada, TipoDeEstimulo.peticionEjecucionDePose, direccion, subtipo);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				desHieloBase = new DesHieloCambioDePose(estimulada, TipoDeEstimulo.peticionEjecucionDePose, direccion, subtipo);
				m_DesHieloDeTiposDeEstimulo.Add(key, desHieloBase);
				m_PeticionCambioDePose.Add((DesHieloCambioDePose)desHieloBase);
			}
			return (DesHieloCambioDePose)desHieloBase;
		}

		private DesHieloDesvestidura GetNotNullPeticionDesvestir(ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, int subtipo)
		{
			(int, int, int, int) key = DesHieloDesvestidura.Key(estimulada, TipoDeEstimulo.peticionDesvestidura, direccion, subtipo);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				desHieloBase = new DesHieloDesvestidura(estimulada, TipoDeEstimulo.peticionDesvestidura, direccion, subtipo);
				m_DesHieloDeTiposDeEstimulo.Add(key, desHieloBase);
				m_PeticionDesvestidura.Add((DesHieloDesvestidura)desHieloBase);
			}
			return (DesHieloDesvestidura)desHieloBase;
		}

		private DesHieloDesvestidura GetNotNullDesvestir(ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion, int subtipo)
		{
			(int, int, int, int) key = DesHieloDesvestidura.Key(estimulada, TipoDeEstimulo.desvestidura, direccion, subtipo);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				desHieloBase = new DesHieloDesvestidura(estimulada, TipoDeEstimulo.desvestidura, direccion, subtipo);
				m_DesHieloDeTiposDeEstimulo.Add(key, desHieloBase);
				m_Desvestidura.Add((DesHieloDesvestidura)desHieloBase);
			}
			return (DesHieloDesvestidura)desHieloBase;
		}

		private DesHieloMovimientoDeBone GetNotNullMovimientoDeBone(ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion)
		{
			(int, int, int, int) key = DesHieloMovimientoDeBone.Key(estimulada, TipoDeEstimulo.manipulandoBone, direccion);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				desHieloBase = new DesHieloMovimientoDeBone(estimulada, TipoDeEstimulo.manipulandoBone, direccion);
				m_DesHieloDeTiposDeEstimulo.Add(key, desHieloBase);
				m_MovimientoDeBone.Add((DesHieloMovimientoDeBone)desHieloBase);
			}
			return (DesHieloMovimientoDeBone)desHieloBase;
		}

		private DesHieloMovimientoDeBone GetNotNullPeticionMovimientoDeBone(ParteDelCuerpoHumano estimulada, DireccionDeEstimulo direccion)
		{
			(int, int, int, int) key = DesHieloMovimientoDeBone.Key(estimulada, TipoDeEstimulo.guiandoBone, direccion);
			if (!m_DesHieloDeTiposDeEstimulo.TryGetValue(key, out var desHieloBase))
			{
				desHieloBase = new DesHieloMovimientoDeBone(estimulada, TipoDeEstimulo.guiandoBone, direccion);
				m_DesHieloDeTiposDeEstimulo.Add(key, desHieloBase);
				m_PeticionMovimientoDeBone.Add((DesHieloMovimientoDeBone)desHieloBase);
			}
			return (DesHieloMovimientoDeBone)desHieloBase;
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			foreach (KeyValuePair<(int, int, int, int), DesHieloBase> item in m_DesHieloDeTiposDeEstimulo)
			{
				item.Value.value = default(PorcentageModificable);
				SetValueNextUpdate(-10000f);
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Reset deshielos"
			};
		}
	}
}
