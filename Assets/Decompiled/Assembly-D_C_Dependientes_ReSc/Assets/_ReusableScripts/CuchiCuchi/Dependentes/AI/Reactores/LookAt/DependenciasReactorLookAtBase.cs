using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.AI.Reactores.LookAt
{
	[Serializable]
	public class DependenciasReactorLookAtBase
	{
		public Personalidad personalidad;

		public LookAtControllerV2 controller;

		public AnimatorCharacter character;

		public ConsentCorrupted consentForzado;

		public void Init(MonoBehaviour mono)
		{
			controller = mono.GetComponentEnCharacter<LookAtControllerV2, AnimatorCharacter>(out character);
			personalidad = mono.GetComponentEnCharacter<Personalidad>();
			if (controller == null)
			{
				throw new ArgumentNullException("controller", "controller null reference.");
			}
			if (personalidad == null)
			{
				throw new ArgumentNullException("personalidad", "personalidad null reference.");
			}
			consentForzado = mono.GetComponentEnCharacter<ConsentCorrupted>();
			if (consentForzado == null)
			{
				throw new ArgumentNullException("consentForzado", "consentForzado null reference.");
			}
		}
	}
}
