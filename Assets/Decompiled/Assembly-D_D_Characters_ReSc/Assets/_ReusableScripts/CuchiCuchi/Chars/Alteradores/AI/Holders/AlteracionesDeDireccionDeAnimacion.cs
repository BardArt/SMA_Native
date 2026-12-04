using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders
{
	public sealed class AlteracionesDeDireccionDeAnimacion : HolderDeAlteradores<AlteradorGenericoDualConInicial>
	{
		public const string nombrePrefijo = "Personalidad_Anim_Direccion_";

		private FemaleSimpleAi m_FemaleSimpleAi;

		private Personalidad m_Personalidad;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_FemaleSimpleAi = this.GetComponentEnRoot<FemaleSimpleAi>();
			if (m_FemaleSimpleAi == null)
			{
				throw new ArgumentNullException("m_FemaleSimpleAi", "m_FemaleSimpleAi null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoDualConInicial> resultado)
		{
			AlteradorGenericoDualConInicial item = new AlteradorGenericoDualConInicial("Personalidad_Anim_Direccion_Facial", this, delegate(float x, float y)
			{
				m_Personalidad.currentPersonalidad.personalidad.facialDirection = new Vector2(x, y);
				m_FemaleSimpleAi.ApplyFacialDirections(force: false);
			}, GetFacialDirection, -1f, 1f, 0f, -1f, 1f, 0f);
			resultado.Add(item);
			AlteradorGenericoDualConInicial item2 = new AlteradorGenericoDualConInicial("Personalidad_Anim_Direccion_Boca", this, delegate(float x, float y)
			{
				m_Personalidad.currentPersonalidad.personalidad.bocalDirection = new Vector2(x, y);
				m_FemaleSimpleAi.ApplyFacialDirections(force: false);
			}, GetBocaDirection, -1f, 1f, 0f, -1f, 1f, 0f);
			resultado.Add(item2);
		}

		private void GetFacialDirection(out float x, out float y)
		{
			Vector2 facialDirection = m_Personalidad.currentPersonalidad.personalidad.facialDirection;
			x = facialDirection.x;
			y = facialDirection.y;
		}

		private void GetBocaDirection(out float x, out float y)
		{
			Vector2 bocalDirection = m_Personalidad.currentPersonalidad.personalidad.bocalDirection;
			x = bocalDirection.x;
			y = bocalDirection.y;
		}
	}
}
