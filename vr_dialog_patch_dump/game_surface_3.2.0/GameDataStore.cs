using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Management;

public class GameDataStore : MonoBehaviour
{
	[ObfuscatedName("GameDataStore/<LateStart>d__46")]
	public sealed class _LateStart_d__46 : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr___1__state;

		private static readonly System.IntPtr NativeFieldInfoPtr___2__current;

		private static readonly System.IntPtr NativeFieldInfoPtr__manager_5__2;

		private static readonly System.IntPtr NativeFieldInfoPtr__initTimeout_5__3;

		private static readonly System.IntPtr NativeFieldInfoPtr__completeWaitStart_5__4;

		private static readonly System.IntPtr NativeFieldInfoPtr__initRoutine_5__5;

		private static readonly System.IntPtr NativeFieldInfoPtr__initStartTime_5__6;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		public unsafe int __1__state
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state)) = num;
			}
		}

		public unsafe Il2CppSystem.Object __2__current
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
			}
		}

		public unsafe XRManagerSettings _manager_5__2
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__manager_5__2);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<XRManagerSettings>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__manager_5__2)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)xRManagerSettings));
			}
		}

		public unsafe bool _initTimeout_5__3
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__initTimeout_5__3);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__initTimeout_5__3)) = flag;
			}
		}

		public unsafe float _completeWaitStart_5__4
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__completeWaitStart_5__4);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__completeWaitStart_5__4)) = num;
			}
		}

		public unsafe IEnumerator _initRoutine_5__5
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__initRoutine_5__5);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__initRoutine_5__5)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)enumerator));
			}
		}

		public unsafe float _initStartTime_5__6
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__initStartTime_5__6);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__initStartTime_5__6)) = num;
			}
		}

		[CallerCount(50)]
		[CachedScanResults(RefRangeStart = 3550, RefRangeEnd = 3600, XrefRangeStart = 3550, XrefRangeEnd = 3600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe _LateStart_d__46([DefaultParameterValue(null)] int _003C_003E1__state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<_LateStart_d__46>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&_003C_003E1__state);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		static _LateStart_d__46()
		{
			Il2CppClassPointerStore<_LateStart_d__46>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "<LateStart>d__46");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<_LateStart_d__46>.NativeClassPtr);
			NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_LateStart_d__46>.NativeClassPtr, "<>1__state");
			NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_LateStart_d__46>.NativeClassPtr, "<>2__current");
			NativeFieldInfoPtr__manager_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_LateStart_d__46>.NativeClassPtr, "<manager>5__2");
			NativeFieldInfoPtr__initTimeout_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_LateStart_d__46>.NativeClassPtr, "<initTimeout>5__3");
			NativeFieldInfoPtr__completeWaitStart_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_LateStart_d__46>.NativeClassPtr, "<completeWaitStart>5__4");
			NativeFieldInfoPtr__initRoutine_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_LateStart_d__46>.NativeClassPtr, "<initRoutine>5__5");
			NativeFieldInfoPtr__initStartTime_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_LateStart_d__46>.NativeClassPtr, "<initStartTime>5__6");
			NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_LateStart_d__46>.NativeClassPtr, 100664205);
		}

		public _LateStart_d__46(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_AssetBundleObjectMap;

	private static readonly System.IntPtr NativeFieldInfoPtr_FlagMap;

	private static readonly System.IntPtr NativeFieldInfoPtr_IsTrial;

	private static readonly System.IntPtr NativeFieldInfoPtr_GalleryMode;

	private static readonly System.IntPtr NativeFieldInfoPtr_KeyAttack;

	private static readonly System.IntPtr NativeFieldInfoPtr_KeyAssist;

	private static readonly System.IntPtr NativeFieldInfoPtr_KeyFunction;

	private static readonly System.IntPtr NativeFieldInfoPtr_KeyBurst;

	private static readonly System.IntPtr NativeFieldInfoPtr_KeyPause;

	private static readonly System.IntPtr NativeFieldInfoPtr_KeyMode1;

	private static readonly System.IntPtr NativeFieldInfoPtr_KeyMode2;

	private static readonly System.IntPtr NativeFieldInfoPtr_KeyViewChange;

	private static readonly System.IntPtr NativeFieldInfoPtr_SaveData;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatchChecked;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatch_Debug;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatch_FreeCamera;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatch_GraphicExtra;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatch_ZR7;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatch_SylpheedEquip;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatch_IDCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatch_BundleStock;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatch_XR;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatch_Cien1;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatch_Cien2;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatch_Cien3;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatch_Cien4;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatch_Cien5;

	private static readonly System.IntPtr NativeFieldInfoPtr_ExtraPatch_Custom;

	private static readonly System.IntPtr NativeFieldInfoPtr_XR;

	private static readonly System.IntPtr NativeFieldInfoPtr_XRSinglepass;

	private static readonly System.IntPtr NativeFieldInfoPtr_XRChecked;

	private static readonly System.IntPtr NativeFieldInfoPtr_XR_INIT_TIMEOUT_SECONDS;

	private static readonly System.IntPtr NativeFieldInfoPtr_XRSubsystemsStarted;

	private static readonly System.IntPtr NativeFieldInfoPtr_QuitHandlersRegistered;

	private static readonly System.IntPtr NativeFieldInfoPtr_XRShutdownInProgress;

	private static readonly System.IntPtr NativeFieldInfoPtr_ScenarioName;

	private static readonly System.IntPtr NativeFieldInfoPtr_Route;

	private static readonly System.IntPtr NativeFieldInfoPtr_LoadingSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_LoadingSpritesStructures;

	private static readonly System.IntPtr NativeFieldInfoPtr_Awaked;

	private static readonly System.IntPtr NativeFieldInfoPtr_ChapterInfoList;

	private static readonly System.IntPtr NativeFieldInfoPtr_ItemInfoList;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetInstance_Public_Static_GameDataStore_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AwakeForce_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AwakeBase_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ApplyPhoneStreamRestrictions_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LateStart_Private_IEnumerator_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RegisterQuitHandlers_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UnregisterQuitHandlers_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnApplicationWantsToQuit_Private_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnApplicationQuitting_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RequestApplicationQuit_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShutdownXR_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HasHeadMountedDevice_Private_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadSaveData_Protected_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MakeSaveFile_Protected_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadFlagMap_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SaveSaveData_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SaveFlagMap_Protected_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetSaveProperty_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetSaveProperty_Public_Static_Void_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetSaveProperty_Public_Static_Void_String_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSavePropertyInt_Public_Static_Int32_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSavePropertyBool_Public_Static_Nullable_1_Boolean_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSavePropertyFloat_Public_Static_Single_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadChapterInfo_Public_Static_List_1_SavedInfo_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadItemInfo_Public_Static_List_1_SavedInfo_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SaveChapterInfo_Public_Static_Void_List_1_SavedInfo_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SaveItemInfo_Public_Static_Void_List_1_SavedInfo_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadGameInfo_Protected_Static_List_1_SavedInfo_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SaveGameInfo_Protected_Static_Void_String_List_1_SavedInfo_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitEquipment_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearChapter_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetKey_Public_Static_KeyCode_KEY_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetKey_Public_Static_Void_KEY_KeyCode_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsFlagSet_Public_Static_Boolean_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetFlag_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetLast_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLast_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitializeCustomData_Protected_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LiberateData_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RebuildSavedInfo_Public_Static_List_1_SavedInfo_List_1_ItemInfo_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RebuildSavedInfo_Public_Static_List_1_SavedInfo_List_1_ChapterInfo_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearAchievement_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetStatsIncrement_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StoreStats_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearAllAchievement_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe static Dictionary<string, GameObject> AssetBundleObjectMap
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_AssetBundleObjectMap, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_AssetBundleObjectMap, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Dictionary<string, bool> FlagMap
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_FlagMap, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_FlagMap, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static bool IsTrial
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_IsTrial, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_IsTrial, (void*)(&flag));
		}
	}

	public unsafe static bool GalleryMode
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_GalleryMode, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_GalleryMode, (void*)(&flag));
		}
	}

	public unsafe static KeyCode KeyAttack
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out KeyCode result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_KeyAttack, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_KeyAttack, (void*)(&keyCode));
		}
	}

	public unsafe static KeyCode KeyAssist
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out KeyCode result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_KeyAssist, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_KeyAssist, (void*)(&keyCode));
		}
	}

	public unsafe static KeyCode KeyFunction
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out KeyCode result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_KeyFunction, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_KeyFunction, (void*)(&keyCode));
		}
	}

	public unsafe static KeyCode KeyBurst
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out KeyCode result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_KeyBurst, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_KeyBurst, (void*)(&keyCode));
		}
	}

	public unsafe static KeyCode KeyPause
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out KeyCode result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_KeyPause, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_KeyPause, (void*)(&keyCode));
		}
	}

	public unsafe static KeyCode KeyMode1
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out KeyCode result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_KeyMode1, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_KeyMode1, (void*)(&keyCode));
		}
	}

	public unsafe static KeyCode KeyMode2
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out KeyCode result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_KeyMode2, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_KeyMode2, (void*)(&keyCode));
		}
	}

	public unsafe static KeyCode KeyViewChange
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out KeyCode result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_KeyViewChange, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_KeyViewChange, (void*)(&keyCode));
		}
	}

	public unsafe static SaveData SaveData
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_SaveData, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<SaveData>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_SaveData, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)saveData));
		}
	}

	public unsafe static bool ExtraPatchChecked
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatchChecked, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatchChecked, (void*)(&flag));
		}
	}

	public unsafe static bool ExtraPatch_Debug
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatch_Debug, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatch_Debug, (void*)(&flag));
		}
	}

	public unsafe static bool ExtraPatch_FreeCamera
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatch_FreeCamera, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatch_FreeCamera, (void*)(&flag));
		}
	}

	public unsafe static bool ExtraPatch_GraphicExtra
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatch_GraphicExtra, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatch_GraphicExtra, (void*)(&flag));
		}
	}

	public unsafe static bool ExtraPatch_ZR7
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatch_ZR7, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatch_ZR7, (void*)(&flag));
		}
	}

	public unsafe static bool ExtraPatch_SylpheedEquip
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatch_SylpheedEquip, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatch_SylpheedEquip, (void*)(&flag));
		}
	}

	public unsafe static bool ExtraPatch_IDCard
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatch_IDCard, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatch_IDCard, (void*)(&flag));
		}
	}

	public unsafe static bool ExtraPatch_BundleStock
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatch_BundleStock, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatch_BundleStock, (void*)(&flag));
		}
	}

	public unsafe static bool ExtraPatch_XR
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatch_XR, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatch_XR, (void*)(&flag));
		}
	}

	public unsafe static bool ExtraPatch_Cien1
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatch_Cien1, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatch_Cien1, (void*)(&flag));
		}
	}

	public unsafe static bool ExtraPatch_Cien2
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatch_Cien2, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatch_Cien2, (void*)(&flag));
		}
	}

	public unsafe static bool ExtraPatch_Cien3
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatch_Cien3, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatch_Cien3, (void*)(&flag));
		}
	}

	public unsafe static bool ExtraPatch_Cien4
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatch_Cien4, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatch_Cien4, (void*)(&flag));
		}
	}

	public unsafe static bool ExtraPatch_Cien5
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatch_Cien5, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatch_Cien5, (void*)(&flag));
		}
	}

	public unsafe static bool ExtraPatch_Custom
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ExtraPatch_Custom, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ExtraPatch_Custom, (void*)(&flag));
		}
	}

	public unsafe static bool XR
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_XR, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_XR, (void*)(&flag));
		}
	}

	public unsafe static bool XRSinglepass
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_XRSinglepass, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_XRSinglepass, (void*)(&flag));
		}
	}

	public unsafe static bool XRChecked
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_XRChecked, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_XRChecked, (void*)(&flag));
		}
	}

	public unsafe static float XR_INIT_TIMEOUT_SECONDS
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_XR_INIT_TIMEOUT_SECONDS, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_XR_INIT_TIMEOUT_SECONDS, (void*)(&num));
		}
	}

	public unsafe static bool XRSubsystemsStarted
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_XRSubsystemsStarted, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_XRSubsystemsStarted, (void*)(&flag));
		}
	}

	public unsafe static bool QuitHandlersRegistered
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_QuitHandlersRegistered, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_QuitHandlersRegistered, (void*)(&flag));
		}
	}

	public unsafe static bool XRShutdownInProgress
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_XRShutdownInProgress, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_XRShutdownInProgress, (void*)(&flag));
		}
	}

	public unsafe static string ScenarioName
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ScenarioName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ScenarioName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static SCENARIO_ROUTE Route
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out SCENARIO_ROUTE result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_Route, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_Route, (void*)(&sCENARIO_ROUTE));
		}
	}

	public unsafe static Sprite LoadingSprite
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_LoadingSprite, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_LoadingSprite, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe static SpriteStructures LoadingSpritesStructures
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_LoadingSpritesStructures, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteStructures>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_LoadingSpritesStructures, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteStructures));
		}
	}

	public unsafe static bool Awaked
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_Awaked, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_Awaked, (void*)(&flag));
		}
	}

	public unsafe static List<SavedInfo> ChapterInfoList
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ChapterInfoList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<SavedInfo>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ChapterInfoList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe static List<SavedInfo> ItemInfoList
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ItemInfoList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<SavedInfo>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ItemInfoList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20280, XrefRangeEnd = 20302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameDataStore GetInstance()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInstance_Public_Static_GameDataStore_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameDataStore>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20302, XrefRangeEnd = 20303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AwakeForce()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AwakeForce_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 20379, RefRangeEnd = 20382, XrefRangeStart = 20303, XrefRangeEnd = 20379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AwakeBase()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AwakeBase_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 20393, RefRangeEnd = 20395, XrefRangeStart = 20382, XrefRangeEnd = 20393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ApplyPhoneStreamRestrictions()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ApplyPhoneStreamRestrictions_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20395, XrefRangeEnd = 20400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20400, XrefRangeEnd = 20404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator LateStart()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LateStart_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20404, XrefRangeEnd = 20428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RegisterQuitHandlers()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RegisterQuitHandlers_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20428, XrefRangeEnd = 20452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void UnregisterQuitHandlers()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UnregisterQuitHandlers_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20452, XrefRangeEnd = 20458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool OnApplicationWantsToQuit()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnApplicationWantsToQuit_Private_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20458, XrefRangeEnd = 20464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void OnApplicationQuitting()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnApplicationQuitting_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20464, XrefRangeEnd = 20491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20491, XrefRangeEnd = 20501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RequestApplicationQuit()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RequestApplicationQuit_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 20566, RefRangeEnd = 20570, XrefRangeStart = 20501, XrefRangeEnd = 20566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ShutdownXR(string source = null)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShutdownXR_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20570, XrefRangeEnd = 20578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool HasHeadMountedDevice()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HasHeadMountedDevice_Private_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(8765)]
	[CachedScanResults(RefRangeStart = 3893, RefRangeEnd = 12658, XrefRangeStart = 3893, XrefRangeEnd = 12658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnEnable()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 20589, RefRangeEnd = 20595, XrefRangeStart = 20578, XrefRangeEnd = 20589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void LoadSaveData()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadSaveData_Protected_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 20620, RefRangeEnd = 20621, XrefRangeStart = 20595, XrefRangeEnd = 20620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void MakeSaveFile()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MakeSaveFile_Protected_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 20648, RefRangeEnd = 20652, XrefRangeStart = 20621, XrefRangeEnd = 20648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void LoadFlagMap()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadFlagMap_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 20663, RefRangeEnd = 20674, XrefRangeStart = 20652, XrefRangeEnd = 20663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SaveSaveData()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SaveSaveData_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 20685, RefRangeEnd = 20688, XrefRangeStart = 20674, XrefRangeEnd = 20685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SaveFlagMap()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SaveFlagMap_Protected_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 20704, RefRangeEnd = 20708, XrefRangeStart = 20688, XrefRangeEnd = 20704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetSaveProperty([DefaultParameterValue(null)] string propertyStr, [DefaultParameterValue(null)] int val)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyStr);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &val;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSaveProperty_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 20724, RefRangeEnd = 20728, XrefRangeStart = 20708, XrefRangeEnd = 20724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetSaveProperty([DefaultParameterValue(null)] string propertyStr, [DefaultParameterValue(null)] bool val)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyStr);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &val;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSaveProperty_Public_Static_Void_String_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 20744, RefRangeEnd = 20746, XrefRangeStart = 20728, XrefRangeEnd = 20744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetSaveProperty([DefaultParameterValue(null)] string propertyStr, [DefaultParameterValue(null)] float val)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyStr);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &val;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSaveProperty_Public_Static_Void_String_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 20765, RefRangeEnd = 20766, XrefRangeStart = 20746, XrefRangeEnd = 20765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetSavePropertyInt([DefaultParameterValue(null)] string propertyStr)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyStr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSavePropertyInt_Public_Static_Int32_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 20781, RefRangeEnd = 20782, XrefRangeStart = 20766, XrefRangeEnd = 20781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.Nullable<bool> GetSavePropertyBool([DefaultParameterValue(null)] string propertyStr)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyStr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
		System.IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSavePropertyBool_Public_Static_Nullable_1_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr);
		Il2CppException.RaiseExceptionIfNecessary(intPtr);
		return new Il2CppSystem.Nullable<bool>(pointer);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 20801, RefRangeEnd = 20802, XrefRangeStart = 20782, XrefRangeEnd = 20801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetSavePropertyFloat([DefaultParameterValue(null)] string propertyStr)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyStr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSavePropertyFloat_Public_Static_Single_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 20816, RefRangeEnd = 20820, XrefRangeStart = 20802, XrefRangeEnd = 20816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<SavedInfo> LoadChapterInfo()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadChapterInfo_Public_Static_List_1_SavedInfo_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<SavedInfo>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20820, XrefRangeEnd = 20834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<SavedInfo> LoadItemInfo()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadItemInfo_Public_Static_List_1_SavedInfo_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<SavedInfo>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20834, XrefRangeEnd = 20846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SaveChapterInfo(List<SavedInfo> savedInfos = null)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)savedInfos);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SaveChapterInfo_Public_Static_Void_List_1_SavedInfo_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20846, XrefRangeEnd = 20858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SaveItemInfo(List<SavedInfo> savedInfos = null)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)savedInfos);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SaveItemInfo_Public_Static_Void_List_1_SavedInfo_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 20872, RefRangeEnd = 20874, XrefRangeStart = 20858, XrefRangeEnd = 20872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<SavedInfo> LoadGameInfo([DefaultParameterValue(null)] string key)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadGameInfo_Protected_Static_List_1_SavedInfo_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<SavedInfo>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20874, XrefRangeEnd = 20877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SaveGameInfo([DefaultParameterValue(null)] string key, [DefaultParameterValue(null)] List<SavedInfo> infoList)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)infoList);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SaveGameInfo_Protected_Static_Void_String_List_1_SavedInfo_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20877, XrefRangeEnd = 20881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitEquipment()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitEquipment_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20881, XrefRangeEnd = 20897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearChapter([DefaultParameterValue(null)] string chapterFlow)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(chapterFlow);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearChapter_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 20903, RefRangeEnd = 20905, XrefRangeStart = 20897, XrefRangeEnd = 20903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static KeyCode GetKey([DefaultParameterValue(null)] KEY key)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&key);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetKey_Public_Static_KeyCode_KEY_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(KeyCode*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20905, XrefRangeEnd = 20936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetKey([DefaultParameterValue(null)] KEY key, [DefaultParameterValue(null)] KeyCode code)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&key);
		*(KeyCode**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &code;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetKey_Public_Static_Void_KEY_KeyCode_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 20945, RefRangeEnd = 20948, XrefRangeStart = 20936, XrefRangeEnd = 20945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsFlagSet([DefaultParameterValue(null)] string key)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsFlagSet_Public_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20948, XrefRangeEnd = 20958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetFlag([DefaultParameterValue(null)] string key)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetFlag_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20958, XrefRangeEnd = 20965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetLast([DefaultParameterValue(null)] string key)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetLast_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20965, XrefRangeEnd = 20974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetLast()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLast_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20974, XrefRangeEnd = 20987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitializeCustomData()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitializeCustomData_Protected_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 20987, XrefRangeEnd = 21008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void LiberateData()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LiberateData_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 21038, RefRangeEnd = 21042, XrefRangeStart = 21008, XrefRangeEnd = 21038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<SavedInfo> RebuildSavedInfo([DefaultParameterValue(null)] List<ItemInfo> itemList)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)itemList);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RebuildSavedInfo_Public_Static_List_1_SavedInfo_List_1_ItemInfo_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<SavedInfo>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 21042, XrefRangeEnd = 21072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<SavedInfo> RebuildSavedInfo([DefaultParameterValue(null)] List<ChapterInfo> chapterList)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)chapterList);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RebuildSavedInfo_Public_Static_List_1_SavedInfo_List_1_ChapterInfo_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<SavedInfo>>(intPtr) : null;
	}

	[CallerCount(8765)]
	[CachedScanResults(RefRangeStart = 3893, RefRangeEnd = 12658, XrefRangeStart = 3893, XrefRangeEnd = 12658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearAchievement([DefaultParameterValue(null)] string key)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearAchievement_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8765)]
	[CachedScanResults(RefRangeStart = 3893, RefRangeEnd = 12658, XrefRangeStart = 3893, XrefRangeEnd = 12658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetStatsIncrement([DefaultParameterValue(null)] string key)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetStatsIncrement_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8765)]
	[CachedScanResults(RefRangeStart = 3893, RefRangeEnd = 12658, XrefRangeStart = 3893, XrefRangeEnd = 12658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StoreStats()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StoreStats_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8765)]
	[CachedScanResults(RefRangeStart = 3893, RefRangeEnd = 12658, XrefRangeStart = 3893, XrefRangeEnd = 12658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearAllAchievement()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearAllAchievement_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(56)]
	[CachedScanResults(RefRangeStart = 15262, RefRangeEnd = 15318, XrefRangeStart = 15262, XrefRangeEnd = 15318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameDataStore()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	static GameDataStore()
	{
		Il2CppClassPointerStore<GameDataStore>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GameDataStore");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr);
		NativeFieldInfoPtr_AssetBundleObjectMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "AssetBundleObjectMap");
		NativeFieldInfoPtr_FlagMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "FlagMap");
		NativeFieldInfoPtr_IsTrial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "IsTrial");
		NativeFieldInfoPtr_GalleryMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "GalleryMode");
		NativeFieldInfoPtr_KeyAttack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "KeyAttack");
		NativeFieldInfoPtr_KeyAssist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "KeyAssist");
		NativeFieldInfoPtr_KeyFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "KeyFunction");
		NativeFieldInfoPtr_KeyBurst = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "KeyBurst");
		NativeFieldInfoPtr_KeyPause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "KeyPause");
		NativeFieldInfoPtr_KeyMode1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "KeyMode1");
		NativeFieldInfoPtr_KeyMode2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "KeyMode2");
		NativeFieldInfoPtr_KeyViewChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "KeyViewChange");
		NativeFieldInfoPtr_SaveData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "SaveData");
		NativeFieldInfoPtr_ExtraPatchChecked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatchChecked");
		NativeFieldInfoPtr_ExtraPatch_Debug = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatch_Debug");
		NativeFieldInfoPtr_ExtraPatch_FreeCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatch_FreeCamera");
		NativeFieldInfoPtr_ExtraPatch_GraphicExtra = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatch_GraphicExtra");
		NativeFieldInfoPtr_ExtraPatch_ZR7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatch_ZR7");
		NativeFieldInfoPtr_ExtraPatch_SylpheedEquip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatch_SylpheedEquip");
		NativeFieldInfoPtr_ExtraPatch_IDCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatch_IDCard");
		NativeFieldInfoPtr_ExtraPatch_BundleStock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatch_BundleStock");
		NativeFieldInfoPtr_ExtraPatch_XR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatch_XR");
		NativeFieldInfoPtr_ExtraPatch_Cien1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatch_Cien1");
		NativeFieldInfoPtr_ExtraPatch_Cien2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatch_Cien2");
		NativeFieldInfoPtr_ExtraPatch_Cien3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatch_Cien3");
		NativeFieldInfoPtr_ExtraPatch_Cien4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatch_Cien4");
		NativeFieldInfoPtr_ExtraPatch_Cien5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatch_Cien5");
		NativeFieldInfoPtr_ExtraPatch_Custom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ExtraPatch_Custom");
		NativeFieldInfoPtr_XR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "XR");
		NativeFieldInfoPtr_XRSinglepass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "XRSinglepass");
		NativeFieldInfoPtr_XRChecked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "XRChecked");
		NativeFieldInfoPtr_XR_INIT_TIMEOUT_SECONDS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "XR_INIT_TIMEOUT_SECONDS");
		NativeFieldInfoPtr_XRSubsystemsStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "XRSubsystemsStarted");
		NativeFieldInfoPtr_QuitHandlersRegistered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "QuitHandlersRegistered");
		NativeFieldInfoPtr_XRShutdownInProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "XRShutdownInProgress");
		NativeFieldInfoPtr_ScenarioName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ScenarioName");
		NativeFieldInfoPtr_Route = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "Route");
		NativeFieldInfoPtr_LoadingSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "LoadingSprite");
		NativeFieldInfoPtr_LoadingSpritesStructures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "LoadingSpritesStructures");
		NativeFieldInfoPtr_Awaked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "Awaked");
		NativeFieldInfoPtr_ChapterInfoList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ChapterInfoList");
		NativeFieldInfoPtr_ItemInfoList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, "ItemInfoList");
		NativeMethodInfoPtr_GetInstance_Public_Static_GameDataStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664154);
		NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664155);
		NativeMethodInfoPtr_AwakeForce_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664156);
		NativeMethodInfoPtr_AwakeBase_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664157);
		NativeMethodInfoPtr_ApplyPhoneStreamRestrictions_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664158);
		NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664159);
		NativeMethodInfoPtr_LateStart_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664160);
		NativeMethodInfoPtr_RegisterQuitHandlers_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664161);
		NativeMethodInfoPtr_UnregisterQuitHandlers_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664162);
		NativeMethodInfoPtr_OnApplicationWantsToQuit_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664163);
		NativeMethodInfoPtr_OnApplicationQuitting_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664164);
		NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664165);
		NativeMethodInfoPtr_RequestApplicationQuit_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664166);
		NativeMethodInfoPtr_ShutdownXR_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664167);
		NativeMethodInfoPtr_HasHeadMountedDevice_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664168);
		NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664169);
		NativeMethodInfoPtr_LoadSaveData_Protected_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664170);
		NativeMethodInfoPtr_MakeSaveFile_Protected_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664171);
		NativeMethodInfoPtr_LoadFlagMap_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664172);
		NativeMethodInfoPtr_SaveSaveData_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664173);
		NativeMethodInfoPtr_SaveFlagMap_Protected_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664174);
		NativeMethodInfoPtr_SetSaveProperty_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664175);
		NativeMethodInfoPtr_SetSaveProperty_Public_Static_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664176);
		NativeMethodInfoPtr_SetSaveProperty_Public_Static_Void_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664177);
		NativeMethodInfoPtr_GetSavePropertyInt_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664178);
		NativeMethodInfoPtr_GetSavePropertyBool_Public_Static_Nullable_1_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664179);
		NativeMethodInfoPtr_GetSavePropertyFloat_Public_Static_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664180);
		NativeMethodInfoPtr_LoadChapterInfo_Public_Static_List_1_SavedInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664181);
		NativeMethodInfoPtr_LoadItemInfo_Public_Static_List_1_SavedInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664182);
		NativeMethodInfoPtr_SaveChapterInfo_Public_Static_Void_List_1_SavedInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664183);
		NativeMethodInfoPtr_SaveItemInfo_Public_Static_Void_List_1_SavedInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664184);
		NativeMethodInfoPtr_LoadGameInfo_Protected_Static_List_1_SavedInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664185);
		NativeMethodInfoPtr_SaveGameInfo_Protected_Static_Void_String_List_1_SavedInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664186);
		NativeMethodInfoPtr_InitEquipment_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664187);
		NativeMethodInfoPtr_ClearChapter_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664188);
		NativeMethodInfoPtr_GetKey_Public_Static_KeyCode_KEY_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664189);
		NativeMethodInfoPtr_SetKey_Public_Static_Void_KEY_KeyCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664190);
		NativeMethodInfoPtr_IsFlagSet_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664191);
		NativeMethodInfoPtr_SetFlag_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664192);
		NativeMethodInfoPtr_SetLast_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664193);
		NativeMethodInfoPtr_GetLast_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664194);
		NativeMethodInfoPtr_InitializeCustomData_Protected_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664195);
		NativeMethodInfoPtr_LiberateData_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664196);
		NativeMethodInfoPtr_RebuildSavedInfo_Public_Static_List_1_SavedInfo_List_1_ItemInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664197);
		NativeMethodInfoPtr_RebuildSavedInfo_Public_Static_List_1_SavedInfo_List_1_ChapterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664198);
		NativeMethodInfoPtr_ClearAchievement_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664199);
		NativeMethodInfoPtr_SetStatsIncrement_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664200);
		NativeMethodInfoPtr_StoreStats_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664201);
		NativeMethodInfoPtr_ClearAllAchievement_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664202);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameDataStore>.NativeClassPtr, 100664203);
	}

	public GameDataStore(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
