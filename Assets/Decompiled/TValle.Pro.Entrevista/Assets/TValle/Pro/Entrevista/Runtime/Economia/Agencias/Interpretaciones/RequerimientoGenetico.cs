using System;
using System.Collections.Generic;
using System.Text;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Interpretaciones
{
	public abstract class RequerimientoGenetico<Tenum> : AgenciaBase.IRequerimiento where Tenum : Enum, IConvertible
	{
		[SerializeField]
		[ReadOnlyUI]
		protected string m_field;

		[SerializeField]
		protected SerializableEnumHashSetListSlow<Tenum> m_condiciones = new SerializableEnumHashSetListSlow<Tenum>();

		protected HashSet<int> m_condicionesValores = new HashSet<int>();

		public RequerimientoGenetico(string field, params Tenum[] aceptables)
		{
			if (string.IsNullOrWhiteSpace(field))
			{
				throw new InvalidOperationException();
			}
			if (aceptables == null || aceptables.Length == 0)
			{
				throw new InvalidOperationException();
			}
			for (int i = 0; i < aceptables.Length; i++)
			{
				Tenum item = aceptables[i];
				m_condiciones.Add(item);
				m_condicionesValores.Add(item.ToInt32(null));
			}
			m_field = field;
		}

		public string DescripcionLocalizada(string localizacion)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string value = ObtenerLocalizadoDeField(localizacion);
			stringBuilder.Append(value);
			stringBuilder.Append(':');
			stringBuilder.Append(' ');
			for (int i = 0; i < m_condiciones.Count; i++)
			{
				string s = TextoLocalizadoAttribute.Localizado(m_condiciones[i], localizacion);
				stringBuilder.Append(s.FirstLetterToUpperCaseOthersToLower());
				if (!i.IsLastIndex(m_condiciones.Count))
				{
					stringBuilder.Append(',');
					stringBuilder.Append(' ');
				}
			}
			return stringBuilder.ToString();
		}

		public abstract bool Cumplido(ref IIntrepretacion postulantePersonalidad, ref IIntrepretacion postulanteApariencia);

		protected abstract string ObtenerLocalizadoDeField(string localizacion);
	}
}
