using Logger = BepInEx.Logging.Logger;
using IList = Il2CppSystem.Collections.IList;
using IEnumerator = Il2CppSystem.Collections.IEnumerator;
using Object = UnityEngine.Object;
using Pointer = UnityEngine.InputSystem.Pointer;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections;
using Microsoft.CodeAnalysis;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: TargetFramework(".NETStandard,Version=v2.1", FrameworkDisplayName = ".NET Standard 2.1")]
[assembly: AssemblyCompany("LunarI18n")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0+84fa8fc2f41d9be4256bfc6357df806604fbfb22")]
[assembly: AssemblyProduct("LunarI18n")]
[assembly: AssemblyTitle("LunarI18n")]
[assembly: AssemblyVersion("1.0.0.0")]
namespace Microsoft.CodeAnalysis
{
	[CompilerGenerated]
	[Microsoft.CodeAnalysis.Embedded]
	internal sealed class EmbeddedAttribute : Attribute
	{
	}
}
namespace LunarI18n
{
	[BepInPlugin("lunar.i18n", "Lunar I18n", "3.0.0")]
	public class Plugin : BasePlugin
	{
		internal static ManualLogSource Log;

		internal static readonly Dictionary<string, string> Map = new Dictionary<string, string>();

		internal static int hits;

		internal static int misses;

		private const string PairPath = "C:\\Users\\User\\Desktop\\Docker_Containers\\lunar_i18n\\catalog\\FINAL_pairs.txt";

		private const string CorpusPath = "C:\\Users\\User\\Desktop\\Docker_Containers\\lunar_i18n\\work\\runtime_corpus.txt";

		private const string MissPath = "C:\\Users\\User\\Desktop\\Docker_Containers\\lunar_i18n\\work\\untranslated.txt";

		private const string AuditPath = "C:\\Users\\User\\Desktop\\Docker_Containers\\lunar_i18n\\work\\render_audit.txt";

		private static readonly Dictionary<int, string> LastJp = new Dictionary<int, string>();

		private static readonly Dictionary<int, string> LastSet = new Dictionary<int, string>();

		private static readonly Dictionary<int, string> LastKey = new Dictionary<int, string>();

		private static readonly Dictionary<int, string> PendingExact = new Dictionary<int, string>();

		private static string ExpectedJp;

		private static string ExpectedJpLove;

		private static string ExpectedKey;

		private static string IdentityTailKey;

		private static readonly HashSet<int> Widened = new HashSet<int>();

		private static readonly object CorpLock = new object();

		private static int diagCount;

		private static Harmony _harmony;

		private static bool _identityFailureLogged = false;

		private static DateTime _pairsLoaded;

		private static string _expectedWhat = "";

		private static readonly Dictionary<int, int> StallCount = new Dictionary<int, int>();

		private static readonly HashSet<string> AuditedKeys = new HashSet<string>();

		private static readonly StringBuilder _log = new StringBuilder();

		private static string _logPath = Path.Combine(Path.GetDirectoryName(typeof(Plugin).Assembly.Location) ?? ".", "..", "..", "..", "lunar_i18n", "work", "match_log.txt");

		private static int _logCount = 0;

		private static readonly HashSet<string> _seenCorpus = new HashSet<string>();

		private static readonly List<string> _corpusPending = new List<string>();

		private static DateTime _corpusLastFlush = DateTime.UtcNow;

		private const int CorpusFlushCount = 64;

		private static bool _corpusOn = false;

		private static bool _debugOn = false;

		private static int patchTryCounter = 0;

		internal static bool ForceFollow;

		internal static bool ForceWorldSpace;

		internal static bool DebugFreeCam;

		private static bool _camInit;

		private static bool _camActive;

		private static float _camYaw;

		private static float _camPitch;

		private static long _camLastMs;

		private static int scanCounter = 0;

		private static long _lastSweepMs;

		private static int _sweepTick;

		private static readonly HashSet<string> _seenText = new HashSet<string>();

		private static readonly HashSet<string> _voiceCallers = new HashSet<string>();

		private static int _lastConvScan;

		private static string _lastRouteSig = "";

		private static string _lastIdentityLog = null;

		internal static bool _identityHookPatched = false;

		private static bool _prefixErrLogged = false;

		private const BindingFlags FieldFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		private static bool _fieldsDumped = false;

		private static int padCounter = 0;

		private static int convCounter = 0;

		internal static bool _xrGatePatched;

		internal static bool _xrGateDone;

		private static FieldInfo _xrFlagF;

		private static bool _xrFlagLogged;

		private static PropertyInfo _vrProp;

		private static bool _vrPropTried;

		private static PropertyInfo _gdsXrProp;

		private static PropertyInfo _gdsXrSubsProp;

		private static bool _gdsXrTried;

		private static long _xrRectLogT;

		private static long _diagErrT;

		private static readonly HashSet<int> _attachLogged = new HashSet<int>();

		internal static bool _convHooksPatched;

		private static int _convTryCounter;

		internal static readonly List<Component> ConvInstances = new List<Component>();

		private static long _syncHbT;

		public override void Load()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Expected O, but got Unknown
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected O, but got Unknown
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Expected O, but got Unknown
			//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c0: Expected O, but got Unknown
			//IL_0705: Unknown result type (might be due to invalid IL or missing references)
			//IL_070a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0710: Expected O, but got Unknown
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Expected O, but got Unknown
			//IL_0529: Unknown result type (might be due to invalid IL or missing references)
			//IL_0537: Expected O, but got Unknown
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Expected O, but got Unknown
			//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ce: Expected O, but got Unknown
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Expected O, but got Unknown
			//IL_0410: Unknown result type (might be due to invalid IL or missing references)
			//IL_041e: Expected O, but got Unknown
			//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Expected O, but got Unknown
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_045a: Expected O, but got Unknown
			//IL_0614: Unknown result type (might be due to invalid IL or missing references)
			//IL_0622: Expected O, but got Unknown
			//IL_065e: Unknown result type (might be due to invalid IL or missing references)
			//IL_066c: Expected O, but got Unknown
			Log = Logger.CreateLogSource("LunarI18n");
			LoadPairs();
			try
			{
				ClassInjector.RegisterTypeInIl2Cpp<DialogHeadFollow>();
				ClassInjector.RegisterTypeInIl2Cpp<DialogFollowBinder>();
				Log.LogInfo((object)"[dialog] custom components registered with IL2CPP");
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[dialog] ClassInjector registration: " + ex.Message));
			}
			Harmony val = new Harmony("lunar.i18n");
			val.Patch((MethodBase)AccessTools.Method(typeof(Text), "set_text", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "TranslateText", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.Method(typeof(TMP_Text), "set_text", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Plugin), "TranslateText", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			try
			{
				Type type = AccessTools.TypeByName("IKA9nt.Encrypter.EncrypterCore");
				MethodInfo methodInfo = ((type != null) ? type.GetMethod("Update", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) : null);
				if (methodInfo != null)
				{
					val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(Plugin), "SweepTickPost", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
			}
			catch (Exception ex2)
			{
				Log.LogWarning((object)("[i18n] sweep carrier patch err: " + ex2.Message));
			}
			DialogHeadFollow.Distance = Bind("dialog", "dialogDistance", 0.9f, "metres in front of camera").Value;
			DialogHeadFollow.HeightBias = Bind("dialog", "dialogHeightBias", 0.05f, "lift above eye line").Value;
			DialogHeadFollow.FollowK = Bind("dialog", "dialogFollowK", 6f, "exponential damping rate").Value;
			DialogHeadFollow.ConeDeg = Bind("dialog", "dialogConeDeg", 35f, "lazy-follow cone half-angle").Value;
			DialogHeadFollow.PitchBlend = Bind("dialog", "dialogPitchBlend", 0.15f, "0=yaw-only billboard").Value;
			DialogHeadFollow.DebugOn = ((BasePlugin)this).Config.Bind<bool>("dialog", "dialogDebug", true, "verbose VR follow logging: attach events + 1Hz rect/cam/cone state").Value;
			ForceFollow = ((BasePlugin)this).Config.Bind<bool>("dialog", "dialogForceFollow", false, "desktop test: attach head-follow without the XR gate (follows Camera.main)").Value;
			ForceWorldSpace = ((BasePlugin)this).Config.Bind<bool>("dialog", "dialogWorldSpaceForce", false, "desktop test: flip the conversation canvas to WorldSpace (mimics VR 6DOF); DISABLE for real gameplay").Value;
			DebugFreeCam = ((BasePlugin)this).Config.Bind<bool>("dialog", "debugFreeCam", false, "desktop test: wire the game's FreeCamera onto Main Camera (Look/Move/Zoom actions)").Value;
			try
			{
				_corpusOn = ((BasePlugin)this).Config.Bind<bool>("logging", "corpusLogging", false, "buffered write of unique JP setter frames to work/runtime_corpus.txt (dev only)").Value;
				_debugOn = ((BasePlugin)this).Config.Bind<bool>("debug", "telemetry", false, "master switch for render_audit MISMATCH/STALL, miss files, [jp] tap and [identity] capture logs").Value;
			}
			catch
			{
			}
			try
			{
				AppDomain.CurrentDomain.ProcessExit += delegate
				{
					FlushCorpus();
				};
			}
			catch
			{
			}
			Type type2 = AccessTools.TypeByName("ConversationUIRectXController");
			if (type2 != null)
			{
				BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
				MethodInfo method = type2.GetMethod("SyncToCharacterWorldXR", bindingAttr);
				if (method != null)
				{
					val.Patch((MethodBase)method, new HarmonyMethod(typeof(Plugin), "DialogXrPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				MethodInfo method2 = type2.GetMethod("SyncToCharacterScreenX", bindingAttr);
				if (method2 != null)
				{
					val.Patch((MethodBase)method2, new HarmonyMethod(typeof(Plugin), "DialogXrPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				MethodInfo method3 = type2.GetMethod("Start", bindingAttr);
				if (method3 != null)
				{
					val.Patch((MethodBase)method3, (HarmonyMethod)null, new HarmonyMethod(typeof(Plugin), "ConvStartPost", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
			}
			try
			{
				Type type3 = AccessTools.TypeByName("SettingsElement");
				if (type3 != null)
				{
					BindingFlags bindingAttr2 = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
					MethodInfo method4 = type3.GetMethod("OnPointerClick", bindingAttr2);
					if (method4 != null)
					{
						val.Patch((MethodBase)method4, new HarmonyMethod(typeof(Plugin), "VrClickLog", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					}
					MethodInfo method5 = type3.GetMethod("OnPointerEnter", bindingAttr2);
					if (method5 != null)
					{
						val.Patch((MethodBase)method5, new HarmonyMethod(typeof(Plugin), "VrEnterLog", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					}
				}
			}
			catch (Exception ex3)
			{
				Log.LogWarning((object)("[vrdbg] settings tap err " + ex3.Message));
			}
			try
			{
				Type type4 = AccessTools.TypeByName("AudioClipList");
				if (type4 != null)
				{
					MethodInfo method6 = type4.GetMethod("AdvanceIndex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (method6 != null)
					{
						val.Patch((MethodBase)method6, new HarmonyMethod(typeof(Plugin), "VoiceAdvanceLog", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					}
				}
			}
			catch (Exception ex4)
			{
				Log.LogWarning((object)("[vrdbg] voice tap err " + ex4.Message));
			}
			try
			{
				MethodInfo method7 = typeof(Button).GetMethod("OnPointerClick", dflags2());
				if (method7 != null)
				{
					val.Patch((MethodBase)method7, new HarmonyMethod(typeof(Plugin), "VrClickLog", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
			}
			catch (Exception ex5)
			{
				Log.LogWarning((object)("[vrdbg] button tap err " + ex5.Message));
			}
			try
			{
				Type type5 = AccessTools.TypeByName("UnityEngine.EventSystems.IPointerClickHandler");
				Type type6 = AccessTools.TypeByName("UnityEngine.EventSystems.IPointerEnterHandler");
				if (type5 != null && type6 != null)
				{
					Type[] typesFromAssembly = AccessTools.GetTypesFromAssembly(typeof(MonoBehaviour).Assembly);
					foreach (Type type7 in typesFromAssembly)
					{
						if (type7 == null || !type7.IsClass || type7.IsAbstract || !type5.IsAssignableFrom(type7))
						{
							continue;
						}
						MethodInfo method8 = type7.GetMethod("OnPointerClick", dflags2());
						if (method8 != null)
						{
							val.Patch((MethodBase)method8, new HarmonyMethod(typeof(Plugin), "VrClickLog", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
						}
						if (type6.IsAssignableFrom(type7))
						{
							MethodInfo method9 = type7.GetMethod("OnPointerEnter", dflags2());
							if (method9 != null)
							{
								val.Patch((MethodBase)method9, new HarmonyMethod(typeof(Plugin), "VrEnterLog", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
							}
						}
					}
				}
			}
			catch (Exception ex6)
			{
				Log.LogWarning((object)("[vrdbg] blanket tap err " + ex6.Message));
			}
			_harmony = val;
			TryPatchIdentity();
			TryPatchXrGate();
			ManualLogSource log = Log;
			bool flag = default(bool);
			BepInExInfoLogInterpolatedStringHandler val2 = new BepInExInfoLogInterpolatedStringHandler(53, 2, out flag);
			if (flag)
			{
				((BepInExLogInterpolatedStringHandler)val2).AppendLiteral("LunarI18n v3.0 loaded: ");
				((BepInExLogInterpolatedStringHandler)val2).AppendFormatted<int>(Map.Count);
				((BepInExLogInterpolatedStringHandler)val2).AppendLiteral(" pairs, identity-hook-patched=");
				((BepInExLogInterpolatedStringHandler)val2).AppendFormatted<bool>(_identityHookPatched);
			}
			log.LogInfo(val2);
			GameObject val3 = new GameObject("DialogFollowBinder");
			Object.DontDestroyOnLoad((Object)val3);
			val3.AddComponent<DialogFollowBinder>();
		}

		internal static void TryPatchIdentity()
		{
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Expected O, but got Unknown
			if (_identityHookPatched || _harmony == null)
			{
				return;
			}
			try
			{
				Type type = AccessTools.TypeByName("ScenarioController");
				if (type == null)
				{
					if (!_identityFailureLogged)
					{
						_identityFailureLogged = true;
						Log.LogWarning((object)"[identity] ScenarioController type not resolvable yet — retrying");
					}
					return;
				}
				BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
				MethodInfo methodInfo = type.GetMethod("OnEventEnter", bindingAttr);
				if (methodInfo == null)
				{
					MethodInfo[] methods = type.GetMethods(bindingAttr);
					foreach (MethodInfo methodInfo2 in methods)
					{
						if (methodInfo2.Name == "OnEventEnter")
						{
							methodInfo = methodInfo2;
							break;
						}
					}
				}
				if (methodInfo == null)
				{
					if (!_identityFailureLogged)
					{
						_identityFailureLogged = true;
						StringBuilder stringBuilder = new StringBuilder();
						MethodInfo[] methods = type.GetMethods(bindingAttr);
						foreach (MethodInfo methodInfo3 in methods)
						{
							stringBuilder.Append(methodInfo3.Name).Append(' ');
						}
						Log.LogWarning((object)("[identity] OnEventEnter missing on " + type.FullName + "; methods: " + stringBuilder));
					}
				}
				else
				{
					_harmony.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(Plugin), "EventEnterPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					_identityHookPatched = true;
					Log.LogInfo((object)("[identity] OnEventEnter patched (deferred install ok) on " + methodInfo.DeclaringType.FullName + "::" + methodInfo.Name));
				}
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[identity] patch retry err " + ex.Message));
			}
		}

		private static void RefreshPairsIfChanged()
		{
			try
			{
				DateTime lastWriteTime = File.GetLastWriteTime("C:\\Users\\User\\Desktop\\Docker_Containers\\lunar_i18n\\catalog\\FINAL_pairs.txt");
				if (_pairsLoaded == default(DateTime))
				{
					_pairsLoaded = lastWriteTime;
				}
				if (!(lastWriteTime == _pairsLoaded))
				{
					_pairsLoaded = lastWriteTime;
					lock (Map)
					{
						Map.Clear();
					}
					LoadPairs();
					Log.LogInfo((object)("[i18n] pairs reloaded: " + Map.Count + " entries"));
				}
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[i18n] pairs reload err " + ex.Message));
			}
		}

		private static void LoadPairs()
		{
			if (!File.Exists("C:\\Users\\User\\Desktop\\Docker_Containers\\lunar_i18n\\catalog\\FINAL_pairs.txt"))
			{
				Log.LogWarning((object)"pairs missing: C:\\Users\\User\\Desktop\\Docker_Containers\\lunar_i18n\\catalog\\FINAL_pairs.txt");
				return;
			}
			string[] array = File.ReadAllLines("C:\\Users\\User\\Desktop\\Docker_Containers\\lunar_i18n\\catalog\\FINAL_pairs.txt", Encoding.UTF8);
			foreach (string text in array)
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				string[] array2 = text.Split('\t');
				if (array2.Length < 2)
				{
					continue;
				}
				string text2 = array2[0].Replace("\\r", "").Replace("\\n", "\n").Replace("\r", "");
				string text3 = array2[1].Replace("\\r", "").Replace("\\n", "\n").Replace("\r", "");
				string text4 = text2.Replace("\r\n", "\n");
				if (text4 != text2 && !Map.ContainsKey(text4))
				{
					Map[text4] = text3;
				}
				text3 = Regex.Replace(text3, "\\t[UDSE](?=\\n|$)", "");
				if (!Map.ContainsKey(text2))
				{
					Map[text2] = text3;
				}
				if (text2.Contains("\n") && !Map.ContainsKey(text2.Replace("\n", "\r\n")))
				{
					Map[text2.Replace("\n", "\r\n")] = text3;
				}
				string text5 = Regex.Replace(text2, "\\s+", " ");
				if (text5 != text2 && !Map.ContainsKey(text5))
				{
					Map[text5] = text3;
				}
				if (text2.StartsWith("…") || text2.StartsWith("…"))
				{
					string text6 = text2.TrimStart('…', '…');
					if (text6.Length > 1 && !Map.ContainsKey(text6))
					{
						Map[text6] = text3;
					}
					if (text6.Contains("\n") && !Map.ContainsKey(text6.Replace("\n", "\r\n")))
					{
						Map[text6.Replace("\n", "\r\n")] = text3;
					}
				}
			}
		}

		private static bool IsNumericText(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return false;
			}
			foreach (char c in s)
			{
				if ((c < '0' || c > '9') && c != '.' && c != '%' && c != '/' && c != ' ' && c != '-')
				{
					return false;
				}
			}
			return true;
		}

		private static bool IsKeyGlyph(string s)
		{
			if (string.IsNullOrEmpty(s) || s.Length > 4)
			{
				return false;
			}
			bool result = false;
			foreach (char c in s)
			{
				if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'))
				{
					result = true;
				}
				else if ((c < '0' || c > '9') && c != ' ' && c != '-' && c != '+')
				{
					return false;
				}
			}
			return result;
		}

		private static int InstId(object inst)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				return ((Object)inst).GetInstanceID();
			}
			catch
			{
				return 0;
			}
		}

		private static void TranslateText(ref string __0, object __instance)
		{
			if (string.IsNullOrEmpty(__0))
			{
				return;
			}
			lock (CorpLock)
			{
				DumpCorpus(__0);
			}
			bool hadRotate = __0.IndexOf("<rotate=") >= 0 || __0.IndexOf("<voffset") >= 0;
			string text = StripTags(__0);
			if (IsNumericText(text))
			{
				__0 = text;
				return;
			}
			if (IsKeyGlyph(text))
			{
				__0 = text;
				return;
			}
			int num = InstId(__instance);
			LastSet.TryGetValue(num, out var value);
			LastJp.TryGetValue(num, out var value2);
			LastKey.TryGetValue(num, out var value3);
			string s = value ?? text;
			string candidate = null;
			try
			{
				if (value != null && value2 != null)
				{
					string text2 = StripTags(value);
					if (text.Length >= text2.Length && text.StartsWith(text2))
					{
						string text3 = text.Substring(text2.Length);
						if (value3 != null && ExpectedKey != null && value3 == ExpectedKey)
						{
							string text4 = value2 + text3;
							if (text4.Length > ExpectedJp.Length)
							{
								text4 = ExpectedJp;
							}
							string text5 = ProportionalFromKey(ExpectedKey, text4);
							s = ((text5 != null) ? Monotonic(StripTags(value), text5) : value);
							value2 = text4;
							hits++;
						}
						else
						{
							string text6 = (value2 + text3).Replace("\r", "");
							if (!Map.ContainsKey(text6) && BestPrefixKey(text6) == null && (ExpectedJp == null || !ExpectedJp.StartsWith(text6)) && (ExpectedJpLove == null || !ExpectedJpLove.StartsWith(text6)) && text3.Length > 0 && (Map.ContainsKey(text3) || BestPrefixKey(text3) != null || (ExpectedJp != null && ExpectedJp.StartsWith(text3))))
							{
								text6 = text3;
							}
							candidate = text6;
							string text7 = ((ExpectedJp != null && ExpectedJp.StartsWith(text6)) ? ExpectedJp : ((ExpectedJpLove != null && ExpectedJpLove.StartsWith(text6)) ? ExpectedJpLove : null));
							if (text7 != null)
							{
								if (!Map.ContainsKey(text7))
								{
									s = ((IdentityTailKey != null) ? ProportionalFromKey(IdentityTailKey, text6) : null) ?? text6;
									value2 = text6;
									hits++;
								}
								else
								{
									string text8 = ExpectedKey ?? text7;
									bool flag = value3 != null && text8 != null && value3 != text8;
									value3 = text8;
									LastKey[num] = text8;
									string text9 = ProportionalFromKey(text8, text6);
									s = ((text9 != null) ? (flag ? text9 : Monotonic(StripTags(value), text9)) : text6);
									value2 = text6;
									hits++;
								}
							}
							else
							{
								string text10 = BestPrefixKey(text6);
								bool flag2 = Map.ContainsKey(text6);
								string text11 = null;
								if (flag2)
								{
									if (PendingExact.TryGetValue(num, out var value4) && value4 == text6)
									{
										text11 = TranslateOne(text6);
									}
									else
									{
										PendingExact[num] = text6;
									}
								}
								else
								{
									PendingExact.Remove(num);
								}
								if (text11 != null)
								{
									s = text11;
									value2 = text6;
									hits++;
									value3 = text6;
								}
								else if (text10 != null)
								{
									bool num2 = value3 != null && text10 != value3;
									value3 = text10;
									LastKey[num] = text10;
									string text12 = ProportionalFromKey(text10, text6);
									s = (num2 ? text12 : Monotonic(StripTags(value), text12));
									value2 = text6;
									hits++;
								}
								else if (flag2)
								{
									s = TranslateOne(text6);
									value2 = text6;
									hits++;
									value3 = text6;
								}
								else
								{
									bool num3 = value3 != null && text6.Length <= value3.Length && value3.StartsWith(text6);
									string text13 = value3;
									if (!num3)
									{
										value3 = BestPrefixKey(text6);
										if (value3 != null)
										{
											LastKey[num] = value3;
										}
									}
									if (value3 != null)
									{
										bool num4 = text13 != null && value3 != text13;
										string text14 = ProportionalFromKey(value3, text6);
										s = (num4 ? text14 : Monotonic(StripTags(value), text14));
										value2 = text6;
										hits++;
									}
									else
									{
										s = value;
									}
								}
							}
						}
					}
					else
					{
						s = FreshTranslate(text, ref value2, ref hadRotate, ref value3);
					}
				}
				else
				{
					s = FreshTranslate(text, ref value2, ref hadRotate, ref value3);
				}
			}
			catch
			{
			}
			s = StripStrayCJK(s);
			if (string.IsNullOrEmpty(s))
			{
				s = value ?? text;
			}
			__0 = s;
			if (!_identityHookPatched && ++patchTryCounter % 10 == 0)
			{
				TryPatchIdentity();
			}
			if (!_convHooksPatched && ++_convTryCounter % 10 == 0)
			{
				TryPatchConvHooks();
			}
			if (!_xrGateDone)
			{
				EnsureXrFlag();
			}
			try
			{
				DialogFollowBinder.Poll();
			}
			catch (Exception e)
			{
				DiagErr("Poll", e);
			}
			try
			{
				DialogFollowBinder.PollMaintenance();
			}
			catch (Exception e2)
			{
				DiagErr("PollM", e2);
			}
			try
			{
				DialogHeadFollow.Pump(0.016f, "setter");
			}
			catch (Exception e3)
			{
				DiagErr("Pump", e3);
			}
			if (++scanCounter % 120 == 0)
			{
				ScanTexts();
			}
			if (++padCounter % 240 == 0)
			{
				EnsureVrPads();
			}
			if (++convCounter >= 600)
			{
				convCounter = 0;
				LogConvState();
			}
			AuditRender(num, text, candidate, value, s);
			LastSet[num] = s;
			LastJp[num] = value2;
			if (value3 != null)
			{
				LastKey[num] = value3;
			}
			else
			{
				LastKey.Remove(num);
			}
			if (hadRotate && s.IndexOf("<rotate=") < 0)
			{
				UnrotateAndWiden(__instance);
			}
			Diag(__instance, __0);
		}

		private static void AuditRender(int id, string inputJp, string candidate, string prevSet, string result)
		{
			if (!_debugOn)
			{
				return;
			}
			try
			{
				if (Map.TryGetValue(inputJp, out var value))
				{
					string item = "M|" + id + "|" + inputJp;
					if (result != value && AuditedKeys.Add(item))
					{
						lock (CorpLock)
						{
							File.AppendAllText("C:\\Users\\User\\Desktop\\Docker_Containers\\lunar_i18n\\work\\render_audit.txt", "MISMATCH\tid=" + id + "\tin=" + inputJp.Replace("\n", "\\n").Replace("\r", "\\r") + "\twant=" + value.Replace("\n", "\\n").Replace("\r", "\\r") + "\tgot=" + (result ?? "").Replace("\n", "\\n").Replace("\r", "\\r") + "\n", Encoding.UTF8);
						}
					}
				}
				if (candidate != null && prevSet != null && result == prevSet && candidate.Length > StripTags(prevSet).Length)
				{
					int value2;
					int num = ((!StallCount.TryGetValue(id, out value2)) ? 1 : (value2 + 1));
					StallCount[id] = num;
					if (num != 10)
					{
						return;
					}
					string item2 = "S|" + id + "|" + candidate;
					if (AuditedKeys.Add(item2))
					{
						lock (CorpLock)
						{
							File.AppendAllText("C:\\Users\\User\\Desktop\\Docker_Containers\\lunar_i18n\\work\\render_audit.txt", "STALL\tid=" + id + "\tcand=" + candidate.Replace("\n", "\\n").Replace("\r", "\\r") + "\theld=" + prevSet.Replace("\n", "\\n").Replace("\r", "\\r") + "\n", Encoding.UTF8);
							return;
						}
					}
				}
				else
				{
					StallCount[id] = 0;
				}
			}
			catch
			{
			}
		}

		private static string StripStrayCJK(string s)
		{
			if (s == null || s.Length < 2)
			{
				return s;
			}
			StringBuilder stringBuilder = new StringBuilder(s.Length);
			for (int i = 0; i < s.Length; i++)
			{
				char c = s[i];
				if (c >= '\u3040' && c <= '鿿')
				{
					char c2 = ((i > 0) ? s[i - 1] : '\0');
					char c3 = ((i + 1 < s.Length) ? s[i + 1] : '\0');
					bool num = c2 != 0 && c2 < '\u0080' && c2 != '\n' && c2 != '\r';
					bool flag = c3 != 0 && c3 < '\u0080' && c3 != '\n' && c3 != '\r';
					if (num && flag)
					{
						continue;
					}
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}

		private static string BestPrefixKey(string s)
		{
			string text = null;
			foreach (KeyValuePair<string, string> item in Map)
			{
				if ((item.Value == null || !item.Value.StartsWith("…")) && item.Key.Length > s.Length && item.Key.StartsWith(s) && (text == null || item.Key.Length < text.Length || (item.Key.Length == text.Length && string.CompareOrdinal(item.Key, text) < 0)))
				{
					text = item.Key;
					_ = item.Value;
				}
			}
			if (text != null)
			{
				return text;
			}
			foreach (KeyValuePair<string, string> item2 in Map)
			{
				if (item2.Key.Length > s.Length && item2.Key.StartsWith(s) && (text == null || item2.Key.Length < text.Length || (item2.Key.Length == text.Length && string.CompareOrdinal(item2.Key, text) < 0)))
				{
					text = item2.Key;
				}
			}
			return text;
		}

		private static string Monotonic(string prev, string next)
		{
			if (string.IsNullOrEmpty(prev) || string.IsNullOrEmpty(next))
			{
				return next;
			}
			int i = 0;
			for (int num = Math.Min(prev.Length, next.Length); i < num && prev[i] == next[i]; i++)
			{
			}
			if (i >= prev.Length)
			{
				return next;
			}
			if (i < 2)
			{
				return prev;
			}
			if (i > 0 && i < next.Length && next[i - 1] != ' ')
			{
				int num2 = next.LastIndexOf(' ', Math.Min(i, next.Length - 1));
				if (num2 > 2)
				{
					i = num2;
				}
			}
			return next.Substring(0, Math.Min(i, next.Length));
		}

		private static string ProportionalFromKey(string key, string s)
		{
			string value;
			string text = (Map.TryGetValue(key, out value) ? value : null);
			if (text == null || string.IsNullOrEmpty(s))
			{
				return null;
			}
			int num = (int)Math.Round((double)s.Length * (double)text.Length / (double)key.Length);
			if (num < 1)
			{
				num = 1;
			}
			if (num > text.Length)
			{
				num = text.Length;
			}
			if (num >= text.Length)
			{
				return text;
			}
			int num2 = -1;
			for (int i = 0; i < 14; i++)
			{
				if (num2 >= 0)
				{
					break;
				}
				int[] array = new int[2]
				{
					num + i,
					num - i
				};
				foreach (int num3 in array)
				{
					if (num3 > 0 && num3 <= text.Length && text[num3 - 1] == ' ')
					{
						num2 = num3;
						break;
					}
				}
			}
			if (num2 < 0)
			{
				int num4 = -1;
				int num5 = int.MaxValue;
				for (int k = 1; k < text.Length; k++)
				{
					bool num6 = IsLetter(text[k - 1]);
					bool flag = IsLetter(text[k]);
					if (num6 != flag)
					{
						int num7 = Math.Abs(k - num);
						if (num7 < num5)
						{
							num5 = num7;
							num4 = k;
						}
					}
				}
				if (num4 < 0)
				{
					return text;
				}
				num = num4;
			}
			else
			{
				num = num2;
			}
			return text.Substring(0, num);
		}

		private static bool IsLetter(char c)
		{
			if (c < 'A' || c > 'Z')
			{
				if (c >= 'a')
				{
					return c <= 'z';
				}
				return false;
			}
			return true;
		}

		private static string FreshTranslate(string stripped, ref string lastJp, ref bool hadRotate, ref string lastKey)
		{
			if (ExpectedJp != null && !Map.ContainsKey(stripped) && ExpectedJp.Length > stripped.Length && ExpectedJp.StartsWith(stripped))
			{
				if (ExpectedKey == null)
				{
					if (IdentityTailKey != null)
					{
						string text = ProportionalFromKey(IdentityTailKey, stripped);
						if (text != null)
						{
							lastJp = stripped;
							lastKey = IdentityTailKey;
							hits++;
							return text;
						}
						lastJp = stripped;
						return stripped;
					}
					lastJp = stripped;
					return stripped;
				}
				string text2 = ProportionalFromKey(ExpectedKey, stripped);
				if (text2 != null)
				{
					lastJp = stripped;
					lastKey = ExpectedKey;
					hits++;
					return text2;
				}
			}
			string text3 = TranslateOne(stripped);
			if (text3 != null)
			{
				lastJp = stripped;
				hits++;
				lastKey = stripped;
				return text3;
			}
			lastKey = BestPrefixKey(stripped);
			string text4 = ((lastKey != null) ? ProportionalFromKey(lastKey, stripped) : null);
			if (text4 != null)
			{
				lastJp = stripped;
				hits++;
				return text4;
			}
			string text5 = EnPrefixStrip(stripped);
			if (text5 != null)
			{
				lastJp = stripped;
				hits++;
				return text5;
			}
			misses++;
			LogMiss(stripped);
			lastJp = stripped;
			return stripped;
		}

		private static string EnPrefixStrip(string s)
		{
			string result = null;
			int num = 0;
			foreach (KeyValuePair<string, string> item in Map)
			{
				string value = item.Value;
				if (value.Length >= 2)
				{
					int i = 0;
					for (int num2 = Math.Min(s.Length, value.Length); i < num2 && s[i] == value[i]; i++)
					{
					}
					if (i >= 2 && i < s.Length && HasJp(s.Substring(i)) && i > num)
					{
						num = i;
						result = s.Substring(0, i);
					}
				}
			}
			return result;
		}

		private static bool HasJp(string s)
		{
			foreach (char c in s)
			{
				if (c >= '\u3040' && c <= 'ヿ')
				{
					return true;
				}
				if (c >= '一' && c <= '鿿')
				{
					return true;
				}
			}
			return false;
		}

		private static void DumpCorpus(string s)
		{
			if (!_corpusOn || string.IsNullOrEmpty(s))
			{
				return;
			}
			bool flag;
			try
			{
				lock (CorpLock)
				{
					flag = _seenCorpus.Add(s);
					if (flag)
					{
						_corpusPending.Add(s);
						DateTime utcNow = DateTime.UtcNow;
						if (_corpusPending.Count >= 64 || (utcNow - _corpusLastFlush).TotalSeconds >= 2.0)
						{
							FlushCorpusLocked();
						}
					}
				}
			}
			catch
			{
				return;
			}
			if (!flag)
			{
				return;
			}
			string text = StripTags(s);
			if (!_debugOn || text.Length <= 2 || !HasJp(text))
			{
				return;
			}
			try
			{
				Log.LogInfo((object)("[jp] " + text.Replace("\n", " | ").Replace("\r", "")));
			}
			catch
			{
			}
		}

		private static void FlushCorpus()
		{
			try
			{
				lock (CorpLock)
				{
					FlushCorpusLocked();
				}
			}
			catch
			{
			}
		}

		private static void FlushCorpusLocked()
		{
			if (_corpusPending.Count == 0)
			{
				return;
			}
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string item in _corpusPending)
				{
					stringBuilder.Append(item.Replace("\n", "\\n").Replace("\r", "\\r")).Append('\n');
				}
				File.AppendAllText("C:\\Users\\User\\Desktop\\Docker_Containers\\lunar_i18n\\work\\runtime_corpus.txt", stringBuilder.ToString(), Encoding.UTF8);
			}
			catch
			{
			}
			_corpusPending.Clear();
			_corpusLastFlush = DateTime.UtcNow;
		}

		private static void LogMatch(string a, string b)
		{
			_log.Append("IN: ").Append(a.Replace("\n", "\\n")).Append("\nOUT: ")
				.Append(b.Replace("\n", "\\n"))
				.Append("\n---\n");
			if (++_logCount % 10 == 0)
			{
				FlushLog();
			}
		}

		public static void FlushLog()
		{
			try
			{
				File.AppendAllText(_logPath, _log.ToString());
				_log.Clear();
			}
			catch
			{
			}
		}

		internal static void TestFreeCamTick()
		{
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Invalid comparison between Unknown and I4
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			if (!DebugFreeCam)
			{
				return;
			}
			Camera main = Camera.main;
			if ((Object)(object)main == (Object)null)
			{
				return;
			}
			Transform transform = ((Component)main).transform;
			Keyboard current = Keyboard.current;
			Mouse current2 = Mouse.current;
			if (current != null && ((ButtonControl)current.backquoteKey).wasPressedThisFrame)
			{
				_camActive = !_camActive;
				Cursor.lockState = (CursorLockMode)(_camActive ? 1 : 0);
				Cursor.visible = !_camActive;
				if (_camActive)
				{
					_camYaw = transform.eulerAngles.y;
					_camPitch = transform.eulerAngles.x;
					_camLastMs = DialogHeadFollow.Ms();
					if (!_camInit)
					{
						_camInit = true;
						Log.LogInfo((object)("[freecam] test cam ON: WASD+QE move, mouse look, Shift turbo, ` off (kb=" + (current != null) + " mouse=" + (current2 != null) + ")"));
					}
				}
			}
			if (!_camActive || current == null)
			{
				return;
			}
			long num = DialogHeadFollow.Ms();
			float num2 = Mathf.Clamp((float)(num - _camLastMs) / 1000f, 0f, 0.1f);
			_camLastMs = num;
			if ((int)Cursor.lockState == 1 && current2 != null)
			{
				Vector2 val = ((InputControl<Vector2>)(object)((Pointer)current2).delta).ReadValue();
				if (val.x != 0f || val.y != 0f)
				{
					_camYaw += val.x * 0.12f;
					_camPitch = Mathf.Clamp(_camPitch - val.y * 0.12f, -85f, 85f);
					transform.rotation = Quaternion.Euler(_camPitch, _camYaw, 0f);
				}
			}
			float num3 = ((((ButtonControl)current.leftShiftKey).isPressed || ((ButtonControl)current.rightShiftKey).isPressed) ? 9f : 3.5f);
			Vector3 val2 = Vector3.zero;
			if (((ButtonControl)current.wKey).isPressed)
			{
				val2 += transform.forward;
			}
			if (((ButtonControl)current.sKey).isPressed)
			{
				val2 -= transform.forward;
			}
			if (((ButtonControl)current.dKey).isPressed)
			{
				val2 += transform.right;
			}
			if (((ButtonControl)current.aKey).isPressed)
			{
				val2 -= transform.right;
			}
			if (((ButtonControl)current.eKey).isPressed)
			{
				val2 += Vector3.up;
			}
			if (((ButtonControl)current.qKey).isPressed)
			{
				val2 -= Vector3.up;
			}
			if (val2.sqrMagnitude > 0.0001f)
			{
				transform.position += val2.normalized * num3 * num2;
			}
		}

		private static void SweepTickPost()
		{
			try
			{
				TestFreeCamTick();
				if (++_sweepTick % 60 == 0)
				{
					long num = DialogHeadFollow.Ms();
					if (num - _lastSweepMs >= 5000)
					{
						_lastSweepMs = num;
						ScanTexts();
					}
				}
			}
			catch
			{
			}
		}

		private static void ScanTexts()
		{
			RefreshPairsIfChanged();
			if (!_identityHookPatched)
			{
				TryPatchIdentity();
			}
			foreach (Text item in Resources.FindObjectsOfTypeAll<Text>())
			{
				string text = item.text;
				if (!string.IsNullOrEmpty(text) && HasJp(text))
				{
					DumpCorpus(text);
					string text2 = MapTranslate(text);
					if (text2 != null && text2 != text)
					{
						item.text = text2;
					}
					else if (text.IndexOf('\n') < 0 && _seenText.Add(text))
					{
						LogMatch(text, text);
					}
				}
			}
			foreach (TMP_Text item2 in Resources.FindObjectsOfTypeAll<TMP_Text>())
			{
				string text3 = item2.text;
				if (!string.IsNullOrEmpty(text3) && HasJp(text3))
				{
					DumpCorpus(text3);
					string text4 = MapTranslate(text3);
					if (text4 != null && text4 != text3)
					{
						item2.text = text4;
					}
					else if (text3.IndexOf('\n') < 0 && _seenText.Add(text3))
					{
						LogMatch(text3, text3);
					}
				}
			}
		}

		private static string MapTranslate(string s)
		{
			if (Map.TryGetValue(s, out var value))
			{
				return value;
			}
			string text = StripTags(s);
			if (text != s && Map.TryGetValue(text, out value))
			{
				return value;
			}
			if (s.IndexOf('\n') < 0)
			{
				return null;
			}
			string[] array = s.Split('\n');
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i];
				string text3 = MapTranslateLine(text2);
				if (text3 != null)
				{
					flag = true;
					text3 = text3;
				}
				else
				{
					text3 = text2;
				}
				if (i > 0)
				{
					stringBuilder.Append('\n');
				}
				stringBuilder.Append(text3);
			}
			if (!flag)
			{
				return null;
			}
			return stringBuilder.ToString();
		}

		private static string MapTranslateLine(string piece)
		{
			if (Map.TryGetValue(piece, out var value))
			{
				return value;
			}
			string text = StripTags(piece);
			if (text != piece && Map.TryGetValue(text, out value))
			{
				return value;
			}
			return null;
		}

		private static BindingFlags dflags2()
		{
			return BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
		}

		private static void VoiceAdvanceLog()
		{
			try
			{
				StackTrace stackTrace = new StackTrace(2, fNeedFileInfo: false);
				if (stackTrace.FrameCount > 1)
				{
					MethodBase methodBase = stackTrace.GetFrame(1)?.GetMethod();
					string text = ((methodBase != null) ? (((methodBase.DeclaringType != null) ? methodBase.DeclaringType.Name : "?") + "." + methodBase.Name) : "?");
					if (_debugOn && _voiceCallers.Add(text))
					{
						Log.LogInfo((object)("[vrdbg] voiceAdvance caller=" + text));
					}
				}
			}
			catch
			{
			}
		}

		private static void VrClickLog(object __0, object eventData)
		{
			try
			{
				Component val = (Component)((__0 is Component) ? __0 : null);
				GameObject val2 = (((Object)(object)val != (Object)null) ? val.gameObject : null) ?? GetPointerEnter(eventData);
				string text = (((Object)(object)val2 != (Object)null) ? FullPath(val2.transform) : "?");
				string text2 = (((Object)(object)val2 != (Object)null && (Object)(object)val2.transform.Find("VRPad") != (Object)null) ? "pad=Y" : "pad=N");
				if (_debugOn)
				{
					Log.LogInfo((object)("[vrdbg] CLICK " + text + " " + text2));
				}
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[vrdbg] clicklog err " + ex.Message));
			}
		}

		private static void VrEnterLog(object __0, object eventData)
		{
			try
			{
				Component val = (Component)((__0 is Component) ? __0 : null);
				GameObject val2 = (((Object)(object)val != (Object)null) ? val.gameObject : GetPointerEnter(eventData));
				if (_debugOn && (Object)(object)val2 != (Object)null)
				{
					Log.LogInfo((object)("[vrdbg] ENTER " + FullPath(val2.transform)));
				}
			}
			catch
			{
			}
		}

		private static GameObject GetPointerEnter(object pe)
		{
			try
			{
				PropertyInfo property = pe.GetType().GetProperty("pointerEnter");
				return (property != null) ? (property.GetValue(pe) as GameObject) : null;
			}
			catch
			{
				return null;
			}
		}

		private static string FullPath(Transform t)
		{
			string text = ((Object)t).name;
			while ((Object)(object)t.parent != (Object)null)
			{
				t = t.parent;
				text = ((Object)t).name + "/" + text;
			}
			return text;
		}

		private static bool CompatibleJp(string a, string b)
		{
			if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
			{
				return true;
			}
			if (a.StartsWith(b) || b.StartsWith(a))
			{
				return true;
			}
			int length = Math.Min(2, Math.Min(a.Length, b.Length));
			return a.Substring(0, length) == b.Substring(0, length);
		}

		private static void PollRouteLove()
		{
			try
			{
				Type type = AccessTools.TypeByName("GameDataStore");
				if (type == null)
				{
					return;
				}
				FieldInfo field = type.GetField("Route", BindingFlags.Static | BindingFlags.Public);
				FieldInfo field2 = type.GetField("ScenarioName", BindingFlags.Static | BindingFlags.Public);
				object obj = ((field != null) ? field.GetValue(null) : null);
				string text = ((field2 != null) ? (field2.GetValue(null) as string) : "");
				bool flag = false;
				string text2 = "";
				Type type2 = AccessTools.TypeByName("AnimatorManager");
				if (type2 != null)
				{
					FieldInfo field3 = type2.GetField("Love", BindingFlags.Instance | BindingFlags.NonPublic);
					bool flag2 = default(bool);
					foreach (MonoBehaviour item in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
					{
						if ((Object)(object)item == (Object)null || ((object)item).GetType() != type2)
						{
							continue;
						}
						FieldInfo field4 = type2.GetField("conv", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
						if (field4 != null)
						{
							object value = field4.GetValue(item);
							int num;
							if (field3 != null)
							{
								object value2 = field3.GetValue(item);
								if (value2 is bool)
								{
									flag2 = (bool)value2;
									num = 1;
								}
								else
								{
									num = 0;
								}
							}
							else
							{
								num = 0;
							}
							bool flag3 = (byte)((uint)num & (flag2 ? 1u : 0u)) != 0;
							if (flag3)
							{
								flag = true;
							}
							FieldInfo fieldInfo = value?.GetType().GetField(flag3 ? "WhatLove" : "What");
							string[] array = ((fieldInfo != null) ? (fieldInfo.GetValue(value) as string[]) : null);
							if (array != null && array.Length != 0 && !string.IsNullOrEmpty(array[0]))
							{
								_expectedWhat = array[0];
								if (flag3)
								{
									text2 = array[0];
								}
							}
						}
						if (flag)
						{
							break;
						}
					}
				}
				string text3 = ((obj == null) ? "?" : obj.ToString()) + "|" + text + "|" + (flag ? "Y" : "N");
				if (text3 != _lastRouteSig)
				{
					_lastRouteSig = text3;
					if (_debugOn)
					{
						Log.LogInfo((object)("[vrdbg] route=" + text3 + ((text2.Length > 0) ? (" loveNode=" + text2.Substring(0, Math.Min(12, text2.Length))) : "")));
					}
				}
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[vrdbg] route/love poll err " + ex.Message));
			}
		}

		private static void LogConvState()
		{
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			RefreshPairsIfChanged();
			PollRouteLove();
			try
			{
				bool flag2 = default(bool);
				foreach (MonoBehaviour item in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
				{
					if ((Object)(object)item == (Object)null || ((object)item).GetType().Name != "ConversationUIRectXController")
					{
						continue;
					}
					Type type = ((object)item).GetType();
					FieldInfo field = type.GetField("conversationRect", BindingFlags.Instance | BindingFlags.NonPublic);
					FieldInfo field2 = type.GetField("xrCamera", BindingFlags.Instance | BindingFlags.NonPublic);
					FieldInfo field3 = type.GetField("rootCanvas", BindingFlags.Instance | BindingFlags.NonPublic);
					RectTransform val = (field != null) ? (field.GetValue(item) as RectTransform) : null;
					Camera val2 = (field2 != null) ? (field2.GetValue(item) as Camera) : null;
					object obj = ((field3 != null) ? field3.GetValue(item) : null);
					bool flag = false;
					if (obj != null)
					{
						PropertyInfo property = obj.GetType().GetProperty("enabled");
						int num;
						if (property != null)
						{
							object value = property.GetValue(obj);
							if (value is bool)
							{
								flag2 = (bool)value;
								num = 1;
							}
							else
							{
								num = 0;
							}
						}
						else
						{
							num = 0;
						}
						flag = (byte)((uint)num & (flag2 ? 1u : 0u)) != 0;
					}
					string text = (((Object)(object)val != (Object)null) ? $"{((Transform)val).position.x:F1},{((Transform)val).position.y:F1},{((Transform)val).position.z:F1}" : "none");
					float num2 = (((Object)(object)val != (Object)null && (Object)(object)val2 != (Object)null) ? Vector3.Distance(((Transform)val).position, ((Component)val2).transform.position) : (-1f));
					if (_debugOn)
					{
						Log.LogInfo((object)string.Format("[vrdbg] conv active={0} rect={1} dist={2:F1} canvas={3} xrCam={4}", ((Component)item).gameObject.activeInHierarchy, text, num2, (obj == null) ? "none" : (flag ? "on" : "off"), ((Object)(object)val2 != (Object)null) ? "Y" : "N"));
					}
				}
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[vrdbg] convstate err " + ex.Message));
			}
		}

		private static void EventEnterPrefix(object eventState)
		{
			try
			{
				bool num = ReadLoveFlag();
				object obj = FindConvData(eventState, "Conv");
				object obj2 = FindConvData(eventState, "ConvRoute2");
				string text = ReadListField(obj, "What");
				string text2 = ReadListField(obj, "WhatLove");
				string text3 = ReadListField(obj2, "What");
				string text4 = ReadListField(obj2, "WhatLove");
				ExpectedJp = (num ? FirstNonEmpty(text2, text4, text) : FirstNonEmpty(text, text3));
				ExpectedJpLove = FirstNonEmpty(text2, text4);
				if (string.IsNullOrEmpty(ExpectedJp))
				{
					DumpOwnerFields(eventState, obj, obj2);
					string text5 = "[identity] FAILED to retrieve full JP line (owner=" + ((eventState == null) ? "null" : eventState.GetType().Name) + ", conv=" + ((obj == null) ? "null" : obj.GetType().Name) + ", conv2=" + ((obj2 == null) ? "null" : obj2.GetType().Name) + ")";
					if (text5 != _lastIdentityLog)
					{
						_lastIdentityLog = text5;
						Log.LogWarning((object)text5);
					}
				}
				ExpectedKey = ((!string.IsNullOrEmpty(ExpectedJp) && Map.ContainsKey(ExpectedJp)) ? ExpectedJp : null);
				IdentityTailKey = null;
				if (ExpectedKey == null && !string.IsNullOrEmpty(ExpectedJp))
				{
					string text6 = null;
					foreach (KeyValuePair<string, string> item in Map)
					{
						string key = item.Key;
						if (key.Length >= 2 && key.Length <= ExpectedJp.Length && ExpectedJp.StartsWith(key) && ExpectedJp.Length - key.Length <= 3 && (text6 == null || key.Length > text6.Length))
						{
							text6 = key;
						}
					}
					IdentityTailKey = text6;
				}
				if (!string.IsNullOrEmpty(ExpectedJp) && _debugOn)
				{
					string text7 = ExpectedJp.Replace("\n", " | ");
					string text8 = "[identity] captured " + ExpectedJp.Length + " chars, catalog-hit=" + (ExpectedKey != null) + ": " + text7.Substring(0, Math.Min(60, text7.Length));
					if (text8 != _lastIdentityLog)
					{
						_lastIdentityLog = text8;
						Log.LogInfo((object)text8);
					}
				}
				foreach (int item2 in new List<int>(LastJp.Keys))
				{
					LastJp[item2] = "";
				}
				LastKey.Clear();
				PendingExact.Clear();
			}
			catch (Exception ex)
			{
				if (!_prefixErrLogged)
				{
					_prefixErrLogged = true;
					Log.LogWarning((object)("[identity] EventEnterPrefix threw: " + ex.GetType().Name + ": " + ex.Message + " | " + (ex.StackTrace ?? "").Split('\n')[0]));
				}
			}
		}

		private static string FirstNonEmpty(params string[] s)
		{
			foreach (string text in s)
			{
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			return null;
		}

		private static bool ReadLoveFlag()
		{
			try
			{
				bool flag = default(bool);
				foreach (MonoBehaviour item in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
				{
					if ((Object)(object)item == (Object)null || ((object)item).GetType().Name != "AnimatorManager")
					{
						continue;
					}
					FieldInfo field = ((object)item).GetType().GetField("Love", BindingFlags.Instance | BindingFlags.NonPublic);
					if (!(field == null))
					{
						object value = field.GetValue(item);
						int num;
						if (value is bool)
						{
							flag = (bool)value;
							num = 1;
						}
						else
						{
							num = 0;
						}
						if (((uint)num & (flag ? 1u : 0u)) != 0)
						{
							return true;
						}
					}
				}
			}
			catch
			{
			}
			return false;
		}

		private static string ReadWhatList(object owner, string fieldName, bool love)
		{
			if (owner == null)
			{
				return null;
			}
			FieldInfo field = owner.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field == null)
			{
				return null;
			}
			object value = field.GetValue(owner);
			if (value == null)
			{
				return null;
			}
			FieldInfo field2 = value.GetType().GetField(love ? "WhatLove" : "What", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field2 == null)
			{
				return null;
			}
			{
				object lv1 = field2.GetValue(value);
				if (lv1 != null)
				{
					PropertyInfo cpi1 = lv1.GetType().GetProperty("Count");
					PropertyInfo ipi1 = lv1.GetType().GetProperty("Item");
					if (cpi1 != null && ipi1 != null)
					{
						object n1 = cpi1.GetValue(lv1);
						if (n1 != null && (int)n1 > 0)
						{
							return ipi1.GetValue(lv1, new object[1] { 0 }) as string;
						}
					}
				}
			}
			return null;
		}

		private static object FindConvData(object owner, string fieldName)
		{
			if (owner == null)
			{
				return null;
			}
			try
			{
				PropertyInfo property = owner.GetType().GetProperty(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (property != null)
				{
					object obj;
					try
					{
						obj = property.GetValue(owner, null);
					}
					catch
					{
						obj = null;
					}
					if (obj != null)
					{
						return obj;
					}
				}
				FieldInfo field = owner.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null)
				{
					object obj3;
					try
					{
						obj3 = field.GetValue(owner);
					}
					catch
					{
						obj3 = null;
					}
					if (obj3 != null)
					{
						return obj3;
					}
				}
				FieldInfo[] fields = owner.GetType().GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo in fields)
				{
					object value;
					try
					{
						value = fieldInfo.GetValue(owner);
					}
					catch
					{
						continue;
					}
					if (value != null && value.GetType().Name.Contains("ConvData"))
					{
						return value;
					}
				}
				PropertyInfo[] properties = owner.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (PropertyInfo propertyInfo in properties)
				{
					object value2;
					try
					{
						value2 = propertyInfo.GetValue(owner, null);
					}
					catch
					{
						continue;
					}
					if (value2 != null && value2.GetType().Name.Contains("ConvData"))
					{
						return value2;
					}
				}
			}
			catch
			{
			}
			return null;
		}

		private static string FirstListItem(object listObj)
		{
			if (listObj == null)
			{
				return null;
			}
			{
				PropertyInfo cpi2 = listObj.GetType().GetProperty("Count");
				PropertyInfo ipi2 = listObj.GetType().GetProperty("Item");
				if (cpi2 != null && ipi2 != null)
				{
					object n2 = cpi2.GetValue(listObj);
					if (n2 != null && (int)n2 > 0)
					{
						return ipi2.GetValue(listObj, new object[1] { 0 }) as string;
					}
				}
				return null;
			}
			try
			{
				Type type = listObj.GetType();
				PropertyInfo property = type.GetProperty("Count", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (property == null)
				{
					return null;
				}
				object value = property.GetValue(listObj, null);
				if (((value is int num) ? num : Convert.ToInt32(value)) <= 0)
				{
					return null;
				}
				PropertyInfo property2 = type.GetProperty("Item", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (property2 == null)
				{
					return null;
				}
				return property2.GetValue(listObj, new object[1] { 0 }) as string;
			}
			catch
			{
				return null;
			}
		}

		private static string ReadListField(object conv, string listName)
		{
			if (conv == null)
			{
				return null;
			}
			try
			{
				PropertyInfo property = conv.GetType().GetProperty(listName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (property != null)
				{
					object listObj;
					try
					{
						listObj = property.GetValue(conv, null);
					}
					catch
					{
						listObj = null;
					}
					string text = FirstListItem(listObj);
					if (text != null)
					{
						return text;
					}
				}
				FieldInfo field = conv.GetType().GetField(listName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null)
				{
					string text2 = FirstListItem(field.GetValue(conv));
					if (text2 != null)
					{
						return text2;
					}
				}
				FieldInfo[] fields = conv.GetType().GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo in fields)
				{
					if (fieldInfo.Name.IndexOf(listName, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						object value;
						try
						{
							value = fieldInfo.GetValue(conv);
						}
						catch
						{
							continue;
						}
						string text3 = FirstListItem(value);
						if (text3 != null)
						{
							return text3;
						}
					}
				}
			}
			catch
			{
			}
			return null;
		}

		private static void DumpOwnerFields(object owner, object conv, object conv2)
		{
			if (_fieldsDumped || owner == null)
			{
				return;
			}
			_fieldsDumped = true;
			try
			{
				Type type = owner.GetType();
				StringBuilder stringBuilder = new StringBuilder();
				FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo in fields)
				{
					stringBuilder.Append(fieldInfo.Name).Append(' ');
				}
				PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (PropertyInfo propertyInfo in properties)
				{
					stringBuilder.Append("prop:" + propertyInfo.Name).Append(' ');
				}
				Log.LogWarning((object)("[identity] " + type.Name + " members: " + stringBuilder));
				if (conv != null)
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					fields = conv.GetType().GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
					foreach (FieldInfo fieldInfo2 in fields)
					{
						stringBuilder2.Append(fieldInfo2.Name).Append(' ');
					}
					Log.LogWarning((object)("[identity] conv members: " + stringBuilder2));
				}
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[identity] field dump err " + ex.Message));
			}
		}

		private static void EnsureVrPads()
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Invalid comparison between Unknown and I4
			bool flag = false;
			Camera main = Camera.main;
			if ((Object)(object)main != (Object)null && (int)main.cameraType == 8)
			{
				flag = true;
			}
			if (!flag)
			{
				foreach (Camera item in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
				{
					if ((Object)(object)item != (Object)null && (int)item.cameraType == 8)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			List<Button> list = new List<Button>();
			list.AddRange((IEnumerable<Button>)Resources.FindObjectsOfTypeAll<Button>());
			foreach (Button item2 in list)
			{
				Pad(((Component)item2).gameObject);
			}
			foreach (MonoBehaviour item3 in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
			{
				if ((Object)(object)item3 == (Object)null || ((object)item3).GetType().GetInterfaces().Length == 0)
				{
					continue;
				}
				bool flag2 = false;
				Type[] interfaces = ((object)item3).GetType().GetInterfaces();
				for (int i = 0; i < interfaces.Length; i++)
				{
					if (interfaces[i].Name == "IPointerClickHandler")
					{
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					Pad(((Component)item3).gameObject);
				}
			}
		}

		private static void Pad(GameObject go)
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			Transform transform = go.transform;
			if (!((Object)(object)transform.Find("VRPad") != (Object)null))
			{
				RectTransform val = go.GetComponent<RectTransform>();
				if ((Object)(object)val == (Object)null)
				{
					val = go.AddComponent<RectTransform>();
				}
				GameObject val2 = new GameObject("VRPad");
				val2.transform.SetParent(transform, false);
				Image obj = val2.AddComponent<Image>();
				((Graphic)obj).color = new Color(1f, 1f, 1f, 0f);
				((Graphic)obj).raycastTarget = true;
				RectTransform obj2 = val2.AddComponent<RectTransform>();
				obj2.anchorMin = Vector2.zero;
				obj2.anchorMax = Vector2.one;
				Rect rect = val.rect;
				float num = Mathf.Max(60f, rect.width * 0.45f);
				rect = val.rect;
				float num2 = Mathf.Max(60f, rect.height * 0.45f);
				obj2.offsetMin = new Vector2(0f - num, 0f - num2);
				obj2.offsetMax = new Vector2(num, num2);
			}
		}

		private static void OnApplicationQuit()
		{
			FlushLog();
		}

		private static string TranslateOne(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return null;
			}
			if (Map.TryGetValue(s, out var value))
			{
				LogMatch(s, value);
				return value;
			}
			string text = StripTags(s);
			if (text != s && Map.TryGetValue(text, out value))
			{
				LogMatch(s, value);
				return value;
			}
			string text2 = s.Replace("\r\n", "\n").Replace("\r", "\n");
			if (text2 != s && Map.TryGetValue(text2, out value))
			{
				LogMatch(s, value);
				return value;
			}
			string text3 = text2.TrimEnd('\n');
			if (text3 != text2 && Map.TryGetValue(text3, out value))
			{
				LogMatch(s, value);
				return value;
			}
			if (text2 != s)
			{
				string text4 = StripTags(text2);
				if (text4 != text2 && Map.TryGetValue(text4, out value))
				{
					LogMatch(s, value);
					return value;
				}
			}
			try
			{
				Encoding encoding = Encoding.GetEncoding(932);
				string text5 = Encoding.UTF8.GetString(encoding.GetBytes(s));
				if (text5 != s && Map.TryGetValue(text5, out value))
				{
					LogMatch(s, value);
					return value;
				}
				string text6 = text5.Replace("\r\n", "\n");
				if (text6 != text5 && Map.TryGetValue(text6, out value))
				{
					LogMatch(s, value);
					return value;
				}
			}
			catch
			{
			}
			if (s.IndexOf('\n') >= 0)
			{
				string[] array = s.Split('\n');
				List<string> list = new List<string>();
				bool flag = false;
				for (int i = 0; i < array.Length; i++)
				{
					string text7 = array[i].TrimEnd('\r');
					string text8 = TranslateOne(text7);
					if (text8 != null)
					{
						list.Add(text8);
						flag = true;
					}
					else
					{
						list.Add(text7);
					}
				}
				if (flag)
				{
					string text9 = string.Join("\n", list);
					LogMatch(s, text9);
					return text9;
				}
			}
			LogMatch(s, s);
			return null;
		}

		private static string PrefixEnFull(string s)
		{
			string text = null;
			string result = null;
			foreach (KeyValuePair<string, string> item in Map)
			{
				if (item.Key.Length > s.Length && item.Key.StartsWith(s) && (text == null || item.Key.Length > text.Length))
				{
					text = item.Key;
					result = item.Value;
				}
			}
			return result;
		}

		private static string PrefixEn(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return null;
			}
			string text = null;
			string text2 = null;
			foreach (KeyValuePair<string, string> item in Map)
			{
				if (item.Key.Length > s.Length && item.Key.StartsWith(s) && (text == null || item.Key.Length > text.Length))
				{
					text = item.Key;
					text2 = item.Value;
				}
			}
			if (text == null)
			{
				return null;
			}
			int num = (int)Math.Round((double)s.Length * (double)text2.Length / (double)text.Length);
			if (num < 1)
			{
				num = 1;
			}
			if (num > text2.Length)
			{
				num = text2.Length;
			}
			int num2 = -1;
			for (int i = 0; i < 14; i++)
			{
				if (num2 >= 0)
				{
					break;
				}
				int[] array = new int[2]
				{
					num + i,
					num - i
				};
				foreach (int num3 in array)
				{
					if (num3 > 0 && num3 <= text2.Length && text2[num3 - 1] == ' ')
					{
						num2 = num3;
						break;
					}
				}
			}
			if (num2 > 0)
			{
				num = num2;
			}
			return text2.Substring(0, num);
		}

		private static void LogMiss(string s)
		{
			if (!_debugOn)
			{
				return;
			}
			try
			{
				lock (CorpLock)
				{
					File.AppendAllText("C:\\Users\\User\\Desktop\\Docker_Containers\\lunar_i18n\\work\\untranslated.txt", s.Replace("\n", "\\n").Replace("\r", "\\r") + "\n", Encoding.UTF8);
				}
			}
			catch
			{
			}
			Log.LogWarning((object)("MISS: " + s.Replace("\n", "\\n")));
		}

		private static void UnrotateAndWiden(object inst)
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				TMP_Text val = (TMP_Text)((inst is TMP_Text) ? inst : null);
				if ((Object)(object)val == (Object)null)
				{
					return;
				}
				RectTransform rectTransform = val.rectTransform;
				if ((Object)(object)rectTransform == (Object)null)
				{
					return;
				}
				int item = InstId(inst);
				lock (Widened)
				{
					if (!Widened.Add(item))
					{
						return;
					}
				}
				rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x * 2f, rectTransform.sizeDelta.y);
				Quaternion identity = Quaternion.identity;
				if (((Transform)rectTransform).localRotation != identity)
				{
					((Transform)rectTransform).localRotation = identity;
					Log.LogInfo((object)("UNROTATE go=" + ((Object)((Component)val).gameObject).name));
				}
				Transform parent = ((Transform)rectTransform).parent;
				if ((Object)(object)parent != (Object)null && parent.localRotation != identity)
				{
					parent.localRotation = identity;
					if (_debugOn)
					{
						Log.LogInfo((object)("UNROTATE-PARENT go=" + ((Object)parent).name));
					}
				}
				if (_debugOn)
				{
					ManualLogSource log = Log;
					string name = ((Object)((Component)val).gameObject).name;
					Rect rect = rectTransform.rect;
					log.LogInfo((object)("FLATTEN go=" + name + " w=" + rect.width));
				}
			}
			catch
			{
			}
		}

		private static string StripTags(string s)
		{
			StringBuilder stringBuilder = new StringBuilder(s.Length);
			for (int i = 0; i < s.Length; i++)
			{
				if (s[i] == '<')
				{
					int num = s.IndexOf('>', i);
					if (num > i)
					{
						i = num;
						continue;
					}
				}
				if (s[i] == '\r')
				{
					continue;
				}
				if (s[i] == '\\' && i + 1 < s.Length && (s[i + 1] == 'n' || s[i + 1] == 'r'))
				{
					if (s[i + 1] == 'n')
					{
						stringBuilder.Append('\n');
					}
					i++;
				}
				else if (s[i] != '\u200b' && s[i] != '\u200c' && s[i] != '\u200d' && s[i] != '\ufeff' && s[i] != '\u2060')
				{
					stringBuilder.Append(s[i]);
				}
			}
			return stringBuilder.ToString();
		}

		private ConfigEntry<float> Bind(string sect, string key, float def, string desc)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			return ((BasePlugin)this).Config.Bind<float>(sect, key, def, new ConfigDescription(desc, (AcceptableValueBase)null, Array.Empty<object>()));
		}

		internal static void TryPatchXrGate()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Expected O, but got Unknown
			if (_harmony == null)
			{
				return;
			}
			try
			{
				Type type = AccessTools.TypeByName("GameDataStore");
				if (type == null)
				{
					return;
				}
				BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
				bool flag = false;
				string[] array = new string[4] { "AwakeBase", "Awake", "Start", "LateStart" };
				foreach (string name in array)
				{
					MethodInfo method = type.GetMethod(name, bindingAttr, null, Type.EmptyTypes, null);
					if (method != null)
					{
						_harmony.Patch((MethodBase)method, new HarmonyMethod(typeof(Plugin), "XrGatePrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
						flag = true;
					}
				}
				if (flag)
				{
					_xrGatePatched = true;
					Log.LogInfo((object)"[xr] ExtraPatch_XR gate patched on GameDataStore lifecycle");
				}
				EnsureXrFlag();
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[xr] gate patch err: " + ex.Message));
			}
		}

		private static void XrGatePrefix()
		{
			try
			{
				bool flag = default(bool);
				int num;
				if (_xrFlagF != null)
				{
					object value = _xrFlagF.GetValue(null);
					if (value is bool)
					{
						flag = (bool)value;
						num = 1;
					}
					else
					{
						num = 0;
					}
				}
				else
				{
					num = 0;
				}
				if (((uint)num & (flag ? 1u : 0u)) == 0)
				{
					EnsureXrFlag();
				}
			}
			catch
			{
			}
		}

		internal static void EnsureXrFlag()
		{
			try
			{
				object value;
				if (_xrFlagF == null)
				{
					Type type = AccessTools.TypeByName("GameDataStore");
					if (type == null)
					{
						return;
					}
					BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
					_xrFlagF = type.GetField("ExtraPatch_XR", bindingAttr);
					if (_xrFlagF == null)
					{
						_xrFlagF = AccessTools.Field(type, "ExtraPatch_XR");
					}
					if (_xrFlagF == null)
					{
						PropertyInfo propertyInfo = type.GetProperty("ExtraPatch_XR", bindingAttr) ?? AccessTools.Property(type, "ExtraPatch_XR");
						if (propertyInfo != null)
						{
							value = propertyInfo.GetValue(null);
							bool flag = default(bool);
							int num;
							if (value is bool)
							{
								flag = (bool)value;
								num = 1;
							}
							else
							{
								num = 0;
							}
							if (((uint)num & (flag ? 1u : 0u)) == 0)
							{
								propertyInfo.SetValue(null, true);
								Log.LogInfo((object)"[xr] ExtraPatch_XR (prop) forced true");
							}
							_xrGateDone = true;
						}
						else if (!_xrFlagLogged)
						{
							_xrFlagLogged = true;
							Log.LogWarning((object)"[xr] ExtraPatch_XR field/prop not found on GameDataStore");
						}
						return;
					}
				}
				value = _xrFlagF.GetValue(null);
				bool flag2 = default(bool);
				int num2;
				if (value is bool)
				{
					flag2 = (bool)value;
					num2 = 1;
				}
				else
				{
					num2 = 0;
				}
				if (((uint)num2 & (flag2 ? 1u : 0u)) == 0)
				{
					_xrFlagF.SetValue(null, true);
					Log.LogInfo((object)"[xr] GameDataStore.ExtraPatch_XR forced true — game XR init unblocked");
				}
				else if (!_xrGateDone)
				{
					_xrGateDone = true;
				}
			}
			catch (Exception ex)
			{
				if (!_xrFlagLogged)
				{
					_xrFlagLogged = true;
					Log.LogWarning((object)("[xr] flag set err: " + ex.Message));
				}
			}
		}

		internal static bool IsXrActive()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Invalid comparison between Unknown and I4
			if (ForceFollow)
			{
				return true;
			}
			foreach (Camera item in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
			{
				if (DialogHeadFollow.SafeStereo(item))
				{
					return true;
				}
			}
			foreach (Camera item2 in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
			{
				if ((Object)(object)item2 != (Object)null && ((Behaviour)item2).isActiveAndEnabled && (int)item2.cameraType == 8)
				{
					return true;
				}
			}
			try
			{
				if (!_gdsXrTried)
				{
					_gdsXrTried = true;
					Type type = AccessTools.TypeByName("GameDataStore");
					if (type != null)
					{
						BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
						_gdsXrSubsProp = type.GetProperty("XRSubsystemsStarted", bindingAttr);
						_gdsXrProp = type.GetProperty("XR", bindingAttr);
						if (_gdsXrSubsProp == null && _gdsXrProp == null)
						{
							Log.LogWarning((object)"[xr] GameDataStore XR props not found (XRSubsystemsStarted/XR)");
						}
					}
				}
				bool flag = default(bool);
				int num;
				if (_gdsXrSubsProp != null)
				{
					object value = _gdsXrSubsProp.GetValue(null);
					if (value is bool)
					{
						flag = (bool)value;
						num = 1;
					}
					else
					{
						num = 0;
					}
				}
				else
				{
					num = 0;
				}
				if (((uint)num & (flag ? 1u : 0u)) != 0)
				{
					return true;
				}
				bool flag2 = default(bool);
				int num2;
				if (_gdsXrProp != null)
				{
					object value = _gdsXrProp.GetValue(null);
					if (value is bool)
					{
						flag2 = (bool)value;
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
				}
				else
				{
					num2 = 0;
				}
				if (((uint)num2 & (flag2 ? 1u : 0u)) != 0)
				{
					return true;
				}
			}
			catch
			{
			}
			try
			{
				if (!_vrPropTried)
				{
					_vrPropTried = true;
					Type type2 = AccessTools.TypeByName("RuntimeUtilities");
					if (type2 != null)
					{
						_vrProp = type2.GetProperty("isVREnabled");
					}
				}
				if (_vrProp != null)
				{
					object value2 = _vrProp.GetValue(null);
					bool flag3 = default(bool);
					int num3;
					if (value2 is bool)
					{
						flag3 = (bool)value2;
						num3 = 1;
					}
					else
					{
						num3 = 0;
					}
					if (((uint)num3 & (flag3 ? 1u : 0u)) != 0)
					{
						return true;
					}
				}
			}
			catch
			{
			}
			return false;
		}

		internal static object ResolveFieldOrProp(Type t, object inst, string name)
		{
			try
			{
				FieldInfo fieldInfo = t.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? AccessTools.Field(t, name);
				if (fieldInfo != null)
				{
					return fieldInfo.GetValue(inst);
				}
				PropertyInfo propertyInfo = t.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? AccessTools.Property(t, name);
				if (propertyInfo != null)
				{
					return propertyInfo.GetValue(inst);
				}
			}
			catch
			{
			}
			return null;
		}

		private static void XrPrefixRectLog(Component inst, object unused)
		{
			try
			{
				long num = DialogHeadFollow.Ms();
				if (num - _xrRectLogT >= 5000)
				{
					_xrRectLogT = num;
					Type type = (((Object)(object)inst != (Object)null) ? ((object)inst).GetType() : null);
					string text = ((!(type != null)) ? "-" : ((type.GetField("conversationRect", BindingFlags.Instance | BindingFlags.NonPublic) != null) ? "field" : ((type.GetProperty("conversationRect", BindingFlags.Instance | BindingFlags.NonPublic) != null) ? "prop" : "NONE")));
					string text2 = "?";
					try
					{
						text2 = Convert.ToString(ResolveFieldOrProp(type, inst, "conversationRect")) ?? "null";
					}
					catch (Exception ex)
					{
						text2 = "err:" + ex.GetType().Name;
					}
					Log.LogInfo((object)string.Format("[dialog] sync prefix: inst={0} type={1} access={2} rectVal={3}", ((Object)(object)inst != (Object)null) ? ((Object)inst).name : "null", (type != null) ? type.FullName : "null", text, text2));
				}
			}
			catch
			{
			}
		}

		internal static void DiagErr(string where, Exception e)
		{
			long num = DialogHeadFollow.Ms();
			if (num - _diagErrT < 10000)
			{
				_diagErrT = num;
				Log.LogWarning((object)("[dialog] " + where + ": " + e.GetType().Name + ": " + e.Message));
			}
		}

		private static string RootName(Transform t)
		{
			try
			{
				while ((Object)(object)t.parent != (Object)null)
				{
					t = t.parent;
				}
				return ((Object)t).name;
			}
			catch
			{
				return "?";
			}
		}

		internal static void DumpCanvases(string tag)
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				foreach (Canvas item in Resources.FindObjectsOfTypeAll<Canvas>())
				{
					GameObject val = (((Object)(object)item == (Object)null) ? null : ((Component)item).gameObject);
					if (!((Object)(object)val == (Object)null) && val.activeInHierarchy)
					{
						RectTransform component = ((Component)item).GetComponent<RectTransform>();
						string text = ((Object)val).name;
						Transform parent = val.transform.parent;
						int num = 0;
						while ((Object)(object)parent != (Object)null && num++ < 6)
						{
							text = ((Object)parent).name + "/" + text;
							parent = parent.parent;
						}
						Log.LogInfo((object)("[canvas] " + tag + " name=" + ((Object)item).name + " mode=" + ((object)item.renderMode/*cast due to .constrained prefix*/).ToString() + " sort=" + item.sortingOrder + " root=" + RootName(val.transform) + " chain=" + text + " wpos=" + (((Object)(object)component != (Object)null) ? ((object)((Transform)component).position/*cast due to .constrained prefix*/).ToString() : "-") + " wscale=" + (((Object)(object)component != (Object)null) ? ((object)((Transform)component).lossyScale/*cast due to .constrained prefix*/).ToString() : "-")));
					}
				}
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[canvas] dump err: " + ex.Message));
			}
		}

		internal static void HarmonizeCanvases(RectTransform rootRt)
		{
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Invalid comparison between Unknown and I4
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)rootRt == (Object)null)
			{
				return;
			}
			try
			{
				foreach (Canvas item in Resources.FindObjectsOfTypeAll<Canvas>())
				{
					if ((Object)(object)item == (Object)null || (Object)(object)((Component)item).gameObject == (Object)null || !((Component)item).gameObject.activeInHierarchy)
					{
						continue;
					}
					Transform transform = ((Component)item).transform;
					bool flag = (Object)(object)transform == (Object)(object)rootRt;
					bool flag2 = false;
					Transform parent = transform.parent;
					while ((Object)(object)parent != (Object)null)
					{
						if ((Object)(object)parent == (Object)(object)rootRt)
						{
							flag2 = true;
							break;
						}
						parent = parent.parent;
					}
					if (!flag && !flag2)
					{
						string text = (((Object)item).name + " " + RootName(transform)).ToLowerInvariant();
						if (!text.Contains("conv") && !text.Contains("popup") && !text.Contains("notif") && !text.Contains("dialog"))
						{
							continue;
						}
						try
						{
							transform.SetParent((Transform)(object)rootRt, true);
						}
						catch
						{
							continue;
						}
					}
					if ((int)item.renderMode != 2)
					{
						item.renderMode = (RenderMode)2;
					}
					if (!flag)
					{
						transform.localScale = Vector3.one;
						continue;
					}
					RectTransform component = ((Component)item).GetComponent<RectTransform>();
					if ((Object)(object)component != (Object)null && component.sizeDelta.x > 1f)
					{
						transform.localScale = Vector3.one * (0.7f / component.sizeDelta.x);
					}
				}
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[canvas] harmonize err: " + ex.Message));
			}
		}

		internal static void ForceWorldCanvas(RectTransform rect)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Invalid comparison between Unknown and I4
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				Canvas componentInParent = ((Component)rect).GetComponentInParent<Canvas>();
				if (!((Object)(object)componentInParent == (Object)null) && (int)componentInParent.renderMode != 2)
				{
					componentInParent.renderMode = (RenderMode)2;
					RectTransform component = ((Component)componentInParent).GetComponent<RectTransform>();
					if ((Object)(object)component != (Object)null && component.sizeDelta.x > 1f)
					{
						((Component)componentInParent).transform.localScale = Vector3.one * (0.7f / component.sizeDelta.x);
					}
					Log.LogInfo((object)("[dialog] canvas forced WorldSpace for desktop test (scale=" + ((Component)componentInParent).transform.localScale.x.ToString("F4") + ")"));
				}
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[dialog] ForceWorldCanvas err: " + ex.Message));
			}
		}

		internal static DialogHeadFollow AttachDialogFollower(RectTransform rect)
		{
			if ((Object)(object)rect == (Object)null)
			{
				return null;
			}
			if (!((Component)rect).gameObject.activeInHierarchy)
			{
				return null;
			}
			if (_attachLogged.Add(((Object)((Component)rect).gameObject).GetInstanceID()))
			{
				Log.LogInfo((object)("[dialog] attach inst=" + ((Object)((Component)rect).gameObject).GetInstanceID() + " rect=" + ((Object)rect).name));
			}
			DialogHeadFollow dialogHeadFollow = ((Component)rect).GetComponent<DialogHeadFollow>();
			if ((Object)(object)dialogHeadFollow == (Object)null)
			{
				dialogHeadFollow = ((Component)rect).gameObject.AddComponent<DialogHeadFollow>();
			}
			dialogHeadFollow.Target = rect;
			if (ForceWorldSpace)
			{
				ForceWorldCanvas(rect);
			}
			if (ForceWorldSpace)
			{
				Canvas componentInParent = ((Component)rect).GetComponentInParent<Canvas>();
				RectTransform val = (componentInParent != null) ? (componentInParent.transform as RectTransform) : null;
				if ((Object)(object)val != (Object)null && (Object)(object)val != (Object)(object)rect)
				{
					dialogHeadFollow.Target = val;
					dialogHeadFollow.RigidRoot = true;
					HarmonizeCanvases(val);
					if (DialogHeadFollow.DebugOn)
					{
						Log.LogInfo((object)("[dialog] driving root canvas " + ((Object)val).name + " (rigid box+text)"));
						DumpCanvases("attach");
					}
				}
			}
			if (!DialogHeadFollow.Active.Contains(dialogHeadFollow))
			{
				DialogHeadFollow.Active.Add(dialogHeadFollow);
			}
			dialogHeadFollow.InitializeAndSnap();
			return dialogHeadFollow;
		}

		internal static void TryPatchConvHooks()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected O, but got Unknown
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Expected O, but got Unknown
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Expected O, but got Unknown
			if (_convHooksPatched || _harmony == null)
			{
				return;
			}
			Type type = AccessTools.TypeByName("ConversationUIRectXController");
			if (!(type == null))
			{
				BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
				bool flag = false;
				MethodInfo method = type.GetMethod("SyncToCharacterWorldXR", bindingAttr);
				if (method != null)
				{
					_harmony.Patch((MethodBase)method, new HarmonyMethod(typeof(Plugin), "DialogXrPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					flag = true;
				}
				MethodInfo method2 = type.GetMethod("SyncToCharacterScreenX", bindingAttr);
				if (method2 != null)
				{
					_harmony.Patch((MethodBase)method2, new HarmonyMethod(typeof(Plugin), "DialogXrPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					flag = true;
				}
				MethodInfo method3 = type.GetMethod("Start", bindingAttr);
				if (method3 != null)
				{
					_harmony.Patch((MethodBase)method3, (HarmonyMethod)null, new HarmonyMethod(typeof(Plugin), "ConvStartPost", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					flag = true;
				}
				if (flag)
				{
					_convHooksPatched = true;
					Log.LogInfo((object)("[dialog] conv hooks installed via lazy retry (xr=" + (method != null) + ", screen=" + (method2 != null) + ", start=" + (method3 != null) + ")"));
				}
			}
		}

		private static void ConvStartPost(Component __instance)
		{
			if ((Object)(object)__instance != (Object)null && !ConvInstances.Contains(__instance))
			{
				ConvInstances.Add(__instance);
				if (DialogHeadFollow.DebugOn)
				{
					Log.LogInfo((object)"[dialog] controller instance registered");
				}
			}
		}

		private static bool DialogXrPrefix(Component __instance)
		{
			if (DialogHeadFollow.Ms() - _syncHbT > 2000)
			{
				_syncHbT = DialogHeadFollow.Ms();
				Log.LogInfo((object)string.Format("[dialog] sync hook fired inst={0} xr={1}", ((Object)(object)__instance != (Object)null) ? ((Object)__instance).name : "null", IsXrActive()));
			}
			if ((Object)(object)__instance == (Object)null)
			{
				return true;
			}
			if (!IsXrActive())
			{
				return true;
			}
			DialogHeadFollow.SuppressVanilla = true;
			try
			{
				DialogHeadFollow.Pump(0.016f, "syncXR");
			}
			catch (Exception e)
			{
				DiagErr("syncPump", e);
			}
			try
			{
				DialogFollowBinder.Poll();
			}
			catch (Exception e2)
			{
				DiagErr("syncPoll", e2);
			}
			DialogHeadFollow.SuppressVanilla = false;
			object obj = ResolveFieldOrProp(((object)__instance).GetType(), __instance, "conversationRect");
			RectTransform val = (RectTransform)((obj is RectTransform) ? obj : null);
			if ((Object)(object)val == (Object)null)
			{
				XrPrefixRectLog(__instance, null);
				return true;
			}
			DialogHeadFollow dialogHeadFollow = AttachDialogFollower(val);
			Log.LogInfo((object)("[dialog] head-follow attached -> conversationRect " + ((Object)val).name));
			if ((Object)(object)dialogHeadFollow != (Object)null)
			{
				dialogHeadFollow.InitializeAndSnap();
			}
			return false;
		}

		private static void Diag(object inst, string after)
		{
			try
			{
				if (_debugOn)
				{
					int num = Interlocked.Increment(ref diagCount);
					if (inst != null && num <= 200)
					{
						string text = "DIAG #" + num + " out=[" + (after ?? "NULL").Replace("\n", "\\n").Replace("\r", "\\r") + "]";
						Log.LogInfo((object)text);
					}
				}
			}
			catch
			{
			}
		}
	}
	public class DialogHeadFollow : MonoBehaviour
	{
		public static float Distance = 0.9f;

		public static float HeightBias = 0.05f;

		public static float FollowK = 6f;

		public static float ConeDeg = 35f;

		public static float PitchBlend = 0.15f;

		public static bool DebugOn = false;

		internal static readonly ManualLogSource _log = Logger.CreateLogSource("LunarI18n");

		private long _dbgMs;

		public RectTransform Target;

		private static readonly long _bootTicks = Stopwatch.GetTimestamp();

		internal static readonly List<DialogHeadFollow> Active = new List<DialogHeadFollow>();

		private int _lastFrame = -1;

		private Vector3 _anchorFwd;

		private bool _hasAnchor;

		private static bool _censused;

		private long _lastStepMs;

		private long _lastVanillaMs;

		private long _lastProbeMs;

		private long _lastHierMs;

		private Vector3 _lastProbePos;

		private Quaternion _lastProbeRot;

		private bool _lastBlocked;

		private Vector3 _lastAdjPos;

		private Vector3 _lastHierPos;

		private Vector3 _commitDir;

		private string _lastHitName = "-";

		private long _lastProbeLogMs;

		internal static bool DebugLog;

		private static readonly HashSet<int> _tmpMoveIds = new HashSet<int>();

		private long _lastDtMs;

		private bool _wasActive;

		private string _carrier = "unmarked";

		private bool _keepAliveStarted;

		internal bool _snapped;

		private static readonly Collider[] HitBuffer = (Collider[])(object)new Collider[4];

		private static readonly Collider[] ScanBuffer = (Collider[])(object)new Collider[24];

		private readonly List<Tuple<Transform, Vector3, Quaternion>> _moves = new List<Tuple<Transform, Vector3, Quaternion>>();

		private bool _collected;

		private readonly List<Collider> _self = new List<Collider>();

		public bool RigidRoot;

		public Component ConvController;

		private MethodInfo _syncXR;

		private bool _syncXTried;

		internal static bool SuppressVanilla;

		private Transform Owned
		{
			get
			{
				if (!((Object)(object)Target != (Object)null))
				{
					return ((Component)this).transform;
				}
				return (Transform)(object)Target;
			}
		}

		internal static long Ms()
		{
			return (Stopwatch.GetTimestamp() - _bootTicks) * 1000 / Stopwatch.Frequency;
		}

		private void OnEnable()
		{
			if (!Active.Contains(this))
			{
				Active.Add(this);
			}
		}

		private void OnDisable()
		{
			Active.Remove(this);
		}

		internal static void Pump(float dt, string carrier)
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			if (DebugOn && ((Il2CppArrayBase<Camera>)(object)Camera.allCameras).Length > 0 && !_censused && Ms() > 3000)
			{
				StringBuilder stringBuilder = new StringBuilder("[dialog] cam census:");
				foreach (Camera item in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
				{
					string arg = "?";
					string arg2 = "?";
					bool flag = false;
					try
					{
						arg = ((Object)item).name;
						flag = item.stereoEnabled;
						arg2 = ((object)item.cameraType/*cast due to .constrained prefix*/).ToString();
					}
					catch
					{
					}
					stringBuilder.Append($" {arg}(stereo={flag},type={arg2})");
				}
				_log.LogInfo((object)stringBuilder.ToString());
				_censused = true;
			}
			for (int i = 0; i < Active.Count; i++)
			{
				if ((Object)(object)Active[i] != (Object)null)
				{
					Active[i].Step(dt, carrier);
				}
			}
		}

		public void Step(float dt)
		{
			Step(dt, "unmarked");
		}

		public void Step(float dt, string carrier)
		{
			Transform owned = Owned;
			if (!((Object)(object)owned != (Object)null) || !((Component)owned).gameObject.activeInHierarchy)
			{
				_wasActive = false;
				return;
			}
			if (!_wasActive)
			{
				_wasActive = true;
				InitializeAndSnap();
			}
			long num = Ms();
			if (num - _lastStepMs >= 8)
			{
				float dt2 = ((_lastDtMs == 0L) ? 0.016f : ((float)(num - _lastDtMs) / 1000f));
				_lastStepMs = num;
				_lastDtMs = num;
				_carrier = carrier;
				StepBodyReal(dt2);
			}
		}

		public void InitializeAndSnap()
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			Camera val = ResolveCam();
			Transform owned = Owned;
			if ((Object)(object)val == (Object)null)
			{
				_log.LogInfo((object)"[dialog] snap FAIL: no camera");
				return;
			}
			Vector3 anchorFwd = Vector3.ProjectOnPlane(((Component)val).transform.forward, Vector3.up);
			if (anchorFwd.sqrMagnitude < 1E-06f)
			{
				anchorFwd = Vector3.forward;
			}
			anchorFwd.Normalize();
			_anchorFwd = anchorFwd;
			_hasAnchor = true;
			Vector3 val2 = ((Component)val).transform.position + _anchorFwd * Distance + Vector3.up * HeightBias;
			Quaternion val3 = Quaternion.LookRotation(((Component)val).transform.forward, Vector3.up);
			Quaternion val4 = Quaternion.Slerp(Quaternion.LookRotation(_anchorFwd, Vector3.up), val3, PitchBlend);
			_ = owned.position;
			if (!_collected)
			{
				CollectMoves();
			}
			NeutralizeInnerRot(owned);
			owned.SetPositionAndRotation(val2, val4);
			ApplyMoves(owned, val);
			_snapped = true;
			if (!_keepAliveStarted)
			{
				_keepAliveStarted = true;
				((MonoBehaviour)this).InvokeRepeating("KeepAliveTick", 0.016f, 0.016f);
			}
		}

		private static void AlignFacing(Transform ttT, Transform alignTo, Camera cam)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)ttT == (Object)null || (Object)(object)alignTo == (Object)null || (Object)(object)cam == (Object)null)
			{
				return;
			}
			Vector3 val = ((Component)cam).transform.position - ttT.position;
			if (!(val.sqrMagnitude < 1E-06f))
			{
				val.Normalize();
				Vector3 val2 = Vector3.ProjectOnPlane(val, Vector3.up);
				if (val2.sqrMagnitude < 1E-06f)
				{
					val2 = Vector3.forward;
				}
				Quaternion val3 = Quaternion.LookRotation(val2.normalized, Vector3.up);
				if (ScaleDetSign(ttT, alignTo) > 0f)
				{
					val3 *= Quaternion.Euler(0f, 180f, 0f);
				}
				if (Quaternion.Angle(ttT.rotation, val3) > 5f)
				{
					ttT.rotation = val3;
				}
			}
		}

		private static float ScaleDetSign(Transform t, Transform stop)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			float num = 1f;
			Transform val = t;
			while ((Object)(object)val != (Object)null && (Object)(object)val != (Object)(object)stop)
			{
				num *= val.localScale.x * val.localScale.y * val.localScale.z;
				val = val.parent;
			}
			return num;
		}

		private static void NeutralizeInnerRot(Transform own)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected O, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)own == (Object)null)
			{
				return;
			}
			Quaternion identity = Quaternion.identity;
			IEnumerator enumerator = own.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Transform val = (Transform)enumerator.Current;
					if ((((Object)val).name.StartsWith("Conv") || ((Object)val).name.StartsWith("Popup")) && val.localRotation != identity)
					{
						val.localRotation = identity;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}

		private void ApplyMoves(Transform own2, Camera cam)
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			foreach (Tuple<Transform, Vector3, Quaternion> move in _moves)
			{
				Transform item = move.Item1;
				if (!((Object)(object)item == (Object)null))
				{
					item.position = own2.TransformPoint(move.Item2);
					if (_tmpMoveIds.Contains(((Object)item).GetInstanceID()))
					{
						AlignFacing(item, own2, cam);
					}
					else
					{
						item.rotation = own2.rotation * move.Item3;
					}
				}
			}
		}

		public void ReapplyPose()
		{
			Transform owned = Owned;
			if (!((Object)(object)owned == (Object)null))
			{
				ApplyMoves(owned, ResolveCam());
			}
		}

		private void KeepAliveTick()
		{
			if (Active.Contains(this))
			{
				Step(0.016f, "keepalive");
			}
		}

		private void LogHierarchy(Transform own, Camera cam)
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				StringBuilder stringBuilder = new StringBuilder("[dialog] hierarchy rect=");
				stringBuilder.Append(((Object)own).name);
				Transform val = own;
				for (int i = 0; i < 6; i++)
				{
					if (!((Object)(object)val != (Object)null))
					{
						break;
					}
					stringBuilder.Append(" <- ");
					stringBuilder.Append(((Object)(object)val.parent != (Object)null) ? ((Object)val.parent).name : "ROOT");
					val = val.parent;
				}
				Canvas componentInParent = ((Component)own).GetComponentInParent<Canvas>();
				stringBuilder.Append(" canvas=").Append(((Object)(object)componentInParent != (Object)null) ? (((Object)componentInParent).name + "/" + ((object)componentInParent.renderMode/*cast due to .constrained prefix*/).ToString()) : "NULL");
				stringBuilder.Append(" children=").Append(own.childCount);
				for (int j = 0; j < own.childCount && j < 5; j++)
				{
					stringBuilder.Append(' ').Append(((Object)own.GetChild(j)).name);
				}
				_log.LogInfo((object)stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				_log.LogWarning((object)("[dialog] hierarchy log fail: " + ex.Message));
			}
		}

		private void CollectSelf()
		{
			_self.Clear();
			foreach (Collider componentsInChild in ((Component)Owned).GetComponentsInChildren<Collider>(true))
			{
				if ((Object)(object)componentsInChild != (Object)null)
				{
					_self.Add(componentsInChild);
				}
			}
			foreach (Tuple<Transform, Vector3, Quaternion> move in _moves)
			{
				if (!((Object)(object)move.Item1 != (Object)null))
				{
					continue;
				}
				foreach (Collider component in ((Component)move.Item1).GetComponents<Collider>())
				{
					if ((Object)(object)component != (Object)null && !_self.Contains(component))
					{
						_self.Add(component);
					}
				}
			}
		}

		private void Self(bool on)
		{
			for (int i = 0; i < _self.Count; i++)
			{
				if ((Object)(object)_self[i] != (Object)null)
				{
					_self[i].enabled = on;
				}
			}
		}

		private static bool IsSceneProp(Renderer r)
		{
			try
			{
				if ((Object)(object)r == (Object)null)
				{
					return false;
				}
				if ((Object)(object)((Component)r).GetComponentInParent<Canvas>() != (Object)null)
				{
					return false;
				}
				return true;
			}
			catch
			{
				return false;
			}
		}

		private static bool IsDialogVisual(Transform t)
		{
			try
			{
				Transform val = t;
				while ((Object)(object)val != (Object)null)
				{
					if ((Object)(object)((Component)val).GetComponent<Canvas>() != (Object)null)
					{
						return ((Object)val).name.IndexOf("Conv") >= 0;
					}
					val = val.parent;
				}
			}
			catch
			{
			}
			return false;
		}

		private void AddMove(Transform own, Transform vis, HashSet<Transform> seen)
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)vis == (Object)null) && !((Object)(object)vis == (Object)(object)own) && seen.Add(vis) && (!((Object)(object)((Component)vis).GetComponent<Renderer>() == (Object)null) || !((Object)(object)((Component)vis).GetComponent<TMP_Text>() == (Object)null)) && IsDialogVisual(vis) && !vis.IsChildOf(own))
			{
				if ((Object)(object)((Component)vis).GetComponent<TMP_Text>() != (Object)null)
				{
					_tmpMoveIds.Add(((Object)vis).GetInstanceID());
				}
				_moves.Add(Tuple.Create<Transform, Vector3, Quaternion>(vis, own.InverseTransformPoint(vis.position), Quaternion.Inverse(own.rotation) * vis.rotation));
			}
		}

		private void CollectMoves()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			_collected = true;
			if (RigidRoot)
			{
				return;
			}
			Camera val = ResolveCam();
			Transform owned = Owned;
			HashSet<Transform> hashSet = new HashSet<Transform>();
			Transform parent = owned.parent;
			while ((Object)(object)parent != (Object)null)
			{
				foreach (TMP_Text componentsInChild in ((Component)parent).GetComponentsInChildren<TMP_Text>(true))
				{
					AddMove(owned, componentsInChild.transform, hashSet);
				}
				foreach (Renderer componentsInChild2 in ((Component)parent).GetComponentsInChildren<Renderer>(true))
				{
					if ((Object)(object)componentsInChild2 != (Object)null && (Object)(object)((Component)componentsInChild2).transform != (Object)null && !IsSceneProp(componentsInChild2))
					{
						AddMove(owned, ((Component)componentsInChild2).transform, hashSet);
					}
				}
				if ((Object)(object)parent.parent == (Object)null)
				{
					break;
				}
				parent = parent.parent;
			}
			int num = Physics.OverlapSphereNonAlloc(owned.position + Vector3.up * HeightBias, 1.4f, ScanBuffer);
			for (int i = 0; i < num; i++)
			{
				Collider val2 = ScanBuffer[i];
				if ((Object)(object)val2 == (Object)null || (Object)(object)((Component)val2).transform == (Object)null || ((Object)(object)val != (Object)null && (((Component)val2).transform.IsChildOf(((Component)val).transform) || (Object)(object)((Component)val2).transform.root == (Object)(object)((Component)val).transform.root)))
				{
					continue;
				}
				Transform val3 = ((Component)val2).transform;
				for (int j = 0; j < 4; j++)
				{
					if (!((Object)(object)val3 != (Object)null))
					{
						break;
					}
					if (!((Object)(object)((Component)val3).GetComponent<Renderer>() == (Object)null))
					{
						break;
					}
					if (!((Object)(object)((Component)val3).GetComponent<TMP_Text>() == (Object)null))
					{
						break;
					}
					if (!((Object)(object)val3.parent != (Object)null))
					{
						break;
					}
					val3 = val3.parent;
				}
				if (!((Object)(object)val3 == (Object)null) && !((Object)(object)val3 == (Object)(object)owned) && hashSet.Add(val3) && (!((Object)(object)((Component)val3).GetComponent<Renderer>() == (Object)null) || !((Object)(object)((Component)val3).GetComponent<TMP_Text>() == (Object)null)) && IsDialogVisual(val3))
				{
					if ((Object)(object)((Component)val3).GetComponent<TMP_Text>() != (Object)null)
					{
						_tmpMoveIds.Add(((Object)val3).GetInstanceID());
					}
					_moves.Add(Tuple.Create<Transform, Vector3, Quaternion>(val3, owned.InverseTransformPoint(val3.position), Quaternion.Inverse(owned.rotation) * val3.rotation));
				}
			}
			CollectSelf();
		}

		internal static Camera XrActiveCam()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Invalid comparison between Unknown and I4
			foreach (Camera item in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
			{
				if (SafeStereo(item))
				{
					return item;
				}
			}
			foreach (Camera item2 in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
			{
				if ((Object)(object)item2 != (Object)null && ((Behaviour)item2).isActiveAndEnabled && (int)item2.cameraType == 8)
				{
					return item2;
				}
			}
			return null;
		}

		internal static bool SafeStereo(Camera c)
		{
			try
			{
				return (Object)(object)c != (Object)null && ((Behaviour)c).isActiveAndEnabled && c.stereoEnabled;
			}
			catch
			{
				return false;
			}
		}

		private Camera ResolveCam()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Invalid comparison between Unknown and I4
			Camera val = CamFromController();
			if ((Object)(object)val != (Object)null)
			{
				return val;
			}
			foreach (Camera item in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
			{
				if ((Object)(object)item != (Object)null && SafeStereo(item))
				{
					return item;
				}
			}
			Camera main = Camera.main;
			if ((Object)(object)main != (Object)null && ((Behaviour)main).isActiveAndEnabled)
			{
				return main;
			}
			foreach (Camera item2 in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
			{
				if ((Object)(object)item2 != (Object)null && ((Behaviour)item2).isActiveAndEnabled && (int)item2.cameraType == 8)
				{
					return item2;
				}
			}
			foreach (Camera item3 in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
			{
				if ((Object)(object)item3 != (Object)null && ((Behaviour)item3).isActiveAndEnabled)
				{
					return item3;
				}
			}
			return null;
		}

		private bool TryVanillaPlacement()
		{
			if ((Object)(object)ConvController == (Object)null || SuppressVanilla)
			{
				return false;
			}
			if (!_syncXTried)
			{
				_syncXTried = true;
				_syncXR = ((object)ConvController).GetType().GetMethod("SyncToCharacterWorldXR", BindingFlags.Instance | BindingFlags.Public);
				if (_syncXR == null)
				{
					_log.LogInfo((object)"[dialog] SyncToCharacterWorldXR method not found on controller");
				}
			}
			if (_syncXR == null)
			{
				return false;
			}
			try
			{
				_syncXR.Invoke(ConvController, null);
				return true;
			}
			catch
			{
				return false;
			}
		}

		private Camera CamFromController()
		{
			if ((Object)(object)ConvController == (Object)null)
			{
				return null;
			}
			try
			{
				string[] array = new string[2] { "xrCamera", "worldCamera" };
				foreach (string name in array)
				{
					FieldInfo field = ((object)ConvController).GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field != null)
					{
						object? value = field.GetValue(ConvController);
						Camera val = (Camera)((value is Camera) ? value : null);
						if ((Object)(object)val != (Object)null && ((Behaviour)val).isActiveAndEnabled)
						{
							return val;
						}
					}
				}
			}
			catch
			{
			}
			return null;
		}

		private void LateUpdate()
		{
			Step(0.016f, "late");
		}

		private void StepBodyReal(float dt)
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0501: Unknown result type (might be due to invalid IL or missing references)
			//IL_0506: Unknown result type (might be due to invalid IL or missing references)
			//IL_050b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0510: Unknown result type (might be due to invalid IL or missing references)
			//IL_0512: Unknown result type (might be due to invalid IL or missing references)
			//IL_0519: Unknown result type (might be due to invalid IL or missing references)
			//IL_051e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0522: Unknown result type (might be due to invalid IL or missing references)
			//IL_0527: Unknown result type (might be due to invalid IL or missing references)
			//IL_052a: Unknown result type (might be due to invalid IL or missing references)
			//IL_052f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0533: Unknown result type (might be due to invalid IL or missing references)
			//IL_0535: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_058f: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0489: Unknown result type (might be due to invalid IL or missing references)
			//IL_048b: Unknown result type (might be due to invalid IL or missing references)
			//IL_045c: Unknown result type (might be due to invalid IL or missing references)
			//IL_045e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0460: Unknown result type (might be due to invalid IL or missing references)
			//IL_0465: Unknown result type (might be due to invalid IL or missing references)
			//IL_0476: Unknown result type (might be due to invalid IL or missing references)
			//IL_047b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_0312: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_0354: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Unknown result type (might be due to invalid IL or missing references)
			//IL_0377: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0402: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_040c: Unknown result type (might be due to invalid IL or missing references)
			//IL_040f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			//IL_0416: Unknown result type (might be due to invalid IL or missing references)
			//IL_0418: Unknown result type (might be due to invalid IL or missing references)
			//IL_041f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0424: Unknown result type (might be due to invalid IL or missing references)
			//IL_0429: Unknown result type (might be due to invalid IL or missing references)
			//IL_0407: Unknown result type (might be due to invalid IL or missing references)
			if (TryVanillaPlacement())
			{
				return;
			}
			Camera val = ResolveCam();
			if ((Object)(object)val == (Object)null)
			{
				Object.Destroy((Object)(object)this);
				return;
			}
			Vector3 val2 = Vector3.ProjectOnPlane(((Component)val).transform.forward, Vector3.up);
			if (val2.sqrMagnitude < 1E-06f)
			{
				val2 = Vector3.forward;
			}
			val2.Normalize();
			float num = 1f - Mathf.Exp((0f - FollowK) * dt);
			if (!_hasAnchor)
			{
				_anchorFwd = val2;
				_hasAnchor = true;
			}
			else if (Vector3.Angle(_anchorFwd, val2) > ConeDeg)
			{
				_anchorFwd = Vector3.Slerp(_anchorFwd, val2, num);
			}
			Vector3 val3 = ((Component)val).transform.position + _anchorFwd * Distance + Vector3.up * HeightBias;
			Transform owned = Owned;
			Vector3 val4;
			if (!_lastBlocked && Ms() - _lastProbeMs <= 100)
			{
				val4 = ((Component)val).transform.position - _lastProbePos;
				if (!(val4.sqrMagnitude > 0.0009f) && !(Quaternion.Angle(((Component)val).transform.rotation, _lastProbeRot) > 3f))
				{
					goto IL_04bc;
				}
			}
			_lastProbeMs = Ms();
			_lastProbePos = ((Component)val).transform.position;
			_lastProbeRot = ((Component)val).transform.rotation;
			Vector3 val5 = ((Component)val).transform.position + _anchorFwd * Distance + Vector3.up * HeightBias;
			Self(on: false);
			RaycastHit val6 = default(RaycastHit);
			bool flag = Physics.SphereCast(((Component)val).transform.position + Vector3.up * HeightBias, 0.22f, _anchorFwd, out val6, Distance, -1) && (!((Object)(object)val6.collider != (Object)null) || (!((Object)(object)((Component)val6.collider).transform == (Object)(object)owned) && !((Component)val6.collider).transform.IsChildOf(owned) && !((Component)val6.collider).transform.IsChildOf(((Component)val).transform)));
			if (flag)
			{
				val5 = val6.point - _anchorFwd * 0.24f;
			}
			Vector3 val7 = val5;
			for (int i = 0; i < 2; i++)
			{
				int num2 = Physics.OverlapSphereNonAlloc(val5, 0.22f, HitBuffer);
				bool flag2 = false;
				for (int j = 0; j < num2; j++)
				{
					Collider val8 = HitBuffer[j];
					if ((Object)(object)val8 == (Object)null || ((Component)val8).transform.IsChildOf(((Component)val).transform) || (Object)(object)((Component)val8).transform == (Object)(object)owned || ((Component)val8).transform.IsChildOf(owned))
					{
						continue;
					}
					Vector3 val9 = val5;
					Bounds bounds = val8.bounds;
					Vector3 val10 = val9 - bounds.center;
					if (val10.sqrMagnitude < 1E-06f)
					{
						val10 = _anchorFwd;
					}
					bounds = val8.bounds;
					val4 = bounds.extents;
					float magnitude = val4.magnitude;
					if (!(val10.magnitude > magnitude + 0.22f + 0.1f))
					{
						Vector3 val11 = ((Component)val).transform.right * Vector3.Dot(val10, ((Component)val).transform.right);
						Vector3 val12 = Vector3.up * Vector3.Dot(val10, Vector3.up);
						if (val11.sqrMagnitude < val12.sqrMagnitude)
						{
							val11 *= 2f;
						}
						val4 = val11 + val12 * 0.35f;
						Vector3 val13 = val4.normalized;
						if (val13.sqrMagnitude < 1E-06f)
						{
							val13 = _anchorFwd;
						}
						val5 += (_commitDir = ((_commitDir.sqrMagnitude > 1E-06f && Vector3.Dot(val13, _commitDir) > 0.25f) ? _commitDir : val13)) * 0.32f;
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					break;
				}
			}
			Self(on: true);
			if (!flag)
			{
				val4 = val5 - val7;
				if (val4.sqrMagnitude < 1E-08f)
				{
					_commitDir = Vector3.zero;
				}
			}
			_lastBlocked = flag;
			_lastAdjPos = val5;
			_lastHitName = ((flag && (Object)(object)val6.collider != (Object)null) ? ((Object)val6.collider).name : "-");
			goto IL_04bc;
			IL_04bc:
			if (_lastBlocked)
			{
				val3 = _lastAdjPos;
			}
			bool lastBlocked = _lastBlocked;
			Transform owned2 = Owned;
			Vector3 val14 = Vector3.Lerp(owned2.position, val3, num);
			Quaternion val15 = Quaternion.LookRotation(_anchorFwd, Vector3.up);
			Quaternion val16 = Quaternion.LookRotation(((Component)val).transform.forward, Vector3.up);
			Quaternion val17 = Quaternion.Slerp(val15, val16, PitchBlend);
			Quaternion val18 = Quaternion.Slerp(owned2.rotation, val17, num);
			owned2.SetPositionAndRotation(val14, val18);
			if (DebugOn && Ms() - _dbgMs > 1000)
			{
				_dbgMs = Ms();
				_log.LogInfo((object)$"[dialog] follow rect={((Object)owned2).name} carrier={_carrier} rectPos={owned2.position} camPos={((Component)val).transform.position} dist={Vector3.Distance(owned2.position, ((Component)val).transform.position):F2} cone={Vector3.Angle(_anchorFwd, val2):F1} blocked={(lastBlocked ? 1 : 0)}");
			}
			if (!_collected)
			{
				CollectMoves();
			}
			NeutralizeInnerRot(owned2);
			ApplyMoves(owned2, val);
		}
	}
	public class DialogFollowBinder : MonoBehaviour
	{
		private static long _binderDbgMs;

		private static float _tS;

		private static MemberInfo _f2;

		private static float _exitT;

		private static float _dossierT;

		private static long _hbT;

		private float _t;

		private long _tW;

		private long _dbgMs;

		private MemberInfo _rectF;

		internal static object MemberGet(MemberInfo m, object inst)
		{
			if (m is FieldInfo fieldInfo)
			{
				return fieldInfo.GetValue(inst);
			}
			if (m is PropertyInfo propertyInfo)
			{
				return propertyInfo.GetValue(inst);
			}
			return null;
		}

		private static void ExitLog(string msg)
		{
			if (DialogHeadFollow.DebugOn)
			{
				long num = DialogHeadFollow.Ms();
				if (!((float)num - _exitT < 5000f))
				{
					_exitT = num;
					DialogHeadFollow._log.LogInfo((object)("[dialog] poll exit: " + msg));
				}
			}
		}

		internal static void Poll()
		{
			try
			{
				PollStatic(attachNow: true);
			}
			catch (Exception e)
			{
				Plugin.DiagErr("Poll", e);
			}
		}

		internal static void PollMaintenance()
		{
			try
			{
				long num = DialogHeadFollow.Ms();
				if (!((float)num - _tS < 300f))
				{
					_tS = num;
					PollStatic(attachNow: false);
				}
			}
			catch (Exception e)
			{
				Plugin.DiagErr("PollMaintenance", e);
			}
		}

		private static void ScanInstances(Type ct)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				for (int i = 0; i < SceneManager.sceneCount; i++)
				{
					Scene sceneAt = SceneManager.GetSceneAt(i);
					foreach (GameObject item in (Il2CppArrayBase<GameObject>)(object)sceneAt.GetRootGameObjects())
					{
						foreach (MonoBehaviour componentsInChild in item.GetComponentsInChildren<MonoBehaviour>(true))
						{
							if ((Object)(object)componentsInChild != (Object)null && ct.IsInstanceOfType(componentsInChild) && !Plugin.ConvInstances.Contains((Component)(object)componentsInChild))
							{
								Plugin.ConvInstances.Add((Component)(object)componentsInChild);
							}
						}
					}
				}
			}
			catch (Exception e)
			{
				Plugin.DiagErr("ScanInstances", e);
			}
		}

		private static void PollStatic(bool attachNow)
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			Plugin.EnsureXrFlag();
			if (DialogHeadFollow.Ms() - _hbT > 2000)
			{
				_hbT = DialogHeadFollow.Ms();
				int num = 0;
				string text = "";
				foreach (Camera item in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
				{
					num++;
					if ((Object)(object)item != (Object)null && text.Length < 220)
					{
						text += $"[{((Object)item).name} stereo={DialogHeadFollow.SafeStereo(item)} type={item.cameraType} active={((Behaviour)item).isActiveAndEnabled}] ";
					}
				}
				if (DialogHeadFollow.DebugLog)
				{
					DialogHeadFollow._log.LogInfo((object)$"[dialog] poll hb xr={Plugin.IsXrActive()} cams={num} insts={Plugin.ConvInstances.Count} :: {text}");
				}
			}
			if (!Plugin.IsXrActive())
			{
				ExitLog("IsXrActive=false (no stereo camera)");
				return;
			}
			Type type = AccessTools.TypeByName("ConversationUIRectXController");
			if (type == null)
			{
				ExitLog("convType null");
				return;
			}
			ScanInstances(type);
			if (_f2 == null)
			{
				_f2 = (MemberInfo)(type.GetField("conversationRect", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? ((object)AccessTools.Field(type, "conversationRect")) ?? ((object)(type.GetProperty("conversationRect", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? AccessTools.Property(type, "conversationRect"))));
			}
			if (_f2 == null)
			{
				ExitLog("conversationRect field/prop null");
				return;
			}
			bool flag = false;
			foreach (Component convInstance in Plugin.ConvInstances)
			{
				if ((Object)(object)convInstance == (Object)null)
				{
					continue;
				}
				RectTransform val = null;
				try
				{
					object obj = MemberGet(_f2, convInstance);
					val = (RectTransform)((obj is RectTransform) ? obj : null);
				}
				catch
				{
					continue;
				}
				if ((Object)(object)val == (Object)null)
				{
					continue;
				}
				flag = true;
				if (DialogHeadFollow.DebugOn && (float)DialogHeadFollow.Ms() - _dossierT > 1000f)
				{
					_dossierT = DialogHeadFollow.Ms();
					Canvas componentInParent = ((Component)val).GetComponentInParent<Canvas>();
					object obj3 = Plugin.ResolveFieldOrProp(((object)convInstance).GetType(), convInstance, "rootCanvas");
					Canvas val2 = (Canvas)((obj3 is Canvas) ? obj3 : null);
					DialogHeadFollow._log.LogInfo((object)string.Format("[dialog] dossier rect={0} parent={1} canvas={2} renderMode={3} worldPos={4} children={5} rootCanvasField={6} inst={7}", ((Object)val).name, ((Object)(object)((Transform)val).parent != (Object)null) ? ((Object)((Transform)val).parent).name : "NULL", ((Object)(object)componentInParent != (Object)null) ? ((Object)componentInParent).name : "NULL", ((Object)(object)componentInParent != (Object)null) ? ((object)componentInParent.renderMode/*cast due to .constrained prefix*/).ToString() : "NULL", ((Transform)val).position, ((Transform)val).childCount, ((Object)(object)val2 != (Object)null) ? ((object)val2.renderMode/*cast due to .constrained prefix*/).ToString() : "NULL", ((object)convInstance).GetType().Name));
				}
				if ((Object)(object)((Component)val).GetComponent<DialogHeadFollow>() == (Object)null)
				{
					DialogHeadFollow dialogHeadFollow = Plugin.AttachDialogFollower(val);
					if ((Object)(object)dialogHeadFollow != (Object)null)
					{
						dialogHeadFollow.ConvController = convInstance;
					}
					DialogHeadFollow._log.LogInfo((object)("[dialog] poll attached follower to conversationRect " + ((Object)val).name + " ctrl=" + ((Object)convInstance).name));
					if ((Object)(object)dialogHeadFollow != (Object)null)
					{
						dialogHeadFollow.InitializeAndSnap();
					}
				}
				else if (attachNow)
				{
					DialogHeadFollow component = ((Component)val).GetComponent<DialogHeadFollow>();
					if ((Object)(object)component != (Object)null && !component._snapped)
					{
						component.InitializeAndSnap();
					}
				}
			}
			if (!flag && DialogHeadFollow.DebugOn && (float)DialogHeadFollow.Ms() - _exitT > 5000f)
			{
				ExitLog("no rect on " + Plugin.ConvInstances.Count + " instance(s) yet");
			}
		}

		private void Start()
		{
			DialogHeadFollow._log.LogInfo((object)"[dialog] binder alive");
		}

		private void Update()
		{
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			long num = DialogHeadFollow.Ms();
			if (num - _tW < 300)
			{
				return;
			}
			_tW = num;
			Type type = AccessTools.TypeByName("ConversationUIRectXController");
			Plugin.TryPatchConvHooks();
			bool debugOn = DialogHeadFollow.DebugOn;
			long num2 = DialogHeadFollow.Ms();
			bool flag = debugOn && num2 - _binderDbgMs > 1000;
			if (flag)
			{
				_binderDbgMs = num2;
			}
			if (type == null)
			{
				if (flag)
				{
					DialogHeadFollow._log.LogInfo((object)"[dialog] binder tick: ct=null");
				}
				return;
			}
			if (_rectF == null)
			{
				_rectF = (MemberInfo)(type.GetField("conversationRect", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? ((object)AccessTools.Field(type, "conversationRect")) ?? ((object)(type.GetProperty("conversationRect", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? AccessTools.Property(type, "conversationRect"))));
			}
			int count = Plugin.ConvInstances.Count;
			for (int i = 0; i < SceneManager.sceneCount; i++)
			{
				Scene sceneAt = SceneManager.GetSceneAt(i);
				foreach (GameObject item in (Il2CppArrayBase<GameObject>)(object)sceneAt.GetRootGameObjects())
				{
					foreach (MonoBehaviour componentsInChild in item.GetComponentsInChildren<MonoBehaviour>(true))
					{
						if ((Object)(object)componentsInChild != (Object)null && type.IsInstanceOfType(componentsInChild) && !Plugin.ConvInstances.Contains((Component)(object)componentsInChild))
						{
							Plugin.ConvInstances.Add((Component)(object)componentsInChild);
						}
					}
				}
			}
			if (flag)
			{
				DialogHeadFollow._log.LogInfo((object)$"[dialog] binder tick: ct=ok inst={Plugin.ConvInstances.Count} (+{Plugin.ConvInstances.Count - count}) rectF={_rectF != null}");
			}
			foreach (Component convInstance in Plugin.ConvInstances)
			{
				if ((Object)(object)convInstance == (Object)null)
				{
					continue;
				}
				RectTransform val = (_rectF != null) ? (((_rectF is FieldInfo f1 ? f1.GetValue(convInstance) : ((_rectF as PropertyInfo)?.GetValue(convInstance))) as RectTransform)) : null;
				if ((Object)(object)val == (Object)null)
				{
					continue;
				}
				if (debugOn)
				{
					Canvas componentInParent = ((Component)val).GetComponentInParent<Canvas>();
					object obj = Plugin.ResolveFieldOrProp(((object)convInstance).GetType(), convInstance, "rootCanvas");
					Canvas val2 = (Canvas)((obj is Canvas) ? obj : null);
					DialogHeadFollow._log.LogInfo((object)string.Format("[dialog] rect={0} parent={1} canvas={2} renderMode={3} worldPos={4} children={5} rootCanvasField={6}", ((Object)val).name, ((Object)(object)((Transform)val).parent != (Object)null) ? ((Object)((Transform)val).parent).name : "NULL", ((Object)(object)componentInParent != (Object)null) ? ((Object)componentInParent).name : "NULL", ((Object)(object)componentInParent != (Object)null) ? ((object)componentInParent.renderMode/*cast due to .constrained prefix*/).ToString() : "NULL", ((Transform)val).position, ((Transform)val).childCount, ((Object)(object)val2 != (Object)null) ? ((object)val2.renderMode/*cast due to .constrained prefix*/).ToString() : "NULL"));
				}
				if ((Object)(object)((Component)val).GetComponent<DialogHeadFollow>() == (Object)null)
				{
					DialogHeadFollow dialogHeadFollow = Plugin.AttachDialogFollower(val);
					if ((Object)(object)dialogHeadFollow != (Object)null)
					{
						dialogHeadFollow.ConvController = convInstance;
					}
					DialogHeadFollow._log.LogInfo((object)("[dialog] binder attached follower to conversationRect " + ((Object)val).name));
				}
			}
		}
	}
}
