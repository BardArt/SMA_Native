using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Shapes.Abstracts;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Shapes
{
	[Obsolete("reemplazado por guias", true)]
	public class DesplazadorDePenePorShapes : BaseDesplazadorSegunShape
	{
		[Serializable]
		public class Info : DesplazamientoInfo
		{
			[SerializeField]
			[StringSelector(typeof(MapaDeMaleBlendShapes), "fieldsEditor")]
			private string m_shape;

			public override string normbreDeShape => MapaSingleton<MapaDeMaleBlendShapes>.instance.ObtenerValorDeField(m_shape);
		}

		[SerializeField]
		private List<Info> m_infos = new List<Info>();

		public override Transform target => base.transform;

		public override int updateEvent1Index => 0;

		public override IReadOnlyList<DesplazamientoInfo> desplazamientoInfo => m_infos;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			PuppetPenisAdder componentEnRoot = this.GetComponentEnRoot<PuppetPenisAdder>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("adder", "adder null reference.");
			}
			componentEnRoot.added += Adder_onAdded;
			SetManualStart();
		}

		private void Adder_onAdded(BehaviourAdder obj)
		{
			ManualStart();
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			Actualizar();
		}
	}
}
