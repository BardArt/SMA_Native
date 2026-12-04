namespace Assets
{
	public interface IConfiguracionParaTarget<Ttarget>
	{
		void Aplicar(ref Ttarget target);

		bool Validar();
	}
}
