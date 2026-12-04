using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.UI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.Funciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.UI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Local;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Textos;
using PixelCrushers.DialogueSystem;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Scripts.Testing
{
	public class PrintTESTALLDialogesFromDyagSystem : AplicableBehaviour
	{
		public readonly string pathExport = Path.Combine("DEBUG_PRINT", "Diags");

		public const string unicosName = "DialoguesUnicosOriginales.txt";

		public const string keysName = "DialoguesKeyToUnico.txt";

		public const string contextName = "DialoguesContext.txt";

		public const string converName = "DialoguesConver.txt";

		public const string debugName = "DialoguesDebug.txt";

		public List<DialogueDatabase> databases = new List<DialogueDatabase>();

		private FemaleChar target;

		private const string lineJump = "[PlaceHolder:J]";

		private Dictionary<string, string> m_idAndResultParesTEMP = new Dictionary<string, string>();

		private static readonly List<ReaccionHumana> m_EmocionesUsadasPorDialogos = new List<ReaccionHumana>
		{
			ReaccionHumana.placer,
			ReaccionHumana.rabia,
			ReaccionHumana.dolor,
			ReaccionHumana.decepcion,
			ReaccionHumana.concentToHero,
			ReaccionHumana.arousal,
			ReaccionHumana.miedo
		};

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (target == null)
			{
				target = UnityEngine.Object.FindObjectOfType<TargetChar>().character as FemaleChar;
			}
			if (target == null)
			{
				throw new ArgumentNullException("tipTarget", "tipTarget null reference.");
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Buscar TODOS los DBs",
				playTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			AddAllDatabasesInFolder("Assets", recursive: true);
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Fix US Localized(dbs NO deberian tener localizacion)",
				playTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Find [lua()]",
				playTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
		}

		protected override CustomMonobehaviourBotonConfig Boton5()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Print dialogos",
				editorTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar5()
		{
			base.OnAplicar5();
		}

		protected override CustomMonobehaviourBotonConfig Boton6()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "RE generar contextos",
				playTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar6()
		{
			base.OnAplicar6();
		}

		private string GetInitialContexto(Sexo sexo)
		{
			return sexo switch
			{
				Sexo.masculino => "Speaker is Male.\r\nListener is Female.", 
				Sexo.femenino => "Speaker is Female.\r\nListener is Male.", 
				_ => throw new ArgumentOutOfRangeException(sexo.ToString()), 
			};
		}

		private IEnumerator PrintDialogos()
		{
			string directoryName = Path.GetDirectoryName(Path.Combine(pathExport, "DialoguesUnicosOriginales.txt"));
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			foreach (DialogueDatabase database in databases)
			{
				StreamWriter unicosWriter = new StreamWriter(Path.Combine(pathExport, database.name + "_DialoguesUnicosOriginales.txt"));
				StreamWriter keysWriter = new StreamWriter(Path.Combine(pathExport, database.name + "_DialoguesKeyToUnico.txt"));
				StreamWriter debugWriter = new StreamWriter(Path.Combine(pathExport, database.name + "_DialoguesDebug.txt"));
				StreamWriter contextWriter = new StreamWriter(Path.Combine(pathExport, database.name + "_DialoguesContext.txt"));
				StreamWriter converWriter = new StreamWriter(Path.Combine(pathExport, database.name + "_DialoguesConver.txt"));
				Dictionary<string, int> indexDeDialogo = new Dictionary<string, int>();
				foreach (Conversation conversation in database.conversations)
				{
					if (conversation.Title.Contains("Entrada de hero") || conversation.Title.Contains("Rogar Cita mas Rapido") || conversation.Title.Contains("Esconder Esa Cosa") || conversation.Title.Contains("Segunda Entrada De Hero") || conversation.Title.Contains("Doctora:") || conversation.Title.Contains("Bugeada") || conversation.Title.Contains("bugueada2"))
					{
						continue;
					}
					GetContext(conversation.Title);
					foreach (DialogueEntry dialogueEntry in conversation.dialogueEntries)
					{
						if (!dialogueEntry.isGroup && !dialogueEntry.isRoot)
						{
							Field field = dialogueEntry.fields.FirstOrDefault((Field f) => f.title == "Dialogue Text");
							Field field2 = dialogueEntry.fields.FirstOrDefault((Field f) => f.title == "Menu Text");
							Sexo sexo = dialogueEntry.ActorID switch
							{
								1 => Sexo.masculino, 
								2 => Sexo.femenino, 
								_ => throw new ArgumentOutOfRangeException(dialogueEntry.ActorID.ToString()), 
							};
							string initialContexto = GetInitialContexto(sexo);
							if (!string.IsNullOrWhiteSpace(field.value))
							{
								string dialogo = field.value.Trim().Replace("\n", "[PlaceHolder:J]").Replace("\r", "");
								m_idAndResultParesTEMP.Clear();
								GetDialogosPares(sexo, conversation.Title, conversation.id, dialogueEntry.id, dialogo, dialogueOrMenu: true, m_idAndResultParesTEMP, out var _);
								string contexto = initialContexto + "\r\n" + GetContext(conversation.Title);
								WriteLines(contextWriter, contexto, converWriter, conversation.Title, unicosWriter, keysWriter, debugWriter, m_idAndResultParesTEMP, indexDeDialogo);
							}
							if (!string.IsNullOrWhiteSpace(field2.value))
							{
								string dialogo2 = field2.value.Trim().Replace("\n", "[PlaceHolder:J]").Replace("\r", "");
								m_idAndResultParesTEMP.Clear();
								GetDialogosPares(sexo, conversation.Title, conversation.id, dialogueEntry.id, dialogo2, dialogueOrMenu: false, m_idAndResultParesTEMP, out var _);
								WriteLines(contextWriter, initialContexto, converWriter, conversation.Title, unicosWriter, keysWriter, debugWriter, m_idAndResultParesTEMP, indexDeDialogo);
							}
						}
					}
					yield return null;
				}
				unicosWriter.Dispose();
				keysWriter.Dispose();
				debugWriter.Dispose();
				contextWriter.Dispose();
				converWriter.Dispose();
			}
			Debug.Log("Completed");
		}

		private static string GetContext(string title)
		{
			if (title.ContainsAll("Practice/"))
			{
				return "The female main character is a model.\r\nThe male main character is her manager.\r\nThey are in the office.\r\nThey are doing some modeling practice, poses, photos, and outfits.";
			}
			if (title.ContainsAll("Preferencias/"))
			{
				return "The female main character is a model.\r\nThe male main character is her manager.\r\nThey are in the office.\r\nThey are discussing which type of modeling the female should perform.";
			}
			if (title.ContainsAll("Spa/"))
			{
				if (title.ContainsAll("Rage"))
				{
					return "The female main character works as a massage therapist at a spa.\r\nThe male main character is a customer.\r\nThe customer is at the spa for a massage.\r\nThe massage therapist is very angry with the customer.";
				}
				if (title.ContainsAll("Pain"))
				{
					return "The female main character works as a massage therapist at a spa.\r\nThe male main character is a customer.\r\nThe customer is at the spa for a massage.\r\nThe massage therapist is in a lot of pain.\r\nThe customer caused her pain.";
				}
				if (title.ContainsAll("Decep"))
				{
					return "The female main character works as a massage therapist at a spa.\r\nThe male main character is a customer.\r\nThe customer is at the spa for a massage.\r\nThe massage therapist is disappointed with the customer.";
				}
				if (title.ContainsAll("Fear"))
				{
					return "The female main character works as a massage therapist at a spa.\r\nThe male main character is a customer.\r\nThe customer is at the spa for a massage.\r\nThe customer is acting strangely.\r\nThe massage therapist is very scared of the customer.";
				}
				if (title.ContainsAll("KickOut"))
				{
					return "The female main character works as a massage therapist at a spa.\r\nThe male main character is a customer.\r\nThe customer is being asked to leave the spa.";
				}
				return "The female main character works as a massage therapist at a spa.\r\nThe male main character is a customer.\r\nThe customer is at the spa for a massage.";
			}
			if (title.ContainsAll("Servicing/"))
			{
				return "The female main character is a model.\r\nThe male main character is asking the model for a service.\r\nThey are discussing the service.";
			}
			if (title.ContainsAll("SP/"))
			{
				if (title.ContainsAll("Rage"))
				{
					return "The female main character is a standardized patient.\r\nThe male main character is a medical student.\r\nThe medical student is practicing with the standardized patient.\r\nThe standardized patient is very angry with the medical student.";
				}
				if (title.ContainsAll("Pain"))
				{
					return "The female main character is a standardized patient.\r\nThe male main character is a medical student.\r\nThe medical student is practicing with the standardized patient.\r\nThe standardized patient is in a lot of pain.\r\nThe medical student caused her pain.";
				}
				if (title.ContainsAll("Decep"))
				{
					return "The female main character is a standardized patient.\r\nThe male main character is a medical student.\r\nThe medical student is practicing with the standardized patient.\r\nThe standardized patient is disappointed with the medical student.";
				}
				if (title.ContainsAll("Fear"))
				{
					return "The female main character is a standardized patient.\r\nThe male main character is a medical student.\r\nThe medical student is practicing with the standardized patient.\r\nThe medical student is acting strangely.\r\nThe standardized patient is very scared of the medical student.";
				}
				if (title.ContainsAll("Examen") || title.ContainsAll("Diagnostico"))
				{
					return "The female main character is a standardized patient.\r\nThe male main character is a medical student.\r\nThe medical student is examining the patient to make a diagnosis.";
				}
				return "The female main character is a standardized patient.\r\nThe male main character is a medical student.\r\nThe medical student is practicing with the standardized patient.";
			}
			if (title.ContainsAll("PhotoShoot/"))
			{
				if (title.ContainsAll("Rage"))
				{
					return "The female main character is a model.\r\nThe other main character is a man.\r\nThey are in a photo studio.\r\nThey are working together.\r\nThe model is very angry with her male colleague.";
				}
				if (title.ContainsAll("Dolor"))
				{
					return "The female main character is a model.\r\nThe other main character is a man.\r\nThey are in a photo studio.\r\nThey are working together.\r\nThe model is in a lot of pain.\r\nHer male colleague caused her pain.";
				}
				if (title.ContainsAll("Decepcion"))
				{
					return "The female main character is a model.\r\nThe other main character is a man.\r\nThey are in a photo studio.\r\nThey are working together.\r\nThe model is disappointed with her colleague.";
				}
				if (title.ContainsAll("Fear"))
				{
					return "The female main character is a model.\r\nThe other main character is a man.\r\nThey are in a photo studio.\r\nThey are working together.\r\nHer male colleague is acting strangely.\r\nThe model is very scared of her male colleague.";
				}
				return "The female main character is a model.\r\nThe other main character is a man.\r\nThey are in a photo studio.\r\nThey are working together.";
			}
			if (title.ContainsAll("Escenas", "Oficina") || title.ContainsAll("Escenas", "Entrevista") || title.ContainsAll("Divergencias/") || title.ContainsAll("Hire/"))
			{
				if (title.ContainsAll("RageMax") || title.ContainsAll("Despachada", "Enojada"))
				{
					return "The female main character is a model.\r\nThe male main character is her manager.\r\nThey are in the office.\r\nThe model is very angry with her manager.";
				}
				if (title.ContainsAll("PainMax") || title.ContainsAll("Despachada", "Adolorida"))
				{
					return "The female main character is a model.\r\nThe male main character is her manager.\r\nThey are in the office.\r\nThe model has a lot of physical pain.\r\nThe manager caused the pain.";
				}
				if (title.ContainsAll("DecepcionMax") || title.ContainsAll("Despachada", "Decep"))
				{
					return "The female main character is a model.\r\nThe male main character is her manager.\r\nThey are in the office.\r\nThe model thinks her manager is not good enough.";
				}
				if (title.ContainsAll("FearMax") || title.ContainsAll("Despachada", "Asustada"))
				{
					return "The female main character is a model.\r\nThe male main character is her manager.\r\nThey are in the office.\r\nThe manager is acting strangely.\r\nThe model is very scared of her manager.";
				}
				if (title.ContainsAll("Despachada", "Liking"))
				{
					return "The female main character is a model.\r\nThe male main character is her manager.\r\nThey are in the office.\r\nThe model is attracted to her manager.";
				}
				if (title.ContainsAll("Despachada", "VeryLike"))
				{
					return "The female main character is a model.\r\nThe male main character is her manager.\r\nThey are in the office.\r\nThe model strongly desires her manager.";
				}
				if (title.ContainsAll("Despachada", "love"))
				{
					return "The female main character is a model.\r\nThe male main character is her manager.\r\nThey are in the office.\r\nThe model is in love with her manager.";
				}
				return "The female main character is a model.\r\nThe male main character is her manager.\r\nThey are in the office.";
			}
			if (title.ContainsAll("Desvestir/") || title.ContainsAll("Outfits/") || title.ContainsAll("Makeover/"))
			{
				return "The female main character is a model.\r\nThe male main character is her manager.\r\nThey are in the office.\r\nThey are discussing which outfit the model should wear.";
			}
			if (title.ContainsAll("Poses/") || title.ContainsAll("Expressions/"))
			{
				return "The female main character is a model.\r\nThe male main character is her manager.\r\nThey are in the office.\r\nThey are discussing which pose the model should do.";
			}
			if (title.ContainsAll("goto/"))
			{
				return "The female main character is a model.\r\nThe male main character is her manager.\r\nThey are in the office.\r\nThey are discussing where the model should stand for the photo.";
			}
			if (title.ContainsAll("canI/"))
			{
				return "The female main character is a model.\r\nThe male main character is her manager.\r\nThey are in the office.\r\nThey are discussing whether the manager can do something with the model.";
			}
			if (title.ContainsAll("OtrasAgencias/"))
			{
				return "The female main character is a model.\r\nThe male main character may become her manager.\r\nThey are in the office.\r\nThey are discussing whether the model will join this agency or be sent to another agency.";
			}
			throw new ArgumentOutOfRangeException(title);
		}

		private static void WriteLines(StreamWriter contextoWriter, string contexto, StreamWriter converWriter, string converTitle, StreamWriter unicosWriter, StreamWriter keysWriter, StreamWriter debugWriter, Dictionary<string, string> linesPares, Dictionary<string, int> indexDeDialogo)
		{
			foreach (KeyValuePair<string, string> linesPare in linesPares)
			{
				if (string.IsNullOrEmpty(linesPare.Value))
				{
					Debug.LogError("Key no tiene texto:\n" + linesPare.Key);
					continue;
				}
				if (linesPare.Value.EndsWith('\n') || linesPare.Value.EndsWith('\r') || linesPare.Value.EndsWith(Environment.NewLine))
				{
					Debug.LogError("linea termina con salto de linea, NO es compatible con esto:\n" + linesPare.Value);
					continue;
				}
				if (indexDeDialogo.TryAdd(linesPare.Value, indexDeDialogo.Count))
				{
					unicosWriter.WriteLine(linesPare.Value);
					contextoWriter.WriteLine(contexto.Replace("\r\n", "[PlaceHolder:J]"));
					converWriter.WriteLine(converTitle.Replace("\r", "").Replace("\n", ""));
				}
				keysWriter.Write(linesPare.Key);
				keysWriter.Write('\t');
				keysWriter.WriteLine(indexDeDialogo[linesPare.Value]);
				if (debugWriter != null)
				{
					debugWriter.Write(linesPare.Key);
					debugWriter.Write('\t');
					debugWriter.WriteLine(linesPare.Value);
				}
			}
		}

		private void GetDialogosPares(Sexo hablando, string conversation, int conversationID, int entryID, string dialogo, bool dialogueOrMenu, Dictionary<string, string> idAndResultPares, out bool conteniaCodigo)
		{
			if (hablando == Sexo.noDefinido)
			{
				throw new InvalidOperationException();
			}
			HashSet<string> hashSet = new HashSet<string>();
			string text = DialogueSystemLocalization.GenerarIdPrimaria(conversationID, entryID, dialogueOrMenu, hablando);
			MatchCollection matchCollection = Regex.Matches(dialogo, "\\[\\s*lua\\(\\s*(.*?)\\s*\\)\\s*\\]");
			if (matchCollection.Count > 0)
			{
				conteniaCodigo = true;
				(string, string)[] array = null;
				(string, string)[] array2 = null;
				(string, string) primerPatron = default((string, string));
				(string, string) segundoPatron = default((string, string));
				for (int i = 0; i < matchCollection.Count; i++)
				{
					Match match = matchCollection[i];
					switch (i)
					{
					case 0:
					{
						primerPatron = (match.Groups[0].Value, match.Groups[1].Value);
						array = Parser(this, target, primerPatron.Item2);
						hashSet.Clear();
						(string, string)[] array3 = array;
						for (int j = 0; j < array3.Length; j++)
						{
							(string, string) tuple2 = array3[j];
							if (!hashSet.Add(tuple2.Item1))
							{
								Debug.LogError("id repetida en : " + dialogo + "\n(" + primerPatron.Item1 + ") \n" + tuple2.Item1);
							}
						}
						break;
					}
					case 1:
					{
						segundoPatron = (match.Groups[0].Value, match.Groups[1].Value);
						array2 = Parser(this, target, segundoPatron.Item2);
						hashSet.Clear();
						(string, string)[] array3 = array2;
						for (int j = 0; j < array3.Length; j++)
						{
							(string, string) tuple = array3[j];
							if (!hashSet.Add(tuple.Item1))
							{
								Debug.LogError("id repetida en : " + dialogo + "\n(" + segundoPatron.Item1 + ") \n" + tuple.Item1);
							}
						}
						break;
					}
					default:
						throw new ArgumentOutOfRangeException(dialogo);
					}
				}
				if (array2 == null)
				{
					(string, string)[] array3 = array;
					for (int j = 0; j < array3.Length; j++)
					{
						(string, string) tuple3 = array3[j];
						var (text2, _) = tuple3;
						idAndResultPares.Add(text + "," + text2, dialogo.Replace(primerPatron.Item1, tuple3.Item2));
					}
				}
				else if (array.Length != array2.Length)
				{
					Debug.LogWarning("posibilidades de blokes: " + primerPatron.Item1 + " " + segundoPatron.Item1 + " es dirferente, existiran muchas mas ids");
					LoadPosibilidadesDiferentesLargo(dialogo, text, idAndResultPares, array, array2, primerPatron, segundoPatron);
				}
				else
				{
					LoadPosibilidadesSameLargo(dialogo, text, idAndResultPares, array, array2, primerPatron, segundoPatron);
				}
			}
			else
			{
				conteniaCodigo = false;
				idAndResultPares.Add(text, dialogo);
			}
		}

		private static void LoadPosibilidadesDiferentesLargo(string dialogo, string idPrimaria, Dictionary<string, string> idAndResultPares, (string id, string text)[] primerPatronPosibilidades, (string id, string text)[] segundoPatronPosibilidades, (string block, string lua) primerPatron, (string block, string lua) segundoPatron)
		{
			for (int i = 0; i < primerPatronPosibilidades.Length; i++)
			{
				(string, string) tuple = primerPatronPosibilidades[i];
				string item = tuple.Item1;
				string text = dialogo.Replace(primerPatron.block, tuple.Item2);
				for (int j = 0; j < segundoPatronPosibilidades.Length; j++)
				{
					(string, string) tuple2 = segundoPatronPosibilidades[j];
					string item2 = tuple2.Item1;
					string value = text.Replace(segundoPatron.block, tuple2.Item2);
					string key = idPrimaria + "," + item + "," + item2;
					try
					{
						idAndResultPares.Add(key, value);
					}
					catch (ArgumentException ex)
					{
						throw ex;
					}
					catch (Exception)
					{
						throw;
					}
				}
			}
		}

		private static void LoadPosibilidadesSameLargo(string dialogo, string idPrimaria, Dictionary<string, string> idAndResultPares, (string id, string text)[] primerPatronPosibilidades, (string id, string text)[] segundoPatronPosibilidades, (string block, string lua) primerPatron, (string block, string lua) segundoPatron)
		{
			for (int i = 0; i < primerPatronPosibilidades.Length; i++)
			{
				(string, string) tuple = primerPatronPosibilidades[i];
				(string, string) tuple2 = segundoPatronPosibilidades[i];
				string item = tuple.Item1;
				string text = dialogo.Replace(primerPatron.block, tuple.Item2);
				string item2 = tuple2.Item1;
				string value = text.Replace(segundoPatron.block, tuple2.Item2);
				idAndResultPares.Add(idPrimaria + "," + item + "," + item2, value);
			}
		}

		public static (string id, string text)[] Parser(UnityEngine.Object context, Character femCharacter, string luaCode)
		{
			switch (luaCode)
			{
			case "Variable[\"Actor\"]":
			case "Actor[\"Player\"].Name":
				return new(string, string)[1] { ("PlayerName", "{MALE_FULLNAME}") };
			case "Variable[\"Conversant\"]":
				return new(string, string)[1] { ("HeroineName", "{FEMALE_FULLNAME}") };
			case "Variable[\"ActorFirst\"]":
				return new(string, string)[1] { ("PlayerPriName", "{MALE_NAME}") };
			case "Variable[\"ConversantFirst\"]":
				return new(string, string)[1] { ("HeroinePriName", "{FEMALE_NAME}") };
			case "Variable[\"SALARIO_OFERTA\"]":
				return new(string, string)[1] { ("Sal_Offe", "{SALARY_OFFER}") };
			case "Variable[\"SALARIO_CONTRA_OFERTA\"]":
				return new(string, string)[1] { ("Sal_C_Offe", "{SALARY_VS_OFFER}") };
			case "Variable[\"SALARIO_RESULT\"]":
				return new(string, string)[1] { ("Sal_Re", "{SALARY_RESULT}") };
			case "Variable[\"COMISION_OFERTA\"]":
				return new(string, string)[1] { ("Com_Offe", "{COMMISSION_OFFER}") };
			case "Variable[\"COMISION_CONTRA_OFERTA\"]":
				return new(string, string)[1] { ("Com_C_Offe", "{COMMISSION_COUNTER_OFFER}") };
			case "Variable[\"COMISION_RESULT\"]":
				return new(string, string)[1] { ("Com_Re", "{COMMISSION_RESULT}") };
			case "tostring(Variable[\"CANTIDAD_DE_PAGO\"])":
				return new(string, string)[1] { ("Sob_Pago", "{PAYMENT_AMOUNT}") };
			case "tostring(Variable[\"CANTIDAD_DE_NECESARIA\"])":
				return new(string, string)[1] { ("Sob_Nece", "{PAYMENT_NEED}") };
			case "PartesConsentidasCariciaStringCheat(Variable[\"ConversantID\"])":
				return new List<(string, string)> { ("PartesConsentidasCariciaStringCheat_Conversant", "{PLAYER_ACTION_A}") }.ToArray();
			case "PartesConsentidasCoitoStringCheat(Variable[\"ConversantID\"])":
				return new List<(string, string)> { ("PartesConsentidasCoitoStringCheat_Conversant", "{PLAYER_ACTION_A}") }.ToArray();
			case "PartesConsentidasClutchStringCheat(Variable[\"ConversantID\"])":
				return new List<(string, string)> { ("PartesConsentidasClutchStringCheat_Conversant", "{PLAYER_ACTION_B}") }.ToArray();
			case "PartesConsentidasHumpStringCheat(Variable[\"ConversantID\"])":
				return new List<(string, string)> { ("PartesConsentidasHumpStringCheat_Conversant", "{PLAYER_ACTION_C}") }.ToArray();
			case "PartesConsentidasCummingStringCheat(Variable[\"ConversantID\"])":
				return new List<(string, string)> { ("PartesConsentidasCummingStringCheat_Conversant", "{PLAYER_ACTION_D") }.ToArray();
			case "NombreDeLaAgenciaSeleccionadaParaEnviarla()":
				return new(string, string)[1] { ("AgenciaName", "{AGENCY_NAME}") };
			case "Variable[\"toHeroNombreDeAccion\"]":
			{
				Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuestaDeDialogoDeHeroina7 = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable;
				List<(string, string)> list36 = new List<(string, string)>();
				foreach (TipoDeEstimuloTactil item50 in typeof(TipoDeEstimuloTactil).GetEnumValoresLimpiosObject())
				{
					if (item50.UsadoPorSMA())
					{
						string item42 = ObtenerDialogosUtil.ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion.nombre, tipoDeRespuestaDeDialogoDeHeroina7, DireccionDeEstimulo.recibida, item50, obtenerPrimero: true);
						int num = (int)tipoDeRespuestaDeDialogoDeHeroina7;
						string text35 = num.ToString();
						num = (int)item50;
						list36.Add(("toHeroNombreDeAccion_" + text35 + "_" + num, item42));
					}
				}
				return list36.ToArray();
			}
			case "Variable[\"toHeroNombreDeAccionPasado\"]":
			{
				Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuestaDeDialogoDeHeroina6 = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable;
				List<(string, string)> list34 = new List<(string, string)>();
				foreach (TipoDeEstimuloTactil item51 in typeof(TipoDeEstimuloTactil).GetEnumValoresLimpiosObject())
				{
					if (item51.UsadoPorSMA())
					{
						string item39 = ObtenerDialogosUtil.ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion.pasado, tipoDeRespuestaDeDialogoDeHeroina6, DireccionDeEstimulo.recibida, item51, obtenerPrimero: true);
						int num = (int)tipoDeRespuestaDeDialogoDeHeroina6;
						string text32 = num.ToString();
						num = (int)item51;
						list34.Add(("toHeroNombreDeAccionPasado_" + text32 + "_" + num, item39));
					}
				}
				return list34.ToArray();
			}
			case "Variable[\"toHeroNombreDeAccionPresente\"]":
			{
				Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuestaDeDialogoDeHeroina5 = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable;
				List<(string, string)> list32 = new List<(string, string)>();
				foreach (TipoDeEstimuloTactil item52 in typeof(TipoDeEstimuloTactil).GetEnumValoresLimpiosObject())
				{
					if (item52.UsadoPorSMA())
					{
						string item36 = ObtenerDialogosUtil.ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion.presente, tipoDeRespuestaDeDialogoDeHeroina5, DireccionDeEstimulo.recibida, item52, obtenerPrimero: true);
						int num = (int)tipoDeRespuestaDeDialogoDeHeroina5;
						string text30 = num.ToString();
						num = (int)item52;
						list32.Add(("toHeroNombreDeAccionPresente_" + text30 + "_" + num, item36));
					}
				}
				return list32.ToArray();
			}
			case "Variable[\"toHeroinaNombreDeAccion\"]":
			{
				List<(string, string)> list30 = new List<(string, string)>();
				foreach (TipoDeEstimuloTactil item53 in typeof(TipoDeEstimuloTactil).GetEnumValoresLimpiosObject())
				{
					if (!item53.UsadoPorSMA())
					{
						continue;
					}
					foreach (Personalidad.TipoDeRespuestaDeDialogoDeHeroina item54 in typeof(Personalidad.TipoDeRespuestaDeDialogoDeHeroina).GetEnumValoresLimpiosObject())
					{
						string item34 = ObtenerDialogosUtil.ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion.nombre, item54, DireccionDeEstimulo.recibida, item53, obtenerPrimero: true);
						int num = (int)item54;
						string text28 = num.ToString();
						num = (int)item53;
						list30.Add(("toHeroinaNombreDeAccion_" + text28 + "_" + num, item34));
					}
				}
				return list30.ToArray();
			}
			case "Variable[\"toHeroinaNombreDeAccionPasado\"]":
			{
				List<(string, string)> list28 = new List<(string, string)>();
				foreach (TipoDeEstimuloTactil item55 in typeof(TipoDeEstimuloTactil).GetEnumValoresLimpiosObject())
				{
					if (!item55.UsadoPorSMA())
					{
						continue;
					}
					foreach (Personalidad.TipoDeRespuestaDeDialogoDeHeroina item56 in typeof(Personalidad.TipoDeRespuestaDeDialogoDeHeroina).GetEnumValoresLimpiosObject())
					{
						string item32 = ObtenerDialogosUtil.ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion.pasado, item56, DireccionDeEstimulo.recibida, item55, obtenerPrimero: true);
						int num = (int)item56;
						string text26 = num.ToString();
						num = (int)item55;
						list28.Add(("toHeroinaNombreDeAccionPasado_" + text26 + "_" + num, item32));
					}
				}
				return list28.ToArray();
			}
			case "Variable[\"toHeroinaNombreDeAccionPresente\"]":
			{
				List<(string, string)> list26 = new List<(string, string)>();
				foreach (TipoDeEstimuloTactil item57 in typeof(TipoDeEstimuloTactil).GetEnumValoresLimpiosObject())
				{
					if (!item57.UsadoPorSMA())
					{
						continue;
					}
					foreach (Personalidad.TipoDeRespuestaDeDialogoDeHeroina item58 in typeof(Personalidad.TipoDeRespuestaDeDialogoDeHeroina).GetEnumValoresLimpiosObject())
					{
						string item30 = ObtenerDialogosUtil.ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion.presente, item58, DireccionDeEstimulo.recibida, item57, obtenerPrimero: true);
						int num = (int)item58;
						string text24 = num.ToString();
						num = (int)item57;
						list26.Add(("toHeroinaNombreDeAccionPresente_" + text24 + "_" + num, item30));
					}
				}
				return list26.ToArray();
			}
			case "Variable[\"toHeroinaNombreDeAccionesConjugado\"]":
			{
				List<(string, string)> list24 = new List<(string, string)>();
				foreach (TipoDeEstimuloTactil item59 in typeof(TipoDeEstimuloTactil).GetEnumValoresLimpiosObject())
				{
					if (!item59.UsadoPorSMA())
					{
						continue;
					}
					foreach (Personalidad.TipoDeRespuestaDeDialogoDeHeroina item60 in typeof(Personalidad.TipoDeRespuestaDeDialogoDeHeroina).GetEnumValoresLimpiosObject())
					{
						string item28 = ObtenerDialogosUtil.ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion.conjugada, item60, DireccionDeEstimulo.recibida, item59, obtenerPrimero: true);
						int num = (int)item60;
						string text22 = num.ToString();
						num = (int)item59;
						list24.Add(("toHeroinaNombreDeAccionesConjugado_" + text22 + "_" + num, item28));
					}
				}
				return list24.ToArray();
			}
			case "DesvestirPartePosesivoSeg(Variable[\"ConversantID\"])":
			{
				List<(string, string)> list22 = new List<(string, string)>();
				foreach (RopaCubre item61 in typeof(RopaCubre).GetEnumValoresLimpiosObject())
				{
					string item26 = ObtenerDialogosUtil.ObtenerPosesivoSegundaPersona(OpcionesDeTHSDonaDeRopaCubreConTextoMutado.DialogoDeRopaCubre(item61).plural, DireccionDeEstimulo.recibida);
					int num = (int)item61;
					list22.Add(("DesvestirPartePosesivoSeg_Conversant_" + num, item26));
				}
				return list22.ToArray();
			}
			case "DesvestirParteNombreFemDesdeMale(Variable[\"ConversantID\"])":
			{
				List<(string, string)> list20 = new List<(string, string)>();
				foreach (RopaCubre item62 in typeof(RopaCubre).GetEnumValoresLimpiosObject())
				{
					string item24 = OpcionesDeTHSDonaDeRopaCubreConTextoMutado.NombreLocalizadoMutadoDeRopaCubre(RestriccionDeEdad.adultos, Sexo.femenino, item62);
					int num = (int)item62;
					list20.Add(("DesvestirParteNombreFemDesdeMale_Conversant_" + num, item24));
				}
				return list20.ToArray();
			}
			case "DesvestirPartePosesivoPri(Variable[\"ConversantID\"])":
			{
				List<(string, string)> list18 = new List<(string, string)>();
				foreach (RopaCubre item63 in typeof(RopaCubre).GetEnumValoresLimpiosObject())
				{
					string item22 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(OpcionesDeTHSDonaDeRopaCubreConTextoMutado.DialogoDeRopaCubre(item63).plural, DireccionDeEstimulo.recibida);
					int num = (int)item63;
					list18.Add(("DesvestirPartePosesivoPri_Conversant_" + num, item22));
				}
				return list18.ToArray();
			}
			case "DesvestirParteNombreF(Variable[\"ConversantID\"])":
			{
				List<(string, string)> list16 = new List<(string, string)>();
				foreach (RopaCubre item64 in typeof(RopaCubre).GetEnumValoresLimpiosObject())
				{
					string item20 = OpcionesDeTHSDonaDeRopaCubreConTextoMutado.NombreLocalizadoMutadoDeRopaCubre(RestriccionDeEdad.adultos, Sexo.femenino, item64);
					int num = (int)item64;
					list16.Add(("DesvestirParteNombreF_Conversant_" + num, item20));
				}
				return list16.ToArray();
			}
			case "DesvestirPiezaPosesivoSeg(Variable[\"ConversantID\"])":
				return new List<(string, string)>
				{
					new ValueTuple<string, string>(item2: ObtenerDialogosUtil.ObtenerPosesivoSegundaPersona(esPlural: true, DireccionDeEstimulo.recibida), item1: "DesvestirPiezaPosesivoSeg_Conversant_" + true),
					new ValueTuple<string, string>(item2: ObtenerDialogosUtil.ObtenerPosesivoSegundaPersona(esPlural: false, DireccionDeEstimulo.recibida), item1: "DesvestirPiezaPosesivoSeg_Conversant_" + false)
				}.ToArray();
			case "DesvestirPiezaNombre(Variable[\"ConversantID\"])":
				return new List<(string, string)>
				{
					("DesvestirPiezaNombre_Conversant_" + true + "_Plural", "clothes ({CLOTHES_NAME})"),
					("DesvestirPiezaNombre_Conversant_" + false + "_Singular", "piece of clothing ({PIECE_OF_CLOTHING_NAME})")
				}.ToArray();
			case "DesvestirPiezaPosesivoPri(Variable[\"ConversantID\"])":
				return new List<(string, string)>
				{
					new ValueTuple<string, string>(item2: ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(esPlural: true, DireccionDeEstimulo.recibida), item1: "DesvestirPiezaPosesivoPri_Conversant_" + true),
					new ValueTuple<string, string>(item2: ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(esPlural: false, DireccionDeEstimulo.recibida), item1: "DesvestirPiezaPosesivoPri_Conversant_" + false)
				}.ToArray();
			case "GotoArticulo(Variable[\"ConversantID\"])":
				return new List<(string, string)> { ("GotoArticulo_Conversant_Goto", "that") }.ToArray();
			case "GotoNombre(Variable[\"ConversantID\"])":
				return new List<(string, string)> { ("GotoNombre_Conversant_Goto", "place ({GOTO_NAME})") }.ToArray();
			case "CambioDePoseNombreSeg(Variable[\"ConversantID\"])":
				return new List<(string, string)> { ("CambioDePoseNombreSeg_Conversant_Pose", "go on this Pose ({POSE_NAME})") }.ToArray();
			case "CambioDePoseNombrePri(Variable[\"ConversantID\"])":
				return new List<(string, string)> { ("CambioDePoseNombrePri_Conversant_Pose", "go on that Pose") }.ToArray();
			case "ParteAtadaPosesivoPri(Variable[\"ConversantID\"],Variable[\"ParteAtada\"])":
			{
				List<(string, string)> list9 = new List<(string, string)>();
				foreach (FullBodyBipedEffector item65 in typeof(FullBodyBipedEffector).GetEnumValoresObject())
				{
					ParteDelCuerpoHumano parte2 = item65.ParceAParteHumama();
					string item11 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(Singleton<NombresLocalizadosDePartes>.instance.ObtenerPrimeroDeCurrentLocalization(parte2).plural, DireccionDeEstimulo.recibida);
					int num = (int)item65;
					list9.Add(("ParteAtadaPosesivoPri_Conversant_" + num, item11));
				}
				return list9.ToArray();
			}
			case "ParteAtadaNombre(Variable[\"ConversantID\"],Variable[\"ParteAtada\"])":
			{
				List<(string, string)> list7 = new List<(string, string)>();
				foreach (FullBodyBipedEffector item66 in typeof(FullBodyBipedEffector).GetEnumValoresObject())
				{
					ParteDelCuerpoHumano parte = item66.ParceAParteHumama();
					string item9 = Singleton<NombresLocalizadosDePartes>.instance.ObtenerPrimeroDeCurrentLocalization(parte).NoMutado(0, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
					int num = (int)item66;
					list7.Add(("ParteAtadaNombre_Conversant_" + num, item9));
				}
				return list7.ToArray();
			}
			case "MiParteNoConsentidoLocalizado()":
			{
				List<(string, string)> list5 = new List<(string, string)>();
				foreach (ParteDelCuerpoHumano item67 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
				{
					DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo2 = RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(item67, usarPrimero: true);
					string text5;
					int num;
					foreach (RestriccionDeEdad item68 in typeof(RestriccionDeEdad).GetEnumValoresObject())
					{
						text5 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo2, item68, Sexo.femenino, item67);
						string item6 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo2.plural, DireccionDeEstimulo.recibida) + " " + text5;
						num = (int)item67;
						string text6 = num.ToString();
						num = (int)item68;
						list5.Add(("MiParteNoConsentidoLocalizado_Fem_" + text6 + "_" + num, item6));
					}
					text5 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo2, RestriccionDeEdad.adultos, Sexo.masculino, item67);
					string item7 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo2.plural, DireccionDeEstimulo.recibida) + " " + text5;
					num = (int)item67;
					list5.Add(("MiParteNoConsentidoLocalizado_Male_" + num + "_" + 4, item7));
				}
				return list5.ToArray();
			}
			case "YourPartLocalizado(Variable[\"ConversantID\"], Variable[\"PARTE_SELEC_MAIN\"])":
			case "YourPartLocalizado(Variable[\"ConversantID\"], Variable[\"PARTE_LAST_SELEC_MAIN\"])":
			{
				List<(string, string)> list2 = new List<(string, string)>();
				foreach (ParteDelCuerpoHumano item69 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
				{
					if (!OpcionesDeTHSDonaDeCanIDisponibles.mainSelectedTactilesInvert.ContainsKey(item69))
					{
						continue;
					}
					DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo = RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(item69, usarPrimero: true);
					string text2;
					int num;
					foreach (RestriccionDeEdad item70 in typeof(RestriccionDeEdad).GetEnumValoresObject())
					{
						text2 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo, item70, Sexo.femenino, item69);
						string item2 = ObtenerDialogosUtil.ObtenerPosesivoSegundaPersona(dialogoInfoParteDelCuerpo.plural, DireccionDeEstimulo.recibida) + " " + text2;
						num = (int)item69;
						string text3 = num.ToString();
						num = (int)item70;
						list2.Add(("YourPartLocalizado_Conversant_Fem_" + text3 + "_" + num, item2));
					}
					text2 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo, RestriccionDeEdad.adultos, Sexo.masculino, item69);
					string item3 = ObtenerDialogosUtil.ObtenerPosesivoSegundaPersona(dialogoInfoParteDelCuerpo.plural, DireccionDeEstimulo.recibida) + " " + text2;
					num = (int)item69;
					list2.Add(("YourPartLocalizado_Conversant_Male_" + num + "_" + 4, item3));
				}
				return list2.ToArray();
			}
			case "MiPartLocalizado(Variable[\"ConversantID\"], Variable[\"PARTE_SELEC_MAIN\"])":
			{
				List<(string, string)> list40 = new List<(string, string)>();
				foreach (ParteDelCuerpoHumano item71 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
				{
					DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo9 = RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(item71, usarPrimero: true);
					string text40;
					int num;
					foreach (RestriccionDeEdad item72 in typeof(RestriccionDeEdad).GetEnumValoresObject())
					{
						text40 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo9, item72, Sexo.femenino, item71);
						string item48 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo9.plural, DireccionDeEstimulo.recibida) + " " + text40;
						num = (int)item71;
						string text41 = num.ToString();
						num = (int)item72;
						list40.Add(("MiPartLocalizado_Conversant_Fem_" + text41 + "_" + num, item48));
					}
					text40 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo9, RestriccionDeEdad.adultos, Sexo.masculino, item71);
					string item49 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo9.plural, DireccionDeEstimulo.recibida) + " " + text40;
					num = (int)item71;
					list40.Add(("MiPartLocalizado_Conversant_Male_" + num + "_" + 4, item49));
				}
				return list40.ToArray();
			}
			case "EsoCosaLocalizado( Variable[\"PARTE_SELEC_MAIN\"])":
			{
				List<(string, string)> list39 = new List<(string, string)>();
				foreach (ParteDelCuerpoHumano item73 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
				{
					if (OpcionesDeTHSDonaDeCanIDisponibles.mainSelectedTactilesInvert.ContainsKey(item73))
					{
						string item47 = ObtenerDialogosUtil.ObtenerEsoCosa(RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(item73, usarPrimero: true).plural, DireccionDeEstimulo.recibida);
						int num = (int)item73;
						list39.Add(("EsoCosaLocalizado_" + num, item47));
					}
				}
				return list39.ToArray();
			}
			case "MiPartLocalizadoPosing()":
			{
				List<(string, string)> list38 = new List<(string, string)>();
				foreach (ParteDelCuerpoHumano item74 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
				{
					DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo8 = RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(item74, usarPrimero: true);
					string text38;
					int num;
					foreach (RestriccionDeEdad item75 in typeof(RestriccionDeEdad).GetEnumValoresObject())
					{
						text38 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo8, item75, Sexo.femenino, item74);
						string item45 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo8.plural, DireccionDeEstimulo.recibida) + " " + text38;
						num = (int)item74;
						string text39 = num.ToString();
						num = (int)item75;
						list38.Add(("MiPartLocalizadoPosing_Fem_" + text39 + "_" + num, item45));
					}
					text38 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo8, RestriccionDeEdad.adultos, Sexo.masculino, item74);
					string item46 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo8.plural, DireccionDeEstimulo.recibida) + " " + text38;
					num = (int)item74;
					list38.Add(("MiPartLocalizadoPosing_Male_" + num + "_" + 4, item46));
				}
				return list38.ToArray();
			}
			case "MiHuesoNoConsentidoLocalizado()":
			{
				List<(string, string)> list37 = new List<(string, string)>();
				foreach (ParteDelCuerpoHumano item76 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
				{
					if (!item76.EsSkeleto())
					{
						continue;
					}
					DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo7 = RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(item76, usarPrimero: true);
					string text36;
					int num;
					foreach (RestriccionDeEdad item77 in typeof(RestriccionDeEdad).GetEnumValoresObject())
					{
						text36 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo7, item77, Sexo.femenino, item76);
						string item43 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo7.plural, DireccionDeEstimulo.recibida) + " " + text36;
						num = (int)item76;
						string text37 = num.ToString();
						num = (int)item77;
						list37.Add(("MiHuesoNoConsentidoLocalizado_Fem_" + text37 + "_" + num, item43));
					}
					text36 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo7, RestriccionDeEdad.adultos, Sexo.masculino, item76);
					string item44 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo7.plural, DireccionDeEstimulo.recibida) + " " + text36;
					num = (int)item76;
					list37.Add(("MiHuesoNoConsentidoLocalizado_Male_" + num + "_" + 4, item44));
				}
				return list37.ToArray();
			}
			case "MiParteMasNoConsentidoLocalizado()":
			{
				List<(string, string)> list35 = new List<(string, string)>();
				foreach (ParteDelCuerpoHumano item78 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
				{
					DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo6 = RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(item78, usarPrimero: true);
					string text33;
					int num;
					foreach (RestriccionDeEdad item79 in typeof(RestriccionDeEdad).GetEnumValoresObject())
					{
						text33 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo6, item79, Sexo.femenino, item78);
						string item40 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo6.plural, DireccionDeEstimulo.recibida) + " " + text33;
						num = (int)item78;
						string text34 = num.ToString();
						num = (int)item79;
						list35.Add(("MiParteMasNoConsentidoLocalizado_Fem_" + text34 + "_" + num, item40));
					}
					text33 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo6, RestriccionDeEdad.adultos, Sexo.masculino, item78);
					string item41 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo6.plural, DireccionDeEstimulo.recibida) + " " + text33;
					num = (int)item78;
					list35.Add(("MiParteMasNoConsentidoLocalizado_Male_" + num + "_" + 4, item41));
				}
				return list35.ToArray();
			}
			case "RespuestaAccionParteEstimuladaNegativaDeAgenciaAccionPasado()":
			{
				ObtenerDialogosUtil util13 = new ObtenerDialogosUtil();
				List<(string, string)> list33 = new List<(string, string)>();
				for (int num22 = 0; num22 < 2; num22++)
				{
					DialogosLocalizadosGenericos lista10 = ((num22 == 0) ? Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasadoConCosaPropia : Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasado);
					for (int num23 = 0; num23 < 2; num23++)
					{
						string text31 = ((num23 == 0) ? null : "golpe");
						foreach (TipoDeEstimulo item80 in typeof(TipoDeEstimulo).GetEnumValoresLimpiosObject())
						{
							if (!item80.UsadoPorSMA())
							{
								continue;
							}
							GetPartesCollection(item80, out var parteDelCuerpoHumano32, out var parteQuePuedeEstimular25);
							foreach (DireccionDeEstimulo item81 in typeof(DireccionDeEstimulo).GetEnumValoresObject())
							{
								foreach (ParteDelCuerpoHumano item82 in parteDelCuerpoHumano32)
								{
									foreach (ParteQuePuedeEstimular item83 in parteQuePuedeEstimular25)
									{
										if (OtrasAgencias.AiEsValido(item80, item81, text31, item83, item82))
										{
											string item37 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogo(context, lista10, util13, femCharacter, ReaccionHumana.rabia, item81, item80, item82, item83, text31, ignorarRedundancia: true, ignorarContextoErrado: true, Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, RestriccionDeEdad.adultos);
											string[] obj13 = new string[12]
											{
												"ResAcPaEstiNegDeAgeAcPas_",
												num22.ToString(),
												"_",
												num23.ToString(),
												"_",
												null,
												null,
												null,
												null,
												null,
												null,
												null
											};
											int num = (int)item80;
											obj13[5] = num.ToString();
											obj13[6] = "_";
											num = (int)item81;
											obj13[7] = num.ToString();
											obj13[8] = "_";
											num = (int)item82;
											obj13[9] = num.ToString();
											obj13[10] = "_";
											num = (int)item83;
											obj13[11] = num.ToString();
											string item38 = string.Concat(obj13);
											list33.Add((item38, item37));
										}
									}
								}
							}
						}
					}
				}
				return list33.ToArray();
			}
			case "RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccionPasado()":
			{
				ObtenerDialogosUtil util12 = new ObtenerDialogosUtil();
				List<(string, string)> list31 = new List<(string, string)>();
				for (int num20 = 0; num20 < 2; num20++)
				{
					DialogosLocalizadosGenericos lista9 = ((num20 == 0) ? Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasadoConCosaPropia : Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasado);
					for (int num21 = 0; num21 < 2; num21++)
					{
						string text29 = ((num21 == 0) ? null : "golpe");
						foreach (TipoDeEstimulo item84 in typeof(TipoDeEstimulo).GetEnumValoresLimpiosObject())
						{
							if (!item84.UsadoPorSMA())
							{
								continue;
							}
							GetPartesCollection(item84, out var parteDelCuerpoHumano30, out var parteQuePuedeEstimular23);
							foreach (DireccionDeEstimulo item85 in typeof(DireccionDeEstimulo).GetEnumValoresObject())
							{
								foreach (ParteDelCuerpoHumano item86 in parteDelCuerpoHumano30)
								{
									foreach (ParteQuePuedeEstimular item87 in parteQuePuedeEstimular23)
									{
										if (OtrasAgencias.AiEsValido(item84, item85, text29, item87, item86))
										{
											string item35 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogo(context, lista9, util12, femCharacter, ReaccionHumana.rabia, item85, item84, item86, item87, text29, ignorarRedundancia: true, ignorarContextoErrado: true, Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, RestriccionDeEdad.adultos);
											string[] obj12 = new string[12]
											{
												"ResAcPaEstiNegGrosDeAgeAcPas_",
												num20.ToString(),
												"_",
												num21.ToString(),
												"_",
												null,
												null,
												null,
												null,
												null,
												null,
												null
											};
											int num = (int)item84;
											obj12[5] = num.ToString();
											obj12[6] = "_";
											num = (int)item85;
											obj12[7] = num.ToString();
											obj12[8] = "_";
											num = (int)item86;
											obj12[9] = num.ToString();
											obj12[10] = "_";
											num = (int)item87;
											obj12[11] = num.ToString();
											list31.Add((string.Concat(obj12), item35));
										}
									}
								}
							}
						}
					}
				}
				return list31.ToArray();
			}
			case "RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccionPasado()":
			{
				ObtenerDialogosUtil util11 = new ObtenerDialogosUtil();
				List<(string, string)> list29 = new List<(string, string)>();
				for (int num18 = 0; num18 < 2; num18++)
				{
					DialogosLocalizadosGenericos lista8 = ((num18 == 0) ? Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasadoConCosaPropia : Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasado);
					for (int num19 = 0; num19 < 2; num19++)
					{
						string text27 = ((num19 == 0) ? null : "golpe");
						foreach (TipoDeEstimulo item88 in typeof(TipoDeEstimulo).GetEnumValoresLimpiosObject())
						{
							if (!item88.UsadoPorSMA())
							{
								continue;
							}
							GetPartesCollection(item88, out var parteDelCuerpoHumano28, out var parteQuePuedeEstimular21);
							foreach (DireccionDeEstimulo item89 in typeof(DireccionDeEstimulo).GetEnumValoresObject())
							{
								foreach (ParteDelCuerpoHumano item90 in parteDelCuerpoHumano28)
								{
									foreach (ParteQuePuedeEstimular item91 in parteQuePuedeEstimular21)
									{
										if (OtrasAgencias.AiEsValido(item88, item89, text27, item91, item90))
										{
											string item33 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogo(context, lista8, util11, femCharacter, ReaccionHumana.rabia, item89, item88, item90, item91, text27, ignorarRedundancia: true, ignorarContextoErrado: true, Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, RestriccionDeEdad.adultos);
											string[] obj11 = new string[12]
											{
												"ResAcPaEstiNegTimiDeAgeAcPas_",
												num18.ToString(),
												"_",
												num19.ToString(),
												"_",
												null,
												null,
												null,
												null,
												null,
												null,
												null
											};
											int num = (int)item88;
											obj11[5] = num.ToString();
											obj11[6] = "_";
											num = (int)item89;
											obj11[7] = num.ToString();
											obj11[8] = "_";
											num = (int)item90;
											obj11[9] = num.ToString();
											obj11[10] = "_";
											num = (int)item91;
											obj11[11] = num.ToString();
											list29.Add((string.Concat(obj11), item33));
										}
									}
								}
							}
						}
					}
				}
				return list29.ToArray();
			}
			case "RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccionPresente()":
			{
				ObtenerDialogosUtil util10 = new ObtenerDialogosUtil();
				List<(string, string)> list27 = new List<(string, string)>();
				for (int num16 = 0; num16 < 2; num16++)
				{
					DialogosLocalizadosGenericos lista7 = ((num16 == 0) ? Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresenteConCosaPropia : Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresente);
					for (int num17 = 0; num17 < 2; num17++)
					{
						string text25 = ((num17 == 0) ? null : "golpe");
						foreach (TipoDeEstimulo item92 in typeof(TipoDeEstimulo).GetEnumValoresLimpiosObject())
						{
							if (!item92.UsadoPorSMA())
							{
								continue;
							}
							GetPartesCollection(item92, out var parteDelCuerpoHumano26, out var parteQuePuedeEstimular19);
							foreach (DireccionDeEstimulo item93 in typeof(DireccionDeEstimulo).GetEnumValoresObject())
							{
								foreach (ParteDelCuerpoHumano item94 in parteDelCuerpoHumano26)
								{
									foreach (ParteQuePuedeEstimular item95 in parteQuePuedeEstimular19)
									{
										if (OtrasAgencias.AiEsValido(item92, item93, text25, item95, item94))
										{
											string item31 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogo(context, lista7, util10, femCharacter, ReaccionHumana.rabia, item93, item92, item94, item95, text25, ignorarRedundancia: true, ignorarContextoErrado: true, Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, RestriccionDeEdad.adultos);
											string[] obj10 = new string[12]
											{
												"ResAcPaEstiNegGrosDeAgeAcPre_",
												num16.ToString(),
												"_",
												num17.ToString(),
												"_",
												null,
												null,
												null,
												null,
												null,
												null,
												null
											};
											int num = (int)item92;
											obj10[5] = num.ToString();
											obj10[6] = "_";
											num = (int)item93;
											obj10[7] = num.ToString();
											obj10[8] = "_";
											num = (int)item94;
											obj10[9] = num.ToString();
											obj10[10] = "_";
											num = (int)item95;
											obj10[11] = num.ToString();
											list27.Add((string.Concat(obj10), item31));
										}
									}
								}
							}
						}
					}
				}
				return list27.ToArray();
			}
			case "RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccion3Persona()":
			{
				ObtenerDialogosUtil util9 = new ObtenerDialogosUtil();
				List<(string, string)> list25 = new List<(string, string)>();
				for (int num14 = 0; num14 < 2; num14++)
				{
					DialogosLocalizadosGenericos lista6 = ((num14 == 0) ? Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3PersonaConCosaPropia : Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3Persona);
					for (int num15 = 0; num15 < 2; num15++)
					{
						string text23 = ((num15 == 0) ? null : "golpe");
						foreach (TipoDeEstimulo item96 in typeof(TipoDeEstimulo).GetEnumValoresLimpiosObject())
						{
							if (!item96.UsadoPorSMA())
							{
								continue;
							}
							GetPartesCollection(item96, out var parteDelCuerpoHumano24, out var parteQuePuedeEstimular17);
							foreach (DireccionDeEstimulo item97 in typeof(DireccionDeEstimulo).GetEnumValoresObject())
							{
								foreach (ParteDelCuerpoHumano item98 in parteDelCuerpoHumano24)
								{
									foreach (ParteQuePuedeEstimular item99 in parteQuePuedeEstimular17)
									{
										if (OtrasAgencias.AiEsValido(item96, item97, text23, item99, item98))
										{
											string item29 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogo(context, lista6, util9, femCharacter, ReaccionHumana.rabia, item97, item96, item98, item99, text23, ignorarRedundancia: true, ignorarContextoErrado: true, Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, RestriccionDeEdad.adultos);
											string[] obj9 = new string[12]
											{
												"ReAcPaEstiNegTimiDeAgeAc3Per_",
												num14.ToString(),
												"_",
												num15.ToString(),
												"_",
												null,
												null,
												null,
												null,
												null,
												null,
												null
											};
											int num = (int)item96;
											obj9[5] = num.ToString();
											obj9[6] = "_";
											num = (int)item97;
											obj9[7] = num.ToString();
											obj9[8] = "_";
											num = (int)item98;
											obj9[9] = num.ToString();
											obj9[10] = "_";
											num = (int)item99;
											obj9[11] = num.ToString();
											list25.Add((string.Concat(obj9), item29));
										}
									}
								}
							}
						}
					}
				}
				return list25.ToArray();
			}
			case "RespuestaAccionParteEstimuladaNegativaDeAgenciaAccion()":
			{
				ObtenerDialogosUtil util8 = new ObtenerDialogosUtil();
				List<(string, string)> list23 = new List<(string, string)>();
				for (int num12 = 0; num12 < 2; num12++)
				{
					DialogosLocalizadosGenericos lista5 = ((num12 == 0) ? Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionConCosaPropia : Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion);
					for (int num13 = 0; num13 < 2; num13++)
					{
						string text21 = ((num13 == 0) ? null : "golpe");
						foreach (TipoDeEstimulo item100 in typeof(TipoDeEstimulo).GetEnumValoresLimpiosObject())
						{
							if (!item100.UsadoPorSMA())
							{
								continue;
							}
							GetPartesCollection(item100, out var parteDelCuerpoHumano22, out var parteQuePuedeEstimular15);
							foreach (DireccionDeEstimulo item101 in typeof(DireccionDeEstimulo).GetEnumValoresObject())
							{
								foreach (ParteDelCuerpoHumano item102 in parteDelCuerpoHumano22)
								{
									foreach (ParteQuePuedeEstimular item103 in parteQuePuedeEstimular15)
									{
										if (OtrasAgencias.AiEsValido(item100, item101, text21, item103, item102))
										{
											string item27 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogo(context, lista5, util8, femCharacter, ReaccionHumana.rabia, item101, item100, item102, item103, text21, ignorarRedundancia: true, ignorarContextoErrado: true, Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, RestriccionDeEdad.adultos);
											string[] obj8 = new string[12]
											{
												"ResAcPaEstiNegDeAgeAc_",
												num12.ToString(),
												"_",
												num13.ToString(),
												"_",
												null,
												null,
												null,
												null,
												null,
												null,
												null
											};
											int num = (int)item100;
											obj8[5] = num.ToString();
											obj8[6] = "_";
											num = (int)item101;
											obj8[7] = num.ToString();
											obj8[8] = "_";
											num = (int)item102;
											obj8[9] = num.ToString();
											obj8[10] = "_";
											num = (int)item103;
											obj8[11] = num.ToString();
											list23.Add((string.Concat(obj8), item27));
										}
									}
								}
							}
						}
					}
				}
				return list23.ToArray();
			}
			case "RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccion()":
			{
				ObtenerDialogosUtil util7 = new ObtenerDialogosUtil();
				List<(string, string)> list21 = new List<(string, string)>();
				for (int num10 = 0; num10 < 2; num10++)
				{
					DialogosLocalizadosGenericos lista4 = ((num10 == 0) ? Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionConCosaPropia : Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion);
					for (int num11 = 0; num11 < 2; num11++)
					{
						string text20 = ((num11 == 0) ? null : "golpe");
						foreach (TipoDeEstimulo item104 in typeof(TipoDeEstimulo).GetEnumValoresLimpiosObject())
						{
							if (!item104.UsadoPorSMA())
							{
								continue;
							}
							GetPartesCollection(item104, out var parteDelCuerpoHumano20, out var parteQuePuedeEstimular13);
							foreach (DireccionDeEstimulo item105 in typeof(DireccionDeEstimulo).GetEnumValoresObject())
							{
								foreach (ParteDelCuerpoHumano item106 in parteDelCuerpoHumano20)
								{
									foreach (ParteQuePuedeEstimular item107 in parteQuePuedeEstimular13)
									{
										if (OtrasAgencias.AiEsValido(item104, item105, text20, item107, item106))
										{
											string item25 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogo(context, lista4, util7, femCharacter, ReaccionHumana.rabia, item105, item104, item106, item107, text20, ignorarRedundancia: true, ignorarContextoErrado: true, Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, RestriccionDeEdad.adultos);
											string[] obj7 = new string[12]
											{
												"ResAcPaEstiNegGrosDeAgAc_",
												num10.ToString(),
												"_",
												num11.ToString(),
												"_",
												null,
												null,
												null,
												null,
												null,
												null,
												null
											};
											int num = (int)item104;
											obj7[5] = num.ToString();
											obj7[6] = "_";
											num = (int)item105;
											obj7[7] = num.ToString();
											obj7[8] = "_";
											num = (int)item106;
											obj7[9] = num.ToString();
											obj7[10] = "_";
											num = (int)item107;
											obj7[11] = num.ToString();
											list21.Add((string.Concat(obj7), item25));
										}
									}
								}
							}
						}
					}
				}
				return list21.ToArray();
			}
			case "RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccion()":
			{
				ObtenerDialogosUtil util6 = new ObtenerDialogosUtil();
				List<(string, string)> list19 = new List<(string, string)>();
				for (int num8 = 0; num8 < 2; num8++)
				{
					DialogosLocalizadosGenericos lista3 = ((num8 == 0) ? Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionConCosaPropia : Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion);
					for (int num9 = 0; num9 < 2; num9++)
					{
						string text19 = ((num9 == 0) ? null : "golpe");
						foreach (TipoDeEstimulo item108 in typeof(TipoDeEstimulo).GetEnumValoresLimpiosObject())
						{
							if (!item108.UsadoPorSMA())
							{
								continue;
							}
							GetPartesCollection(item108, out var parteDelCuerpoHumano18, out var parteQuePuedeEstimular11);
							foreach (DireccionDeEstimulo item109 in typeof(DireccionDeEstimulo).GetEnumValoresObject())
							{
								foreach (ParteDelCuerpoHumano item110 in parteDelCuerpoHumano18)
								{
									foreach (ParteQuePuedeEstimular item111 in parteQuePuedeEstimular11)
									{
										if (OtrasAgencias.AiEsValido(item108, item109, text19, item111, item110))
										{
											string item23 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogo(context, lista3, util6, femCharacter, ReaccionHumana.rabia, item109, item108, item110, item111, text19, ignorarRedundancia: true, ignorarContextoErrado: true, Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, RestriccionDeEdad.adultos);
											string[] obj6 = new string[12]
											{
												"ResAcPaEstiNegTimiDeAgAc_",
												num8.ToString(),
												"_",
												num9.ToString(),
												"_",
												null,
												null,
												null,
												null,
												null,
												null,
												null
											};
											int num = (int)item108;
											obj6[5] = num.ToString();
											obj6[6] = "_";
											num = (int)item109;
											obj6[7] = num.ToString();
											obj6[8] = "_";
											num = (int)item110;
											obj6[9] = num.ToString();
											obj6[10] = "_";
											num = (int)item111;
											obj6[11] = num.ToString();
											list19.Add((string.Concat(obj6), item23));
										}
									}
								}
							}
						}
					}
				}
				return list19.ToArray();
			}
			case "RespuestaAccionParteEstimuladaPositivaDeAgenciaAccionPasado()":
			{
				ObtenerDialogosUtil util5 = new ObtenerDialogosUtil();
				List<(string, string)> list17 = new List<(string, string)>();
				for (int num6 = 0; num6 < 2; num6++)
				{
					DialogosLocalizadosGenericos lista2 = ((num6 == 0) ? Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasadoConCosaPropia : Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasado);
					for (int num7 = 0; num7 < 2; num7++)
					{
						string text18 = ((num7 == 0) ? null : "golpe");
						foreach (TipoDeEstimulo item112 in typeof(TipoDeEstimulo).GetEnumValoresLimpiosObject())
						{
							if (!item112.UsadoPorSMA())
							{
								continue;
							}
							GetPartesCollection(item112, out var parteDelCuerpoHumano16, out var parteQuePuedeEstimular9);
							foreach (DireccionDeEstimulo item113 in typeof(DireccionDeEstimulo).GetEnumValoresObject())
							{
								foreach (ParteDelCuerpoHumano item114 in parteDelCuerpoHumano16)
								{
									foreach (ParteQuePuedeEstimular item115 in parteQuePuedeEstimular9)
									{
										if (OtrasAgencias.AiEsValido(item112, item113, text18, item115, item114))
										{
											string item21 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogo(context, lista2, util5, femCharacter, ReaccionHumana.placer, item113, item112, item114, item115, text18, ignorarRedundancia: true, ignorarContextoErrado: true, Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, RestriccionDeEdad.adultos);
											string[] obj5 = new string[12]
											{
												"ResAcPaEstiPosDeAgAcPas_",
												num6.ToString(),
												"_",
												num7.ToString(),
												"_",
												null,
												null,
												null,
												null,
												null,
												null,
												null
											};
											int num = (int)item112;
											obj5[5] = num.ToString();
											obj5[6] = "_";
											num = (int)item113;
											obj5[7] = num.ToString();
											obj5[8] = "_";
											num = (int)item114;
											obj5[9] = num.ToString();
											obj5[10] = "_";
											num = (int)item115;
											obj5[11] = num.ToString();
											list17.Add((string.Concat(obj5), item21));
										}
									}
								}
							}
						}
					}
				}
				return list17.ToArray();
			}
			case "RespuestaAccionParteEstimuladaPositivaDeAgenciaAccion()":
			{
				ObtenerDialogosUtil util4 = new ObtenerDialogosUtil();
				List<(string, string)> list15 = new List<(string, string)>();
				for (int num4 = 0; num4 < 2; num4++)
				{
					DialogosLocalizadosGenericos lista = ((num4 == 0) ? Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionConCosaPropia : Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion);
					for (int num5 = 0; num5 < 2; num5++)
					{
						string text17 = ((num5 == 0) ? null : "golpe");
						foreach (TipoDeEstimulo item116 in typeof(TipoDeEstimulo).GetEnumValoresLimpiosObject())
						{
							if (!item116.UsadoPorSMA())
							{
								continue;
							}
							GetPartesCollection(item116, out var parteDelCuerpoHumano14, out var parteQuePuedeEstimular7);
							foreach (DireccionDeEstimulo item117 in typeof(DireccionDeEstimulo).GetEnumValoresObject())
							{
								foreach (ParteDelCuerpoHumano item118 in parteDelCuerpoHumano14)
								{
									foreach (ParteQuePuedeEstimular item119 in parteQuePuedeEstimular7)
									{
										if (OtrasAgencias.AiEsValido(item116, item117, text17, item119, item118))
										{
											string item19 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogo(context, lista, util4, femCharacter, ReaccionHumana.placer, item117, item116, item118, item119, text17, ignorarRedundancia: true, ignorarContextoErrado: true, Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, RestriccionDeEdad.adultos);
											string[] obj4 = new string[12]
											{
												"ResAcPaEstiPosiDeAgAc_",
												num4.ToString(),
												"_",
												num5.ToString(),
												"_",
												null,
												null,
												null,
												null,
												null,
												null,
												null
											};
											int num = (int)item116;
											obj4[5] = num.ToString();
											obj4[6] = "_";
											num = (int)item117;
											obj4[7] = num.ToString();
											obj4[8] = "_";
											num = (int)item118;
											obj4[9] = num.ToString();
											obj4[10] = "_";
											num = (int)item119;
											obj4[11] = num.ToString();
											list15.Add((string.Concat(obj4), item19));
										}
									}
								}
							}
						}
					}
				}
				return list15.ToArray();
			}
			case "RespuestaDeAgenciaTipoDePersonajeEntimulanteWithIndefiniteArticle()":
			{
				new ObtenerDialogosUtil();
				List<(string, string)> list14 = new List<(string, string)>();
				for (int num3 = 0; num3 < 2; num3++)
				{
					bool flag = num3 == 0;
					foreach (TipoDePersonaje item120 in typeof(TipoDePersonaje).GetEnumValoresObject())
					{
						if (Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.TryObtenerDialogoTipoDePersonaje(item120, flag, out var noMutado2))
						{
							string item18 = (flag ? noMutado2 : (("aeiouAEIOU".IndexOf(noMutado2.First()) < 0) ? ("a " + noMutado2) : ("an " + noMutado2)));
							int num = num3;
							string text16 = num.ToString();
							num = (int)item120;
							list14.Add(("RespDeAgeTipoDePersoEntiWithIndefArti_" + text16 + "_" + num, item18));
						}
					}
				}
				return list14.ToArray();
			}
			case "RespuestaDeAgenciaTipoDePersonajeEntimulante()":
			{
				new ObtenerDialogosUtil();
				List<(string, string)> list13 = new List<(string, string)>();
				for (int num2 = 0; num2 < 2; num2++)
				{
					bool plural = num2 == 0;
					foreach (TipoDePersonaje item121 in typeof(TipoDePersonaje).GetEnumValoresObject())
					{
						if (Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.TryObtenerDialogoTipoDePersonaje(item121, plural, out var noMutado))
						{
							int num = num2;
							string text15 = num.ToString();
							num = (int)item121;
							list13.Add(("ResDeAgeTipoDePersoEnti_" + text15 + "_" + num, noMutado));
						}
					}
				}
				return list13.ToArray();
			}
			case "MiParteNoConsentidoParaOutfitLocalizadoConMedio(\"naked\")":
			{
				List<(string, string)> list12 = new List<(string, string)>();
				foreach (ParteDelCuerpoHumano item122 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
				{
					DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo5 = RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(item122, usarPrimero: true);
					string text13;
					int num;
					foreach (RestriccionDeEdad item123 in typeof(RestriccionDeEdad).GetEnumValoresObject())
					{
						text13 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo5, item123, Sexo.femenino, item122);
						string item16 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo5.plural, DireccionDeEstimulo.recibida) + " naked " + text13;
						num = (int)item122;
						string text14 = num.ToString();
						num = (int)item123;
						list12.Add(("MiPartNoConsenParaOutfitLocalConMedio_naked_Fem_" + text14 + "_" + num, item16));
					}
					text13 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo5, RestriccionDeEdad.adultos, Sexo.masculino, item122);
					string item17 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo5.plural, DireccionDeEstimulo.recibida) + " naked " + text13;
					num = (int)item122;
					list12.Add(("MiPartNoConsenParaOutfitLocalConMedio_naked_Male_" + num + "_" + 4, item17));
				}
				return list12.ToArray();
			}
			case "MiParteNoConsentidoParaOutfitLocalizadoConMedio(\" bare\")":
			{
				List<(string, string)> list11 = new List<(string, string)>();
				foreach (ParteDelCuerpoHumano item124 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
				{
					DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo4 = RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(item124, usarPrimero: true);
					string text11;
					int num;
					foreach (RestriccionDeEdad item125 in typeof(RestriccionDeEdad).GetEnumValoresObject())
					{
						text11 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo4, item125, Sexo.femenino, item124);
						string item14 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo4.plural, DireccionDeEstimulo.recibida) + "  bare " + text11;
						num = (int)item124;
						string text12 = num.ToString();
						num = (int)item125;
						list11.Add(("MiPartNoConsenParaOutfitLocalConMedio_bare_Fem_" + text12 + "_" + num, item14));
					}
					text11 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo4, RestriccionDeEdad.adultos, Sexo.masculino, item124);
					string item15 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo4.plural, DireccionDeEstimulo.recibida) + "  bare " + text11;
					num = (int)item124;
					list11.Add(("MiPartNoConsenParaOutfitLocalConMedio_bare_Male_" + num + "_" + 4, item15));
				}
				return list11.ToArray();
			}
			case "MiParteNoConsentidoParaOutfitLocalizado()":
			{
				List<(string, string)> list10 = new List<(string, string)>();
				foreach (ParteDelCuerpoHumano item126 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
				{
					DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo3 = RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(item126, usarPrimero: true);
					string text9;
					int num;
					foreach (RestriccionDeEdad item127 in typeof(RestriccionDeEdad).GetEnumValoresObject())
					{
						text9 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo3, item127, Sexo.femenino, item126);
						string item12 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo3.plural, DireccionDeEstimulo.recibida) + " " + text9;
						num = (int)item126;
						string text10 = num.ToString();
						num = (int)item127;
						list10.Add(("MiPartNoConsenParaOutfitLocal_Fem_" + text10 + "_" + num, item12));
					}
					text9 = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo3, RestriccionDeEdad.adultos, Sexo.masculino, item126);
					string item13 = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo3.plural, DireccionDeEstimulo.recibida) + " " + text9;
					num = (int)item126;
					list10.Add(("MiPartNoConsenParaOutfitLocal_Male_" + num + "_" + 4, item13));
				}
				return list10.ToArray();
			}
			case "AccionPresenteRecibidaDialogue()":
			{
				ObtenerDialogosUtil util3 = new ObtenerDialogosUtil();
				List<(string, string)> list8 = new List<(string, string)>();
				for (int m = 0; m < 2; m++)
				{
					bool usaParteEstimulada3 = m == 0;
					for (int n = 0; n < 2; n++)
					{
						string text8 = ((n == 0) ? null : "golpe");
						foreach (TipoDeEstimulo item128 in typeof(TipoDeEstimulo).GetEnumValoresLimpiosObject())
						{
							if (!item128.UsadoPorSMA())
							{
								continue;
							}
							GetPartesCollection(item128, out var parteDelCuerpoHumano9, out var parteQuePuedeEstimular5);
							foreach (ReaccionHumana emocionesUsadasPorDialogo in m_EmocionesUsadasPorDialogos)
							{
								foreach (ParteDelCuerpoHumano item129 in parteDelCuerpoHumano9)
								{
									foreach (ParteQuePuedeEstimular item130 in parteQuePuedeEstimular5)
									{
										if (RegistroDeFuncionesDeAIP2.Pedido.EsValido(emocionesUsadasPorDialogo, item128, item129, item130, text8))
										{
											string item10 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(context, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresente, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresenteConCosaPropia, util3, femCharacter, Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, emocionesUsadasPorDialogo, DireccionDeEstimulo.recibida, item128, usaParteEstimulada3, item129, item130, text8, ignorarRedundancia: true, ignorarContextoErrado: true, RestriccionDeEdad.adultos);
											string[] obj3 = new string[12]
											{
												"AcPreReciDia_",
												m.ToString(),
												"_",
												n.ToString(),
												"_",
												null,
												null,
												null,
												null,
												null,
												null,
												null
											};
											int num = (int)item128;
											obj3[5] = num.ToString();
											obj3[6] = "_";
											num = (int)emocionesUsadasPorDialogo;
											obj3[7] = num.ToString();
											obj3[8] = "_";
											num = (int)item129;
											obj3[9] = num.ToString();
											obj3[10] = "_";
											num = (int)item130;
											obj3[11] = num.ToString();
											list8.Add((string.Concat(obj3), item10));
										}
									}
								}
							}
						}
					}
				}
				return list8.ToArray();
			}
			case "AccionPresenteDadaDialogue()":
			{
				ObtenerDialogosUtil util2 = new ObtenerDialogosUtil();
				List<(string, string)> list6 = new List<(string, string)>();
				for (int k = 0; k < 2; k++)
				{
					bool usaParteEstimulada2 = k == 0;
					for (int l = 0; l < 2; l++)
					{
						string text7 = ((l == 0) ? null : "golpe");
						foreach (TipoDeEstimulo item131 in typeof(TipoDeEstimulo).GetEnumValoresLimpiosObject())
						{
							if (!item131.UsadoPorSMA())
							{
								continue;
							}
							GetPartesCollection(item131, out var parteDelCuerpoHumano7, out var parteQuePuedeEstimular3);
							foreach (ReaccionHumana emocionesUsadasPorDialogo2 in m_EmocionesUsadasPorDialogos)
							{
								foreach (ParteDelCuerpoHumano item132 in parteDelCuerpoHumano7)
								{
									foreach (ParteQuePuedeEstimular item133 in parteQuePuedeEstimular3)
									{
										if (RegistroDeFuncionesDeAIP2.Pedido.EsValido(emocionesUsadasPorDialogo2, item131, item132, item133, text7))
										{
											string item8 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(context, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresente, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresenteConCosaPropia, util2, femCharacter, Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, emocionesUsadasPorDialogo2, DireccionDeEstimulo.dada, item131, usaParteEstimulada2, item132, item133, text7, ignorarRedundancia: true, ignorarContextoErrado: true, RestriccionDeEdad.adultos);
											string[] obj2 = new string[12]
											{
												"AcPreDadaDia_",
												k.ToString(),
												"_",
												l.ToString(),
												"_",
												null,
												null,
												null,
												null,
												null,
												null,
												null
											};
											int num = (int)item131;
											obj2[5] = num.ToString();
											obj2[6] = "_";
											num = (int)emocionesUsadasPorDialogo2;
											obj2[7] = num.ToString();
											obj2[8] = "_";
											num = (int)item132;
											obj2[9] = num.ToString();
											obj2[10] = "_";
											num = (int)item133;
											obj2[11] = num.ToString();
											list6.Add((string.Concat(obj2), item8));
										}
									}
								}
							}
						}
					}
				}
				return list6.ToArray();
			}
			case "AccionPasadoDadaDialogue()":
			{
				ObtenerDialogosUtil util = new ObtenerDialogosUtil();
				List<(string, string)> list4 = new List<(string, string)>();
				for (int i = 0; i < 2; i++)
				{
					bool usaParteEstimulada = i == 0;
					for (int j = 0; j < 2; j++)
					{
						string text4 = ((j == 0) ? null : "golpe");
						foreach (TipoDeEstimulo item134 in typeof(TipoDeEstimulo).GetEnumValoresLimpiosObject())
						{
							if (!item134.UsadoPorSMA())
							{
								continue;
							}
							GetPartesCollection(item134, out var parteDelCuerpoHumano4, out var parteQuePuedeEstimular);
							foreach (ReaccionHumana emocionesUsadasPorDialogo3 in m_EmocionesUsadasPorDialogos)
							{
								foreach (ParteDelCuerpoHumano item135 in parteDelCuerpoHumano4)
								{
									foreach (ParteQuePuedeEstimular item136 in parteQuePuedeEstimular)
									{
										if (RegistroDeFuncionesDeAIP2.Pedido.EsValido(emocionesUsadasPorDialogo3, item134, item135, item136, text4))
										{
											string item5 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(context, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasado, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasadoConCosaPropia, util, femCharacter, Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, emocionesUsadasPorDialogo3, DireccionDeEstimulo.dada, item134, usaParteEstimulada, item135, item136, text4, ignorarRedundancia: true, ignorarContextoErrado: true, RestriccionDeEdad.adultos);
											string[] obj = new string[12]
											{
												"AcPasDadaDia_",
												i.ToString(),
												"_",
												j.ToString(),
												"_",
												null,
												null,
												null,
												null,
												null,
												null,
												null
											};
											int num = (int)item134;
											obj[5] = num.ToString();
											obj[6] = "_";
											num = (int)emocionesUsadasPorDialogo3;
											obj[7] = num.ToString();
											obj[8] = "_";
											num = (int)item135;
											obj[9] = num.ToString();
											obj[10] = "_";
											num = (int)item136;
											obj[11] = num.ToString();
											list4.Add((string.Concat(obj), item5));
										}
									}
								}
							}
						}
					}
				}
				return list4.ToArray();
			}
			case "Actor_BodyPartsDialog(Variable[\"SELECTED_BODYPART\"],\"masculino\")":
			{
				List<(string, string)> list3 = new List<(string, string)>();
				foreach (ParteDelCuerpoHumano item137 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
				{
					if (Singleton<NombresLocalizadosDePartes>.instance.TryObtenerPrimeroPluralDeCurrentLocalization(item137, out var diag2))
					{
						string item4 = RegistroDeFuncionesDeAI.NombreLocalizadoMutadoDeParteDelCuerpoHumano(diag2, RestriccionDeEdad.adultos, Sexo.masculino, item137);
						int num = (int)item137;
						list3.Add(("Actor_BodyPartsDialog_Male_Male_" + num, item4));
					}
				}
				return list3.ToArray();
			}
			case "Conversant_BodyPartsDialog(Variable[\"SELECTED_BODYPART\"],\"masculino\")":
			{
				List<(string, string)> list = new List<(string, string)>();
				foreach (ParteDelCuerpoHumano item138 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
				{
					if (!Singleton<NombresLocalizadosDePartes>.instance.TryObtenerPrimeroPluralDeCurrentLocalization(item138, out var diag))
					{
						continue;
					}
					foreach (RestriccionDeEdad item139 in typeof(RestriccionDeEdad).GetEnumValoresObject())
					{
						string item = RegistroDeFuncionesDeAI.NombreLocalizadoMutadoDeParteDelCuerpoHumano(diag, item139, Sexo.masculino, item138);
						int num = (int)item138;
						string text = num.ToString();
						num = (int)item139;
						list.Add(("Conversant_BodyPartsDialog_Fem_Male_" + text + "_" + num, item));
					}
				}
				return list.ToArray();
			}
			default:
				throw new ArgumentOutOfRangeException(luaCode.ToString());
			}
		}

		private static void GetPartesCollection(TipoDeEstimulo tipoDeEstimulo, out ICollection parteDelCuerpoHumano, out ICollection parteQuePuedeEstimular)
		{
			switch (tipoDeEstimulo)
			{
			case TipoDeEstimulo.tactil:
				parteDelCuerpoHumano = typeof(ParteDelCuerpoHumano).GetEnumValoresObject();
				parteQuePuedeEstimular = ParteQuePuedeEstimularHelper.puedenTocar as ICollection;
				break;
			case TipoDeEstimulo.visual:
				parteDelCuerpoHumano = typeof(ParteDelCuerpoHumano).GetEnumValoresObject();
				parteQuePuedeEstimular = ParteQuePuedeEstimularHelper.puedenVer as ICollection;
				break;
			case TipoDeEstimulo.coital:
				parteDelCuerpoHumano = ParteDelCuerpoHumanoHelper.holes as ICollection;
				parteQuePuedeEstimular = ParteQuePuedeEstimularHelper.puedenPenetrar as ICollection;
				break;
			case TipoDeEstimulo.desvestidura:
				parteDelCuerpoHumano = (from RopaCubre r in typeof(RopaCubre).GetEnumValoresLimpiosObject()
					select r.ParceToParteDelCuerpoHumano()).Distinct().ToArray();
				parteQuePuedeEstimular = ParteQuePuedeEstimularHelper.puedenDesvestir as ICollection;
				break;
			case TipoDeEstimulo.peticionDesvestidura:
				parteDelCuerpoHumano = (from RopaCubre r in typeof(RopaCubre).GetEnumValoresLimpiosObject()
					select r.ParceToParteDelCuerpoHumano()).Distinct().ToArray();
				parteQuePuedeEstimular = ParteQuePuedeEstimularHelper.puedenComunicar as ICollection;
				break;
			case TipoDeEstimulo.ejecucionDePose:
				parteDelCuerpoHumano = typeof(ParteDelCuerpoHumano).GetEnumValoresObject();
				parteQuePuedeEstimular = ParteQuePuedeEstimularHelper.puedenDesvestir as ICollection;
				break;
			case TipoDeEstimulo.peticionEjecucionDePose:
				parteDelCuerpoHumano = typeof(ParteDelCuerpoHumano).GetEnumValoresObject();
				parteQuePuedeEstimular = ParteQuePuedeEstimularHelper.puedenComunicar as ICollection;
				break;
			case TipoDeEstimulo.guiandoBone:
				parteDelCuerpoHumano = ParteDelCuerpoHumanoHelper.partesDeSkeleto as ICollection;
				parteQuePuedeEstimular = ParteQuePuedeEstimularHelper.puedenDesvestir as ICollection;
				break;
			case TipoDeEstimulo.manipulandoBone:
				parteDelCuerpoHumano = ParteDelCuerpoHumanoHelper.partesDeSkeleto as ICollection;
				parteQuePuedeEstimular = ParteQuePuedeEstimularHelper.puedenManipular as ICollection;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
			}
		}

		private IEnumerator FindLuaCode()
		{
			HashSet<string> tiposDeLuaCode = new HashSet<string>();
			HashSet<string> tiposDeVarCode = new HashSet<string>();
			int cantidadSinCode = 0;
			int cantidadCon1Code = 0;
			int cantidadCon2Code = 0;
			int cantidadCon3Code = 0;
			int cantidadConMasDe3Code = 0;
			List<string> entrysCon3Plus = new List<string>();
			foreach (DialogueDatabase database in databases)
			{
				foreach (Conversation conversation in database.conversations)
				{
					foreach (DialogueEntry dialogueEntry in conversation.dialogueEntries)
					{
						Field field = dialogueEntry.fields.FirstOrDefault((Field f) => f.title == "Dialogue Text");
						Field field2 = dialogueEntry.fields.FirstOrDefault((Field f) => f.title == "Menu Text");
						if (!string.IsNullOrEmpty(field.value))
						{
							MatchCollection matchCollection = Regex.Matches(field.value, "\\[\\s*lua\\(\\s*(.*?)\\s*\\)\\s*\\]");
							MatchCollection matchCollection2 = Regex.Matches(field.value, "\\[\\s*lua\\(\\s*.*?\\s*\\)\\s*\\]|Variable\\[\\s*\"(.*?)\"\\s*\\]");
							int num = 0;
							if (matchCollection.Count > 0)
							{
								Debug.Log("lua en: " + conversation.Title + "." + dialogueEntry.id + ":\n dialogo: " + field.value);
								foreach (Match item in matchCollection)
								{
									foreach (Group group in item.Groups)
									{
										Debug.LogWarning(group.Value);
									}
									tiposDeLuaCode.Add(item.Groups[1].Value);
								}
							}
							if (matchCollection2.Count > 0)
							{
								Debug.Log("var en: " + conversation.Title + "." + dialogueEntry.id + ":\n dialogo: " + field.value);
								foreach (Match item2 in matchCollection2)
								{
									if (item2.Groups[1].Success)
									{
										num++;
										Debug.LogWarning(item2.Groups[1].Value);
										tiposDeVarCode.Add(item2.Groups[1].Value);
									}
								}
							}
							switch (matchCollection.Count + num)
							{
							case 0:
								cantidadSinCode++;
								break;
							case 1:
								cantidadCon1Code++;
								break;
							case 2:
								cantidadCon2Code++;
								break;
							case 3:
								cantidadCon3Code++;
								entrysCon3Plus.Add(conversation.Title + "." + dialogueEntry.id);
								break;
							default:
								cantidadConMasDe3Code++;
								entrysCon3Plus.Add(conversation.Title + "." + dialogueEntry.id);
								break;
							}
						}
						if (string.IsNullOrEmpty(field2.value))
						{
							continue;
						}
						MatchCollection matchCollection3 = Regex.Matches(field2.value, "\\[\\s*lua\\(\\s*(.*?)\\s*\\)\\s*\\]");
						MatchCollection matchCollection4 = Regex.Matches(field2.value, "\\[\\s*lua\\(\\s*.*?\\s*\\)\\s*\\]|Variable\\[\\s*\"(.*?)\"\\s*\\]");
						int num2 = 0;
						if (matchCollection3.Count > 0)
						{
							Debug.Log("lua en: " + conversation.Title + "." + dialogueEntry.id + ":\n dialogo: " + field2.value);
							foreach (Match item3 in matchCollection3)
							{
								foreach (Group group2 in item3.Groups)
								{
									Debug.LogWarning(group2.Value);
								}
								tiposDeLuaCode.Add(item3.Groups[1].Value);
							}
						}
						if (matchCollection4.Count > 0)
						{
							Debug.Log("var en: " + conversation.Title + "." + dialogueEntry.id + ":\n dialogo: " + field2.value);
							foreach (Match item4 in matchCollection4)
							{
								if (item4.Groups[1].Success)
								{
									num2++;
									Debug.LogWarning(item4.Groups[1].Value);
									tiposDeVarCode.Add(item4.Groups[1].Value);
								}
							}
						}
						switch (matchCollection3.Count + num2)
						{
						case 0:
							cantidadSinCode++;
							break;
						case 1:
							cantidadCon1Code++;
							break;
						case 2:
							cantidadCon2Code++;
							break;
						case 3:
							cantidadCon3Code++;
							entrysCon3Plus.Add(conversation.Title + "." + dialogueEntry.id);
							break;
						default:
							cantidadConMasDe3Code++;
							entrysCon3Plus.Add(conversation.Title + "." + dialogueEntry.id);
							break;
						}
					}
					yield return null;
				}
			}
			Debug.Log("LUA CODE:\n" + string.Join("\n", tiposDeLuaCode));
			Debug.Log("VAR CODE:\n" + string.Join("\n", tiposDeVarCode));
			Debug.Log("Luas por dialogos:\ncon 0: " + cantidadSinCode + "\ncon 1: " + cantidadCon1Code + "\ncon 2: " + cantidadCon2Code + "\ncon 3: " + cantidadCon3Code + "\ncon mas: " + cantidadConMasDe3Code + "\n");
			Debug.Log("Luas fuera de rango Incompatibles con traduccion:\n" + string.Join("\n", entrysCon3Plus));
			Debug.Log("Completed");
		}

		private IEnumerator CheckFieldsLocalzation()
		{
			foreach (DialogueDatabase database in databases)
			{
				bool saveDb = false;
				foreach (Conversation conversation in database.conversations)
				{
					foreach (DialogueEntry dialogueEntry in conversation.dialogueEntries)
					{
						bool flag = dialogueEntry.fields.FirstOrDefault((Field f) => f.type == FieldType.Localization) != null;
						Field field = dialogueEntry.fields.FirstOrDefault((Field f) => f.title == "US");
						Field field2 = dialogueEntry.fields.FirstOrDefault((Field f) => f.title == "Dialogue Text US");
						Field field3 = dialogueEntry.fields.FirstOrDefault((Field f) => f.title == "Menu Text US");
						if (!flag && field == null && field2 == null && field3 == null)
						{
							continue;
						}
						Field field4 = dialogueEntry.fields.FirstOrDefault((Field f) => f.title == "Dialogue Text");
						Field field5 = dialogueEntry.fields.FirstOrDefault((Field f) => f.title == "Menu Text");
						string text = field?.value ?? field2?.value ?? string.Empty;
						string text2 = field3?.value ?? string.Empty;
						Debug.LogWarning("Probelma en: " + conversation.Title + "." + dialogueEntry.id + ":\n tiene localizacion? " + flag + " tiene diagUS? " + (field != null || field2 != null) + " tiene menuUS? " + (field3 != null) + " Dialogue es diferente en localization?" + (text != field4.value) + " Menu es diferente en localization?" + (text2 != field5.value));
						if (!string.IsNullOrWhiteSpace(text) && string.IsNullOrWhiteSpace(field4.value))
						{
							field4.value = text;
							Debug.Log("Fixed dialogue en: " + conversation.Title + "." + dialogueEntry.id + ":\n antes: " + field4.value + " ahora: " + text);
							saveDb = true;
						}
						if (!string.IsNullOrWhiteSpace(text2) && string.IsNullOrWhiteSpace(field5.value))
						{
							field5.value = text2;
							Debug.Log("Fixed menu en: " + conversation.Title + "." + dialogueEntry.id + ":\n antes: " + field5.value + " ahora: " + text2);
							saveDb = true;
						}
						if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(field4.value) && text == field4.value)
						{
							if (field != null)
							{
								dialogueEntry.fields.Remove(field);
								Debug.Log("Fixed dialogue en: " + conversation.Title + "." + dialogueEntry.id + ":\n removed field: " + field.title);
							}
							if (field2 != null)
							{
								dialogueEntry.fields.Remove(field2);
								Debug.Log("Fixed dialogue en: " + conversation.Title + "." + dialogueEntry.id + ":\n removed field: " + field2.title);
							}
							saveDb = true;
						}
						if (!string.IsNullOrWhiteSpace(text2) && !string.IsNullOrWhiteSpace(field5.value) && text2 == field5.value)
						{
							if (field3 != null)
							{
								dialogueEntry.fields.Remove(field3);
								Debug.Log("Fixed dialogue en: " + conversation.Title + "." + dialogueEntry.id + ":\n removed field: " + field3.title);
							}
							saveDb = true;
						}
						if (string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(field4.value))
						{
							if (field != null)
							{
								dialogueEntry.fields.Remove(field);
								Debug.Log("Fixed dialogue en: " + conversation.Title + "." + dialogueEntry.id + ":\n removed field: " + field.title);
							}
							if (field2 != null)
							{
								dialogueEntry.fields.Remove(field2);
								Debug.Log("Fixed dialogue en: " + conversation.Title + "." + dialogueEntry.id + ":\n removed field: " + field2.title);
							}
							saveDb = true;
						}
						if (string.IsNullOrWhiteSpace(text2) && !string.IsNullOrWhiteSpace(field5.value))
						{
							if (field3 != null)
							{
								dialogueEntry.fields.Remove(field3);
								Debug.Log("Fixed dialogue en: " + conversation.Title + "." + dialogueEntry.id + ":\n removed field: " + field3.title);
							}
							saveDb = true;
						}
						if (!string.IsNullOrWhiteSpace(text))
						{
							field4.value = text;
							Debug.Log("Fixed dialogue en: " + conversation.Title + "." + dialogueEntry.id + ":\n antes: " + field4.value + " ahora: " + text);
							if (field != null)
							{
								field.value = string.Empty;
							}
							if (field2 != null)
							{
								field2.value = string.Empty;
							}
							saveDb = true;
						}
						if (!string.IsNullOrWhiteSpace(text2))
						{
							field5.value = text2;
							Debug.Log("Fixed menu en: " + conversation.Title + "." + dialogueEntry.id + ":\n antes: " + field5.value + " ahora: " + text2);
							if (field3 != null)
							{
								field3.value = string.Empty;
							}
							saveDb = true;
						}
					}
					yield return null;
				}
				_ = saveDb;
			}
			Debug.Log("Conpleted");
		}

		private void AddAllDatabasesInFolder(string folderPath, bool recursive)
		{
		}
	}
}
