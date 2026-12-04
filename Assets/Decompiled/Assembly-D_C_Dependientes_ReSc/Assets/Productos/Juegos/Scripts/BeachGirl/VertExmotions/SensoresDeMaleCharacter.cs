using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Bones.Runtime.BoneColliders;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts;
using Assets._ReusableScripts.BoneColliders;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.VertExmotions
{
	public sealed class SensoresDeMaleCharacter : SensoresDeCharacter
	{
		public enum Estado
		{
			None,
			pene,
			mano,
			dedo,
			prop,
			peneMano,
			peneDedo,
			propPene,
			propMano,
			propDedo,
			propPeneMano,
			propPeneDedo
		}

		public class PresupuestoNone : Presupuesto
		{
			public override int count => 0;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
			}
		}

		public class PresupuestoMano : Presupuesto
		{
			private SensoresUtils.SensorDeCapsuleData[] pulgar;

			private SensoresUtils.SensorDeCapsuleData[] indice;

			private SensoresUtils.SensorDeCapsuleData[] corazon;

			private SensoresUtils.SensorDeCapsuleData[] angular;

			private SensoresUtils.SensorDeCapsuleData[] menique;

			public override int count => pulgar.Length + indice.Length + corazon.Length + angular.Length + menique.Length;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				pulgar = new SensoresUtils.SensorDeCapsuleData[4];
				indice = new SensoresUtils.SensorDeCapsuleData[4];
				corazon = new SensoresUtils.SensorDeCapsuleData[4];
				angular = new SensoresUtils.SensorDeCapsuleData[4];
				menique = new SensoresUtils.SensorDeCapsuleData[4];
				Queue<SensorConLayers> disponibles = new Queue<SensorConLayers>(todosLosSensores);
				SensoresUtils.DedoDeMassageTransfomrsALinkedSensoresFull(pulgar, disponibles);
				SensoresUtils.DedoDeMassageTransfomrsALinkedSensoresFull(indice, disponibles);
				SensoresUtils.DedoDeMassageTransfomrsALinkedSensoresFull(corazon, disponibles);
				SensoresUtils.DedoDeMassageTransfomrsALinkedSensoresFull(angular, disponibles);
				SensoresUtils.DedoDeMassageTransfomrsALinkedSensoresFull(menique, disponibles);
				SetFigersPointsAutoCalculeState(owner as SensoresDeMaleCharacter, estate: true);
				owner.CambiarEstadoDeSensores(pulgar.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), linked: true, added: true);
				owner.CambiarEstadoDeSensores(indice.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), linked: true, added: true);
				owner.CambiarEstadoDeSensores(corazon.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), linked: true, added: true);
				owner.CambiarEstadoDeSensores(angular.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), linked: true, added: true);
				owner.CambiarEstadoDeSensores(menique.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), linked: true, added: true);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				if (owner.updateSensores)
				{
					SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
					UpdateFingersState(sensoresDeMaleCharacter, CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character, out var handRadius, pulgar, indice, corazon, angular, menique);
					float sensorRadiusMod = Mathf.InverseLerp(0.975f, 1f, sensoresDeMaleCharacter.handController.weigth.InPow(4f));
					SensoresUtils.DedoDeMassageLinkedSensoresFullUpdate(sensoresDeMaleCharacter.paraDedoConfig, owner.updateSensoresProperties, handRadius, 5, pulgar, sensoresDeMaleCharacter.m_modsDeLayers, sensorRadiusMod);
					SensoresUtils.DedoDeMassageLinkedSensoresFullUpdate(sensoresDeMaleCharacter.paraDedoConfig, owner.updateSensoresProperties, handRadius, 5, indice, sensoresDeMaleCharacter.m_modsDeLayers, sensorRadiusMod);
					SensoresUtils.DedoDeMassageLinkedSensoresFullUpdate(sensoresDeMaleCharacter.paraDedoConfig, owner.updateSensoresProperties, handRadius, 5, corazon, sensoresDeMaleCharacter.m_modsDeLayers, sensorRadiusMod);
					SensoresUtils.DedoDeMassageLinkedSensoresFullUpdate(sensoresDeMaleCharacter.paraDedoConfig, owner.updateSensoresProperties, handRadius, 5, angular, sensoresDeMaleCharacter.m_modsDeLayers, sensorRadiusMod);
					SensoresUtils.DedoDeMassageLinkedSensoresFullUpdate(sensoresDeMaleCharacter.paraDedoConfig, owner.updateSensoresProperties, handRadius, 5, menique, sensoresDeMaleCharacter.m_modsDeLayers, sensorRadiusMod);
				}
				if (owner.debugDraw)
				{
					Presupuesto.DebugDrawSensores(pulgar.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), Color.white, owner.debugDrawInflate);
					Presupuesto.DebugDrawSensores(indice.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), Color.white, owner.debugDrawInflate);
					Presupuesto.DebugDrawSensores(corazon.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), Color.white, owner.debugDrawInflate);
					Presupuesto.DebugDrawSensores(angular.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), Color.white, owner.debugDrawInflate);
					Presupuesto.DebugDrawSensores(menique.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), Color.white, owner.debugDrawInflate);
				}
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				if (sensoresDeMaleCharacter.m_PuppetExtraColliders != null)
				{
					SetFigersPointsAutoCalculeState(sensoresDeMaleCharacter, estate: false);
				}
				pulgar = null;
				indice = null;
				corazon = null;
				angular = null;
				menique = null;
			}

			public static void UpdateFingersState(SensoresDeMaleCharacter owner, ICharacter targetChar, out float handRadius, IReadOnlyList<SensoresUtils.SensorDeCapsuleData> pulgar, IReadOnlyList<SensoresUtils.SensorDeCapsuleData> indice, IReadOnlyList<SensoresUtils.SensorDeCapsuleData> corazon, IReadOnlyList<SensoresUtils.SensorDeCapsuleData> angular, IReadOnlyList<SensoresUtils.SensorDeCapsuleData> menique)
			{
				CreadorDeCollidersParaManos creadorDeCollidersParaManos = owner.handController.side switch
				{
					Side.L => owner.m_PuppetExtraColliders.CreadorDeCollidersParaManosL, 
					Side.R => owner.m_PuppetExtraColliders.CreadorDeCollidersParaManosR, 
					_ => throw new ArgumentOutOfRangeException(owner.handController.side.ToString()), 
				};
				UpdateRadiusDeColliders(pulgar, targetChar, creadorDeCollidersParaManos.colliders.thumbDistal, creadorDeCollidersParaManos.colliders.thumbIntermediate, creadorDeCollidersParaManos.colliders.thumbProximal, creadorDeCollidersParaManos.colliders.handTothumb, 1f);
				UpdateRadiusDeColliders(indice, targetChar, creadorDeCollidersParaManos.colliders.indexDistal, creadorDeCollidersParaManos.colliders.indexIntermediate, creadorDeCollidersParaManos.colliders.indexProximal, creadorDeCollidersParaManos.colliders.handToindex, 1f);
				UpdateRadiusDeColliders(corazon, targetChar, creadorDeCollidersParaManos.colliders.middleDistal, creadorDeCollidersParaManos.colliders.middleIntermediate, creadorDeCollidersParaManos.colliders.middleProximal, creadorDeCollidersParaManos.colliders.handTomiddle, 1f);
				UpdateRadiusDeColliders(angular, targetChar, creadorDeCollidersParaManos.colliders.ringDistal, creadorDeCollidersParaManos.colliders.ringIntermediate, creadorDeCollidersParaManos.colliders.ringProximal, creadorDeCollidersParaManos.colliders.handToring, 1f);
				UpdateRadiusDeColliders(menique, targetChar, creadorDeCollidersParaManos.colliders.littleDistal, creadorDeCollidersParaManos.colliders.littleIntermediate, creadorDeCollidersParaManos.colliders.littleProximal, creadorDeCollidersParaManos.colliders.handTolittle, 1f);
				handRadius = creadorDeCollidersParaManos.localMedidas.handAncho2 * 2f * 0.5f * owner.m_character.escala;
			}

			public static void SetFigersPointsAutoCalculeState(SensoresDeMaleCharacter owner, bool estate)
			{
				CreadorDeCollidersParaManos creadorDeCollidersParaManos = owner.handController.side switch
				{
					Side.L => owner.m_PuppetExtraColliders.CreadorDeCollidersParaManosL, 
					Side.R => owner.m_PuppetExtraColliders.CreadorDeCollidersParaManosR, 
					_ => throw new ArgumentOutOfRangeException(owner.handController.side.ToString()), 
				};
				AnimatorDedoParteCollider thumbDistal = creadorDeCollidersParaManos.colliders.thumbDistal;
				AnimatorDedoParteCollider thumbIntermediate = creadorDeCollidersParaManos.colliders.thumbIntermediate;
				AnimatorDedoParteCollider thumbProximal = creadorDeCollidersParaManos.colliders.thumbProximal;
				CapsuleParteCollider handTothumb = creadorDeCollidersParaManos.colliders.handTothumb;
				AnimatorDedoParteCollider indexDistal = creadorDeCollidersParaManos.colliders.indexDistal;
				AnimatorDedoParteCollider indexIntermediate = creadorDeCollidersParaManos.colliders.indexIntermediate;
				AnimatorDedoParteCollider indexProximal = creadorDeCollidersParaManos.colliders.indexProximal;
				CapsuleParteCollider handToindex = creadorDeCollidersParaManos.colliders.handToindex;
				AnimatorDedoParteCollider middleDistal = creadorDeCollidersParaManos.colliders.middleDistal;
				AnimatorDedoParteCollider middleIntermediate = creadorDeCollidersParaManos.colliders.middleIntermediate;
				AnimatorDedoParteCollider middleProximal = creadorDeCollidersParaManos.colliders.middleProximal;
				CapsuleParteCollider handTomiddle = creadorDeCollidersParaManos.colliders.handTomiddle;
				AnimatorDedoParteCollider ringDistal = creadorDeCollidersParaManos.colliders.ringDistal;
				AnimatorDedoParteCollider ringIntermediate = creadorDeCollidersParaManos.colliders.ringIntermediate;
				AnimatorDedoParteCollider ringProximal = creadorDeCollidersParaManos.colliders.ringProximal;
				CapsuleParteCollider handToring = creadorDeCollidersParaManos.colliders.handToring;
				AnimatorDedoParteCollider littleDistal = creadorDeCollidersParaManos.colliders.littleDistal;
				AnimatorDedoParteCollider littleIntermediate = creadorDeCollidersParaManos.colliders.littleIntermediate;
				AnimatorDedoParteCollider littleProximal = creadorDeCollidersParaManos.colliders.littleProximal;
				bool flag = (creadorDeCollidersParaManos.colliders.handTolittle.constantCalculeCapsulePuntos = estate);
				bool flag3 = (littleProximal.constantCalculeCapsulePuntos = flag);
				bool flag5 = (littleIntermediate.constantCalculeCapsulePuntos = flag3);
				bool flag7 = (littleDistal.constantCalculeCapsulePuntos = flag5);
				bool flag9 = (handToring.constantCalculeCapsulePuntos = flag7);
				bool flag11 = (ringProximal.constantCalculeCapsulePuntos = flag9);
				bool flag13 = (ringIntermediate.constantCalculeCapsulePuntos = flag11);
				bool flag15 = (ringDistal.constantCalculeCapsulePuntos = flag13);
				bool flag17 = (handTomiddle.constantCalculeCapsulePuntos = flag15);
				bool flag19 = (middleProximal.constantCalculeCapsulePuntos = flag17);
				bool flag21 = (middleIntermediate.constantCalculeCapsulePuntos = flag19);
				bool flag23 = (middleDistal.constantCalculeCapsulePuntos = flag21);
				bool flag25 = (handToindex.constantCalculeCapsulePuntos = flag23);
				bool flag27 = (indexProximal.constantCalculeCapsulePuntos = flag25);
				bool flag29 = (indexIntermediate.constantCalculeCapsulePuntos = flag27);
				bool flag31 = (indexDistal.constantCalculeCapsulePuntos = flag29);
				bool flag33 = (handTothumb.constantCalculeCapsulePuntos = flag31);
				bool flag35 = (thumbProximal.constantCalculeCapsulePuntos = flag33);
				bool constantCalculeCapsulePuntos = (thumbIntermediate.constantCalculeCapsulePuntos = flag35);
				thumbDistal.constantCalculeCapsulePuntos = constantCalculeCapsulePuntos;
			}

			private static void UpdateRadiusDeColliders(IReadOnlyList<SensoresUtils.SensorDeCapsuleData> target, ICharacter targetChar, ICapsuleParteCollider distal, ICapsuleParteCollider intermediate, ICapsuleParteCollider proximal, ICapsuleParteCollider toHand, float radiusMod)
			{
				if (!target.ContieneIndexReadOnly(0))
				{
					return;
				}
				UpdateRadiusDeCollider(target[0], distal, targetChar, radiusMod);
				if (!target.ContieneIndexReadOnly(1))
				{
					return;
				}
				UpdateRadiusDeCollider(target[1], intermediate, targetChar, radiusMod);
				if (target.ContieneIndexReadOnly(2))
				{
					UpdateRadiusDeCollider(target[2], proximal, targetChar, radiusMod);
					if (target.ContieneIndexReadOnly(3))
					{
						UpdateRadiusDeCollider(target[3], toHand, targetChar, radiusMod);
					}
				}
			}

			private static void UpdateRadiusDeCollider(SensoresUtils.SensorDeCapsuleData par, ICapsuleParteCollider collider, ICharacter targetChar, float radiusMod)
			{
				par.worldpoint0 = collider.worldpoint0;
				par.worldpoint1 = collider.worldpoint1;
				par.sensorRadius = collider.radius * 2f * collider.lastFollowEscale * radiusMod;
				par.worldHeight = collider.height * collider.lastFollowEscale;
				par.width = collider.radius * 2f * (collider.lastFollowEscale / targetChar.escala);
			}
		}

		public static class PresupuestoPeneHelper
		{
			public static void OnComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores, ref List<SensorConLayers> linkedDePenisParts, int startIndex)
			{
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				int count = todosLosSensores.Count;
				Queue<SensorConLayers> queue = new Queue<SensorConLayers>(count - startIndex);
				for (int i = startIndex; i < count; i++)
				{
					queue.Enqueue(todosLosSensores[i]);
				}
				linkedDePenisParts = SensoresUtils.PeneALinkedSensorsFull(sensoresDeMaleCharacter.m_Penis, queue);
				owner.CambiarEstadoDeSensores(linkedDePenisParts, linked: true, added: true);
			}

			public static void Update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> linkedDePenisParts)
			{
				if (owner.updateSensores)
				{
					SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
					SensoresUtils.PeneLinkedSensorsFullUpdateV2(sensoresDeMaleCharacter.paraPeneConfig, owner.updateSensoresProperties, sensoresDeMaleCharacter.m_Penis, CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character, linkedDePenisParts, sensoresDeMaleCharacter.m_modsDeLayers);
				}
				if (owner.debugDraw)
				{
					Presupuesto.DebugDrawSensores(linkedDePenisParts, Color.white, owner.debugDrawInflate);
				}
			}

			public static void OnTermina(SensoresDeCharacter owner, ref List<SensorConLayers> linkedDePenisParts)
			{
				linkedDePenisParts = null;
			}
		}

		public static class PresupuestoMano15Helper
		{
			public static void OnComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores, ref SensoresUtils.SensorDeCapsuleData[] pulgar, ref SensoresUtils.SensorDeCapsuleData[] indice, ref SensoresUtils.SensorDeCapsuleData[] corazon, ref SensoresUtils.SensorDeCapsuleData[] angular, ref SensoresUtils.SensorDeCapsuleData[] menique, int startIndex)
			{
				SensoresDeMaleCharacter owner2 = owner as SensoresDeMaleCharacter;
				pulgar = new SensoresUtils.SensorDeCapsuleData[3];
				indice = new SensoresUtils.SensorDeCapsuleData[3];
				corazon = new SensoresUtils.SensorDeCapsuleData[3];
				angular = new SensoresUtils.SensorDeCapsuleData[3];
				menique = new SensoresUtils.SensorDeCapsuleData[3];
				int count = todosLosSensores.Count;
				Queue<SensorConLayers> queue = new Queue<SensorConLayers>(count - startIndex);
				for (int i = startIndex; i < count; i++)
				{
					queue.Enqueue(todosLosSensores[i]);
				}
				SensoresUtils.DedoDeMassageTransfomrsALinkedSensoresFull(pulgar, queue);
				SensoresUtils.DedoDeMassageTransfomrsALinkedSensoresFull(indice, queue);
				SensoresUtils.DedoDeMassageTransfomrsALinkedSensoresFull(corazon, queue);
				SensoresUtils.DedoDeMassageTransfomrsALinkedSensoresFull(angular, queue);
				SensoresUtils.DedoDeMassageTransfomrsALinkedSensoresFull(menique, queue);
				PresupuestoMano.SetFigersPointsAutoCalculeState(owner2, estate: true);
				owner.CambiarEstadoDeSensores(pulgar.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), linked: true, added: true);
				owner.CambiarEstadoDeSensores(indice.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), linked: true, added: true);
				owner.CambiarEstadoDeSensores(corazon.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), linked: true, added: true);
				owner.CambiarEstadoDeSensores(angular.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), linked: true, added: true);
				owner.CambiarEstadoDeSensores(menique.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), linked: true, added: true);
			}

			public static void Update(SensoresDeCharacter owner, bool usarHandControllerWeigth, IReadOnlyList<SensoresUtils.SensorDeCapsuleData> pulgar, IReadOnlyList<SensoresUtils.SensorDeCapsuleData> indice, IReadOnlyList<SensoresUtils.SensorDeCapsuleData> corazon, IReadOnlyList<SensoresUtils.SensorDeCapsuleData> angular, IReadOnlyList<SensoresUtils.SensorDeCapsuleData> menique)
			{
				if (owner.updateSensores)
				{
					SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
					PresupuestoMano.UpdateFingersState(sensoresDeMaleCharacter, CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character, out var _, pulgar, indice, corazon, angular, menique);
					float sensorRadiusMod = (usarHandControllerWeigth ? Mathf.InverseLerp(0.975f, 1f, sensoresDeMaleCharacter.handController.weigth.InPow(4f)) : 1f);
					SensoresUtils.DedoDeMassageLinkedSensoresHalfUpdate(sensoresDeMaleCharacter.paraDedoConfig, owner.updateSensoresProperties, pulgar, sensoresDeMaleCharacter.m_modsDeLayers, sensorRadiusMod);
					SensoresUtils.DedoDeMassageLinkedSensoresHalfUpdate(sensoresDeMaleCharacter.paraDedoConfig, owner.updateSensoresProperties, indice, sensoresDeMaleCharacter.m_modsDeLayers, sensorRadiusMod);
					SensoresUtils.DedoDeMassageLinkedSensoresHalfUpdate(sensoresDeMaleCharacter.paraDedoConfig, owner.updateSensoresProperties, corazon, sensoresDeMaleCharacter.m_modsDeLayers, sensorRadiusMod);
					SensoresUtils.DedoDeMassageLinkedSensoresHalfUpdate(sensoresDeMaleCharacter.paraDedoConfig, owner.updateSensoresProperties, angular, sensoresDeMaleCharacter.m_modsDeLayers, sensorRadiusMod);
					SensoresUtils.DedoDeMassageLinkedSensoresHalfUpdate(sensoresDeMaleCharacter.paraDedoConfig, owner.updateSensoresProperties, menique, sensoresDeMaleCharacter.m_modsDeLayers, sensorRadiusMod);
				}
				if (owner.debugDraw)
				{
					Presupuesto.DebugDrawSensores(pulgar.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), Color.white, owner.debugDrawInflate);
					Presupuesto.DebugDrawSensores(indice.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), Color.white, owner.debugDrawInflate);
					Presupuesto.DebugDrawSensores(corazon.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), Color.white, owner.debugDrawInflate);
					Presupuesto.DebugDrawSensores(angular.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), Color.white, owner.debugDrawInflate);
					Presupuesto.DebugDrawSensores(menique.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), Color.white, owner.debugDrawInflate);
				}
			}

			public static void OnTermina(SensoresDeCharacter owner, ref SensoresUtils.SensorDeCapsuleData[] pulgar, ref SensoresUtils.SensorDeCapsuleData[] indice, ref SensoresUtils.SensorDeCapsuleData[] corazon, ref SensoresUtils.SensorDeCapsuleData[] angular, ref SensoresUtils.SensorDeCapsuleData[] menique)
			{
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				if (sensoresDeMaleCharacter.m_PuppetExtraColliders != null)
				{
					PresupuestoMano.SetFigersPointsAutoCalculeState(sensoresDeMaleCharacter, estate: false);
				}
				pulgar = null;
				indice = null;
				corazon = null;
				angular = null;
				menique = null;
			}
		}

		public static class PresupuestoDedoHelper
		{
			public static void OnComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores, ref List<SensorConLayers> indice, ref SensoresUtils.SensorDeCapsuleData[] nudillos, int startIndex)
			{
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				nudillos = new SensoresUtils.SensorDeCapsuleData[3];
				int count = todosLosSensores.Count;
				Queue<SensorConLayers> queue = new Queue<SensorConLayers>(count - startIndex);
				for (int i = startIndex; i < count; i++)
				{
					queue.Enqueue(todosLosSensores[i]);
				}
				indice = SensoresUtils.PeneALinkedSensorsFull(sensoresDeMaleCharacter.m_finger, queue);
				SensoresUtils.DedoDeMassageTransfomrsALinkedSensoresFull(nudillos, queue);
				SetFigersPointsAutoCalculeState(sensoresDeMaleCharacter, estate: true);
				owner.CambiarEstadoDeSensores(indice, linked: true, added: true);
				owner.CambiarEstadoDeSensores(nudillos.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), linked: true, added: true);
			}

			public static void Update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> indice, IReadOnlyList<SensoresUtils.SensorDeCapsuleData> nudillos)
			{
				if (owner.updateSensores)
				{
					SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
					UpdateFingersState(sensoresDeMaleCharacter, CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character, nudillos);
					SensoresUtils.PeneLinkedSensorsFullUpdateV2(sensoresDeMaleCharacter.paraFingerConfig, owner.updateSensoresProperties, sensoresDeMaleCharacter.m_finger, CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character, indice, sensoresDeMaleCharacter.m_modsDeLayers);
					SensoresUtils.NudillosLinkedSensoresFullUpdate(sensoresDeMaleCharacter.paraFingerConfig, owner.updateSensoresProperties, nudillos, sensoresDeMaleCharacter.m_modsDeLayers, Mathf.InverseLerp(0.975f, 1f, sensoresDeMaleCharacter.handController.weigth.InPow(4f)));
				}
				if (owner.debugDraw)
				{
					Presupuesto.DebugDrawSensores(indice, Color.white, owner.debugDrawInflate);
					Presupuesto.DebugDrawSensores(nudillos.Select((SensoresUtils.SensorDeCapsuleData par) => par.sensor).ToArray(), Color.white, owner.debugDrawInflate);
				}
			}

			public static void OnTermina(SensoresDeCharacter owner, ref List<SensorConLayers> indice, ref SensoresUtils.SensorDeCapsuleData[] nudillos)
			{
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				if (sensoresDeMaleCharacter.m_PuppetExtraColliders != null)
				{
					SetFigersPointsAutoCalculeState(sensoresDeMaleCharacter, estate: false);
				}
				indice = null;
				nudillos = null;
			}

			public static void UpdateFingersState(SensoresDeMaleCharacter owner, ICharacter targetChar, IReadOnlyList<SensoresUtils.SensorDeCapsuleData> nudillos)
			{
				CreadorDeCollidersParaManos creadorDeCollidersParaManos = owner.handController.side switch
				{
					Side.L => owner.m_PuppetExtraColliders.CreadorDeCollidersParaManosL, 
					Side.R => owner.m_PuppetExtraColliders.CreadorDeCollidersParaManosR, 
					_ => throw new ArgumentOutOfRangeException(owner.handController.side.ToString()), 
				};
				UpdateRadiusDeCollidersNudillos(nudillos, targetChar, creadorDeCollidersParaManos.colliders.middleProximal, creadorDeCollidersParaManos.colliders.ringProximal, creadorDeCollidersParaManos.colliders.littleProximal, 1f);
			}

			public static void SetFigersPointsAutoCalculeState(SensoresDeMaleCharacter owner, bool estate)
			{
				CreadorDeCollidersParaManos creadorDeCollidersParaManos = owner.handController.side switch
				{
					Side.L => owner.m_PuppetExtraColliders.CreadorDeCollidersParaManosL, 
					Side.R => owner.m_PuppetExtraColliders.CreadorDeCollidersParaManosR, 
					_ => throw new ArgumentOutOfRangeException(owner.handController.side.ToString()), 
				};
				AnimatorDedoParteCollider middleProximal = creadorDeCollidersParaManos.colliders.middleProximal;
				AnimatorDedoParteCollider ringProximal = creadorDeCollidersParaManos.colliders.ringProximal;
				bool flag = (creadorDeCollidersParaManos.colliders.littleProximal.constantCalculeCapsulePuntos = estate);
				bool constantCalculeCapsulePuntos = (ringProximal.constantCalculeCapsulePuntos = flag);
				middleProximal.constantCalculeCapsulePuntos = constantCalculeCapsulePuntos;
			}

			private static void UpdateRadiusDeCollidersNudillos(IReadOnlyList<SensoresUtils.SensorDeCapsuleData> target, ICharacter targetChar, ICapsuleParteCollider proximalMiddle, ICapsuleParteCollider proximalRing, ICapsuleParteCollider proximalLittle, float radiusMod)
			{
				if (!target.ContieneIndexReadOnly(0))
				{
					return;
				}
				UpdateRadiusDeCollider(target[0], proximalMiddle, targetChar, radiusMod);
				if (target.ContieneIndexReadOnly(1))
				{
					UpdateRadiusDeCollider(target[1], proximalRing, targetChar, radiusMod);
					if (target.ContieneIndexReadOnly(2))
					{
						UpdateRadiusDeCollider(target[2], proximalLittle, targetChar, radiusMod);
					}
				}
			}

			private static void UpdateRadiusDeCollider(SensoresUtils.SensorDeCapsuleData par, ICapsuleParteCollider collider, ICharacter targetChar, float radiusMod)
			{
				par.worldpoint0 = collider.worldpoint0;
				par.worldpoint1 = collider.worldpoint1;
				par.sensorRadius = collider.radius * 2f * collider.lastFollowEscale * radiusMod;
				par.worldHeight = collider.height * collider.lastFollowEscale;
				par.width = collider.radius * 2f * (collider.lastFollowEscale / targetChar.escala);
			}
		}

		public class PresupuestoPene : Presupuesto
		{
			private List<SensorConLayers> linkedDePenisParts;

			public override int count => linkedDePenisParts.Count;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoPeneHelper.OnComienza(owner, todosLosSensores, ref linkedDePenisParts, 0);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoPeneHelper.Update(owner, linkedDePenisParts);
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoPeneHelper.OnTermina(owner, ref linkedDePenisParts);
			}
		}

		public class PresupuestoPeneMano : Presupuesto
		{
			private SensoresUtils.SensorDeCapsuleData[] pulgar;

			private SensoresUtils.SensorDeCapsuleData[] indice;

			private SensoresUtils.SensorDeCapsuleData[] corazon;

			private SensoresUtils.SensorDeCapsuleData[] angular;

			private SensoresUtils.SensorDeCapsuleData[] menique;

			private List<SensorConLayers> linkedDePenisParts;

			public override int count => linkedDePenisParts.Count + pulgar.Length + indice.Length + corazon.Length + angular.Length + menique.Length;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoMano15Helper.OnComienza(owner, todosLosSensores, ref pulgar, ref indice, ref corazon, ref angular, ref menique, 0);
				PresupuestoPeneHelper.OnComienza(owner, todosLosSensores, ref linkedDePenisParts, 15);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoMano15Helper.Update(owner, usarHandControllerWeigth: true, pulgar, indice, corazon, angular, menique);
				PresupuestoPeneHelper.Update(owner, linkedDePenisParts);
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoMano15Helper.OnTermina(owner, ref pulgar, ref indice, ref corazon, ref angular, ref menique);
				PresupuestoPeneHelper.OnTermina(owner, ref linkedDePenisParts);
			}
		}

		public class PresupuestoDedo : Presupuesto
		{
			private List<SensorConLayers> indice;

			private SensoresUtils.SensorDeCapsuleData[] nudillos;

			public override int count => indice.Count + nudillos.Length;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoDedoHelper.OnComienza(owner, todosLosSensores, ref indice, ref nudillos, 0);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoDedoHelper.Update(owner, indice, nudillos);
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoDedoHelper.OnTermina(owner, ref indice, ref nudillos);
			}
		}

		public class PresupuestoPeneDedo : Presupuesto
		{
			private List<SensorConLayers> indice;

			private SensoresUtils.SensorDeCapsuleData[] nudillos;

			private List<SensorConLayers> linkedDePenisParts;

			public override int count => indice.Count + nudillos.Length + linkedDePenisParts.Count;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoDedoHelper.OnComienza(owner, todosLosSensores, ref indice, ref nudillos, 0);
				PresupuestoPeneHelper.OnComienza(owner, todosLosSensores, ref linkedDePenisParts, indice.Count + nudillos.Length);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoDedoHelper.Update(owner, indice, nudillos);
				PresupuestoPeneHelper.Update(owner, linkedDePenisParts);
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoDedoHelper.OnTermina(owner, ref indice, ref nudillos);
				PresupuestoPeneHelper.OnTermina(owner, ref linkedDePenisParts);
			}
		}

		public static class PresupuestoNonPenePropsHelper
		{
			public static int OnComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores, ref SensorConLayers[][] propsSensors, int startIndex, IReadOnlyList<IGrabablePropConSensores> currentProps, ref IGrabablePropConSensores[] currentPropsCopy)
			{
				int num = 0;
				if (currentProps.Count > 10)
				{
					Debug.LogError("no se pueden tener mas de 5 props sexuales penetrables en scena");
				}
				currentPropsCopy = currentProps.ToArray();
				propsSensors = new SensorConLayers[currentProps.Count][];
				int num2 = startIndex;
				for (int i = 0; i < currentProps.Count; i++)
				{
					IGrabablePropConSensores grabablePropConSensores = currentProps[i];
					grabablePropConSensores.UpdateSensorsData();
					if (grabablePropConSensores.sensorsData.Count > 5)
					{
						Debug.LogError("la maxima cantidad compatible de partes para prop es 5");
					}
					int count = grabablePropConSensores.sensorsData.Count;
					num += count;
					SensorConLayers[] array = new SensorConLayers[count];
					for (int j = 0; j < count; j++)
					{
						array[j] = todosLosSensores[num2];
						num2++;
					}
					propsSensors[i] = array;
					owner.CambiarEstadoDeSensores(array, grabablePropConSensores.linkedSensors, added: true);
				}
				return num;
			}

			public static void Update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers[]> penisSensors, IReadOnlyList<IGrabablePropConSensores> currentProps, SensoresUtils.Config config, SensoresUtils.LayerMods[] modsDeLayers)
			{
				if (owner.updateSensores)
				{
					Character character = CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character;
					for (int i = 0; i < penisSensors.Count; i++)
					{
						SensorConLayers[] usando = penisSensors[i];
						SensoresUtils.PropLinkedSensorsUpdate(config, owner.updateSensoresProperties, currentProps[i], character, usando, modsDeLayers);
					}
				}
				if (owner.debugDraw)
				{
					for (int j = 0; j < penisSensors.Count; j++)
					{
						Presupuesto.DebugDrawSensores(penisSensors[j], Color.white, owner.debugDrawInflate);
					}
				}
			}

			public static void OnTermina(SensoresDeCharacter owner, ref SensorConLayers[][] penisSensors, ref IGrabablePropConSensores[] currentPropsCopy)
			{
				for (int i = 0; i < penisSensors.Length; i++)
				{
					penisSensors[i] = null;
				}
				penisSensors = null;
				currentPropsCopy = null;
			}
		}

		public static class PresupuestoPenePropsHelper
		{
			public static int OnComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores, ref SensorConLayers[][] penisSensors, int startIndex, IReadOnlyList<IPeneConPartes> currentPropsPenes, ref IPeneConPartes[] currentPropsPenesCopy, out int step)
			{
				int num = 0;
				if (currentPropsPenes.Count > 5)
				{
					Debug.LogError("no se pueden tener mas de 5 props sexuales penetrables en scena");
				}
				bool flag = currentPropsPenes.Count > 3;
				if (flag)
				{
					Debug.LogError("props en scena usaran version economica para ahorrar sensores, verificar que todo este bien");
				}
				currentPropsPenesCopy = currentPropsPenes.ToArray();
				step = ((!flag) ? 1 : 2);
				penisSensors = new SensorConLayers[currentPropsPenes.Count][];
				int num2 = startIndex;
				for (int i = 0; i < currentPropsPenes.Count; i++)
				{
					IPeneConPartes peneConPartes = currentPropsPenes[i];
					if (peneConPartes.countDePartes > 10)
					{
						Debug.LogError("la maxima cantidad compatible de partes para prop es 10");
					}
					int num3 = Mathf.CeilToInt((float)peneConPartes.countDePartes / (float)step);
					int num4 = 1 + num3;
					num += num4;
					SensorConLayers[] array = new SensorConLayers[num4];
					for (int j = 0; j < num4; j++)
					{
						array[j] = todosLosSensores[num2];
						num2++;
					}
					penisSensors[i] = array;
					owner.CambiarEstadoDeSensores(array, linked: true, added: true);
				}
				return num;
			}

			public static void Update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers[]> penisSensors, IReadOnlyList<IPeneConPartes> currentPropsPenes, SensoresUtils.Config config, SensoresUtils.LayerMods[] modsDeLayers, int step)
			{
				if (owner.updateSensores)
				{
					Character character = CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character;
					for (int i = 0; i < penisSensors.Count; i++)
					{
						SensorConLayers[] usando = penisSensors[i];
						SensoresUtils.PenePropLinkedSensorsUpdate(config, owner.updateSensoresProperties, currentPropsPenes[i], character, usando, modsDeLayers, step);
					}
				}
				if (owner.debugDraw)
				{
					for (int j = 0; j < penisSensors.Count; j++)
					{
						Presupuesto.DebugDrawSensores(penisSensors[j], Color.white, owner.debugDrawInflate);
					}
				}
			}

			public static void OnTermina(SensoresDeCharacter owner, ref SensorConLayers[][] penisSensors, ref IPeneConPartes[] currentPropsPenesCopy)
			{
				for (int i = 0; i < penisSensors.Length; i++)
				{
					penisSensors[i] = null;
				}
				penisSensors = null;
				currentPropsPenesCopy = null;
			}
		}

		public class PresupuestoProp : Presupuesto
		{
			public class PenePropsData
			{
				public SensorConLayers[][] penisSensors;

				public int step;

				public IPeneConPartes[] currentPropsPenesCopy;

				public int m_propsSensorCount;
			}

			public class PropsData
			{
				public SensorConLayers[][] sensors;

				public IGrabablePropConSensores[] currentPropsCopy;

				public int m_propsSensorCount;
			}

			private PenePropsData penePropsData = new PenePropsData();

			private PropsData propsData = new PropsData();

			public override int count => penePropsData.m_propsSensorCount + penePropsData.m_propsSensorCount;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				penePropsData.m_propsSensorCount = PresupuestoPenePropsHelper.OnComienza(owner, todosLosSensores, ref penePropsData.penisSensors, 0, sensoresDeMaleCharacter.m_PropsPenesTEMP, ref penePropsData.currentPropsPenesCopy, out penePropsData.step);
				propsData.m_propsSensorCount = PresupuestoNonPenePropsHelper.OnComienza(owner, todosLosSensores, ref propsData.sensors, penePropsData.m_propsSensorCount, sensoresDeMaleCharacter.m_PropsGrabablesTEMP, ref propsData.currentPropsCopy);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				PresupuestoPenePropsHelper.Update(owner, penePropsData.penisSensors, penePropsData.currentPropsPenesCopy, sensoresDeMaleCharacter.paraPeneConfig, sensoresDeMaleCharacter.m_modsDeLayers, penePropsData.step);
				PresupuestoNonPenePropsHelper.Update(owner, propsData.sensors, propsData.currentPropsCopy, sensoresDeMaleCharacter.paraPeneConfig, sensoresDeMaleCharacter.m_modsDeLayers);
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoPenePropsHelper.OnTermina(owner, ref penePropsData.penisSensors, ref penePropsData.currentPropsPenesCopy);
				PresupuestoNonPenePropsHelper.OnTermina(owner, ref propsData.sensors, ref propsData.currentPropsCopy);
			}
		}

		public class PresupuestoPropPene : Presupuesto
		{
			private PresupuestoProp.PenePropsData penePropsData = new PresupuestoProp.PenePropsData();

			private PresupuestoProp.PropsData propsData = new PresupuestoProp.PropsData();

			private List<SensorConLayers> linkedDePenisParts;

			public override int count => penePropsData.m_propsSensorCount + penePropsData.m_propsSensorCount + linkedDePenisParts.Count;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoPeneHelper.OnComienza(owner, todosLosSensores, ref linkedDePenisParts, 0);
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				penePropsData.m_propsSensorCount = PresupuestoPenePropsHelper.OnComienza(owner, todosLosSensores, ref penePropsData.penisSensors, linkedDePenisParts.Count, sensoresDeMaleCharacter.m_PropsPenesTEMP, ref penePropsData.currentPropsPenesCopy, out penePropsData.step);
				propsData.m_propsSensorCount = PresupuestoNonPenePropsHelper.OnComienza(owner, todosLosSensores, ref propsData.sensors, linkedDePenisParts.Count + penePropsData.m_propsSensorCount, sensoresDeMaleCharacter.m_PropsGrabablesTEMP, ref propsData.currentPropsCopy);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoPeneHelper.Update(owner, linkedDePenisParts);
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				PresupuestoPenePropsHelper.Update(owner, penePropsData.penisSensors, penePropsData.currentPropsPenesCopy, sensoresDeMaleCharacter.paraPeneConfig, sensoresDeMaleCharacter.m_modsDeLayers, penePropsData.step);
				PresupuestoNonPenePropsHelper.Update(owner, propsData.sensors, propsData.currentPropsCopy, sensoresDeMaleCharacter.paraPeneConfig, sensoresDeMaleCharacter.m_modsDeLayers);
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoPeneHelper.OnTermina(owner, ref linkedDePenisParts);
				PresupuestoPenePropsHelper.OnTermina(owner, ref penePropsData.penisSensors, ref penePropsData.currentPropsPenesCopy);
				PresupuestoNonPenePropsHelper.OnTermina(owner, ref propsData.sensors, ref propsData.currentPropsCopy);
			}
		}

		public class PresupuestoPropMano : Presupuesto
		{
			private PresupuestoProp.PenePropsData penePropsData = new PresupuestoProp.PenePropsData();

			private PresupuestoProp.PropsData propsData = new PresupuestoProp.PropsData();

			private SensoresUtils.SensorDeCapsuleData[] pulgar;

			private SensoresUtils.SensorDeCapsuleData[] indice;

			private SensoresUtils.SensorDeCapsuleData[] corazon;

			private SensoresUtils.SensorDeCapsuleData[] angular;

			private SensoresUtils.SensorDeCapsuleData[] menique;

			public override int count => penePropsData.m_propsSensorCount + penePropsData.m_propsSensorCount + pulgar.Length + indice.Length + corazon.Length + angular.Length + menique.Length;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoMano15Helper.OnComienza(owner, todosLosSensores, ref pulgar, ref indice, ref corazon, ref angular, ref menique, 0);
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				penePropsData.m_propsSensorCount = PresupuestoPenePropsHelper.OnComienza(owner, todosLosSensores, ref penePropsData.penisSensors, 15, sensoresDeMaleCharacter.m_PropsPenesTEMP, ref penePropsData.currentPropsPenesCopy, out penePropsData.step);
				propsData.m_propsSensorCount = PresupuestoNonPenePropsHelper.OnComienza(owner, todosLosSensores, ref propsData.sensors, 15 + penePropsData.m_propsSensorCount, sensoresDeMaleCharacter.m_PropsGrabablesTEMP, ref propsData.currentPropsCopy);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoMano15Helper.Update(owner, usarHandControllerWeigth: false, pulgar, indice, corazon, angular, menique);
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				PresupuestoPenePropsHelper.Update(owner, penePropsData.penisSensors, penePropsData.currentPropsPenesCopy, sensoresDeMaleCharacter.paraPeneConfig, sensoresDeMaleCharacter.m_modsDeLayers, penePropsData.step);
				PresupuestoNonPenePropsHelper.Update(owner, propsData.sensors, propsData.currentPropsCopy, sensoresDeMaleCharacter.paraPeneConfig, sensoresDeMaleCharacter.m_modsDeLayers);
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoMano15Helper.OnTermina(owner, ref pulgar, ref indice, ref corazon, ref angular, ref menique);
				PresupuestoPenePropsHelper.OnTermina(owner, ref penePropsData.penisSensors, ref penePropsData.currentPropsPenesCopy);
				PresupuestoNonPenePropsHelper.OnTermina(owner, ref propsData.sensors, ref propsData.currentPropsCopy);
			}
		}

		public class PresupuestoPropPeneMano : Presupuesto
		{
			private SensoresUtils.SensorDeCapsuleData[] pulgar;

			private SensoresUtils.SensorDeCapsuleData[] indice;

			private SensoresUtils.SensorDeCapsuleData[] corazon;

			private SensoresUtils.SensorDeCapsuleData[] angular;

			private SensoresUtils.SensorDeCapsuleData[] menique;

			private List<SensorConLayers> linkedDePenisParts;

			private PresupuestoProp.PenePropsData penePropsData = new PresupuestoProp.PenePropsData();

			private PresupuestoProp.PropsData propsData = new PresupuestoProp.PropsData();

			public override int count => linkedDePenisParts.Count + penePropsData.m_propsSensorCount + penePropsData.m_propsSensorCount + pulgar.Length + indice.Length + corazon.Length + angular.Length + menique.Length;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoMano15Helper.OnComienza(owner, todosLosSensores, ref pulgar, ref indice, ref corazon, ref angular, ref menique, 0);
				PresupuestoPeneHelper.OnComienza(owner, todosLosSensores, ref linkedDePenisParts, 15);
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				penePropsData.m_propsSensorCount = PresupuestoPenePropsHelper.OnComienza(owner, todosLosSensores, ref penePropsData.penisSensors, 15 + linkedDePenisParts.Count, sensoresDeMaleCharacter.m_PropsPenesTEMP, ref penePropsData.currentPropsPenesCopy, out penePropsData.step);
				propsData.m_propsSensorCount = PresupuestoNonPenePropsHelper.OnComienza(owner, todosLosSensores, ref propsData.sensors, 15 + linkedDePenisParts.Count + penePropsData.m_propsSensorCount, sensoresDeMaleCharacter.m_PropsGrabablesTEMP, ref propsData.currentPropsCopy);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoMano15Helper.Update(owner, usarHandControllerWeigth: false, pulgar, indice, corazon, angular, menique);
				PresupuestoPeneHelper.Update(owner, linkedDePenisParts);
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				PresupuestoPenePropsHelper.Update(owner, penePropsData.penisSensors, penePropsData.currentPropsPenesCopy, sensoresDeMaleCharacter.paraPeneConfig, sensoresDeMaleCharacter.m_modsDeLayers, penePropsData.step);
				PresupuestoNonPenePropsHelper.Update(owner, propsData.sensors, propsData.currentPropsCopy, sensoresDeMaleCharacter.paraPeneConfig, sensoresDeMaleCharacter.m_modsDeLayers);
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoMano15Helper.OnTermina(owner, ref pulgar, ref indice, ref corazon, ref angular, ref menique);
				PresupuestoPeneHelper.OnTermina(owner, ref linkedDePenisParts);
				PresupuestoPenePropsHelper.OnTermina(owner, ref penePropsData.penisSensors, ref penePropsData.currentPropsPenesCopy);
				PresupuestoNonPenePropsHelper.OnTermina(owner, ref propsData.sensors, ref propsData.currentPropsCopy);
			}
		}

		public class PresupuestoPropDedo : Presupuesto
		{
			private List<SensorConLayers> indice;

			private SensoresUtils.SensorDeCapsuleData[] nudillos;

			private PresupuestoProp.PenePropsData penePropsData = new PresupuestoProp.PenePropsData();

			private PresupuestoProp.PropsData propsData = new PresupuestoProp.PropsData();

			public override int count => penePropsData.m_propsSensorCount + penePropsData.m_propsSensorCount + indice.Count + nudillos.Length;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoDedoHelper.OnComienza(owner, todosLosSensores, ref indice, ref nudillos, 0);
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				penePropsData.m_propsSensorCount = PresupuestoPenePropsHelper.OnComienza(owner, todosLosSensores, ref penePropsData.penisSensors, indice.Count + nudillos.Length, sensoresDeMaleCharacter.m_PropsPenesTEMP, ref penePropsData.currentPropsPenesCopy, out penePropsData.step);
				propsData.m_propsSensorCount = PresupuestoNonPenePropsHelper.OnComienza(owner, todosLosSensores, ref propsData.sensors, indice.Count + nudillos.Length + penePropsData.m_propsSensorCount, sensoresDeMaleCharacter.m_PropsGrabablesTEMP, ref propsData.currentPropsCopy);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoDedoHelper.Update(owner, indice, nudillos);
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				PresupuestoPenePropsHelper.Update(owner, penePropsData.penisSensors, penePropsData.currentPropsPenesCopy, sensoresDeMaleCharacter.paraPeneConfig, sensoresDeMaleCharacter.m_modsDeLayers, penePropsData.step);
				PresupuestoNonPenePropsHelper.Update(owner, propsData.sensors, propsData.currentPropsCopy, sensoresDeMaleCharacter.paraPeneConfig, sensoresDeMaleCharacter.m_modsDeLayers);
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoDedoHelper.OnTermina(owner, ref indice, ref nudillos);
				PresupuestoPenePropsHelper.OnTermina(owner, ref penePropsData.penisSensors, ref penePropsData.currentPropsPenesCopy);
				PresupuestoNonPenePropsHelper.OnTermina(owner, ref propsData.sensors, ref propsData.currentPropsCopy);
			}
		}

		public class PresupuestoPropPeneDedo : Presupuesto
		{
			private List<SensorConLayers> indice;

			private SensoresUtils.SensorDeCapsuleData[] nudillos;

			private List<SensorConLayers> linkedDePenisParts;

			private PresupuestoProp.PenePropsData penePropsData = new PresupuestoProp.PenePropsData();

			private PresupuestoProp.PropsData propsData = new PresupuestoProp.PropsData();

			public override int count => linkedDePenisParts.Count + penePropsData.m_propsSensorCount + penePropsData.m_propsSensorCount + indice.Count + nudillos.Length;

			protected override void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoDedoHelper.OnComienza(owner, todosLosSensores, ref indice, ref nudillos, 0);
				PresupuestoPeneHelper.OnComienza(owner, todosLosSensores, ref linkedDePenisParts, indice.Count + nudillos.Length);
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				penePropsData.m_propsSensorCount = PresupuestoPenePropsHelper.OnComienza(owner, todosLosSensores, ref penePropsData.penisSensors, indice.Count + nudillos.Length + linkedDePenisParts.Count, sensoresDeMaleCharacter.m_PropsPenesTEMP, ref penePropsData.currentPropsPenesCopy, out penePropsData.step);
				propsData.m_propsSensorCount = PresupuestoNonPenePropsHelper.OnComienza(owner, todosLosSensores, ref propsData.sensors, indice.Count + nudillos.Length + linkedDePenisParts.Count + penePropsData.m_propsSensorCount, sensoresDeMaleCharacter.m_PropsGrabablesTEMP, ref propsData.currentPropsCopy);
			}

			protected override void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoDedoHelper.Update(owner, indice, nudillos);
				PresupuestoPeneHelper.Update(owner, linkedDePenisParts);
				SensoresDeMaleCharacter sensoresDeMaleCharacter = owner as SensoresDeMaleCharacter;
				PresupuestoPenePropsHelper.Update(owner, penePropsData.penisSensors, penePropsData.currentPropsPenesCopy, sensoresDeMaleCharacter.paraPeneConfig, sensoresDeMaleCharacter.m_modsDeLayers, penePropsData.step);
				PresupuestoNonPenePropsHelper.Update(owner, propsData.sensors, propsData.currentPropsCopy, sensoresDeMaleCharacter.paraPeneConfig, sensoresDeMaleCharacter.m_modsDeLayers);
			}

			protected override void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				PresupuestoDedoHelper.OnTermina(owner, ref indice, ref nudillos);
				PresupuestoPeneHelper.OnTermina(owner, ref linkedDePenisParts);
				PresupuestoPenePropsHelper.OnTermina(owner, ref penePropsData.penisSensors, ref penePropsData.currentPropsPenesCopy);
				PresupuestoNonPenePropsHelper.OnTermina(owner, ref propsData.sensors, ref propsData.currentPropsCopy);
			}
		}

		[SerializeField]
		private ModificableDeBool m_puedeProducirSensoresParaManoAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private ModificableDeBool m_puedeProducirSensoresParaFingerAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		private Penis m_Penis;

		private Finger m_finger;

		private HandControllerV2 handController;

		private MaleChar m_character;

		private PuppetExtraColliders m_PuppetExtraColliders;

		[ReadOnlyUI]
		[SerializeField]
		private Estado m_currentEstado;

		[ReadOnlyUI]
		[SerializeField]
		private Estado m_lastEstado;

		[ReadOnlyUI]
		[SerializeField]
		private int m_currentPenePropsCount;

		[ReadOnlyUI]
		[SerializeField]
		private int m_currentNonPenePropsCount;

		[ReadOnlyUI]
		[SerializeField]
		private int m_lastPenePropsCount;

		[ReadOnlyUI]
		[SerializeField]
		private int m_lastNonPenePropsCount;

		private Dictionary<int, Presupuesto> m_presupuestoDeEstado = new Dictionary<int, Presupuesto>();

		private SensoresUtils.CambiarEstadoDeSensoresHandler m_stateChanger;

		[Header("SensorConfigs")]
		public SensoresUtils.Config paraPeneConfig = new SensoresUtils.Config
		{
			minPower = 3.8f,
			maxPower = 3.4f,
			widthToMinPower = 0.07f,
			widthToMaxPower = 0.02f,
			motionFactor = 0f,
			onPenetrationPower = 2.4f
		};

		public SensoresUtils.Config paraDedoConfig = new SensoresUtils.Config
		{
			minPower = 12f,
			maxPower = 12f,
			widthToMinPower = 1f,
			widthToMaxPower = 1f,
			envelopRadiusMod = 10f,
			inflateFromRadius = 0.05f,
			motionFactor = 0f,
			onPenetrationPower = 12f
		};

		public SensoresUtils.Config paraFingerConfig = new SensoresUtils.Config
		{
			minPower = 20f,
			maxPower = 10f,
			widthToMinPower = 0.03f,
			widthToMaxPower = 0.01f,
			envelopRadiusMod = 3f,
			inflateFromRadius = 0.125f,
			motionFactor = 0f,
			onPenetrationPower = 20f
		};

		[Header("Layer Modifications")]
		public SensoresUtils.LayerMods subSkinMods = new SensoresUtils.LayerMods
		{
			inflate = 2f
		};

		public SensoresUtils.LayerMods skinMods = new SensoresUtils.LayerMods();

		public SensoresUtils.LayerMods ropaInteriorMods = new SensoresUtils.LayerMods
		{
			inflate = 5f / 6f
		};

		public SensoresUtils.LayerMods ropaMods = new SensoresUtils.LayerMods
		{
			inflate = 0.666666f
		};

		public SensoresUtils.LayerMods ropaExteriorMods = new SensoresUtils.LayerMods
		{
			inflate = 0.5f
		};

		private SensoresUtils.LayerMods[] m_modsDeLayers;

		private List<IToyPropCharacter> m_ToyPropsTEMP = new List<IToyPropCharacter>();

		private HashSet<IToyPropCharacter> m_ToyPropsSetTEMP = new HashSet<IToyPropCharacter>();

		private List<IPeneConPartes> m_PropsPenesTEMP = new List<IPeneConPartes>();

		private List<IPropCharacter> m_PropsTEMP = new List<IPropCharacter>();

		private List<IGrabablePropConSensores> m_PropsGrabablesTEMP = new List<IGrabablePropConSensores>();

		public ModificableDeBool puedeProducirSensoresParaManoAND => m_puedeProducirSensoresParaManoAND;

		public ModificableDeBool puedeProducirSensoresParaFingerAND => m_puedeProducirSensoresParaFingerAND;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.meshGeneralModsUpdate1;

		protected override int maxSensorCount => 59;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
			m_modsDeLayers = new SensoresUtils.LayerMods[5] { skinMods, ropaMods, ropaInteriorMods, ropaExteriorMods, subSkinMods };
			m_stateChanger = base.CambiarEstadoDeSensores;
			m_presupuestoDeEstado.Add(0, new PresupuestoNone());
			m_presupuestoDeEstado.Add(2, new PresupuestoMano());
			m_presupuestoDeEstado.Add(1, new PresupuestoPene());
			m_presupuestoDeEstado.Add(5, new PresupuestoPeneMano());
			m_presupuestoDeEstado.Add(3, new PresupuestoDedo());
			m_presupuestoDeEstado.Add(6, new PresupuestoPeneDedo());
			m_presupuestoDeEstado.Add(4, new PresupuestoProp());
			m_presupuestoDeEstado.Add(7, new PresupuestoPropPene());
			m_presupuestoDeEstado.Add(8, new PresupuestoPropMano());
			m_presupuestoDeEstado.Add(9, new PresupuestoPropDedo());
			m_presupuestoDeEstado.Add(11, new PresupuestoPropPeneDedo());
			m_presupuestoDeEstado.Add(10, new PresupuestoPropPeneMano());
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_currentEstado = Estado.None;
			UpdateCurrentPresupuesto();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (m_Penis == null || m_finger == null)
			{
				m_Penis = this.GetComponentEnRoot<Penis>(includeInactive: true);
				m_finger = this.GetComponentEnRoot<Finger>(includeInactive: true);
				yield return null;
			}
			handController = this.GetComponentEnRoot<HandControllerV2>();
			if (handController == null)
			{
				throw new ArgumentNullException("handController", "handController null reference.");
			}
			m_character = this.GetComponentEnRoot<MaleChar>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_PuppetExtraColliders = this.GetComponentEnRoot<PuppetExtraColliders>();
			if (m_PuppetExtraColliders == null)
			{
				throw new ArgumentNullException("m_PuppetExtraColliders", "m_PuppetExtraColliders null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			if (CurrentMainCharacter<CurrentTargetChar, TargetChar>.current?.character == null)
			{
				return;
			}
			try
			{
				bool flag = false;
				bool flag2 = false;
				int num = 0;
				int num2 = 0;
				Singleton<CharacteresActivos>.instance.GetSlavesDe(m_character, m_ToyPropsTEMP, m_ToyPropsSetTEMP);
				for (int i = 0; i < m_ToyPropsTEMP.Count; i++)
				{
					IPeneConPartes peneConPartes = m_ToyPropsTEMP[i]?.sexualProp as IPeneConPartes;
					IPropPeneConPartes propPeneConPartes = peneConPartes as IPropPeneConPartes;
					if (peneConPartes != null && (propPeneConPartes == null || propPeneConPartes.propEstaActivo))
					{
						flag = true;
						num++;
						m_PropsPenesTEMP.Add(peneConPartes);
					}
				}
				Singleton<CharacteresActivos>.instance.GetSlavesDeIgnoring(m_character, m_PropsTEMP, m_ToyPropsSetTEMP);
				for (int j = 0; j < m_PropsTEMP.Count; j++)
				{
					if (m_PropsTEMP[j]?.prop is IGrabablePropConSensores { propEstaActivo: not false } grabablePropConSensores)
					{
						flag2 = true;
						num2++;
						m_PropsGrabablesTEMP.Add(grabablePropConSensores);
					}
				}
				bool tienePene = !m_Penis.hidden && m_Penis.currentRealErectionValue >= 1f && m_Penis.isVisible;
				bool tieneMano = handController.enabled && handController.tipoDePose == HandTipoDePose.massage && m_puedeProducirSensoresParaManoAND.And(valor: true);
				bool tieneDedo = handController.enabled && handController.tipoDePose == HandTipoDePose.finger && m_puedeProducirSensoresParaFingerAND.And(valor: true);
				m_currentEstado = GetEstado(flag || flag2, tienePene, tieneMano, tieneDedo);
				m_currentPenePropsCount = num;
				m_currentNonPenePropsCount = num2;
				UpdateCurrentPresupuesto();
			}
			finally
			{
				m_PropsPenesTEMP.Clear();
				m_ToyPropsTEMP.Clear();
				m_ToyPropsSetTEMP.Clear();
				m_PropsTEMP.Clear();
				m_PropsGrabablesTEMP.Clear();
				m_lastEstado = m_currentEstado;
				m_lastPenePropsCount = m_currentPenePropsCount;
				m_lastNonPenePropsCount = m_currentNonPenePropsCount;
			}
		}

		private void UpdateCurrentPresupuesto()
		{
			Presupuesto presupuesto = GetPresupuesto(m_currentEstado);
			if (m_currentEstado != m_lastEstado || m_currentPenePropsCount != m_lastPenePropsCount || m_currentNonPenePropsCount != m_lastNonPenePropsCount)
			{
				GetPresupuesto(m_lastEstado).OnTermina(this, m_sensoresDisponibles);
				presupuesto.OnComienza(this, m_sensoresDisponibles);
			}
			presupuesto.Update(this, m_sensoresDisponibles);
		}

		private Estado GetEstado(bool tieneProp, bool tienePene, bool tieneMano, bool tieneDedo)
		{
			if (!tieneProp && !tienePene && !tieneMano && !tieneDedo)
			{
				return Estado.None;
			}
			if (tieneProp && tienePene && tieneMano && tieneDedo)
			{
				Debug.LogError("TODO, aun no es compatible con prop,pene,mano,dedo");
				return Estado.None;
			}
			if (tieneProp && tienePene && tieneDedo)
			{
				return Estado.propPeneDedo;
			}
			if (tieneProp && tienePene && tieneMano)
			{
				return Estado.propPeneMano;
			}
			if (tieneProp && tienePene)
			{
				return Estado.propPene;
			}
			if (tieneProp && tieneDedo)
			{
				return Estado.propDedo;
			}
			if (tieneProp && tieneMano)
			{
				return Estado.propMano;
			}
			if (tieneProp)
			{
				return Estado.prop;
			}
			if (tienePene && tieneMano)
			{
				return Estado.peneMano;
			}
			if (tienePene && tieneDedo)
			{
				return Estado.peneDedo;
			}
			if (tienePene)
			{
				return Estado.pene;
			}
			if (tieneMano)
			{
				return Estado.mano;
			}
			if (tieneDedo)
			{
				return Estado.dedo;
			}
			return Estado.None;
		}

		private Presupuesto GetPresupuesto(Estado estado)
		{
			m_presupuestoDeEstado.TryGetValue((int)estado, out var value);
			return value;
		}
	}
}
