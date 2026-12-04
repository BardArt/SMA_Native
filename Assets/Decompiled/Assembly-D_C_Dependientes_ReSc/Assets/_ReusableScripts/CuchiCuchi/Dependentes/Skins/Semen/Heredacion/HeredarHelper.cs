using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Skins.Physics;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Skins.Semen.Heredacion
{
	public static class HeredarHelper
	{
		private class RemovingSkinHandler : PedidoDePhyscisBakeDeSkin.IUser
		{
			private readonly List<(SemenSelfPointToSemenSkinData selfData, SemenPointToSemenSkinData nextData)> particleData;

			public bool isCooked;

			public RemovingSkinHandler(List<(SemenSelfPointToSemenSkinData selfData, SemenPointToSemenSkinData nextData)> ParticleData)
			{
				particleData = ParticleData;
			}

			void PedidoDePhyscisBakeDeSkin.IUser.OnCooked(Mesh mesh, MeshCollider collider, object extraData, Skin cooked, PedidoDePhyscisBakeDeSkin sender)
			{
				for (int i = 0; i < particleData.Count; i++)
				{
					(SemenSelfPointToSemenSkinData, SemenPointToSemenSkinData) value = particleData[i];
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
					particleData[i] = value;
				}
				isCooked = true;
			}
		}

		private class AddingSkinHandler : PedidoDePhyscisBakeDeSkin.IUser
		{
			private readonly List<(SemenSelfPointToSemenSkinData selfData, SemenPointToSemenSkinData nextData)> particleData;

			public bool isCooked;

			public AddingSkinHandler(List<(SemenSelfPointToSemenSkinData selfData, SemenPointToSemenSkinData nextData)> ParticleData)
			{
				particleData = ParticleData;
			}

			void PedidoDePhyscisBakeDeSkin.IUser.OnCooked(Mesh mesh, MeshCollider collider, object extraData, Skin cooked, PedidoDePhyscisBakeDeSkin sender)
			{
				for (int num = particleData.Count - 1; num >= 0; num--)
				{
					(SemenSelfPointToSemenSkinData, SemenPointToSemenSkinData) value = particleData[num];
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
						particleData.RemoveAt(num);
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
						particleData[num] = value;
					}
				}
				isCooked = true;
			}
		}

		private static List<MapaDeRopa.RopaData> padresDePiezaDeConjuntoTEMP = new List<MapaDeRopa.RopaData>();

		public static IEnumerator DowngradeConjuntoDeRopa(IConjuntoDeRopa conjunto, IRopaManager ropaManager, MonoBehaviour context)
		{
			foreach (Pieza pieza in conjunto.piezas)
			{
				ropaManager.OcultarPieza(pieza.ropaIDString, ocultar: false, null);
			}
			HashSet<PiezaDeRopaBase> hashSet = ropaManager.piezasPuestas.Where((PiezaDeRopaBase pp) => conjunto.piezas.FirstOrDefault((Pieza pieza) => pieza.ropaIDString == pp.dataDeRopa.stringId) == null).ToHashSet();
			HashSet<Pieza> hashSet2 = conjunto.piezas.Where((Pieza pieza) => !ropaManager.piezasPuestasPorId.ContainsKey(pieza.ropaIDString)).ToHashSet();
			(Pieza ps, string stringId)[] array = (from p in conjunto.piezas
				select (p) into ps
				select (ps: ps, stringId: AsyncSingleton<RopaParaAvatarUnificado>.instance.ObtenerFirstRootData(ps.ropaIDString)?.stringId) into par
				where !string.IsNullOrWhiteSpace(par.stringId)
				select par).ToArray();
			HashSet<PiezaDeRopaBase> hashSet3 = new HashSet<PiezaDeRopaBase>(ropaManager.piezasPuestas.Distinct());
			List<GlobalUpdater.Corrutina> waitngFor = new List<GlobalUpdater.Corrutina>();
			(Pieza, string)[] array2 = array;
			for (int num = 0; num < array2.Length; num++)
			{
				(Pieza, string) tuple = array2[num];
				try
				{
					AsyncSingleton<RopaParaAvatarUnificado>.instance.SeleccionarJerarquiaPadres(tuple.Item2, tuple.Item1.ropaIDString, padresDePiezaDeConjuntoTEMP);
					PiezaDeRopaBase piezaDeRopaBase = hashSet3.Where((PiezaDeRopaBase pp) => padresDePiezaDeConjuntoTEMP.FirstOrDefault((MapaDeRopa.RopaData padre) => padre.stringId == pp.dataDeRopa.stringId) != null).FirstOrDefault();
					if (piezaDeRopaBase != null)
					{
						hashSet.Remove(piezaDeRopaBase);
						hashSet2.Remove(tuple.Item1);
						hashSet3.Remove(piezaDeRopaBase);
						GlobalUpdater.Corrutina item = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.updateActor, context, RestorePiezaDeRopa(ropaManager, tuple.Item1, piezaDeRopaBase));
						waitngFor.Add(item);
					}
				}
				finally
				{
					padresDePiezaDeConjuntoTEMP.Clear();
				}
			}
			foreach (Pieza item3 in hashSet2)
			{
				GlobalUpdater.Corrutina item2 = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.updateActor, context, ropaManager.AddPiezaAsync<PiezaDeRopaBase>(item3, null, showLoadingScreen: true));
				waitngFor.Add(item2);
			}
			foreach (PiezaDeRopaBase item4 in hashSet)
			{
				ropaManager.RemovePieza(item4.dataDeRopa.stringId, destroy: true, null);
			}
			bool flag;
			do
			{
				yield return null;
				flag = true;
				for (int num2 = 0; num2 < waitngFor.Count; num2++)
				{
					if (!waitngFor[num2].finalizada)
					{
						flag = false;
						break;
					}
				}
			}
			while (!flag);
		}

		public static IEnumerator RestoreConjuntoDeRopa(IConjuntoDeRopa conjunto, IRopaManager ropaManager, MonoBehaviour context)
		{
			foreach (Pieza pieza2 in conjunto.piezas)
			{
				ropaManager.OcultarPieza(pieza2.ropaIDString, ocultar: false, null);
			}
			HashSet<PiezaDeRopaBase> hashSet = ropaManager.piezasPuestas.Where((PiezaDeRopaBase pp) => conjunto.piezas.FirstOrDefault((Pieza pieza2) => pieza2.ropaIDString == pp.dataDeRopa.stringId) == null).ToHashSet();
			HashSet<Pieza> hashSet2 = conjunto.piezas.Where((Pieza pieza2) => !ropaManager.piezasPuestasPorId.ContainsKey(pieza2.ropaIDString)).ToHashSet();
			List<GlobalUpdater.Corrutina> waitngFor = new List<GlobalUpdater.Corrutina>();
			foreach (PiezaDeRopaBase puesta in ropaManager.piezasPuestas)
			{
				if (conjunto.piezas.FirstOrDefault((Pieza p) => p.ropaIDString == puesta.dataDeRopa.stringId) == null)
				{
					MapaDeRopa.RopaData root = AsyncSingleton<RopaParaAvatarUnificado>.instance.ObtenerFirstRootData(puesta.dataDeRopa.stringId);
					Pieza pieza = conjunto.piezas.FirstOrDefault((Pieza p) => p.ropaIDString == root.stringId);
					if (pieza != null && root.stringId != puesta.dataDeRopa.stringId)
					{
						hashSet.Remove(puesta);
						hashSet2.Remove(pieza);
						GlobalUpdater.Corrutina item = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.updateActor, context, RestorePiezaDeRopa(ropaManager, pieza, puesta));
						waitngFor.Add(item);
					}
				}
			}
			foreach (Pieza item3 in hashSet2)
			{
				GlobalUpdater.Corrutina item2 = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.updateActor, context, ropaManager.AddPiezaAsync<PiezaDeRopaBase>(item3, null, showLoadingScreen: true));
				waitngFor.Add(item2);
			}
			foreach (PiezaDeRopaBase item4 in hashSet)
			{
				ropaManager.RemovePieza(item4.dataDeRopa.stringId, destroy: true, null);
			}
			bool flag;
			do
			{
				yield return null;
				flag = true;
				for (int num = 0; num < waitngFor.Count; num++)
				{
					if (!waitngFor[num].finalizada)
					{
						flag = false;
						break;
					}
				}
			}
			while (!flag);
		}

		private static IEnumerator RestorePiezaDeRopa(IRopaManager ropaManager, Pieza toAdd, PiezaDeRopaBase toRemove)
		{
			PiezaDeRopaBase restaurada = null;
			yield return ropaManager.AddPiezaAsync(toAdd, delegate(PiezaDeRopaBase r)
			{
				restaurada = r;
			}, showLoadingScreen: true);
			SemenSkinController component = toRemove.GetComponent<SemenSkinController>();
			SemenSkinController componentNotNull = restaurada.GetComponentNotNull<SemenSkinController>();
			yield return TransferSemenParticles(component, componentNotNull);
			ropaManager.RemovePieza(toRemove.dataDeRopa.stringId, destroy: true, null);
			yield return null;
		}

		private static IEnumerator TransferSemenParticles(SemenSkinController from, SemenSkinController to)
		{
			if (from == null || to == null)
			{
				yield break;
			}
			while (!to.skins.isStared)
			{
				yield return null;
			}
			if (!from.skins.isCookable || !to.skins.isCookable)
			{
				yield break;
			}
			yield return to.skins.InitTriangleAttachmentSystem();
			if (!to.skins.CheckIfIsTriangleAttachable())
			{
				yield break;
			}
			List<(SemenSelfPointToSemenSkinData selfData, SemenPointToSemenSkinData nextData)> particleData = new List<(SemenSelfPointToSemenSkinData, SemenPointToSemenSkinData)>();
			for (int i = 0; i < from.semenSkins.Count; i++)
			{
				from.semenSkins[i]?.GetParticlesData(particleData);
			}
			if (particleData.Count != 0)
			{
				RemovingSkinHandler rev = new RemovingSkinHandler(particleData);
				from.skins.Cook(rev, gpu: false, null);
				while (!rev.isCooked)
				{
					yield return null;
				}
				AddingSkinHandler adding = new AddingSkinHandler(particleData);
				to.skins.Cook(adding, gpu: false, null);
				while (!adding.isCooked)
				{
					yield return null;
				}
				for (int j = 0; j < particleData.Count; j++)
				{
					(SemenSelfPointToSemenSkinData, SemenPointToSemenSkinData) tuple = particleData[j];
					to.Add(ref tuple.Item1, ref tuple.Item2);
				}
				to.flagDontWait = true;
			}
		}
	}
}
