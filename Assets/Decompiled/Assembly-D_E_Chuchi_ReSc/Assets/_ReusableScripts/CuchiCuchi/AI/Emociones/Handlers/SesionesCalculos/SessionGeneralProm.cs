using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos
{
	public abstract class SessionGeneralProm<TCalculador, TSelf, TResultWrapper, T_TipoDeEstimuloSegundario> : SessionDeCalculosDeEstimuloPromiscua<TCalculador, TSelf, TResultWrapper, T_TipoDeEstimuloSegundario>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where TCalculador : ICalculadorDeEstimuloConCalculos, IActivable where TSelf : SessionDeCalculosDeEstimuloPromiscua<TCalculador, TSelf, TResultWrapper, T_TipoDeEstimuloSegundario> where TResultWrapper : SessionDeCalculosDeEstimuloPromiscua<TCalculador, TSelf, TResultWrapper, T_TipoDeEstimuloSegundario>.ResultadoDeSession, IClearable, new() where T_TipoDeEstimuloSegundario : struct
	{
		public virtual DireccionDeEstimulo direccionDeEstimulo => DireccionDeEstimulo.recibida;

		public sealed override TipoDeCalculadorDeEstimulo tipo => TipoDeCalculadorDeEstimulo.sesionGeneral;

		protected override bool EsAcumulable(ICalculoDeEstimulo calculo)
		{
			if (calculo is ICalculoDeInteracionEstimulante)
			{
				return (calculo as ICalculoDeInteracionEstimulante).estimuloBasico.tipo == direccionDeEstimulo;
			}
			return false;
		}

		protected override void Acumulado(TResultWrapper resultado, ICalculoDeEstimulo resultadoAcumulado, ICalculoDeEstimulo acumulando)
		{
		}

		protected override void Acumuladondo(TResultWrapper resultado, ICalculoDeEstimulo resultadoAcumulado, ICalculoDeEstimulo acumulando)
		{
			(resultadoAcumulado as ICalculoDeEstimuloDeParteEstimulante).estimulanteParte = (resultadoAcumulado as ICalculoDeEstimuloDeParteEstimulante).estimulanteParte;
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
