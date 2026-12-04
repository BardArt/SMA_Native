namespace Assets._ReusableScripts.Miscellaneous.Activables
{
	public delegate void IActivableAndEventHandler<TActivableAnd>(TActivableAnd sender) where TActivableAnd : IActivableAndOr;
}
