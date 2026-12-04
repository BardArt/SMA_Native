using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Shapes.Abstracts;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Shapes
{
	public sealed class FemalePuppetModificadorDeVolumenDeMusculos : PuppetModificadorDeVolumenDeMusculos
	{
		[Serializable]
		public class Info : ModificacionDeParteInfo
		{
			[SerializeField]
			[StringSelector(typeof(MapaDeFemaleBlendShapes), "fieldsEditor")]
			private string m_shape;

			public override string normbreDeShape => MapaSingleton<MapaDeFemaleBlendShapes>.instance.ObtenerValorDeField(m_shape);
		}

		[SerializeField]
		private List<Info> m_fatP = new List<Info>();

		[SerializeField]
		private List<Info> m_fatN = new List<Info>();

		private List<Info> m_infosJoind;

		public override int updateEvent1Index => 0;

		public override IReadOnlyList<ModificacionInfo> infos => m_infosJoind;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_infosJoind = new List<Info>();
			m_infosJoind.AddRange(m_fatP);
			m_infosJoind.AddRange(m_fatN);
		}

		public override void OnUpdateEvent1()
		{
			Actualizar();
		}
	}
}
