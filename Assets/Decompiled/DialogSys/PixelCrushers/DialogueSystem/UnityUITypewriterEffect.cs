using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/unity_u_i_dialogue_u_i.html#unityUIDialogueUITypewriterEffect")]
	[AddComponentMenu("Dialogue System/UI/Unity UI/Effects/Unity UI Typewriter Effect")]
	[DisallowMultipleComponent]
	public class UnityUITypewriterEffect : MonoBehaviour
	{
		[Serializable]
		public class AutoScrollSettings
		{
			[Tooltip("Automatically scroll to bottom of scroll rect. Useful for long text. Works best with left justification. Make sure the text has a Content Size Fitter.")]
			public bool autoScrollEnabled;

			public ScrollRect scrollRect;

			[Tooltip("If assigned, the Scrollbar Enabler will be updated with each character to determine if it needs to show the scrollbar.")]
			public UnityUIScrollbarEnabler scrollbarEnabler;

			[Tooltip("If assigned, this should be a copy of the Text component on this typewriter effect. The Sizer Text should have a Content Size Fitter, but the typewriter Text component should not. Make the Sizer Text a parent of the typewriter Text component.")]
			public Text sizerText;
		}

		private enum TokenType
		{
			Character,
			BoldOpen,
			BoldClose,
			ItalicOpen,
			ItalicClose,
			ColorOpen,
			ColorClose,
			SizeOpen,
			SizeClose,
			Quad,
			Pause,
			InstantOpen,
			InstantClose
		}

		private class Token
		{
			public TokenType tokenType;

			public char character;

			public string code;

			public float duration;

			public Token(TokenType tokenType, char character, string code, float duration)
			{
				this.tokenType = tokenType;
				this.character = character;
				this.code = code;
				this.duration = duration;
			}
		}

		[Tooltip("Tick for right-to-left text such as Arabic.")]
		public bool rightToLeft;

		[Tooltip("How fast to type. This is separate from Dialogue Manager > Subtitle Settings > Chars Per Second.")]
		public float charactersPerSecond = 50f;

		[Tooltip("Optional audio clip to play with each character.")]
		public AudioClip audioClip;

		[Tooltip("If specified, randomly use these clips or the main Audio Clip.")]
		public AudioClip[] alternateAudioClips = new AudioClip[0];

		[Tooltip("Optional audio source through which to play the clip.")]
		public AudioSource audioSource;

		[Tooltip("If audio clip is still playing from previous character, stop and restart it when typing next character.")]
		public bool interruptAudioClip;

		[Tooltip("Don't play audio on these characters.")]
		public string silentCharacters = string.Empty;

		[Tooltip("Duration to pause on when text contains '\\.'")]
		public float fullPauseDuration = 1f;

		[Tooltip("Duration to pause when text contains '\\,'")]
		public float quarterPauseDuration = 0.25f;

		[Tooltip("Ensure this GameObject has only one typewriter effect.")]
		public bool removeDuplicateTypewriterEffects = true;

		[Tooltip("Play using the current text content whenever component is enabled.")]
		public bool playOnEnable = true;

		[Tooltip("Wait one frame to allow layout elements to setup first.")]
		public bool waitOneFrameBeforeStarting;

		public AutoScrollSettings autoScrollSettings = new AutoScrollSettings();

		public UnityEvent onBegin = new UnityEvent();

		public UnityEvent onCharacter = new UnityEvent();

		public UnityEvent onEnd = new UnityEvent();

		private const string RichTextBoldOpen = "<b>";

		private const string RichTextBoldClose = "</b>";

		private const string RichTextItalicOpen = "<i>";

		private const string RichTextItalicClose = "</i>";

		private const string RichTextColorOpenPrefix = "<color=";

		private const string RichTextColorClose = "</color>";

		private const string RichTextSizeOpenPrefix = "<size=";

		private const string RichTextSizeClose = "</size>";

		private const string QuadPrefix = "<quad ";

		private const string RPGMakerCodeQuarterPause = "\\,";

		private const string RPGMakerCodeFullPause = "\\.";

		private const string RPGMakerCodeSkipToEnd = "\\^";

		private const string RPGMakerCodeInstantOpen = "\\>";

		private const string RPGMakerCodeInstantClose = "\\<";

		private Text control;

		private bool started;

		private bool paused;

		private string original;

		private Coroutine typewriterCoroutine;

		private MonoBehaviour coroutineController;

		private StringBuilder current;

		private List<TokenType> openTokenTypes;

		private List<Token> tokens;

		private int MaxSafeguard = 16384;

		public bool IsPlaying => typewriterCoroutine != null;

		public void Awake()
		{
			control = GetComponent<Text>();
			if (removeDuplicateTypewriterEffects)
			{
				RemoveIfDuplicate();
			}
			if (audioSource == null)
			{
				audioSource = GetComponent<AudioSource>();
			}
			if (audioSource == null && (audioClip != null || (alternateAudioClips != null && alternateAudioClips.Length != 0)))
			{
				audioSource = base.gameObject.AddComponent<AudioSource>();
				audioSource.playOnAwake = false;
				audioSource.panStereo = 0f;
			}
		}

		private void RemoveIfDuplicate()
		{
			UnityUITypewriterEffect[] components = GetComponents<UnityUITypewriterEffect>();
			if (components.Length <= 1)
			{
				return;
			}
			UnityUITypewriterEffect unityUITypewriterEffect = components[0];
			for (int i = 1; i < components.Length; i++)
			{
				if (components[i].GetInstanceID() < unityUITypewriterEffect.GetInstanceID())
				{
					unityUITypewriterEffect = components[i];
				}
			}
			for (int j = 0; j < components.Length; j++)
			{
				if (components[j] != unityUITypewriterEffect)
				{
					UnityEngine.Object.Destroy(components[j]);
				}
			}
		}

		public void Start()
		{
			if (control != null)
			{
				control.supportRichText = true;
			}
			if (!IsPlaying && playOnEnable)
			{
				original = null;
				StopTypewriterCoroutine();
				StartTypewriterCoroutine();
			}
			started = true;
		}

		public void OnEnable()
		{
			if (!IsPlaying && playOnEnable && started)
			{
				original = null;
				StopTypewriterCoroutine();
				StartTypewriterCoroutine();
			}
		}

		public void OnDisable()
		{
			Stop();
		}

		public void Pause()
		{
			paused = true;
		}

		public void Unpause()
		{
			paused = false;
		}

		public void PlayText(string text)
		{
			StopTypewriterCoroutine();
			original = text;
			StartTypewriterCoroutine();
		}

		private void StartTypewriterCoroutine()
		{
			if (coroutineController == null || !coroutineController.gameObject.activeInHierarchy)
			{
				MonoBehaviour monoBehaviour = GetComponentInParent<UnityUIDialogueUI>();
				if (monoBehaviour == null)
				{
					monoBehaviour = DialogueManager.Instance;
				}
				coroutineController = monoBehaviour;
			}
			typewriterCoroutine = coroutineController.StartCoroutine(Play());
		}

		public IEnumerator Play()
		{
			if (control != null && charactersPerSecond > 0f)
			{
				InitAutoScroll();
				if (waitOneFrameBeforeStarting)
				{
					yield return null;
				}
				if (audioSource != null)
				{
					audioSource.clip = audioClip;
				}
				onBegin.Invoke();
				paused = false;
				float delay = 1f / charactersPerSecond;
				float lastTime = DialogueTime.time;
				float elapsed = 0f;
				int charactersTyped = 0;
				if (original == null)
				{
					original = control.text;
				}
				tokens = Tokenize(original);
				openTokenTypes = new List<TokenType>();
				current = new StringBuilder();
				while (tokens.Count > 0)
				{
					if (!paused)
					{
						float num = DialogueTime.time - lastTime;
						elapsed += num;
						float goal = elapsed * charactersPerSecond;
						bool flag = false;
						while (((float)charactersTyped < goal || flag) && tokens.Count > 0)
						{
							Token nextToken = GetNextToken(tokens);
							switch (nextToken.tokenType)
							{
							case TokenType.Character:
								if (rightToLeft)
								{
									current.Insert(0, nextToken.character);
								}
								else
								{
									current.Append(nextToken.character);
								}
								if (!IsSilentCharacter(nextToken.character))
								{
									PlayCharacterAudio();
								}
								onCharacter.Invoke();
								charactersTyped++;
								break;
							case TokenType.BoldOpen:
							case TokenType.ItalicOpen:
							case TokenType.ColorOpen:
							case TokenType.SizeOpen:
								OpenRichText(current, nextToken, openTokenTypes);
								break;
							case TokenType.BoldClose:
							case TokenType.ItalicClose:
							case TokenType.ColorClose:
							case TokenType.SizeClose:
								CloseRichText(current, nextToken, openTokenTypes);
								break;
							case TokenType.Quad:
								current.Append(nextToken.code);
								break;
							case TokenType.Pause:
							{
								control.text = GetCurrentText(current, openTokenTypes, tokens);
								paused = true;
								float continueTime = DialogueTime.time + nextToken.duration;
								int pauseSafeguard = 0;
								while (DialogueTime.time < continueTime && pauseSafeguard < 999)
								{
									pauseSafeguard++;
									yield return null;
								}
								paused = false;
								break;
							}
							case TokenType.InstantOpen:
								AddInstantText(current, openTokenTypes, tokens);
								break;
							}
							flag = tokens.Count > 0 && tokens[0].tokenType != TokenType.Character;
						}
					}
					control.text = GetCurrentText(current, openTokenTypes, tokens);
					HandleAutoScroll();
					lastTime = DialogueTime.time;
					float delayTime = DialogueTime.time + delay;
					int delaySafeguard = 0;
					while (DialogueTime.time < delayTime && delaySafeguard < 999)
					{
						delaySafeguard++;
						yield return null;
					}
				}
			}
			Stop();
		}

		private void PlayCharacterAudio()
		{
			if (this.audioClip == null || audioSource == null)
			{
				return;
			}
			AudioClip audioClip = null;
			if (alternateAudioClips != null && alternateAudioClips.Length != 0)
			{
				int num = UnityEngine.Random.Range(0, alternateAudioClips.Length + 1);
				audioClip = ((num < alternateAudioClips.Length) ? alternateAudioClips[num] : this.audioClip);
			}
			if (interruptAudioClip)
			{
				if (audioSource.isPlaying)
				{
					audioSource.Stop();
				}
				if (audioClip != null)
				{
					audioSource.clip = audioClip;
				}
				audioSource.Play();
			}
			else if (!audioSource.isPlaying)
			{
				if (audioClip != null)
				{
					audioSource.clip = audioClip;
				}
				audioSource.Play();
			}
		}

		private bool IsSilentCharacter(char c)
		{
			if (string.IsNullOrEmpty(silentCharacters))
			{
				return false;
			}
			return silentCharacters.Contains(c.ToString());
		}

		private Token GetNextToken(List<Token> tokens)
		{
			if (tokens.Count == 0)
			{
				return null;
			}
			int index = (rightToLeft ? (tokens.Count - 1) : 0);
			Token result = tokens[index];
			tokens.RemoveAt(index);
			return result;
		}

		private void OpenRichText(StringBuilder current, Token token, List<TokenType> openTokens)
		{
			switch (token.tokenType)
			{
			case TokenType.BoldOpen:
				current.Append("<b>");
				break;
			case TokenType.ItalicOpen:
				current.Append("<i>");
				break;
			case TokenType.ColorOpen:
			case TokenType.SizeOpen:
				current.Append(token.code);
				break;
			}
			openTokens.Insert(0, token.tokenType);
		}

		private void CloseRichText(StringBuilder current, Token token, List<TokenType> openTokens)
		{
			TokenType tokenType = TokenType.BoldOpen;
			switch (token.tokenType)
			{
			case TokenType.BoldClose:
				current.Append("</b>");
				tokenType = TokenType.BoldOpen;
				break;
			case TokenType.ItalicClose:
				current.Append("</i>");
				tokenType = TokenType.ItalicOpen;
				break;
			case TokenType.ColorClose:
				current.Append("</color>");
				tokenType = TokenType.ColorOpen;
				break;
			case TokenType.SizeClose:
				current.Append("</size>");
				tokenType = TokenType.SizeOpen;
				break;
			}
			int num = -1;
			for (int i = 0; i < openTokens.Count; i++)
			{
				if (openTokens[i] == tokenType)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				openTokens.RemoveAt(num);
			}
		}

		private void AddInstantText(StringBuilder current, List<TokenType> openTokenTypes, List<Token> tokens)
		{
			int num = 0;
			while (tokens.Count > 0 && num < MaxSafeguard)
			{
				num++;
				Token nextToken = GetNextToken(tokens);
				switch (nextToken.tokenType)
				{
				case TokenType.Character:
					current.Append(nextToken.character);
					break;
				case TokenType.BoldOpen:
				case TokenType.ItalicOpen:
				case TokenType.ColorOpen:
				case TokenType.SizeOpen:
					OpenRichText(current, nextToken, openTokenTypes);
					break;
				case TokenType.BoldClose:
				case TokenType.ItalicClose:
				case TokenType.ColorClose:
				case TokenType.SizeClose:
					CloseRichText(current, nextToken, openTokenTypes);
					break;
				case TokenType.InstantClose:
					return;
				}
			}
		}

		private string GetCurrentText(StringBuilder current, List<TokenType> openTokenTypes, List<Token> tokens, bool withoutTransparentText = false)
		{
			if (current == null)
			{
				return string.Empty;
			}
			if (openTokenTypes == null || tokens == null)
			{
				return current.ToString();
			}
			StringBuilder stringBuilder = new StringBuilder(current.ToString());
			for (int i = 0; i < openTokenTypes.Count; i++)
			{
				switch (openTokenTypes[i])
				{
				case TokenType.BoldOpen:
					stringBuilder.Append("</b>");
					break;
				case TokenType.ItalicOpen:
					stringBuilder.Append("</i>");
					break;
				case TokenType.ColorOpen:
					stringBuilder.Append("</color>");
					break;
				case TokenType.SizeOpen:
					stringBuilder.Append("</size>");
					break;
				}
			}
			if (withoutTransparentText)
			{
				return stringBuilder.ToString();
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			if (!autoScrollSettings.autoScrollEnabled || !(autoScrollSettings.sizerText == null))
			{
				stringBuilder2.Append("<color=#00000000>");
				for (int num = openTokenTypes.Count - 1; num >= 0; num--)
				{
					switch (openTokenTypes[num])
					{
					case TokenType.BoldOpen:
						stringBuilder2.Append("<b>");
						break;
					case TokenType.ItalicOpen:
						stringBuilder2.Append("<i>");
						break;
					}
				}
				for (int j = 0; j < tokens.Count; j++)
				{
					Token token = tokens[j];
					switch (token.tokenType)
					{
					case TokenType.BoldOpen:
						stringBuilder2.Append("<b>");
						break;
					case TokenType.BoldClose:
						stringBuilder2.Append("</b>");
						break;
					case TokenType.ItalicOpen:
						stringBuilder2.Append("<i>");
						break;
					case TokenType.ItalicClose:
						stringBuilder2.Append("</i>");
						break;
					case TokenType.Character:
						stringBuilder2.Append(token.character);
						break;
					}
				}
				stringBuilder2.Append("</color>");
				if (rightToLeft)
				{
					stringBuilder.Insert(0, stringBuilder2);
				}
				else
				{
					stringBuilder.Append(stringBuilder2);
				}
			}
			return stringBuilder.ToString();
		}

		private List<Token> Tokenize(string text)
		{
			List<Token> list = new List<Token>();
			string remainder = text;
			int num = 0;
			while (!string.IsNullOrEmpty(remainder) && num < MaxSafeguard)
			{
				num++;
				Token token = null;
				if (remainder.StartsWith("<"))
				{
					token = TryTokenize("<b>", TokenType.BoldOpen, 0f, ref remainder);
					if (token == null)
					{
						token = TryTokenize("</b>", TokenType.BoldClose, 0f, ref remainder);
					}
					if (token == null)
					{
						token = TryTokenize("<i>", TokenType.ItalicOpen, 0f, ref remainder);
					}
					if (token == null)
					{
						token = TryTokenize("</i>", TokenType.ItalicClose, 0f, ref remainder);
					}
					if (token == null)
					{
						token = TryTokenize("</color>", TokenType.ColorClose, 0f, ref remainder);
					}
					if (token == null)
					{
						token = TryTokenize("</size>", TokenType.SizeClose, 0f, ref remainder);
					}
					if (token == null)
					{
						token = TryTokenizeColorOpen(ref remainder);
					}
					if (token == null)
					{
						token = TryTokenizeSizeOpen(ref remainder);
					}
					if (token == null)
					{
						token = TryTokenizeQuad(ref remainder);
					}
				}
				else if (remainder.StartsWith("\\"))
				{
					token = TryTokenize("\\.", TokenType.Pause, fullPauseDuration, ref remainder);
					if (token == null)
					{
						token = TryTokenize("\\,", TokenType.Pause, quarterPauseDuration, ref remainder);
					}
					if (token == null)
					{
						token = TryTokenize("\\>", TokenType.InstantOpen, 0f, ref remainder);
					}
					if (token == null)
					{
						token = TryTokenize("\\<", TokenType.InstantClose, 0f, ref remainder);
					}
					if (token == null)
					{
						token = TryTokenize("\\^", TokenType.InstantOpen, 0f, ref remainder);
					}
				}
				if (token == null)
				{
					token = new Token(TokenType.Character, remainder[0], string.Empty, 0f);
					remainder = remainder.Remove(0, 1);
				}
				list.Add(token);
			}
			return list;
		}

		private Token TryTokenize(string code, TokenType tokenType, float duration, ref string remainder)
		{
			if (remainder.StartsWith(code))
			{
				remainder = remainder.Remove(0, code.Length);
				return new Token(tokenType, ' ', string.Empty, duration);
			}
			return null;
		}

		private Token TryTokenizeColorOpen(ref string remainder)
		{
			if (remainder.StartsWith("<color="))
			{
				string text = remainder.Substring(0, remainder.IndexOf('>') + 1);
				remainder = remainder.Remove(0, text.Length);
				return new Token(TokenType.ColorOpen, ' ', text, 0f);
			}
			return null;
		}

		private Token TryTokenizeSizeOpen(ref string remainder)
		{
			if (remainder.StartsWith("<size="))
			{
				string text = remainder.Substring(0, remainder.IndexOf('>') + 1);
				remainder = remainder.Remove(0, text.Length);
				return new Token(TokenType.SizeOpen, ' ', text, 0f);
			}
			return null;
		}

		private Token TryTokenizeQuad(ref string remainder)
		{
			if (remainder.StartsWith("<quad "))
			{
				string text = remainder.Substring(0, remainder.IndexOf('>') + 1);
				remainder = remainder.Remove(0, text.Length);
				return new Token(TokenType.Quad, ' ', text, 0f);
			}
			return null;
		}

		public static string StripRPGMakerCodes(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return s;
			}
			if (!s.Contains("\\"))
			{
				return s;
			}
			return s.Replace("\\,", string.Empty).Replace("\\.", string.Empty).Replace("\\^", string.Empty)
				.Replace("\\>", string.Empty)
				.Replace("\\<", string.Empty);
		}

		private void StopTypewriterCoroutine()
		{
			if (typewriterCoroutine != null)
			{
				if (coroutineController == null)
				{
					StopCoroutine(typewriterCoroutine);
				}
				else
				{
					coroutineController.StopCoroutine(typewriterCoroutine);
				}
				typewriterCoroutine = null;
				coroutineController = null;
			}
		}

		public void Stop()
		{
			if (IsPlaying)
			{
				onEnd.Invoke();
			}
			StopTypewriterCoroutine();
			if (control != null)
			{
				control.text = StripRPGMakerCodes(original);
			}
			original = null;
			if (!autoScrollSettings.autoScrollEnabled)
			{
				return;
			}
			if (current != null && autoScrollSettings.sizerText != null)
			{
				current = new StringBuilder(control.text);
				if (base.enabled && base.gameObject.activeInHierarchy)
				{
					StartCoroutine(HandleAutoScrollAfterOneFrame());
				}
			}
			HandleAutoScroll();
		}

		private void InitAutoScroll()
		{
			if (autoScrollSettings.autoScrollEnabled && autoScrollSettings.sizerText != null)
			{
				autoScrollSettings.sizerText.color = new Color(0f, 0f, 0f, 0f);
			}
		}

		private void HandleAutoScroll()
		{
			if (autoScrollSettings.autoScrollEnabled)
			{
				if (autoScrollSettings.sizerText != null)
				{
					autoScrollSettings.sizerText.text = GetCurrentText(current, openTokenTypes, tokens, withoutTransparentText: true);
				}
				if (autoScrollSettings.scrollRect != null)
				{
					autoScrollSettings.scrollRect.normalizedPosition = Vector2.zero;
				}
				if (autoScrollSettings.scrollbarEnabler != null)
				{
					autoScrollSettings.scrollbarEnabler.CheckScrollbar();
				}
			}
		}

		private IEnumerator HandleAutoScrollAfterOneFrame()
		{
			yield return null;
			HandleAutoScroll();
		}
	}
}
