namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public interface IUIElementoConValorModificable : IUIElemento
	{
		float GetValorAsModZeroToOne();

		void SetValorAsModZeroToOne(float valorZeroToOne, bool silenced);
	}
}
