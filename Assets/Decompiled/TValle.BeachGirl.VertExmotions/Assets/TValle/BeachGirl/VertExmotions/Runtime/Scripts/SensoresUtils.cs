using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets._ReusableScripts.CuchiCuchi;
using Kalagaan;
using UnityEngine;

namespace Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts
{
	public static class SensoresUtils
	{
		public delegate void CambiarEstadoDeSensoresHandler(SensorConLayers sensor, bool linked, bool added);

		[Serializable]
		public class SensorDeCapsuleData
		{
			public SensorConLayers sensor;

			public float sensorRadius;

			public float worldHeight;

			public float width;

			public Vector3 worldpoint0;

			public Vector3 worldpoint1;
		}

		[Serializable]
		public class LayerMods
		{
			public float envelopRadius = 1f;

			public float inflate = 1f;

			public float power = 1f;

			public float motionFactor = 1f;

			public float damping = 1f;

			public float bouncing = 1f;
		}

		[Serializable]
		public class ConfigSimple
		{
			public int layerID = 2;

			public float envelopRadiusMod = 1f;

			[Range(0f, 1f)]
			public float inflateFromRadius = 0.5f;

			public float power;

			public float motionFactor = 0.15f;

			[Range(0f, 1f)]
			public float outerMaxDistanceFromRadius = 1f;

			[Range(0f, 1f)]
			public float innerMaxDistanceFromRadius = 1f;

			public float damping = 30f;

			public float bouncing = 20f;
		}

		[Serializable]
		public class Config
		{
			public int layerID = 2;

			public float envelopRadiusMod = 1f;

			[Range(0f, 1f)]
			public float inflateFromRadius = 0.5f;

			[Obsolete("", true)]
			public float power;

			public float motionFactor = 0.15f;

			[Range(0f, 1f)]
			public float outerMaxDistanceFromRadius = 1f;

			[Range(0f, 1f)]
			public float innerMaxDistanceFromRadius = 1f;

			public float damping = 30f;

			public float bouncing = 20f;

			[Space]
			public float minPower = 2.4f;

			public float maxPower = 4.2f;

			public float widthToMinPower = 0.16f;

			public float widthToMaxPower = 0.01f;

			[Space]
			public float onPenetrationPower = 1f;

			public float onPenetrationPowerInPower = 1f;
		}

		public static bool ClaudeContactFxEnabled;

		public static float ClaudeContactSquash = 0.15f;

		public static float ClaudeContactStretch = 0.12f;

		public static float ClaudeContactStretchMinSpeed = 0.05f;

		public static float ClaudeContactStretchMax = 1f;

		public static float ClaudeContactTorqueAmplitude = 0.02f;

		public static float ClaudeContactTorqueMax = 0.5f;

		public static float ClaudeContactTorqueDamping = 30f;

		public static float ClaudeContactTorqueBouncing = 20f;

		public static float ClaudeFingerInflateMul = 1.3f;

		private static void ApplyFingerInflateMul(bool updateProperties, IReadOnlyList<SensorDeCapsuleData> dedoRefs)
		{
			if (!updateProperties || ClaudeFingerInflateMul == 1f)
			{
				return;
			}
			for (int i = 0; i < dedoRefs.Count; i++)
			{
				IReadOnlyList<VertExmotionSensorBase> vertExmotionSensores = dedoRefs[i].sensor.vertExmotionSensores;
				for (int j = 0; j < vertExmotionSensores.Count; j++)
				{
					vertExmotionSensores[j].m_params.inflate *= ClaudeFingerInflateMul;
				}
			}
		}

		private static void ApplyContactFx(VertExmotionSensorBase.Parameter p)
		{
			if (!ClaudeContactFxEnabled)
			{
				p.fx.squash = 0f;
				p.fx.stretch = 0f;
				p.torque.amplitude = 0f;
				p.torque.max = 0f;
			}
			else
			{
				p.fx.squash = ClaudeContactSquash;
				p.fx.stretch = ClaudeContactStretch;
				p.fx.stretchMinSpeed = ClaudeContactStretchMinSpeed;
				p.fx.stretchMax = ClaudeContactStretchMax;
				p.torque.amplitude = ClaudeContactTorqueAmplitude;
				p.torque.max = ClaudeContactTorqueMax;
				p.torque.damping = ClaudeContactTorqueDamping;
				p.torque.bouncing = ClaudeContactTorqueBouncing;
			}
		}

		public static List<SensorConLayers> PeneALinkedSensorsFull(IPeneConPartes pene, Queue<SensorConLayers> disponibles)
		{
			if (pene.countDePartes + 1 >= disponibles.Count)
			{
				List<SensorConLayers> result = new List<SensorConLayers>(disponibles);
				disponibles.Clear();
				return result;
			}
			List<SensorConLayers> list = new List<SensorConLayers>(pene.countDePartes + 1);
			for (int i = 0; i < pene.countDePartes + 1; i++)
			{
				list.Add(disponibles.Dequeue());
			}
			return list;
		}

		public static void InternalsLinkedSensorsFullUpdate(ConfigSimple config, bool updateProperties, IHole hole, IPeneConPartes pene, IReadOnlyList<SensorConLayers> usando, IReadOnlyList<LayerMods> layerMods, float baseToTipW)
		{
			float num = 0.005f * hole.worldScaleReal;
			for (int i = 0; i < usando.Count; i++)
			{
				int index = pene.countDePartes - i - 1;
				if (!pene.partesEnOrden.ContieneIndexReadOnly(index))
				{
					DisableSensor(usando[i], layerMods);
					continue;
				}
				PenisPart penisPart = pene.partesEnOrden[index];
				Vector3 lastColliderTipWorldPosition = penisPart.mainCollider.GetLastColliderTipWorldPosition();
				float num2 = Mathf.Lerp(penisPart.worldBasePenetrationDistance, penisPart.worldTipPenetrationDistance, baseToTipW) - num;
				num2 = ((num2 < 0f) ? 0f : num2);
				float num3 = Mathf.Min(num2, penisPart.maxWorldRadius);
				UpdateSensor(updateProperties, usando[i], lastColliderTipWorldPosition, (penisPart.penetrationState == PenisPart.PenetrationState.adentroDesactivado || num2 <= 0f) ? 0f : num3, penisPart.worldForward, config, layerMods, num2);
			}
		}

		public static void PenePropLinkedSensorsUpdate(Config config, bool updateProperties, IPeneConPartes pene, ICharacter targetChar, IReadOnlyList<SensorConLayers> usando, IReadOnlyList<LayerMods> layerMods, int step = 1)
		{
			if (pene is IPropPeneConPartes propPeneConPartes)
			{
				PeneLinkedSensorsFullUpdateV2(config, updateProperties, propPeneConPartes, targetChar, usando, layerMods, 1, step);
				PenisPart penisPart = pene.partesEnOrden[0];
				UpdateSensor(updateProperties, usando[usando.Count - 1], propPeneConPartes.baseDeProp.position, (penisPart.penetrationState == PenisPart.PenetrationState.adentroDesactivado) ? 0f : (propPeneConPartes.worldRadiusDeBaseDeProp * 2f), propPeneConPartes.worldRadiusDeBaseDeProp * 2f / targetChar.escala, penisPart.deepMod, propPeneConPartes.baseDeProp.forward, config, layerMods);
			}
			else
			{
				PeneLinkedSensorsFullUpdateV2(config, updateProperties, pene, targetChar, usando, layerMods, 0, step);
			}
		}

		public static void PropLinkedSensorsUpdate(Config config, bool updateProperties, IGrabablePropConSensores prop, ICharacter targetChar, IReadOnlyList<SensorConLayers> usando, IReadOnlyList<LayerMods> layerMods)
		{
			prop.UpdateSensorsData();
			for (int i = 0; i < prop.sensorsData.Count; i++)
			{
				(Transform, float) tuple = prop.sensorsData[i];
				UpdateSensor(updateProperties, usando[i], tuple.Item1.position, tuple.Item2 * 2f, tuple.Item2 * 2f / targetChar.escala, 0f, tuple.Item1.forward, config, layerMods);
			}
		}

		public static void PeneLinkedSensorsFullUpdateV2(Config config, bool updateProperties, IPeneConPartes pene, ICharacter targetChar, IReadOnlyList<SensorConLayers> usando, IReadOnlyList<LayerMods> layerMods, int usandoCountDisminucion = 0, int step = 1)
		{
			step = Mathf.Max(1, step);
			Transform tipPhysics = pene.tipPhysics;
			float escala = targetChar.escala;
			PenisPart puntaParte = pene.puntaParte;
			float minWorldRadius = puntaParte.minWorldRadius;
			_ = puntaParte.avgWorldHeight;
			float objectWidth = puntaParte.maxWorldRadius * 2f / escala;
			Vector3 worldForward = puntaParte.worldForward;
			Vector3 worldPosition = tipPhysics.position - worldForward * minWorldRadius;
			UpdateSensor(updateProperties, usando[0], worldPosition, (puntaParte.penetrationState == PenisPart.PenetrationState.adentroDesactivado) ? 0f : (minWorldRadius * 2f), objectWidth, puntaParte.deepMod, worldForward, config, layerMods);
			int num = usando.Count - usandoCountDisminucion;
			for (int i = 1; i < num; i++)
			{
				int num2 = pene.countDePartes - i * step;
				if (num2 >= 0)
				{
					PenisPart penisPart = pene.partesEnOrden[num2];
					int num3 = num2 - step;
					PenisPart penisPart2 = ((num3 >= 0) ? pene.partesEnOrden[num3] : null);
					float penetrationW = ((penisPart2 != null) ? penisPart2.deepMod : penisPart.deepMod);
					Transform transform = penisPart.physicBone.transform;
					UpdateSensor(updateProperties, usando[i], transform.position, (penisPart.penetrationState == PenisPart.PenetrationState.adentroDesactivado) ? 0f : (penisPart.avgWorldRadius * 2f), penisPart.maxWorldRadius * 2f / escala, penetrationW, penisPart.worldForward, config, layerMods);
					continue;
				}
				break;
			}
		}

		public static void PeneLinkedSensorsFullUpdateOld(Config config, bool updateProperties, IPeneConPartes pene, ICharacter targetChar, IReadOnlyList<SensorConLayers> usando, IReadOnlyList<LayerMods> layerMods, int usandoCountDisminucion = 0)
		{
			Transform tipPhysics = pene.tipPhysics;
			float escala = targetChar.escala;
			PenisPart puntaParte = pene.puntaParte;
			float minWorldRadius = puntaParte.minWorldRadius;
			_ = puntaParte.avgWorldHeight;
			float objectWidth = puntaParte.maxWorldRadius * 2f / escala;
			Vector3 worldForward = puntaParte.worldForward;
			Vector3 worldPosition = tipPhysics.position - worldForward * minWorldRadius;
			UpdateSensor(updateProperties, usando[0], worldPosition, (puntaParte.penetrationState == PenisPart.PenetrationState.adentroDesactivado) ? 0f : (minWorldRadius * 2f), objectWidth, puntaParte.deepMod, worldForward, config, layerMods);
			for (int i = 1; i < usando.Count - usandoCountDisminucion; i++)
			{
				PenisPart penisPart = pene.partesEnOrden[pene.countDePartes - i];
				PenisPart penisPart2 = (usando.ContieneIndexReadOnly(pene.countDePartes - (i + 1)) ? pene.partesEnOrden[pene.countDePartes - (i + 1)] : null);
				float penetrationW = ((penisPart2 != null) ? penisPart2.deepMod : penisPart.deepMod);
				Transform transform = penisPart.physicBone.transform;
				UpdateSensor(updateProperties, usando[i], transform.position, (penisPart.penetrationState == PenisPart.PenetrationState.adentroDesactivado) ? 0f : (penisPart.avgWorldRadius * 2f), penisPart.maxWorldRadius * 2f / escala, penetrationW, penisPart.worldForward, config, layerMods);
			}
		}

		[Obsolete("El Pene Siempre Debeterner Todos Sus Sensores", true)]
		public static void PeneLinkedSensorsHalfUpdate(Config config, bool updateProperties, IPeneConPartes pene, ICharacter targetChar, IReadOnlyList<SensorConLayers> usando, IReadOnlyList<LayerMods> layerMods)
		{
			Transform tipPhysics = pene.tipPhysics;
			float num = pene.worldScale / targetChar.escala;
			float worldMaxWidth = pene.worldMaxWidth;
			float num2 = worldMaxWidth * 0.5f;
			PenisPart puntaParte = pene.puntaParte;
			Vector3 worldForward = puntaParte.worldForward;
			Vector3 worldPosition = tipPhysics.position - worldForward * num2;
			UpdateSensor(updateProperties, usando[0], worldPosition, (puntaParte.penetrationState == PenisPart.PenetrationState.adentroDesactivado) ? 0f : worldMaxWidth, puntaParte.mainCollider.radius * num * 2f, puntaParte.deepMod, worldForward, config, layerMods);
			for (int i = 1; i < usando.Count; i++)
			{
				int index = pene.countDePartes - i * 2;
				if (!pene.partesEnOrden.ContieneIndexReadOnly(index))
				{
					Debug.LogError("Hay muchos sensores asignados a prop: " + pene.name, pene as UnityEngine.Object);
					continue;
				}
				PenisPart penisPart = pene.partesEnOrden[index];
				PenisPart penisPart2 = (usando.ContieneIndexReadOnly(pene.countDePartes - (i + 1) * 2) ? pene.partesEnOrden[pene.countDePartes - (i + 1) * 2] : null);
				float penetrationW = ((penisPart2 != null) ? penisPart2.deepMod : penisPart.deepMod);
				Transform transform = penisPart.physicBone.transform;
				UpdateSensor(updateProperties, usando[i], transform.position, (penisPart.penetrationState == PenisPart.PenetrationState.adentroDesactivado) ? 0f : worldMaxWidth, penisPart.mainCollider.radius * num * 2f, penetrationW, penisPart.worldForward, config, layerMods);
			}
		}

		public static void DedoDeMassageTransfomrsALinkedSensoresFull(IList<SensorDeCapsuleData> dedoRefs, Queue<SensorConLayers> disponibles)
		{
			if (dedoRefs.Count > disponibles.Count)
			{
				throw new NotSupportedException();
			}
			for (int i = 0; i < dedoRefs.Count; i++)
			{
				SensorConLayers sensor = disponibles.Dequeue();
				SensorDeCapsuleData sensorDeCapsuleData = new SensorDeCapsuleData();
				sensorDeCapsuleData.sensor = sensor;
				dedoRefs[i] = sensorDeCapsuleData;
			}
		}

		public static void NudillosLinkedSensoresFullUpdate(Config config, bool updateProperties, IReadOnlyList<SensorDeCapsuleData> dedoRefs, IReadOnlyList<LayerMods> layerMods, float sensorRadiusMod)
		{
			for (int i = 0; i < dedoRefs.Count; i++)
			{
				bool num = i.IsLastIndex(dedoRefs.Count);
				SensorDeCapsuleData sensorDeCapsuleData = dedoRefs[i];
				Vector3 worldpoint = sensorDeCapsuleData.worldpoint1;
				UpdateSensor(worldForward: num ? (worldpoint - dedoRefs[i - 1].worldpoint1) : (dedoRefs[i + 1].worldpoint1 - worldpoint), updateProperties: updateProperties, sensor: sensorDeCapsuleData.sensor, worldPosition: worldpoint, sensorRadius: sensorDeCapsuleData.sensorRadius * sensorRadiusMod, objectWidth: sensorDeCapsuleData.width, penetrationW: 0f, config: config, layerMods: layerMods);
			}
		}

		public static void DedoDeMassageLinkedSensoresFullUpdate(Config config, bool updateProperties, float handRadius, int cantidadDeDedos, IReadOnlyList<SensorDeCapsuleData> dedoRefs, IReadOnlyList<LayerMods> layerMods, float sensorRadiusMod)
		{
			SensorDeCapsuleData sensorDeCapsuleData = dedoRefs[0];
			Vector3 worldpoint = sensorDeCapsuleData.worldpoint0;
			Vector3 normalized = (worldpoint - sensorDeCapsuleData.worldpoint1).normalized;
			worldpoint -= normalized * sensorDeCapsuleData.worldHeight * 0.1f;
			UpdateSensor(updateProperties, sensorDeCapsuleData.sensor, worldpoint, sensorDeCapsuleData.sensorRadius * sensorRadiusMod, sensorDeCapsuleData.width, 0f, normalized, config, layerMods);
			for (int i = 1; i < dedoRefs.Count; i++)
			{
				SensorDeCapsuleData sensorDeCapsuleData2 = dedoRefs[i];
				Vector3 worldpoint2 = sensorDeCapsuleData2.worldpoint1;
				Vector3 worldForward = sensorDeCapsuleData2.worldpoint0 - worldpoint2;
				bool flag = i.IsLastIndex(dedoRefs.Count);
				UpdateSensor(updateProperties, sensorDeCapsuleData2.sensor, worldpoint2, (flag ? handRadius : sensorDeCapsuleData2.sensorRadius) * sensorRadiusMod, sensorDeCapsuleData2.width, 0f, worldForward, config, layerMods);
				if (flag)
				{
					for (int j = 0; j < sensorDeCapsuleData2.sensor.vertExmotionSensores.Count; j++)
					{
						VertExmotionSensorBase vertExmotionSensorBase = sensorDeCapsuleData2.sensor.vertExmotionSensores[j];
						vertExmotionSensorBase.m_params.translation.motionFactor /= cantidadDeDedos;
						vertExmotionSensorBase.m_params.inflate /= cantidadDeDedos;
					}
				}
			}
			ApplyFingerInflateMul(updateProperties, dedoRefs);
		}

		public static void DedoDeMassageLinkedSensoresHalfUpdate(Config config, bool updateProperties, IReadOnlyList<SensorDeCapsuleData> dedoRefs, IReadOnlyList<LayerMods> layerMods, float sensorRadiusMod)
		{
			SensorDeCapsuleData sensorDeCapsuleData = dedoRefs[0];
			Vector3 worldpoint = sensorDeCapsuleData.worldpoint0;
			Vector3 vector = worldpoint - sensorDeCapsuleData.worldpoint1;
			worldpoint -= vector * sensorDeCapsuleData.worldHeight * 0.1f;
			UpdateSensor(updateProperties, sensorDeCapsuleData.sensor, worldpoint, sensorDeCapsuleData.sensorRadius * sensorRadiusMod, sensorDeCapsuleData.width, 0f, vector, config, layerMods);
			for (int i = 1; i < dedoRefs.Count; i++)
			{
				SensorDeCapsuleData sensorDeCapsuleData2 = dedoRefs[i];
				Vector3 worldpoint2 = sensorDeCapsuleData2.worldpoint1;
				Vector3 worldForward = sensorDeCapsuleData2.worldpoint0 - worldpoint2;
				UpdateSensor(updateProperties, sensorDeCapsuleData2.sensor, worldpoint2, sensorDeCapsuleData2.sensorRadius * sensorRadiusMod, sensorDeCapsuleData2.width, 0f, worldForward, config, layerMods);
			}
			ApplyFingerInflateMul(updateProperties, dedoRefs);
		}

		public static void UpdateSensor(bool updateProperties, SensorConLayers sensor, Vector3 worldPosition, float sensorRadius, float objectWidth, float penetrationW, Vector3 worldForward, Config config, IReadOnlyList<LayerMods> layerMods, float maxSensorRadius = float.MaxValue)
		{
			Transform transform = sensor.transform;
			transform.forward = worldForward;
			transform.position = worldPosition;
			if (!updateProperties)
			{
				return;
			}
			if (sensor.vertExmotionSensores.Count != layerMods.Count)
			{
				Debug.LogError("Cantidad de layer No coinicde", sensor);
				return;
			}
			for (int i = 0; i < sensor.vertExmotionSensores.Count; i++)
			{
				VertExmotionSensorBase sensor2 = sensor.vertExmotionSensores[i];
				LayerMods mods = layerMods[i];
				UpdateSensor(sensor2, sensorRadius, config, mods, maxSensorRadius);
				UpdateSensorNoMutable(sensor2, sensorRadius, objectWidth, penetrationW, config, mods);
			}
		}

		public static void UpdateSensor(bool updateProperties, SensorConLayers sensor, Vector3 worldPosition, float sensorRadius, Vector3 worldForward, ConfigSimple config, IReadOnlyList<LayerMods> layerMods, float maxSensorRadius = float.MaxValue)
		{
			Transform transform = sensor.transform;
			transform.forward = worldForward;
			transform.position = worldPosition;
			if (!updateProperties)
			{
				return;
			}
			if (sensor.vertExmotionSensores.Count != layerMods.Count)
			{
				Debug.LogError("Cantidad de layer No coinicde", sensor);
				return;
			}
			for (int i = 0; i < sensor.vertExmotionSensores.Count; i++)
			{
				VertExmotionSensorBase sensor2 = sensor.vertExmotionSensores[i];
				LayerMods mods = layerMods[i];
				UpdateSensor(sensor2, sensorRadius, config, mods, maxSensorRadius);
				UpdateSensorNoMutable(sensor2, sensorRadius, config, mods);
			}
		}

		public static void DisableSensor(SensorConLayers sensor, IReadOnlyList<LayerMods> layerMods)
		{
			if (sensor.vertExmotionSensores.Count != layerMods.Count)
			{
				Debug.LogError("Cantidad de layer No coinicde", sensor);
				return;
			}
			for (int i = 0; i < sensor.vertExmotionSensores.Count; i++)
			{
				VertExmotionSensorBase sensor2 = sensor.vertExmotionSensores[i];
				LayerMods mods = layerMods[i];
				UpdateSensor(sensor2, 0f, 0f, 0f, mods, 0f);
			}
		}

		public static void UpdateSensor(VertExmotionSensorBase sensor, float sensorRadius, Config config, LayerMods mods, float maxSensorRadius = float.MaxValue)
		{
			UpdateSensor(sensor, sensorRadius, config.envelopRadiusMod, config.inflateFromRadius, mods, maxSensorRadius);
		}

		public static void UpdateSensor(VertExmotionSensorBase sensor, float sensorRadius, ConfigSimple config, LayerMods mods, float maxSensorRadius = float.MaxValue)
		{
			UpdateSensor(sensor, sensorRadius, config.envelopRadiusMod, config.inflateFromRadius, mods, maxSensorRadius);
		}

		private static void UpdateSensor(VertExmotionSensorBase sensor, float sensorRadius, float envelopRadiusMod, float inflateFromRadius, LayerMods mods, float maxSensorRadius)
		{
			sensorRadius *= envelopRadiusMod;
			sensorRadius = Mathf.Clamp(sensorRadius, 0f, maxSensorRadius);
			sensor.m_envelopRadius = sensorRadius * mods.envelopRadius;
			sensor.m_params.inflate = inflateFromRadius * sensorRadius * mods.inflate;
		}

		public static void UpdateSensorNoMutable(VertExmotionSensorBase sensor, float sensorRadius, ConfigSimple config, LayerMods mods)
		{
			sensor.m_layerID = config.layerID;
			VertExmotionSensorBase.Parameter parameter = sensor.m_params;
			parameter.power = config.power * mods.power;
			parameter.translation.motionFactor = config.motionFactor * mods.motionFactor;
			parameter.translation.outerMaxDistance = config.outerMaxDistanceFromRadius * sensorRadius;
			parameter.translation.innerMaxDistance = config.innerMaxDistanceFromRadius * sensorRadius;
			parameter.damping = config.damping * mods.damping;
			parameter.bouncing = config.bouncing * mods.bouncing;
			ApplyContactFx(parameter);
		}

		public static void UpdateSensorNoMutable(VertExmotionSensorBase sensor, float sensorRadius, float objectWidth, float penetrationW, Config config, LayerMods mods)
		{
			sensor.m_layerID = config.layerID;
			VertExmotionSensorBase.Parameter parameter = sensor.m_params;
			parameter.power = Mathf.Lerp(config.minPower, config.maxPower, Mathf.InverseLerp(config.widthToMinPower, config.widthToMaxPower, objectWidth)) * mods.power;
			parameter.power = Mathf.Lerp(parameter.power, config.onPenetrationPower, penetrationW.InPow(config.onPenetrationPowerInPower));
			parameter.translation.motionFactor = config.motionFactor * mods.motionFactor;
			parameter.translation.outerMaxDistance = config.outerMaxDistanceFromRadius * sensorRadius;
			parameter.translation.innerMaxDistance = config.innerMaxDistanceFromRadius * sensorRadius;
			parameter.damping = config.damping * mods.damping;
			parameter.bouncing = config.bouncing * mods.bouncing;
			ApplyContactFx(parameter);
		}
	}
}
