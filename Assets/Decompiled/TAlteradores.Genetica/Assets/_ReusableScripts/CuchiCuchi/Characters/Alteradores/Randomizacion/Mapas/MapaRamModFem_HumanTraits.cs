using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Mapas
{
	[CreateAssetMenu(fileName = "MapaRamModFem_HumanTraits", menuName = "Objetos/Genetica/Randomizado/Mapa HumanTraits")]
	public class MapaRamModFem_HumanTraits : MapaDeModificacionDeRandomizadoBase
	{
		[Header("Se crean dinamicamente")]
		[ReadOnlyUI]
		[SerializeField]
		private Randomizado.ModificadorSimpleParaNombre[] m_mods;

		protected override void OnApplyTo(IReadOnlyDictionary<string, ModificadoresDeAlterador> modificadoresDeAlterador, IReadOnlyDictionary<string, ModificadoresDeAlterador> defaults)
		{
			for (int i = 0; i < m_mods.Length; i++)
			{
				Randomizado.ModificadorSimpleParaNombre modificadorSimpleParaNombre = m_mods[i];
				if (!modificadoresDeAlterador.TryGetValue(modificadorSimpleParaNombre.name, out var value))
				{
					Debug.LogWarning("no se encontro mod de alterador: " + modificadorSimpleParaNombre.name + " en targets a modificar", this);
					continue;
				}
				if (!defaults.TryGetValue(modificadorSimpleParaNombre.name, out var value2))
				{
					Debug.LogError("no se encontro mod de alterador: " + modificadorSimpleParaNombre.name + " en defaults", this);
					continue;
				}
				if (value.modificadores.Length != value2.modificadores.Length)
				{
					Debug.LogError("target modificadores y defaults modificadores NO tiene la misma cantidad: " + modificadorSimpleParaNombre.name, this);
				}
				if (value.modificadores.Length > 1)
				{
					Debug.LogError("Este no es el modificador de modificadores adecuado para " + value.alteradorName, this);
				}
				value.modificadores[0] = modificadorSimpleParaNombre.Modificar(value.modificadores[0], 0f, 1f, value2.modificadores[0]);
			}
		}

		protected override void OnInit()
		{
			DiccionaryEnum<TraitHumano, string> nombresDeAlteradoresDeTraitHumanoTodos = AlteracionesDeTraitsDePersonalidad.nombresDeAlteradoresDeTraitHumanoTodos;
			m_mods = new Randomizado.ModificadorSimpleParaNombre[nombresDeAlteradoresDeTraitHumanoTodos.Count];
			int num = 0;
			foreach (KeyValuePair<int, string> item in nombresDeAlteradoresDeTraitHumanoTodos)
			{
				Randomizado.ModificadorSimpleParaNombre modificadorSimpleParaNombre = new Randomizado.ModificadorSimpleParaNombre();
				modificadorSimpleParaNombre.SetPowers(2f, 2f);
				modificadorSimpleParaNombre.SetName(item.Value);
				m_mods[num] = modificadorSimpleParaNombre;
				num++;
			}
		}
	}
}
