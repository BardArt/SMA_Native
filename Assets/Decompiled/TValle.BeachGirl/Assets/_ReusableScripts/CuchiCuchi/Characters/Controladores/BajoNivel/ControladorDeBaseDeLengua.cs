using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.BajoNivel
{
	public class ControladorDeBaseDeLengua : ControllerMultipleDirectoModificableDeUnSoloFloat, IControladorDeBaseDeLengua, IControladorDirecto, IComponentStartable
	{
		private IIKUpdater m_updater;

		private AnimatorCharacter m_character;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_animationAngles;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_controlladorAngles;

		protected override int cantidadDeTipos => 3;

		protected override TipoDeValor valorActualSeModificaComo => TipoDeValor.bajaPrioridad;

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
			m_character.stared += M_character_stared;
		}

		private void M_character_stared(object obj)
		{
			DoStart();
			if (m_character.bones.lenguaBase?.transform == null)
			{
				throw new InvalidOperationException();
			}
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
			m_animationAngles = m_character.bones.lenguaBase.currentRotationAnglesDesdeJaw;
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
			Vector3 currentRotationAnglesDesdeJaw = new Vector3(resultados[0].valor, resultados[1].valor, resultados[2].valor);
			m_character.bones.lenguaBase.currentRotationAnglesDesdeJaw = currentRotationAnglesDesdeJaw;
		}

		protected override void Updated()
		{
			m_controlladorAngles = m_character.bones.lenguaBase.currentRotationAnglesDesdeJaw;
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
			m_character.bones.lenguaBase.currentRotationAnglesDesdeJaw = Vector3.zero;
		}

		protected override float ValorPorDefectoDeIndex(int index)
		{
			return 0f;
		}
	}
}
