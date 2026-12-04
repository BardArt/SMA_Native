using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.ReductoresEnMaxValue.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.CustomPoses;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades.Maps
{
	[CreateAssetMenu(fileName = "DefaultActividadFemaleConfigMap", menuName = "Objetos/Activities/DefaultActividadFemaleConfigMap")]
	public class DefaultActividadFemaleConfigMap : ActividadFemaleConfigMap
	{
		[Serializable]
		public class DeshabilitarCalculadoresDeEstimulosEnConversacion
		{
			public bool activar = true;

			public List<DireccionDeEstimulo> ignorarDirecciones = new List<DireccionDeEstimulo>();

			public List<TipoDeEstimulo> ignorarTipos = new List<TipoDeEstimulo>();

			public List<ReaccionHumana> ignorarReacciones = new List<ReaccionHumana>();
		}

		[Serializable]
		public class DeshabilitarCalculadoresDeEstimulosEnEdicionPose
		{
			public bool activar = true;

			[Tooltip("en lugar de ignorar, lo que hace es que solo se aplican a los establecidos")]
			public bool invertido;

			public List<DireccionDeEstimulo> ignorarDirecciones = new List<DireccionDeEstimulo>();

			public List<TipoDeEstimulo> ignorarTipos = new List<TipoDeEstimulo>();

			public List<ReaccionHumana> ignorarReacciones = new List<ReaccionHumana>();
		}

		[Serializable]
		public class NoReducirMaxEmocionValueHastaSalirDeConversacion
		{
			public bool activar = true;
		}

		[SerializeField]
		private NoReducirMaxEmocionValueHastaSalirDeConversacion m_NoReducirMaxEmocionValueHastaSalirDeConversacion = new NoReducirMaxEmocionValueHastaSalirDeConversacion();

		[Tooltip("la razon por la q hay glitches es q algunas penticiones o forzamients se ejecutan justo despues de la conversacion y otros en medio de esta, por eso hay q ignorarlos")]
		[SerializeField]
		private DeshabilitarCalculadoresDeEstimulosEnConversacion m_DeshabilitarCalculadoresDeEstimulosEnConversacion = new DeshabilitarCalculadoresDeEstimulosEnConversacion();

		[Tooltip("si esta editando pose, es mejor des activar algunos AI")]
		[SerializeField]
		private DeshabilitarCalculadoresDeEstimulosEnEdicionPose m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose = new DeshabilitarCalculadoresDeEstimulosEnEdicionPose();

		[Header("Extra Objects")]
		[SerializeField]
		private List<GameObject> m_extraObjectsPrefabs = new List<GameObject>();

		public override void SetConfig(Character character)
		{
			Transform childNotNull = character.transform.GetChildNotNull("ActividadLogic");
			if (m_NoReducirMaxEmocionValueHastaSalirDeConversacion.activar)
			{
				ReductorDeEmocionValueEnMaxEmocionValue[] componentsInChildren = character.GetComponentsInChildren<ReductorDeEmocionValueEnMaxEmocionValue>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].GetComponentNotNull<BlockearReduccionDeEmocionMaxValueEnConversacion>();
				}
			}
			if (m_DeshabilitarCalculadoresDeEstimulosEnConversacion.activar)
			{
				ICalculadorDeEstimuloClasificable[] componentsInChildren2 = character.GetComponentsInChildren<ICalculadorDeEstimuloClasificable>();
				foreach (ICalculadorDeEstimuloClasificable calculadorDeEstimuloClasificable in componentsInChildren2)
				{
					if (!m_DeshabilitarCalculadoresDeEstimulosEnConversacion.ignorarDirecciones.Contains(calculadorDeEstimuloClasificable.direccionDeEstimulo) && !m_DeshabilitarCalculadoresDeEstimulosEnConversacion.ignorarTipos.Contains(calculadorDeEstimuloClasificable.tipoDeEstimulo) && !m_DeshabilitarCalculadoresDeEstimulosEnConversacion.ignorarReacciones.Contains(calculadorDeEstimuloClasificable.reaccion))
					{
						CalculoDeEstimuloEnFrame calculoDeEstimuloEnFrame = calculadorDeEstimuloClasificable as CalculoDeEstimuloEnFrame;
						if (calculoDeEstimuloEnFrame != null)
						{
							calculoDeEstimuloEnFrame.GetComponentNotNull<BlockearActualizacionDeCalculoDeEstimuloEnConversacion>();
							calculoDeEstimuloEnFrame.UpdateCheckers();
						}
					}
				}
			}
			if (m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.activar)
			{
				ICalculadorDeEstimuloClasificable[] componentsInChildren2 = character.GetComponentsInChildren<ICalculadorDeEstimuloClasificable>();
				foreach (ICalculadorDeEstimuloClasificable calculadorDeEstimuloClasificable2 in componentsInChildren2)
				{
					if (!m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.invertido)
					{
						if (m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarDirecciones.Contains(calculadorDeEstimuloClasificable2.direccionDeEstimulo) || m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarTipos.Contains(calculadorDeEstimuloClasificable2.tipoDeEstimulo) || m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarReacciones.Contains(calculadorDeEstimuloClasificable2.reaccion))
						{
							continue;
						}
					}
					else if (!m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarDirecciones.Contains(calculadorDeEstimuloClasificable2.direccionDeEstimulo) && !m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarTipos.Contains(calculadorDeEstimuloClasificable2.tipoDeEstimulo) && !m_DeshabilitarCalculadoresDeEstimulosEnEdicionPose.ignorarReacciones.Contains(calculadorDeEstimuloClasificable2.reaccion))
					{
						continue;
					}
					CalculoDeEstimuloEnFrame calculoDeEstimuloEnFrame2 = calculadorDeEstimuloClasificable2 as CalculoDeEstimuloEnFrame;
					if (calculoDeEstimuloEnFrame2 != null)
					{
						if (calculoDeEstimuloEnFrame2.tipoDeEstimulo == TipoDeEstimulo.visual)
						{
							calculoDeEstimuloEnFrame2.GetComponentNotNull<BlockearActualizacionDeCalculoDeEstimuloEnEditarPose>();
						}
						calculoDeEstimuloEnFrame2.UpdateCheckers();
					}
				}
			}
			foreach (GameObject extraObjectsPrefab in m_extraObjectsPrefabs)
			{
				UnityEngine.Object.Instantiate(extraObjectsPrefab, character.transform.position, character.transform.rotation, childNotNull).SetActive(value: true);
			}
		}
	}
}
