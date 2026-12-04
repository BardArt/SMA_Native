using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.AI.Reactores.Effector
{
	[Serializable]
	public class DependenciasGetter
	{
		public Animator animator;

		public AnimatorCharacter character;

		public EffectorsController effectorsController;

		public IInteractionController interactionEffectorController;

		public DeteccionDePuntosDeApoyoDePuppet deteccionDePuntosDeApoyoDePuppet;

		public Personalidad personalidad;

		public void Init(MonoBehaviour mono)
		{
			if (mono == null)
			{
				throw new ArgumentNullException("mono", "mono null reference.");
			}
			effectorsController = mono.GetComponentEnCharacter<EffectorsController>(out var character);
			animator = mono.GetComponentEnCharacter<Animator>();
			interactionEffectorController = mono.GetComponentEnCharacter<IInteractionController>();
			deteccionDePuntosDeApoyoDePuppet = character.GetComponent<DeteccionDePuntosDeApoyoDePuppet>();
			personalidad = character.GetComponentInChildren<Personalidad>();
			this.character = character as AnimatorCharacter;
			if (this.character == null)
			{
				throw new ArgumentNullException("character", "character null reference.");
			}
			if (animator == null)
			{
				throw new ArgumentNullException("animator", "animator null reference.");
			}
			if (effectorsController == null)
			{
				throw new ArgumentNullException("effectorsController", "effectorsController null reference.");
			}
			if (interactionEffectorController == null)
			{
				throw new ArgumentNullException("interactionEffectorController", "interactionEffectorController null reference.");
			}
			if (deteccionDePuntosDeApoyoDePuppet == null)
			{
				throw new ArgumentNullException("deteccionDePuntosDeApoyoDePuppet", "deteccionDePuntosDeApoyoDePuppet null reference.");
			}
			if (personalidad == null)
			{
				throw new ArgumentNullException("personalidad", "personalidad null reference.");
			}
		}
	}
}
