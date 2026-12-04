using System;
using System.Collections.Generic;
using Assets.Base.Controllers;
using Assets.TValle.BeachGirl;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Controlladores
{
	public class ControlladorDeShapeDeAmigdalas : ControllerGenericoDeShapesKey
	{
		private SkinnedMeshRenderer m_amigdalas;

		public const string A = "FACE_AmigInflaA";

		public const string B = "FACE_AmigInflaB";

		public const string C = "FACE_AmigInflaC";

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			IFemaleSkins componentEnRoot = this.GetComponentEnRoot<IFemaleSkins>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("femSkins", "femSkins null reference.");
			}
			m_amigdalas = componentEnRoot.amigdalas;
			if (m_amigdalas == null)
			{
				throw new ArgumentNullException("m_amigdalas", "m_amigdalas null reference.");
			}
		}

		protected override SkinnedMeshRenderer GetRenderer()
		{
			return m_amigdalas;
		}

		protected override void InstantiateShapeKeys(List<IShapeKey> resultado)
		{
			resultado.Add(new ShapeKey("FACE_AmigInflaA"));
			resultado.Add(new ShapeKey("FACE_AmigInflaB"));
			resultado.Add(new ShapeKey("FACE_AmigInflaC"));
		}

		protected override void ProducirGrupos()
		{
			base.ProducirGrupos();
			AgruparNormalizandoExagerado(4f, "FACE_AmigInflaA", "FACE_AmigInflaB", "FACE_AmigInflaC");
		}
	}
}
