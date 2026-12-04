using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Memorias;
using InterfaceFields;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Memoria
{
	public class MaleCharRopaMemory : SingleControllerDeMemoriaDeCharacter
	{
		public const string MemID = "Ropa";

		[ConstraintType(typeof(IConjuntoDeRopa), true)]
		[SerializeField]
		private UnityEngine.Object m_defaultConjunto;

		private IRopaManager m_ropaManager;

		protected override string nodeID => "Ropa";

		private IConjuntoDeRopa defaultConjunto
		{
			get
			{
				return m_defaultConjunto as IConjuntoDeRopa;
			}
			set
			{
				m_defaultConjunto = value as UnityEngine.Object;
			}
		}

		public static void Registrar(string personajeID, IConjuntoDeRopa conjunto)
		{
			for (int i = 0; i < conjunto.piezas.Count; i++)
			{
				Pieza pieza = conjunto.piezas[i];
				for (int j = 0; j < pieza.materiales.Count; j++)
				{
					SlotDeMaterialDeRopa slotDeMaterialDeRopa = pieza.materiales[j];
					string preRuta = "Ropa/" + pieza.ropaIDString + "/";
					Color color = slotDeMaterialDeRopa.color;
					MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, slotDeMaterialDeRopa.materialIDString, "r", color.r, null, preRuta);
					MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, slotDeMaterialDeRopa.materialIDString, "g", color.g, null, preRuta);
					MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, slotDeMaterialDeRopa.materialIDString, "b", color.b, null, preRuta);
					MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, slotDeMaterialDeRopa.materialIDString, "a", color.a, null, preRuta);
					MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, slotDeMaterialDeRopa.materialIDString, "materialSlot", slotDeMaterialDeRopa.materialSlot, null, preRuta);
					MemoriaDeCharacterBase.RegistrarToNonVolatil(personajeID, slotDeMaterialDeRopa.materialIDString, "añadirUnaCopia".Replace("ñ", "n"), slotDeMaterialDeRopa.añadirUnaCopia, null, preRuta);
				}
			}
		}

		public static void Borrar(string personajeID)
		{
			MemoriaDeCharacterBase.BorrarChildFromNonVolatil(personajeID, "Ropa");
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ropaManager = this.GetComponentEnRoot<IRopaManager>();
			if (m_ropaManager == null)
			{
				throw new ArgumentNullException("m_ropaManager", "m_ropaManager null reference.");
			}
		}

		public override void LoadFromMemory()
		{
			MapaConjuntoDeRopa mapaConjuntoDeRopa = ScriptableObject.CreateInstance<MapaConjuntoDeRopa>();
			try
			{
				IReadOnlyList<IMemoryNode<string, string>> children = m_memoria.children;
				for (int i = 0; i < children.Count; i++)
				{
					IMemoryNode<string, string> memoryNode = children[i];
					Pieza pieza = new Pieza();
					mapaConjuntoDeRopa.piezas.Add(pieza);
					pieza.ropaIDString = memoryNode.nodeID;
					IReadOnlyList<IMemoryNode<string, string>> children2 = memoryNode.children;
					for (int j = 0; j < children2.Count; j++)
					{
						IMemoryNode<string, string> memoryNode2 = children2[j];
						ISerializedDataContainer node = (ISerializedDataContainer)memoryNode2;
						SlotDeMaterialDeRopa slotDeMaterialDeRopa = new SlotDeMaterialDeRopa();
						pieza.materiales.Add(slotDeMaterialDeRopa);
						slotDeMaterialDeRopa.SetMaterialID(memoryNode2.nodeID);
						slotDeMaterialDeRopa.color = new Color
						{
							r = node.FindDataFloat("r", 1f),
							g = node.FindDataFloat("g", 1f),
							b = node.FindDataFloat("b", 1f),
							a = node.FindDataFloat("a", 0f)
						};
						slotDeMaterialDeRopa.añadirUnaCopia = node.FindDataBool("añadirUnaCopia".Replace("ñ", "n"), defaultValue: true);
						slotDeMaterialDeRopa.materialSlot = node.FindDataInt("materialSlot", 0);
					}
				}
				IConjuntoDeRopa conjuntoAsset = ((mapaConjuntoDeRopa.piezas.Count != 0) ? mapaConjuntoDeRopa : defaultConjunto);
				StartCoroutine(m_ropaManager.LoadConjuntoAsset(conjuntoAsset, removerExistentes: true));
			}
			finally
			{
				UnityEngine.Object.Destroy(mapaConjuntoDeRopa);
			}
		}

		public override void SaveToMemory()
		{
		}
	}
}
