using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.Clothing;
using Assets._ReusableScripts.UI;
using Assets._ReusableScripts.UI.Modales.Globales;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa.Clases
{
	[Serializable]
	public class ConjuntoDeRopa : IConjuntoDeRopa, IConjuntoDeRopaMutable
	{
		public const int lastSerializedVersion = 2;

		public string name;

		[CoolArrayItem]
		public List<Pieza> piezas = new List<Pieza>();

		public int serialVersionPiezas;

		public int serialVersionMateriales;

		IReadOnlyList<Pieza> IConjuntoDeRopa.piezas => piezas;

		string IConjuntoDeRopa.name => name;

		string IConjuntoDeRopaMutable.name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
			}
		}

		List<Pieza> IConjuntoDeRopaMutable.piezas
		{
			get
			{
				return piezas;
			}
			set
			{
				piezas = value;
			}
		}

		public static ConjuntoDeRopa FromOutif(ITValleOutfit outfit)
		{
			ConjuntoDeRopa conjuntoDeRopa = new ConjuntoDeRopa();
			conjuntoDeRopa.serialVersionPiezas = 2;
			conjuntoDeRopa.serialVersionMateriales = 2;
			foreach (ITVallePiecesOfClothing piece in outfit.pieces)
			{
				Pieza pieza = new Pieza();
				pieza.ropaIDString = piece.ID;
				conjuntoDeRopa.piezas.Add(pieza);
				foreach (ITValleClothingMaterial item in piece.slotMaterial)
				{
					SlotDeMaterialDeRopa slotDeMaterialDeRopa = new SlotDeMaterialDeRopa();
					slotDeMaterialDeRopa.SetMaterialID(item.ID);
					slotDeMaterialDeRopa.materialSlot = item.slotIndex;
					slotDeMaterialDeRopa.añadirUnaCopia = true;
					slotDeMaterialDeRopa.color = item.color;
					pieza.materiales.Add(slotDeMaterialDeRopa);
				}
			}
			return conjuntoDeRopa;
		}

		public static bool VerificarYCorregirIntegridadPiezas(ConjuntoDeRopa conjunto, ref List<Pieza> missingPiezas, List<MapaDeRopa.RopaData> dataColectadaSoloValidos = null)
		{
			RopaParaAvatarUnificado instance = AsyncSingleton<RopaParaAvatarUnificado>.instance;
			if (missingPiezas == null)
			{
				missingPiezas = new List<Pieza>();
			}
			if (missingPiezas.Count > 0)
			{
				missingPiezas.Clear();
			}
			int num = conjunto.serialVersionPiezas;
			int index = dataColectadaSoloValidos?.Count ?? 0;
			for (int num2 = conjunto.piezas.Count - 1; num2 >= 0; num2--)
			{
				Pieza pieza = conjunto.piezas[num2];
				MapaDeRopa.RopaData ropaData = null;
				switch (num)
				{
				case 0:
				case 1:
				{
					string text = instance.ConvertirID(pieza.ropaID_OLD);
					if (!string.IsNullOrWhiteSpace(text))
					{
						ropaData = instance.ObtenerData(text);
						if (ropaData != null)
						{
							pieza.ropaIDString = text;
						}
					}
					break;
				}
				case 2:
					ropaData = instance.ObtenerData(pieza.ropaIDString);
					break;
				}
				if (ropaData == null)
				{
					conjunto.piezas.RemoveAt(num2);
					missingPiezas.Add(pieza);
				}
				else
				{
					dataColectadaSoloValidos?.Insert(index, ropaData);
				}
			}
			conjunto.serialVersionPiezas = 2;
			return missingPiezas.Count == 0;
		}

		public static bool VerificarYCorregirIntegridadPiezasConMsg(ConjuntoDeRopa conjunto, List<MapaDeRopa.RopaData> dataColectadaSoloValidos = null)
		{
			List<Pieza> missingPiezas = null;
			bool result = VerificarYCorregirIntegridadPiezas(conjunto, ref missingPiezas, dataColectadaSoloValidos);
			for (int i = 0; i < missingPiezas.Count; i++)
			{
				Pieza pieza = missingPiezas[i];
				Singleton<MainCanvas>.instance.MostrartMsg("Missing Asset", "Clothing with ID:".GetLocalizedText() + " " + pieza.ropaIDString + " | " + pieza.ropaID_OLD + "  " + "has not loaded into the game.".GetLocalizedText(), 10f, waitInFront: true);
				Singleton<ModalWindow>.instance.AcumularErrores("Clothing with ID:".GetLocalizedText() + " " + pieza.ropaIDString + " | " + pieza.ropaID_OLD + "  " + "has not loaded into the game.".GetLocalizedText());
			}
			return result;
		}

		public static bool VerificarYCorregirIntegridadMateriales(ConjuntoDeRopa conjunto, ref List<SlotDeMaterialDeRopa> missingMaterials, List<List<MaterialParaRopaData>> dataColectadaTodos = null)
		{
			MaterialesParaRopa instance = AsyncSingleton<MaterialesParaRopa>.instance;
			if (missingMaterials == null)
			{
				missingMaterials = new List<SlotDeMaterialDeRopa>();
			}
			if (missingMaterials.Count > 0)
			{
				missingMaterials.Clear();
			}
			int num = conjunto.serialVersionMateriales;
			for (int i = 0; i < conjunto.piezas.Count; i++)
			{
				Pieza pieza = conjunto.piezas[i];
				List<MaterialParaRopaData> list = null;
				if (dataColectadaTodos != null)
				{
					list = new List<MaterialParaRopaData>();
					dataColectadaTodos.Add(list);
				}
				for (int j = 0; j < pieza.materiales.Count; j++)
				{
					SlotDeMaterialDeRopa slotDeMaterialDeRopa = pieza.materiales[j];
					MaterialParaRopaData materialParaRopaData = null;
					switch (num)
					{
					case 0:
					case 1:
					{
						string text = instance.ConvertirID(slotDeMaterialDeRopa.materialID_OLD);
						if (!string.IsNullOrWhiteSpace(text))
						{
							materialParaRopaData = instance.ObtenerData(text);
							if (materialParaRopaData != null)
							{
								slotDeMaterialDeRopa.SetMaterialID(text);
							}
						}
						break;
					}
					case 2:
						materialParaRopaData = instance.ObtenerData(slotDeMaterialDeRopa.materialIDString);
						break;
					}
					if (materialParaRopaData == null)
					{
						missingMaterials.Add(slotDeMaterialDeRopa);
					}
					list?.Add(materialParaRopaData);
				}
			}
			conjunto.serialVersionMateriales = 2;
			return missingMaterials.Count == 0;
		}

		public static bool VerificarYCorregirIntegridadMaterialesConMsg(ConjuntoDeRopa conjunto, List<List<MaterialParaRopaData>> dataColectadaTodos = null)
		{
			List<SlotDeMaterialDeRopa> missingMaterials = null;
			bool result = VerificarYCorregirIntegridadMateriales(conjunto, ref missingMaterials, dataColectadaTodos);
			for (int i = 0; i < missingMaterials.Count; i++)
			{
				SlotDeMaterialDeRopa slotDeMaterialDeRopa = missingMaterials[i];
				Singleton<MainCanvas>.instance.MostrartMsg("Missing Asset", "Clothing Material with ID: " + slotDeMaterialDeRopa.materialIDString + " | " + slotDeMaterialDeRopa.materialID_OLD + "  has not loaded into the game.", 10f, waitInFront: true);
				Singleton<ModalWindow>.instance.AcumularErrores("Clothing Material with ID: " + slotDeMaterialDeRopa.materialIDString + " | " + slotDeMaterialDeRopa.materialID_OLD + "  has not loaded into the game.");
			}
			return result;
		}
	}
}
