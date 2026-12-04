namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public interface IEstadisticasDeHoleInterpretadorHelper
	{
		public delegate float OffsetGetterHandler(float input, RangeValueV2 rangoLocal);

		void VaginalProfundidadRangoDeSufrimiento(out OffsetGetterHandler offsetGetter, out RangeValueV2 rangoLocalCoitalPene, out float holeScale);

		void AnalProfundidadRangoDeSufrimiento(out OffsetGetterHandler offsetGetter, out RangeValueV2 rangoLocalCoitalPene, out float holeScale);

		void OralProfundidadRangoDeSufrimiento(out OffsetGetterHandler offsetGetter, out RangeValueV2 rangoLocalCoitalPene, out float holeScale);

		void VaginalAnchuraRangoDeSufrimiento(out OffsetGetterHandler offsetGetter, out RangeValueV2 rangoLocalCoitalPene, out float holeScale);

		void AnalAnchuraRangoDeSufrimiento(out OffsetGetterHandler offsetGetter, out RangeValueV2 rangoLocalCoitalPene, out float holeScale);

		void OralAnchuraRangoDeSufrimiento(out OffsetGetterHandler offsetGetter, out RangeValueV2 rangoLocalCoitalPene, out float holeScale);
	}
}
