namespace Assets._ReusableScripts.Genetica.Mapas.Abstracts
{
	internal interface IResultadoDeGruposAdder<TSujeto> where TSujeto : class, ISujeto
	{
		void ClearGrupos();

		void Add(TSujeto sujeto, ResultadoDeGrupos<TSujeto>.Grupo grupo);
	}
}
