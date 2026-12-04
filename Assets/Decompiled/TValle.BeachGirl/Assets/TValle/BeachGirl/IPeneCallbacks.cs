namespace Assets.TValle.BeachGirl
{
	public interface IPeneCallbacks
	{
		event IPeneCallbacksHandler peneTryingEnterInHole;

		event IPeneCallbacksHandler peneEnteredInHole;

		event IPeneCallbacksHandler peneStayedInHole;

		event IPeneCallbacksHandler peneExitedInHole;
	}
}
