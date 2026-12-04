namespace Assets._ReusableScripts
{
	public interface IControllerColaDePrioridad
	{
		bool AlgunaOrndeEjecutandose();

		bool AlgunaOrndeDeteniendose();

		bool OrdenEstaTerminando(IOrdenDeController orden);
	}
}
