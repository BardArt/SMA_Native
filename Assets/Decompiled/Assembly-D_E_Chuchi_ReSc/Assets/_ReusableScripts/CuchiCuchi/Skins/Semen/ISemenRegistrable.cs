using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Semen
{
	public interface ISemenRegistrable
	{
		void RegistrarContacto(IPeneSimple emisor, TipoDeSemen tipo, Vector3 wPosition, Vector3 wNormal, Vector3 velocity, IReadOnlyList<BodyPartEnum> impactadas);
	}
}
