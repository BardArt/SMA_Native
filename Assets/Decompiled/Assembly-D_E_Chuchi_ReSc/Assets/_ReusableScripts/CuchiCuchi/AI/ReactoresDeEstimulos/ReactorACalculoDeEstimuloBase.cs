using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public abstract class ReactorACalculoDeEstimuloBase<TCalculo> : ReactorACalculoDeEstimuloBase where TCalculo : class, ICalculoDeEstimulo
	{
		public abstract bool ReaccionarACalculo(TCalculo calculo);

		public abstract bool ReaccionarACalculos(IReadOnlyList<TCalculo> calculos);

		protected sealed override float ModificadorDeCoolDown(object arg)
		{
			if (!(arg is TCalculo val))
			{
				return 1f;
			}
			if (arg is ICalculoDeEstimuloReaccionable { ignorarCoolDown: not false })
			{
				return 0f;
			}
			float num = 1f;
			num = val.tipo switch
			{
				TipoDeCalculoDeEstimulo.None => num * 1f, 
				TipoDeCalculoDeEstimulo.frame => num * 1f, 
				TipoDeCalculoDeEstimulo.sesionComienza => num * 0.95f, 
				TipoDeCalculoDeEstimulo.sesionEnCurso => num * 0.99f, 
				TipoDeCalculoDeEstimulo.sesionTermina => num * 0.94f, 
				_ => throw new ArgumentOutOfRangeException(val.tipo.ToString()), 
			};
			if (val.producidoPor != null)
			{
				num = val.producidoPor.tipo switch
				{
					TipoDeCalculadorDeEstimulo.None => num * 1f, 
					TipoDeCalculadorDeEstimulo.frame => num * 1f, 
					TipoDeCalculadorDeEstimulo.sesionEspecifica => num * 0.95f, 
					TipoDeCalculadorDeEstimulo.sesionEspecificaDe => num * 0.9f, 
					TipoDeCalculadorDeEstimulo.sesionGeneral => num * 0.975f, 
					TipoDeCalculadorDeEstimulo.sesionGeneralDe => num * 0.96f, 
					TipoDeCalculadorDeEstimulo.sesionGeneralDeTipoDeCualquierEmocion => num * 0.98f, 
					_ => throw new ArgumentOutOfRangeException(val.producidoPor.tipo.ToString()), 
				};
			}
			return CoolDownModificadorParaCalculo(val) * num;
		}

		protected sealed override float ModificadorDeProbabilidadPorSegundo(object arg)
		{
			if (!(arg is TCalculo val))
			{
				return 1f;
			}
			if (arg is ICalculoDeEstimuloReaccionable { ignorarProbabilidad: not false })
			{
				return float.MaxValue;
			}
			float num = 1f;
			num = val.tipo switch
			{
				TipoDeCalculoDeEstimulo.None => num * 1f, 
				TipoDeCalculoDeEstimulo.frame => num * 1f, 
				TipoDeCalculoDeEstimulo.sesionComienza => num * 1.2f, 
				TipoDeCalculoDeEstimulo.sesionEnCurso => num * 1.1f, 
				TipoDeCalculoDeEstimulo.sesionTermina => num * 1.3f, 
				_ => throw new ArgumentOutOfRangeException(val.tipo.ToString()), 
			};
			if (val.producidoPor != null)
			{
				num = val.producidoPor.tipo switch
				{
					TipoDeCalculadorDeEstimulo.None => num * 1f, 
					TipoDeCalculadorDeEstimulo.frame => num * 1f, 
					TipoDeCalculadorDeEstimulo.sesionEspecifica => num * 1.2f, 
					TipoDeCalculadorDeEstimulo.sesionEspecificaDe => num * 1.15f, 
					TipoDeCalculadorDeEstimulo.sesionGeneral => num * 1.05f, 
					TipoDeCalculadorDeEstimulo.sesionGeneralDe => num * 1.1f, 
					TipoDeCalculadorDeEstimulo.sesionGeneralDeTipoDeCualquierEmocion => num * 1.05f, 
					_ => throw new ArgumentOutOfRangeException(val.producidoPor.tipo.ToString()), 
				};
			}
			return ProbabilidadPorSegundoModificadorParaCalculo(val) * num;
		}

		public sealed override bool ReactorPadrePuedeReaccionar(ReactorPadre padre, object arg, out bool negarTodos)
		{
			if (arg == null)
			{
				negarTodos = false;
				return true;
			}
			return PadrePuedeReaccionar(padre, arg as TCalculo, arg, out negarTodos);
		}

		protected abstract bool CalculoEsValido(TCalculo calculo);

		protected abstract bool ReaccionarCalculo(TCalculo calculo);

		protected abstract float CoolDownModificadorParaCalculo(TCalculo calculo);

		protected abstract float ProbabilidadPorSegundoModificadorParaCalculo(TCalculo calculo);

		protected virtual bool PadrePuedeReaccionar(ReactorPadre padre, TCalculo calculo, object arg, out bool negarTodos)
		{
			negarTodos = false;
			return true;
		}
	}
	public abstract class ReactorACalculoDeEstimuloBase : ReactorPadre
	{
		[Header("Condiciones: Todas Deben Ser Verdaderas")]
		public bool debugBreakCondiciones;

		public Condicion condicionesGenerales = new Condicion();

		[Tooltip("Si un trigger se cumple se aplican las condiciones del trigger, si no se ignoran. Solo puede entrar a un trigger")]
		public CondicionesConTriggerParallel condicionesParallelas = new CondicionesConTriggerParallel();

		private List<ICheckeadorDeCalculo> m_condicionesTEMP = new List<ICheckeadorDeCalculo>();

		protected virtual int OnLoadCondiciones(List<ICheckeadorDeCalculo> result)
		{
			return 0;
		}

		protected bool CondicionesSeCumplen(ICalculoDeEstimulo calculo)
		{
			try
			{
				int num = 0;
				if (condicionesGenerales.reglas.Count > 0)
				{
					m_condicionesTEMP.Add(condicionesGenerales);
					num += condicionesGenerales.reglas.Count;
				}
				if (condicionesParallelas.condiciones.Count > 0)
				{
					m_condicionesTEMP.Add(condicionesParallelas);
					num += condicionesParallelas.condiciones.Count;
				}
				num += OnLoadCondiciones(m_condicionesTEMP);
				if (num <= 0)
				{
					return true;
				}
				for (int i = 0; i < m_condicionesTEMP.Count; i++)
				{
					if (!(m_condicionesTEMP[i]?.Check(calculo) ?? true))
					{
						return false;
					}
				}
				return true;
			}
			finally
			{
				m_condicionesTEMP.Clear();
			}
		}
	}
}
