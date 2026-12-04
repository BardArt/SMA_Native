using System;
using System.Collections;
using System.Collections.Generic;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.Genetica.NPCs.Mapas
{
	[CreateAssetMenu(fileName = "PiscinaDeNpcsIdentificables", menuName = "Objetos/Genetica/Piscina De Npcs Identificables")]
	public class PiscinaDeNpcsIdentificables : AplicableScriptable, IEnumerable<ISujetoIdentificableNpc>, IEnumerable
	{
		[Obsolete("usar como IEnumerable", true)]
		private List<ISujetoIdentificableNpc> m_temp = new List<ISujetoIdentificableNpc>();

		[ConstraintType(typeof(ISujetoIdentificableNpc), true)]
		public List<UnityEngine.Object> sujetos = new List<UnityEngine.Object>();

		[Obsolete("usar como IEnumerable", true)]
		public IList<ISujetoIdentificableNpc> ObtenerSujetos()
		{
			m_temp.Clear();
			for (int i = 0; i < sujetos.Count; i++)
			{
				m_temp.Add(sujetos[i] as ISujetoIdentificableNpc);
			}
			return m_temp;
		}

		public void Destruir(bool destroirTambienSuejtos)
		{
			if (destroirTambienSuejtos)
			{
				foreach (UnityEngine.Object sujeto in sujetos)
				{
					if (sujeto is ISujetoIdentificableNpc)
					{
						((ISujetoIdentificableNpc)sujeto).Destruir();
					}
				}
			}
			if (!TValleEditorTools.IsPersistent(this))
			{
				UnityEngine.Object.Destroy(this);
			}
		}

		private IEnumerator<ISujetoIdentificableNpc> Enumerator()
		{
			foreach (UnityEngine.Object sujeto in sujetos)
			{
				yield return sujeto as ISujetoIdentificableNpc;
			}
		}

		IEnumerator<ISujetoIdentificableNpc> IEnumerable<ISujetoIdentificableNpc>.GetEnumerator()
		{
			return Enumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return Enumerator();
		}
	}
}
