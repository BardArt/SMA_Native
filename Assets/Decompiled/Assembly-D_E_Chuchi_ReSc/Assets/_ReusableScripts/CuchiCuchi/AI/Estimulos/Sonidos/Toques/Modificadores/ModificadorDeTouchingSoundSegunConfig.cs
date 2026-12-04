using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques.Modificadores;
using Assets._ReusableScripts.Sonidos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.Sonidos.Toques.Modificadores
{
	public class ModificadorDeTouchingSoundSegunConfig : ModificadorDeTouchingSound
	{
		public float calibrationDEBUG = 1f;

		protected override void OnRegistrando(EstimuloTactil toque, SonidoProductor other, ref SonidoMods mods, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender)
		{
			mods.volumen *= Singleton<ConfiguracionGeneralDeAudio>.instance.skinTouch * calibrationDEBUG;
		}
	}
}
