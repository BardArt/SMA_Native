namespace Assets.TValle.BeachGirl.Estimulos.Runtime
{
	public interface IInteracionEstimulanteInversible : IInteracionEstimulanteBasica
	{
		void ClearInvertedCopy();

		void ClearOriginalCopy();

		void SetAsInvertedCopy(IInteracionEstimulanteBasica original);

		void SwitchReferencias();
	}
}
