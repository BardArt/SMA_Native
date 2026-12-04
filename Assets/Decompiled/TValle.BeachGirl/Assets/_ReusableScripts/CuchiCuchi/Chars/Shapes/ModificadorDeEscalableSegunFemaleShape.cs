using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Shapes.Abstracts;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Shapes
{
	public sealed class ModificadorDeEscalableSegunFemaleShape : BaseModificadorDeEscalaSegunShape
	{
		[Serializable]
		public class Info : ModificacionInfo
		{
			[SerializeField]
			[StringSelector(typeof(MapaDeFemaleBlendShapes), "fieldsEditor")]
			private string m_shape;

			public override string normbreDeShape => MapaSingleton<MapaDeFemaleBlendShapes>.instance.ObtenerValorDeField(m_shape);
		}

		[SerializeField]
		public List<Info> modificacionInfo = new List<Info>();

		private ITransformScaleModificable m_modificable;

		public override int updateEvent1Index => 0;

		public override IReadOnlyList<ModificacionInfo> infos => modificacionInfo;

		public override ITransformScaleModificable modificable => m_modificable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			m_modificable = GetComponent<ITransformScaleModificable>();
			if (m_modificable == null)
			{
				throw new ArgumentNullException("m_modificable", "m_modificable null reference.");
			}
			base.StartUnityEvent();
		}

		public override void OnUpdateEvent1()
		{
			Actualizar();
		}
	}
}
