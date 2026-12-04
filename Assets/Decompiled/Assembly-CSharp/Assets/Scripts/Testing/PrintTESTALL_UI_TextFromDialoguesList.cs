using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Assets._ReusableScripts;

namespace Assets.Scripts.Testing
{
	public class PrintTESTALL_UI_TextFromDialoguesList : AplicableBehaviour
	{
		public class LocalizationEntry
		{
			public string TypeName = "ND";

			public string MemberName = "ND";

			public string AttributeType = "ND";

			public string texto;

			public string GetID()
			{
				return GetID(texto);
			}

			public static string GetID(string text)
			{
				text = text.RemoveContextMarkers();
				return text.CreatePrefix() + "_" + text.ToHashHexa();
			}
		}

		public readonly string pathExport = Path.Combine("DEBUG_PRINT", "UIText");

		public const string oriName = "UIPares.txt";

		public List<string> Forzar = new List<string>
		{
			"Items", "Dispatch her«send»", "Are you sure you want to dispatch her to this other agency?", "Beneficial", "Unproductive", "Make sure she has these qualities before sending her to this agency.", "Ensure that she does not have these flaws at all.", "Requirements", "Default Payment: {0} Relationship Bonuses: <color=#{1}>{2}</color>", "Session Failed",
			"Session Succeeded", "Total Income", "Exp Gain", "Total Exp", "Activity Exp Gain", "Activity Total Exp", "Modeling Exp Gain", "Modeling Total Exp", "«her vocation»Model", "«in Game»Player",
			"Activity Exp", "Modeling Exp", "Management Exp", "Fatigue", "Fatigue Gain", "Total Fatigue", "«his vocation»Model Management Exp", "Expense Obligations", "Rent Expense", "Talent Salaries",
			"Total", "Earnings", "Expenses", "New Office", "There are no more offices available for rent.", "Do you want to transfer operations to this new office space?", "You’ve successfully moved to your new office location.", "Female", "None", "Deactivating High Heels...",
			"Known", "Points Added", "gain", "then«after»", "gain Interval Expand", "gain Interval Increase", "Forgotten", "Minimum", "toward", "Exertion Sensitivity",
			"Custom Poses", "Please ensure that the custom pose is activated before attempting to save it.", "Save Model mode has been activated.", "Save Pose mode has been activated.", "Save Outfit mode has been activated.", "Save Facial Gestures mode has been activated.", "Save Makeover mode has been activated.", "Phone Camera", "Invalid Pose File", "Phase Ended",
			"Please go to campaign info and click go next phase.", "Campaign Ended", "Please end the campaign and start a new one if you want to.", "Insufficient Funds", "Buff Added", "Buff Applied", "Buff Removed", "Custom Outfit", "Invalid Outfit File", "Missing Asset",
			"Clothing with ID:", "has not loaded into the game.", "Version:", "From:", "It is recommended that you load and save the following profile to keep it up to date", "Objective Completed", "Custom Gesture", "Invalid Gesture File", "Account Balance", "Your bank account balance has changed to",
			"Inbox", "There is a new message in your inbox.", "A new campaign was launched.", "A new campaign phase started.", "Talent Deployment", "Talent Assignments", "Please select a model first.", "Please select a job first.", "The model's career choices in modeling are inappropriate for this job. Talk to her about it.", "No Incomes Found.",
			"Please select a valid Lvl first.", "No Income for Selected level Found.", "Can I«do»", "Accept", "Sit Down", "Get Up", "Chat", "«do»Say Hello", "You Look...", "What Are Your Preferences?",
			"Let's Do Some Posing...", "Let's Do Some Lingerie Modeling...", "Let's Do Some Erotic Modeling...", "Tip Her«money»", "Need More Money?", "Pay Her For Oral Sex", "Pay Her For Sex", "Pay Her For Anal Sex", "Cheat: Caresses", "Cheat: Intercouse«sex»",
			"Cheat: Tipping«touch»", "Cheat: Humping«touch»", "Cheat: Cumming«semen»", "Massage Shoulders", "Massage feet", "Expressions", "Custom«assets»", "Built In«assets»", "Load", "Guide Her«body»",
			"Look At«me»", "«Look At»Me", "«Look At»Away", "Poses", "Relax", "«do»Hand job", "Stop", "«do it»Faster", "«do it»Slower", "Let me see your...«body»",
			"Take off your...«clothing»", "Change«clothing»", "Put these cheap clothes on.", "Put these clothes on.", "Put these exclusive clothes on.", "Get Naked", "Makeover", "Modeling", "Servicing", "Outfit",
			"Caress... (Beta)", "Poke... (Beta)", "Caress...", "Poke...", "Consensual Caresses", "Consensual Intercouse", "Consensual Tipping", "Consensual Humping", "Consensual Cumming", "«go to: move to this location»Turn around",
			"«go to: move to this location»PatientCambiarRopa", "«go to: move to this location»WelcomeClient", "«go to: move to this location»trash can", "«go to: move to this location»---", "«go to: move to this location»wall", "«go to: move to this location»Calf", "«go to: move to this location»Legs", "«go to: move to this location»desk side", "«go to: move to this location»Off Female", "«go to: move to this location»WelcomePatient",
			"«go to: move to this location»FemaleOffPosition", "«go to: move to this location»MaleOffPosition", "«go to: move to this location»Groin", "«go to: move to this location»desk right", "«go to: move to this location»back of the sofa", "«go to: move to this location»HandJob", "«go to: move to this location»sofa", "«go to: move to this location»Exam Chair", "«go to: move to this location»sofa side", "«go to: move to this location»Chair",
			"«go to: move to this location»desk", "«go to: move to this location»Exam Table", "«go to: move to this location»WelcomeMedic", "«go to: move to this location»light", "«go to: move to this location»OnFemaleSex.Inv", "«go to: move to this location»back of the office", "«go to: move to this location»WelcomeWorker", "«go to: move to this location»Off Male", "«go to: move to this location»Chest", "«go to: move to this location»Abs",
			"«go to: move to this location»On Male", "«go to: move to this location»OnFemaleSex", "«go to: move to this location»Camera", "«go to: move to this location»Shoulders", "«go to: move to this location»platform", "«go to: move to this location»desk left", "«go to: move to this location»OnFemaleOral", "«pose: do this body position»lean against the wall", "«pose: do this body position»stop leaning against the wall", "«pose: do this body position»spread my legs against the desk",
			"«pose: do this body position»get down", "«pose: do this body position»spread your legs against the desk", "«pose: do this body position»spread my legs against the wall", "«pose: do this body position»spread your legs against the wall", "«pose: do this body position»rest on the desk", "«pose: do this body position»get up", "«pose: do this body position»lie on the desk", "«pose: do this body position»lie on my side", "«pose: do this body position»lie on your side on the desk", "«pose: do this body position»bend against the wall",
			"«pose: do this body position»lie on the sofa", "«pose: do this body position»kneel", "«pose: do this body position»get on your knees", "«pose: do this body position»lean forward", "«pose: do this body position»unbend", "«pose: do this body position»go on all fours", "«pose: do this body position»go on all fours on the sofa with legs spread", "«pose: do this body position»rise my legs up", "«pose: do this body position»rise your legs up", "«pose: do this body position»lie down on the floor",
			"«pose: do this body position»go on all fours on the sofa with legs together", "«pose: do this body position»do that", "«pose: do this body position»relax", "«pose: do this body position»do this", "«pose: do this body position»sit down", "«pose: do this body position»sit on the ground", "«pose: do this body position»bend forward", "Use", "End interview", "Control Lights ",
			"Control Lights", "Desk", "«press»to interact", "«her status»New", "Insufficient Funds", "Hospitality Costs", "Name", "name", "«her»Salary", "«her»salary",
			"«her»Commission", "«her»commission", "«her»Fatigue", "«her»fatigue", "«she»Interested", "«she»Not Interested", "None", "«her»Interests", "«her»Modeling Requirement", "None.",
			"«her vocation»Be a Model.", "«her vocation»Be a Lingerie Model.", "«her vocation»Be an Erotic Model.", "«her»Interest Requirement", "«her vocation»Companion Services (Non-Sexual).", "«her vocation»Girlfriend Services (Softcore).", "«her vocation»Escort Services (Explicit).", "«scene is»Cleared", "«scene is»Pending", "Description",
			"«email: body fragment»Requirements are not met. Try persuading her to switch modeling type, or have her work on the required job or activity until she reaches the required level. If she is not interested in this type of work, nothing can be done.", "Income", "«email: body fragment, talking about her»Warning: The more often you use the same job or activity with the same model, the worse its financial value becomes. The value returns to normal every weekend.", "«body part: anatomical»Height", "«body part: anatomical»Chest", "«body part: anatomical»Waist", "«body part: anatomical»Hips", "«email: body fragment»You'll have to pay", "«email: body fragment, payment»per week.", "«Req. means requirement»Favorability Req.",
			"«Req. means requirement»Req. Modeling lvl 1", "«Req. means requirement»Req. Modeling lvl 2", "«Req. means requirement»Req. Modeling lvl 3", "«Req. means requirement»Req. Modeling lvl 4", "«Req. means requirement»Req. Spa lvl 1", "«Req. means requirement»Req. Spa lvl 2", "«Req. means requirement»Req. Spa lvl 3", "And", "and", "«she»Must be hired.",
			"«she»Must finish other massage requests.", "Pending...", "Done.", "«she»Must be sitting.", "«amount»Very Low", "«amount»Low", "«amount»Avarage", "«amount»High", "«amount»Very High", "Under Development",
			"«breast size»Cup", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday", "«body part: anatomical»breast", "«body part: anatomical»Breast",
			"Current Exp", "«email: body fragment, talking about to him»Model Lvl Up Notice:", "«email: body fragment, talking about to him»Dear", "«email: body fragment, talking about to him»I hope this message finds you well.", "«email: body fragment, talking about her»We're pleased to inform you that our model", "«email: body fragment, talking about her»has shown remarkable development in her professional performance.", "«email: body fragment, talking to him»Best regards,", "The score for attributes:", "Height", "Body",
			"The score for attributes:", "Body Fat Percentage.", "Rib cage thickness. ", "Skin", "The score for attributes:", "Skin color.", "Skin roughness.", "Skin glossiness.", "Amount of makeup. (cake face)", "Hair",
			"The score for attributes:", "Hair color.", "Hair curls.", "Hair volume.", "Pubic Hair color.", "Pubic Hair density.", "Head", "The score for attributes:", "Head size.", "Neck thickness.",
			"Neck length.", "Forehead shape.", "Face", "The score for attributes:", "Face shape.", "Facial aging.", "Cheek shape.", "Chin shape.", "Jaw shape.", "Eyebrow color.",
			"Eyebrow shape.", "Eyes", "The score for attributes:", "Eye size.", "Eye position.", "Eye shape.", "Eyelid shape.", "Iris size.", "Iris type.", "Iris color.",
			"Eyelash shape.", "Nose", "The score for attributes:", "Nose size.", "Nose position.", "Nose shape.", "Nostril size.", "Nostril shape.", "Septum shape.", "Mouth",
			"The score for attributes:", "Mouth size.", "Mouth shape.", "Lips size.", "Lips shape.", "Lips roughness.", "Lip groove shape.", "Lipstick color.", "Lipstick gloss.", "Breasts",
			"The score for attributes:", "Breasts size.", "Breasts position.", "Breasts shape.", "Breasts sagginess.", "Nipple size.", "Nipple color.", "Nipple roughness .", "Arms", "The score for attributes:",
			"Arms thickness.", "Forearms thickness.", "Hands size.", "Fingers position .", "Waist-Hip", "The score for attributes:", "Waist thickness.", "Hips shape.", "Hips thickness.", "Crotch",
			"The score for attributes:", "Thigh gap.", "Vagina size.", "Vagina position.", "Vagina shape.", "Vagina skin roughness.", "Vagina skin color.", "Vagina hole initial capacity.", "Buttocks", "The score for attributes:",
			"Butt size.", "Butt shape.", "Butt sagging .", "Anus butt gap.", "Anus size.", "Anus position.", "Anus shape.", "Anus skin color.", "Anus skin roughness.", "Anus hole initial capacity.",
			"Legs", "The score for attributes:", "Thigh thickness.", "Calf thickness.", "Feet size .", "Anger Management", "The score for attributes:", "Anger Gain.", "(All interactions)", "Anger Gain",
			"vs Horniness.", "Favorability", "by hero's Appearance / Responses.", "Pain Tolerance", "The score for attributes:", "Pain Gain.", "(All interactions)", "Pain Gain", "Modifiers for each Body Part.", "Pain Gain",
			"vs Pleasure.", "Pain Gain", "vs Horniness.", "Horniness", "The score for attributes:", "Pleasure Gain.", "(All interactions)", "Favorability Gain.", "Max Pleasure", "for each Body Part.",
			"Max Pleasure", "for each Body Part vs Horniness(emotion).", "Favorability Requirement", "(Looking at Hero's Body) for each Body Part.", "Favorability Requirement", "(Fondling) for each Body Part.", "Favorability Requirement", "(Forcing Undress).", "Favorability Requirement", "(Forcing Pose).",
			"Favorability Requirement", "(Sex) for each \"Body Part\".", "Favorability Requirement", "vs Horniness.", "Exhibitionism", "The score for attributes:", "Favorability Requirement", "(Being Watched by Hero) for each Body Part.", "Favorability Requirement", "(Asking Undress).",
			"Favorability Requirement", "(Asking Pose).", "Servicing", "The score for attributes:", "Desire Initial:", "Oral, Vaginal, Anal.", "Desire Gain:", "Oral, Vaginal, Anal.", "Desire Gain by each Stimulus Type:", "Oral, Vaginal, Anal.",
			"Ignoring her looks:", "Do you think she is fit for a \"modeling\" career?", "- Minor aspects of the personality, such as rudeness, submission, etc.", "Models are automatically rated based on the Profile used for the Campaign. You can optionally override any of the ratings assigned by the system.", "Good Rating Practices:", "-ONE is not the minimum rating. ZERO is the minimum rating. Use ZERO for traits that you do NOT want to encourage in future generations.", "-Only give ratings above ZERO to traits that you want to encourage in future generations.", "-Use a rating of 10 for traits that you consider ideal or that you would like to strongly encourage.", "Bad Rating Practices:", "-Giving high ratings to traits that do not meet your criteria simply to avoid giving a low score.",
			"-Giving a low rating to a trait that actually meets your criteria. Ex:", "\"She has a trait I like, but I will give it a zero because I dislike another trait.\"", "-Giving ratings of one or two to traits that you do not actually want to encourage. Ex:", "\"I don't particularly like this trait, but I will give it a two instead of a zero.\"", "Create or load a profile for the upcoming campaign; the higher the campaign tier, the closer the models will resemble the profile.", "She understands that she will be photographed.", "She can be promoted to Professional Model. Once promoted, she will pose for the camera.", "She can be promoted to Lingerie Model. Once promoted, she will pose for the camera in underwear and lingerie.", "She can be promoted to Erotic Model. Once promoted, she will pose for the camera in suggestive poses without clothing.", "«her vocation»Promotional Model",
			"«her vocation»Professional Model", "«her vocation»Lingerie Model", "«her vocation»Erotic Model", "Let's Practice«modeling»", "Resume Practice«modeling»", "Update Portrait«modeling»", "Better salaries and commissions are negotiable at higher levels, and there is a higher chance that a model will be referred to another agency."
		};

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Print UI",
				playTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Log AllGotos (TODAS scenas de logic deben estar abiertas)",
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
				text = "Log All Poses (TODAS scenas de logic deben estar abiertas)",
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
				text = "Log All Usables (TODAS scenas deben estar abiertas)",
				playTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar5()
		{
			base.OnAplicar4();
		}

		private IEnumerator PrintUI()
		{
			yield break;
		}

		private static void AddLocalizationEntry(List<LocalizationEntry> result, string typeName, string memberName, string attributeType, string text)
		{
			if (!string.IsNullOrEmpty(text))
			{
				result.Add(new LocalizationEntry
				{
					TypeName = typeName,
					MemberName = memberName,
					AttributeType = attributeType,
					texto = text
				});
			}
		}

		private static void AddLocalizationAttributes<T>(List<LocalizationEntry> result, string typeName, string memberName, MemberInfo member, Func<T, string> getText) where T : Attribute
		{
			foreach (T customAttribute in member.GetCustomAttributes<T>(inherit: true))
			{
				AddLocalizationEntry(result, typeName, memberName, customAttribute.GetType().Name, getText(customAttribute));
			}
		}
	}
}
