using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Shapes.Abstracts;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Shapes
{
	public sealed class MalePuppetModificadorDeVolumenDeMusculos : PuppetModificadorDeVolumenDeMusculos
	{
		[Serializable]
		public class Info : ModificacionDeParteInfo
		{
			[SerializeField]
			[StringSelector(typeof(MapaDeMaleBlendShapes), "fieldsEditor")]
			private string m_shape;

			public override string normbreDeShape => MapaSingleton<MapaDeMaleBlendShapes>.instance.ObtenerValorDeField(m_shape);
		}

		[SerializeField]
		private List<Info> m_infos = new List<Info>();

		[SerializeField]
		private List<Info> m_infos2 = new List<Info>();

		[SerializeField]
		private List<Info> m_infos3 = new List<Info>();

		[SerializeField]
		private List<Info> m_infos4 = new List<Info>();

		private List<Info> m_infosJoind;

		public override int updateEvent1Index => 0;

		public override IReadOnlyList<ModificacionInfo> infos => m_infosJoind;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_infosJoind = new List<Info>();
			m_infosJoind.AddRange(m_infos);
			m_infosJoind.AddRange(m_infos2);
			m_infosJoind.AddRange(m_infos3);
			m_infosJoind.AddRange(m_infos4);
		}

		public override void OnUpdateEvent1()
		{
			Actualizar();
		}
	}
}
