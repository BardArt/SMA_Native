namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics
{
	public interface IControlDeParpadeo
	{
		float cerradoWeightL { get; }

		float cerradoWeightR { get; }

		ControlDeParpadeoValores targets { get; set; }

		ControlDeParpadeoValores currents { get; }

		ControlDeParpadeoModificablesHolder modificableDeParpadeo { get; }

		ControlDeParpadeoModificablesHolder modificableDeGuiñoR { get; }

		ControlDeParpadeoModificablesHolder modificableDeGuiñoL { get; }

		ControlDeParpadeoModificablesHolder modificableDeAchiquitamiento { get; }

		ControlDeParpadeoModificablesHolder modificableDeAgrandamiento { get; }
	}
}
