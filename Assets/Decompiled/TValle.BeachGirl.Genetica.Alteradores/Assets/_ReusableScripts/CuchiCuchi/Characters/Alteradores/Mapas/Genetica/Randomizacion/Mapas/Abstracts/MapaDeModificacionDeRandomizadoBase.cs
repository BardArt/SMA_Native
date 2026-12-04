using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts
{
	public abstract class MapaDeModificacionDeRandomizadoBase : ScriptableObject
	{
		[NonSerialized]
		private bool m_initiated;

		private void CheckInit()
		{
			if (!m_initiated)
			{
				OnInit();
				m_initiated = true;
			}
		}

		protected abstract void OnInit();

		public void ApplyTo(IReadOnlyDictionary<string, ModificadoresDeAlterador> modificadoresDeAlterador, IReadOnlyDictionary<string, ModificadoresDeAlterador> defaults)
		{
			CheckInit();
			OnApplyTo(modificadoresDeAlterador, defaults);
		}

		protected abstract void OnApplyTo(IReadOnlyDictionary<string, ModificadoresDeAlterador> modificadoresDeAlterador, IReadOnlyDictionary<string, ModificadoresDeAlterador> defaults);
	}
}
