namespace Assets._ReusableScripts.Genetica
{
	public interface ISujetosMemoria<TSujeto> where TSujeto : ISujeto
	{
		void Init();

		bool Contiene(string sujetoID);

		bool EsValido(string sujetoID);

		TSujeto LeerSujetoEnMemoria(string sujetoID);

		bool EscribirSujetoEnMemoria(string sujetoID, TSujeto sujeto);

		void BorrarSujetoEnMemoria(string sujetoID);
	}
}
