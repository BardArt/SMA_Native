using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.NPCs;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs
{
	[CreateAssetMenu(fileName = "SujetoIdentificableNpcAlteradoresFemeninos", menuName = "Objetos/Genetica/Sujeto Identificable Npc Alteradores Femeninos")]
	public class SujetoIdentificableNpcAlteradoresFemeninos : AplicableScriptable, ISujetoIdentificableNpc, ISujetoNpc, INpc, INpcIdentificable, ISujetoNivel, ISujetoCalificable
	{
		[SerializeField]
		private string m_ID = "default";

		[SerializeField]
		private StringKeyStringValueDictionary m_extraData = new StringKeyStringValueDictionary();

		private Guid? m_NpcID;

		public SujetoIdentificableAlteradoresAparienciaFemeninos aparienciaFisicaMapa;

		public SujetoIdentificableAlteradoresPersonalidadFemeninos personalidadMapa;

		int ISujetoNivel.nivel
		{
			get
			{
				return Mathf.Max((((ISujetoNivel)aparienciaFisicaMapa)?.nivel).GetValueOrDefault(), (((ISujetoNivel)personalidadMapa)?.nivel).GetValueOrDefault());
			}
			set
			{
				ISujetoNivel sujetoNivel = aparienciaFisicaMapa;
				if (sujetoNivel != null)
				{
					sujetoNivel.nivel = value;
				}
				ISujetoNivel sujetoNivel2 = personalidadMapa;
				if (sujetoNivel2 != null)
				{
					sujetoNivel2.nivel = value;
				}
			}
		}

		public bool rated
		{
			get
			{
				return m_extraData.FindDataBool("Rated", defaultValue: false);
			}
			set
			{
				m_extraData.AddData("Rated", value);
			}
		}

		public bool interviewed
		{
			get
			{
				return m_extraData.FindDataBool("Interviewed", defaultValue: false);
			}
			set
			{
				m_extraData.AddData("Interviewed", value);
			}
		}

		[Obsolete("", true)]
		public bool calificado
		{
			get
			{
				return m_extraData.FindDataBool("CALIFICADO", defaultValue: false);
			}
			set
			{
				m_extraData.AddData("CALIFICADO", value);
			}
		}

		public Guid NpcID
		{
			get
			{
				if (!m_NpcID.HasValue)
				{
					try
					{
						m_NpcID = new Guid(m_ID);
					}
					catch (Exception ex)
					{
						Debug.LogException(ex, this);
						throw ex;
					}
				}
				return m_NpcID.Value;
			}
			set
			{
				m_NpcID = value;
				m_ID = m_NpcID.ToString();
			}
		}

		public ISujetoIdentificable aparienciaFisica => aparienciaFisicaMapa;

		public ISujetoIdentificable personalidad => personalidadMapa;

		public ISerializedDataContainer dataContainer => m_extraData;

		[Obsolete]
		void ISujetoNivel.SubirNivel()
		{
			((ISujetoNivel)aparienciaFisicaMapa)?.SubirNivel();
			((ISujetoNivel)personalidadMapa)?.SubirNivel();
		}

		public void SetStringID(string value)
		{
			m_ID = value;
		}

		public void Destruir()
		{
			aparienciaFisicaMapa?.Destruir();
			personalidadMapa?.Destruir();
			if (!TValleEditorTools.IsPersistent(this))
			{
				UnityEngine.Object.Destroy(this);
			}
		}

		public IReadOnlyDictionary<string, string> GetAllData()
		{
			return m_extraData;
		}

		string ISujetoCalificable.name => base.name;
	}
}
