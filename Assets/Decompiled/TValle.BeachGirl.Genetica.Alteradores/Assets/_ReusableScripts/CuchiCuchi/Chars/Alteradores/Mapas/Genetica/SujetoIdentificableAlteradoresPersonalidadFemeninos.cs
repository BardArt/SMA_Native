using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.Genetica;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica
{
	[CreateAssetMenu(fileName = "SujetoIdentificableAlteradoresPersonalidadFemeninos", menuName = "Objetos/Genetica/Sujeto Identificable Alteradores Personalidad Femeninos")]
	public class SujetoIdentificableAlteradoresPersonalidadFemeninos : SujetoAlteradoresPersonalidadFemeninos, ISujetoIdentificable, ISujeto, ISujetoNivel
	{
		[Space]
		[SerializeField]
		private int m_nivel;

		[SerializeField]
		private string m_ID = "default";

		private Guid? m_sujetoID;

		public int nivel
		{
			get
			{
				return m_nivel;
			}
			set
			{
				m_nivel = value;
			}
		}

		public Guid sujetoID
		{
			get
			{
				if (!m_sujetoID.HasValue)
				{
					try
					{
						m_sujetoID = new Guid(m_ID);
					}
					catch (Exception ex)
					{
						throw ex;
					}
				}
				return m_sujetoID.Value;
			}
			set
			{
				m_sujetoID = value;
				m_ID = m_sujetoID.ToString();
			}
		}

		void ISujetoNivel.SubirNivel()
		{
			m_nivel++;
		}

		public void SetStringID(string value)
		{
			m_ID = value;
		}

		public IReadOnlyList<ModificadoresDeAlterador> ObtenerAlteradorModificadores()
		{
			return @base.ObtenerAlteradorModificadores();
		}

		string ISujeto.name => base.name;
	}
}
