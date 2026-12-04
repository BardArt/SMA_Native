using System;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	[Serializable]
	public class CalculoDeEstimuloPorPenetracionHoleResultadoProfunda : CalculoDeEstimuloPorPenetracionHoleResultadoSimpleBase, ICalculoDeEstimuloCoitalHoleProfundaV2, ICalculoDeEstimuloCoitalHoleSimple, ICalculoDeEstimulo<EstimuloPenetrante>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante, ICalculoDeEstimuloCoitalHole, ICalculoDeEstimuloCoitalHoleConSubTipoSegundario
	{
		public override float estimuloGeneradoEnFrame => data.estado.estimulacionGeneradaEnFrame;

		public override int cantidadDeEstados => 1;

		public override bool esSingleEstado => true;

		[Obsolete("", true)]
		UmbralBasico.Estado ICalculoDeEstimuloCoitalHole.anchura => default(UmbralBasico.Estado);

		[Obsolete("", true)]
		UmbralBasico.Estado ICalculoDeEstimuloCoitalHole.apertura => default(UmbralBasico.Estado);

		[Obsolete("", true)]
		UmbralBasico.Estado ICalculoDeEstimuloCoitalHole.movimiento => default(UmbralBasico.Estado);

		[Obsolete("", true)]
		UmbralBasico.Estado ICalculoDeEstimuloCoitalHole.penetracion => default(UmbralBasico.Estado);

		[Obsolete("", true)]
		UmbralBasico.Estado ICalculoDeEstimuloCoitalHole.profundidad => data.estado;

		public TipoDeEstimuloCoitalSegundaria GetTipoDeEstimuloCoitalSegundariaDeIndex(int estadoIndex)
		{
			return TipoDeEstimuloCoitalSegundaria.profundidad;
		}

		public override void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
		{
			estado = default(UmbralBasico.Estado);
			if (index == 0)
			{
				estado = data.estado;
			}
		}

		public override void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
		{
			if (index == 0)
			{
				data.estado = estado;
			}
		}

		public override void GetSingleEstado(out UmbralBasico.Estado estado)
		{
			estado = data.estado;
		}

		public override void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
		{
			data.estado = estado;
		}

		public void GetEstadoProfundidadReference(out UmbralBasico.Estado profundidad)
		{
			profundidad = data.estado;
		}

		public void GetEstados(out UmbralBasico.Estado penetracion, out UmbralBasico.Estado apertura, out UmbralBasico.Estado movimiento, out UmbralBasico.Estado profundidad, out UmbralBasico.Estado anchura)
		{
			apertura = default(UmbralBasico.Estado);
			movimiento = default(UmbralBasico.Estado);
			profundidad = data.estado;
			anchura = default(UmbralBasico.Estado);
			penetracion = default(UmbralBasico.Estado);
		}

		public void SetEstado(TipoDeEstimuloCoitalSegundaria tipo, ref UmbralBasico.Estado estado)
		{
			if (tipo == TipoDeEstimuloCoitalSegundaria.profundidad)
			{
				data.estado = estado;
				return;
			}
			throw new ArgumentOutOfRangeException(tipo.ToString());
		}

		public void SetEstadoAny(ref UmbralBasico.Estado estado)
		{
			data.estado = estado;
		}
	}
}
