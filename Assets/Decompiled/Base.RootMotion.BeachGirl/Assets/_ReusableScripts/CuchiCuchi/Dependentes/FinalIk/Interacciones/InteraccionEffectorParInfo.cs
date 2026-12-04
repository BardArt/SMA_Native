using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	[Serializable]
	public class InteraccionEffectorParInfo : IInteractionObjectPar
	{
		public bool activado = true;

		public InteractionObjectV2Base interactionObject;

		public FullBodyBipedEffector fullBodyBipedEffector;

		[Tooltip(" significa que una interaccion segundaria NO puede ejecutarse en este FullBodyBipedEffector")]
		public bool fijaPorAnimacion;

		[Tooltip("significa q puede ser trasladada por algun Ik effector")]
		public bool puedeTrasladarse = true;

		[Tooltip("significa q el ai de apoyo dinamico puede apoyar este FullBodyBipedEffector")]
		public bool puedeApoyarse = true;

		[Tooltip("para codos y ridillas")]
		public bool puedeApoyarseExtencion;

		public bool isValid => interactionObject != null;

		InteractionObjectV2Base IInteractionObjectPar.interactionObject => interactionObject;

		FullBodyBipedEffector IInteractionObjectPar.effector => fullBodyBipedEffector;

		bool IInteractionObjectPar.activado => activado;

		bool IInteractionObjectPar.fijaPorAnimacion => fijaPorAnimacion;

		bool IInteractionObjectPar.puedeTrasladarse => puedeTrasladarse;

		bool IInteractionObjectPar.puedeApoyarse => puedeApoyarse;

		bool IInteractionObjectPar.puedeApoyarseExtencion => puedeApoyarseExtencion;
	}
}
