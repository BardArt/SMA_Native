using System;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics
{
	[Serializable]
	public class ControlDeParpadeoModificablesHolder
	{
		public ModificableDeFloat power = new ModificableDeFloat(1f);

		public ModificableDeFloat tiempoIn = new ModificableDeFloat(1f);

		public ModificableDeFloat tiempoOut = new ModificableDeFloat(1f);

		public void Modificar(ref float powerValor, ref float tiempoInValor, ref float tiempoOutValor)
		{
			ModificadorDeFloatBase.Data valor = new ModificadorDeFloatBase.Data
			{
				valor = powerValor
			};
			ModificadorDeFloatBase.Data valor2 = new ModificadorDeFloatBase.Data
			{
				valor = tiempoInValor
			};
			ModificadorDeFloatBase.Data valor3 = new ModificadorDeFloatBase.Data
			{
				valor = tiempoOutValor
			};
			power.ModificarValor(ref valor);
			tiempoIn.ModificarValor(ref valor2);
			tiempoOut.ModificarValor(ref valor3);
			powerValor = valor.valor;
			tiempoInValor = valor2.valor;
			tiempoOutValor = valor3.valor;
		}
	}
}
