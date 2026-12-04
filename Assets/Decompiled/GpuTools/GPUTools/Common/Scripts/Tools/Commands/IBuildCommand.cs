namespace GPUTools.Common.Scripts.Tools.Commands
{
	public interface IBuildCommand
	{
		void Build();

		void Dispatch();

		void UpdateSettings();

		void Dispose();
	}
}
