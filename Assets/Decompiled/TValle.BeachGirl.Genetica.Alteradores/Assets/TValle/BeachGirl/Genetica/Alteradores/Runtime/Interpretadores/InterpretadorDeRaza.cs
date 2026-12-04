using System;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretadorDeRaza
	{
		public static InterpretacionDeRaza Interpretar(IRazaInterpretadorHelper helper)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			return new InterpretacionDeRaza
			{
				african = InterHelper.GetParaGenesDefault<Interpretacion.CantidadNoContable>(MathfExtension.InverseLerpConMedio(0.7f, 0.85f, 1f, helper.african)),
				nordic = InterHelper.GetParaGenesDefault<Interpretacion.CantidadNoContable>(MathfExtension.InverseLerpConMedio(0.7f, 0.85f, 1f, helper.cau)),
				asian = InterHelper.GetParaGenesDefault<Interpretacion.CantidadNoContable>(MathfExtension.InverseLerpConMedio(0.7f, 0.85f, 1f, helper.asian)),
				hispanic = InterHelper.GetParaGenesDefault<Interpretacion.CantidadNoContable>(MathfExtension.InverseLerpConMedio(0.7f, 0.85f, 1f, helper.latina)),
				elf = InterHelper.GetParaGenesDefault<Interpretacion.CantidadNoContable>(MathfExtension.InverseLerpConMedio(0.7f, 0.85f, 1f, helper.anime))
			};
		}
	}
}
