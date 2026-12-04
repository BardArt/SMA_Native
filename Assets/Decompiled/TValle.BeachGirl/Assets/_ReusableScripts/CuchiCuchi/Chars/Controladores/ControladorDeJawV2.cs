using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.Controllers;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Controladores
{
	public sealed class ControladorDeJawV2 : ControllerMultipleDirectoModificableDeUnSoloFloat, IControladorDeJaw, IControladorDirecto, IComponentStartable
	{
		public enum Axis
		{
			x,
			y,
			z
		}

		private IIKUpdater m_updater;

		private AnimatorCharacter m_character;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_animationAngles;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_controlladorAngles;

		private IBocaHole m_bocaHole;

		protected override int cantidadDeTipos => 3;

		protected override TipoDeValor valorActualSeModificaComo => TipoDeValor.bajaPrioridad;

		public bool estaObstruido => m_bocaHole.isPenetrated;

		public Vector3 animationAngles => m_animationAngles;

		public Vector3 controlladorAngles => m_controlladorAngles;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			m_character = this.GetComponentEnRoot<AnimatorCharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			m_bocaHole = this.GetComponentEnRoot<IBocaHole>();
			if (m_bocaHole == null)
			{
				throw new ArgumentNullException("m_bocaHole", "m_bocaHole null reference.");
			}
			m_character.stared += M_character_stared;
		}

		private void M_character_stared(object obj)
		{
			DoStart();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_updater.onAllIKsUpdated += AfterIks;
			m_updater.onFixingTransforms += M_updater_iKsFixedTransforms;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_updater != null)
			{
				m_updater.onAllIKsUpdated -= AfterIks;
				m_updater.onFixingTransforms -= M_updater_iKsFixedTransforms;
			}
		}

		private void M_updater_iKsFixedTransforms(IIKUpdater obj)
		{
			if (!(m_character == null))
			{
				FixValues();
			}
		}

		private void AfterIks(IIKUpdater obj)
		{
			if (!(m_character == null))
			{
				DoUpdate();
			}
		}

		protected override void Updating()
		{
			m_animationAngles = m_character.bones.jaw.currentRotationAnglesDesdeHead;
		}

		protected override void ActualizarValor(int index, Valor valor)
		{
			switch (index)
			{
			case 0:
				valor.valor = m_animationAngles.x;
				break;
			case 1:
				valor.valor = m_animationAngles.y;
				break;
			case 2:
				valor.valor = m_animationAngles.z;
				break;
			default:
				throw new ArgumentOutOfRangeException(index.ToString());
			}
		}

		protected override void SetValues(Dictionary<int, Resultado> diccResultados, List<Resultado> resultados)
		{
			float valor = resultados[0].valor;
			float valor2 = resultados[1].valor;
			float valor3 = resultados[2].valor;
			if (Application.isEditor)
			{
				if (float.IsNaN(valor) || float.IsInfinity(valor))
				{
					Debug.LogError("x value de controllador fue invalido " + valor, this);
					Debug.Break();
					return;
				}
				if (float.IsNaN(valor2) || float.IsInfinity(valor2))
				{
					Debug.LogError("y value de controllador fue invalido " + valor2, this);
					Debug.Break();
					return;
				}
				if (float.IsNaN(valor3) || float.IsInfinity(valor3))
				{
					Debug.LogError("z value de controllador fue invalido " + valor3, this);
					Debug.Break();
					return;
				}
			}
			Vector3 currentRotationAnglesDesdeHead = new Vector3(valor.ToEuler(), valor2.ToEuler(), valor3.ToEuler());
			m_character.bones.jaw.currentRotationAnglesDesdeHead = currentRotationAnglesDesdeHead;
		}

		protected override void Updated()
		{
			m_controlladorAngles = m_character.bones.jaw.currentRotationAnglesDesdeHead;
		}

		public override string KeyDeIndex(int index)
		{
			return index switch
			{
				0 => "x", 
				1 => "y", 
				2 => "z", 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		public override int IndexDeKey(string key)
		{
			return key switch
			{
				"x" => 0, 
				"y" => 1, 
				"z" => 2, 
				_ => throw new ArgumentOutOfRangeException(key), 
			};
		}

		protected override void SetDefaultValues()
		{
			m_character.bones.jaw.currentRotationAnglesDesdeHead = Vector3.zero;
		}

		protected override float ValorPorDefectoDeIndex(int index)
		{
			return 0f;
		}
	}
}
