using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;

namespace Assets._ReusableScripts
{
	public class Luces : Singleton<Luces>
	{
		private ModificableDeFloat m_modificableDeEmisionDeCamaraScreens = new ModificableDeFloat(1f);

		public ModificableDeFloat modificableDeEmisionDeCamaraScreens => m_modificableDeEmisionDeCamaraScreens;
	}
}
