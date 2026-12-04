using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Interpretaciones
{
	[Serializable]
	public class RequerimientoDeApariencia<Tenum> : RequerimientoGenetico<Tenum>, AgenciaBase.IRequerimiento where Tenum : Enum, IConvertible
	{
		public RequerimientoDeApariencia(string field, params Tenum[] aceptables)
			: base(field, aceptables)
		{
		}

		protected override string ObtenerLocalizadoDeField(string localizacion)
		{
			return InterpretacionDeAparienciaFisica.Localizado(m_field, localizacion);
		}

		public override bool Cumplido(ref IIntrepretacion postulantePersonalidad, ref IIntrepretacion postulanteApariencia)
		{
			int valor = postulanteApariencia.GetValor(m_field);
			return m_condicionesValores.Contains(valor);
		}
	}
}
