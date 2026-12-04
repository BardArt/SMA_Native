using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Shapes.Abstracts;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Shapes
{
	public class DesplazadorSegunFemaleShape : BaseDesplazadorSegunShape
	{
		[Serializable]
		public class Info : DesplazamientoInfo
		{
			[SerializeField]
			[StringSelector(typeof(MapaDeFemaleBlendShapes), "fieldsEditor")]
			private string m_shape;

			public override string normbreDeShape => MapaSingleton<MapaDeFemaleBlendShapes>.instance.ObtenerValorDeField(m_shape);
		}

		[SerializeField]
		private List<Info> m_infos = new List<Info>();

		public override Transform target => base.transform;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public override IReadOnlyList<DesplazamientoInfo> desplazamientoInfo => m_infos;

		public override void OnUpdateEvent1()
		{
			Actualizar();
		}
	}
}
