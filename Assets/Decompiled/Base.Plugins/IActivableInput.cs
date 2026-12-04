public interface IActivableInput : IActivable
{
	bool movementActivado { get; set; }

	bool viewActivado { get; set; }

	bool actionActivado { get; set; }

	bool UIActivado { get; set; }
}
