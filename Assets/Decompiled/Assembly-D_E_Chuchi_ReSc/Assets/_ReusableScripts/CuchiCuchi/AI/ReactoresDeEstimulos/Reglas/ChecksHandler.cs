namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas
{
	public static class ChecksHandler
	{
		public static ModificableDeBool isDrawingModificable = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		public static bool isEditorDrawing => isDrawingModificable.Or(valor: false);
	}
}
