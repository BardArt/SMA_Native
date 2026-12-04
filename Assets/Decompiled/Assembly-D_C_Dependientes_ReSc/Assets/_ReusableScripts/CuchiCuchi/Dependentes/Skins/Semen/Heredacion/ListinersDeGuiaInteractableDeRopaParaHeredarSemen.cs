using System;
using System.Collections;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime.Skins.Physics;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Skins.Semen.Heredacion
{
	public class ListinersDeGuiaInteractableDeRopaParaHeredarSemen : CustomMonobehaviour
	{
		private class HeredarData
		{
			public GuiaDeRopaInteractable sender;

			public PiezaDeRopaBase siendoRemovida;

			public RemovingSkinHandler removingSkinHandler;

			public List<(SemenSelfPointToSemenSkinData selfData, SemenPointToSemenSkinData nextData)> particleData;

			public AddingSkinHandler addingSkinHandler;

			public PiezaDeRopaBase siendoAdded;

			public bool cooked;

			public bool finalizado;

			public bool failed;

			public void Clear(bool clearImpactadas)
			{
				if (clearImpactadas)
				{
					for (int i = 0; i < particleData.Count; i++)
					{
						(SemenSelfPointToSemenSkinData, SemenPointToSemenSkinData) tuple = particleData[i];
						if (tuple.Item1.partesImpactadas.IsCreated)
						{
							tuple.Item1.partesImpactadas.Dispose();
						}
					}
				}
				particleData = null;
				sender = null;
				siendoRemovida = null;
				removingSkinHandler = null;
				addingSkinHandler = null;
				siendoAdded = null;
			}
		}

		private class RemovingSkinHandler : PedidoDePhyscisBakeDeSkin.IUser
		{
			private readonly ListinersDeGuiaInteractableDeRopaParaHeredarSemen m_owner;

			private readonly HeredarData m_data;

			public RemovingSkinHandler(ListinersDeGuiaInteractableDeRopaParaHeredarSemen Owner, HeredarData Data)
			{
				m_data = Data;
				m_owner = Owner;
			}

			void PedidoDePhyscisBakeDeSkin.IUser.OnCooked(Mesh mesh, MeshCollider collider, object extraData, Skin cooked, PedidoDePhyscisBakeDeSkin sender)
			{
				ModificadorDeBool obj = extraData as ModificadorDeBool;
				obj.valor.valor = false;
				obj.TryRemoverDeOwner(m_owner);
				for (int i = 0; i < m_data.particleData.Count; i++)
				{
					(SemenSelfPointToSemenSkinData, SemenPointToSemenSkinData) value = m_data.particleData[i];
					sender.GetWorldVerticesOfTriangle(value.Item1.semenData.hitData.triangleIndex, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var wVertex, out var wVertex2, out var wVertex3, out var wNormal, out var wNormal2, out var wNormal3, out var _, out var _, out var _);
					Vector3 barycentricCoordinate = value.Item1.semenData.hitData.barycentricCoordinate;
					Vector3 wNormal4 = wNormal * barycentricCoordinate.x + wNormal2 * barycentricCoordinate.y + wNormal3 * barycentricCoordinate.z;
					Vector3 wPoint = wVertex * barycentricCoordinate.x + wVertex2 * barycentricCoordinate.y + wVertex3 * barycentricCoordinate.z;
					value.Item1.semenData.hitData.wNormal = wNormal4;
					value.Item1.semenData.hitData.wPoint = wPoint;
					sender.GetWorldVerticesOfTriangle(value.Item2.hitData.triangleIndex, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var wVertex4, out var wVertex5, out var wVertex6, out var wNormal5, out var wNormal6, out var wNormal7, out var _, out var _, out var _);
					Vector3 barycentricCoordinate2 = value.Item2.hitData.barycentricCoordinate;
					Vector3 wNormal8 = wNormal5 * barycentricCoordinate2.x + wNormal6 * barycentricCoordinate2.y + wNormal7 * barycentricCoordinate2.z;
					Vector3 wPoint2 = wVertex4 * barycentricCoordinate2.x + wVertex5 * barycentricCoordinate2.y + wVertex6 * barycentricCoordinate2.z;
					value.Item2.hitData.wNormal = wNormal8;
					value.Item2.hitData.wPoint = wPoint2;
					m_data.particleData[i] = value;
				}
			}
		}

		private class AddingSkinHandler : PedidoDePhyscisBakeDeSkin.IUser
		{
			private readonly ListinersDeGuiaInteractableDeRopaParaHeredarSemen m_owner;

			private readonly HeredarData m_data;

			public AddingSkinHandler(ListinersDeGuiaInteractableDeRopaParaHeredarSemen Owner, HeredarData Data)
			{
				m_data = Data;
				m_owner = Owner;
			}

			void PedidoDePhyscisBakeDeSkin.IUser.OnCooked(Mesh mesh, MeshCollider collider, object extraData, Skin cooked, PedidoDePhyscisBakeDeSkin sender)
			{
				if (m_data == null)
				{
					return;
				}
				for (int num = m_data.particleData.Count - 1; num >= 0; num--)
				{
					(SemenSelfPointToSemenSkinData, SemenPointToSemenSkinData) value = m_data.particleData[num];
					SemenPuntoCollisionContraSkin.SkinHitResult result = SemenPuntoCollisionContraSkin.SkinHitResult.GetResult(sender.owner.skinnedMeshRenderer.transform.rotation * value.Item1.semenData.hitData.initialLocalRotationFromMesh, sender, collider, -value.Item1.semenData.hitData.wNormal, value.Item1.semenData.hitData.wPoint, value.Item1.semenData.hitData.prioridad, value.Item1.semenData.hitData.semenColliderOffset, 1f, 0f);
					value.Item1.semenData.hitData = result.data;
					if (!result.data.usable)
					{
						value.Item1.semenData.existio = false;
						value.Item2.existio = false;
						if (value.Item1.partesImpactadas.IsCreated)
						{
							value.Item1.partesImpactadas.Dispose();
						}
						m_data.particleData.RemoveAt(num);
					}
					else
					{
						if (value.Item2.existio)
						{
							SemenPuntoCollisionContraSkin.SkinHitResult result2 = SemenPuntoCollisionContraSkin.SkinHitResult.GetResult(sender.owner.skinnedMeshRenderer.transform.rotation * value.Item2.hitData.initialLocalRotationFromMesh, sender, collider, -value.Item2.hitData.wNormal, value.Item2.hitData.wPoint, value.Item2.hitData.prioridad, value.Item2.hitData.semenColliderOffset, 1f, 0f);
							value.Item2.hitData = result2.data;
							if (!result2.data.usable)
							{
								value.Item2.existio = false;
							}
						}
						m_data.particleData[num] = value;
					}
				}
				m_data.cooked = true;
			}
		}

		private GuiaDeRopaInteractable m_GuiaDeRopaInteractable;

		private GlobalUpdater.Corrutina m_Coroutine;

		private HeredarData m_HeredarData;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_GuiaDeRopaInteractable = GetComponent<GuiaDeRopaInteractable>();
			if (m_GuiaDeRopaInteractable == null)
			{
				throw new ArgumentNullException("m_GuiaDeRopaInteractable", "m_GuiaDeRopaInteractable null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_GuiaDeRopaInteractable.piezaChangingWaitFor += M_GuiaDeRopaInteractable_piezaChangingWaitFor;
			m_GuiaDeRopaInteractable.piezaChanging += M_GuiaDeRopaInteractable_piezaChanging;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_GuiaDeRopaInteractable != null)
			{
				m_GuiaDeRopaInteractable.piezaChangingWaitFor -= M_GuiaDeRopaInteractable_piezaChangingWaitFor;
				m_GuiaDeRopaInteractable.piezaChanging -= M_GuiaDeRopaInteractable_piezaChanging;
			}
		}

		private void M_GuiaDeRopaInteractable_piezaChangingWaitFor(PiezaDeRopaBase siendoRemovida, ModificableDeBool Or, GuiaDeRopaInteractable sender)
		{
			if (m_HeredarData != null && !m_HeredarData.finalizado)
			{
				return;
			}
			SemenSkinController semenSkinController = siendoRemovida?.GetComponent<SemenSkinController>();
			if (!(semenSkinController == null) && semenSkinController.semenSkins != null && semenSkinController.semenSkins.Count != 0)
			{
				List<(SemenSelfPointToSemenSkinData, SemenPointToSemenSkinData)> list = new List<(SemenSelfPointToSemenSkinData, SemenPointToSemenSkinData)>();
				for (int i = 0; i < semenSkinController.semenSkins.Count; i++)
				{
					semenSkinController.semenSkins[i]?.GetParticlesData(list);
				}
				if (list.Count != 0)
				{
					ModificadorDeBool modificadorDeBool = Or.ObtenerModificadorNotNull(this);
					modificadorDeBool.valor.valor = true;
					m_HeredarData = new HeredarData();
					m_HeredarData.sender = sender;
					m_HeredarData.siendoRemovida = siendoRemovida;
					m_HeredarData.removingSkinHandler = new RemovingSkinHandler(this, m_HeredarData);
					m_HeredarData.particleData = list;
					siendoRemovida.Cook(m_HeredarData.removingSkinHandler, gpu: false, modificadorDeBool);
				}
			}
		}

		private void M_GuiaDeRopaInteractable_piezaChanging(PiezaDeRopaBase siendoRemovida, PiezaDeRopaBase siendoAdded, GuiaDeRopaInteractable sender)
		{
			if ((m_Coroutine == null || m_Coroutine.finalizada) && m_HeredarData != null)
			{
				m_HeredarData.siendoAdded = siendoAdded;
				m_HeredarData.addingSkinHandler = new AddingSkinHandler(this, m_HeredarData);
				m_Coroutine = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.yieldFixedOnUpdateEmulacionDeEventosDeColision, m_HeredarData, this, HeredarRutine(m_HeredarData), OnEndedHandlerConEstado);
			}
		}

		private void OnEndedHandlerConEstado(HeredarData heredarData, MonoBehaviour owner, ManualCorrutina ended, Exception error)
		{
			heredarData.Clear(heredarData.failed || error != null);
			heredarData.finalizado = true;
		}

		private IEnumerator HeredarRutine(HeredarData heredarData)
		{
			while (!heredarData.siendoAdded.isStared)
			{
				yield return null;
			}
			if (heredarData.siendoAdded == null || !heredarData.siendoAdded.CheckIfIsTriangleAttachable())
			{
				heredarData.failed = true;
				yield break;
			}
			yield return heredarData.siendoAdded.InitTriangleAttachmentSystem();
			heredarData.siendoAdded.Cook(heredarData.addingSkinHandler, gpu: false, null);
			while (!heredarData.cooked)
			{
				yield return null;
			}
			SemenSkinController semenSkinController = heredarData?.siendoAdded?.GetComponentNotNull<SemenSkinController>();
			if (heredarData?.particleData != null)
			{
				for (int i = 0; i < heredarData.particleData.Count; i++)
				{
					(SemenSelfPointToSemenSkinData, SemenPointToSemenSkinData) tuple = heredarData.particleData[i];
					semenSkinController.Add(ref tuple.Item1, ref tuple.Item2);
				}
			}
			semenSkinController.flagDontWait = true;
		}
	}
}
