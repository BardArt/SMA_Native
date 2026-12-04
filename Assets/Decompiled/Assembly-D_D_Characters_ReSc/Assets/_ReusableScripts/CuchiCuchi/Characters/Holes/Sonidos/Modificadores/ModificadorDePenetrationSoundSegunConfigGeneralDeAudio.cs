using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Sonidos;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos.Modificadores
{
	public class ModificadorDePenetrationSoundSegunConfigGeneralDeAudio : ModificadorDePenetrationSound
	{
		public float calibrationDEBUG = 1f;

		protected override void OnRegistrandoPedido(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender)
		{
			pedido.mods.volumen *= Singleton<ConfiguracionGeneralDeAudio>.instance.intercouse * calibrationDEBUG;
		}
	}
}
