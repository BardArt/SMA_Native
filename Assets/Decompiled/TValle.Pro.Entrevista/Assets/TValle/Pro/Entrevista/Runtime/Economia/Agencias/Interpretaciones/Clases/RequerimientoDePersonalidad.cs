using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Interpretaciones.Clases
{
	[Serializable]
	public class RequerimientoDePersonalidad<Tenum> : RequerimientoGenetico<Tenum>, AgenciaBase.IRequerimiento where Tenum : Enum, IConvertible
	{
		public RequerimientoDePersonalidad(string field, params Tenum[] aceptables)
			: base(field, aceptables)
		{
		}

		protected override string ObtenerLocalizadoDeField(string localizacion)
		{
			return InterpretacionDePersonalidad_DELETE.Localizado(m_field, localizacion);
		}

		public override bool Cumplido(ref IIntrepretacion postulantePersonalidad, ref IIntrepretacion postulanteApariencia)
		{
			int valor = postulanteApariencia.GetValor(m_field);
			return m_condicionesValores.Contains(valor);
		}
	}
}
