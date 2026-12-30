using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Security.Cryptography;
using SeekableAesAssetBundle.Scripts;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

[assembly: AssemblyVersion("0.0.0.0")]
public class PasswordMap : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_passCharacter;

	private static readonly System.IntPtr NativeFieldInfoPtr_map;

	private static readonly System.IntPtr NativeFieldInfoPtr_additionalMap;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Substring_Private_String_Int32_0;

	public unsafe static string passCharacter
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_passCharacter, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_passCharacter, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe Dictionary<string, string> map
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_map);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_map)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe Dictionary<string, string> additionalMap
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_additionalMap);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_additionalMap)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 705978, RefRangeEnd = 705979, XrefRangeStart = 705658, XrefRangeEnd = 705978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PasswordMap()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PasswordMap>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(129)]
	[CachedScanResults(RefRangeStart = 705997, RefRangeEnd = 706126, XrefRangeStart = 705979, XrefRangeEnd = 705997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Substring([DefaultParameterValue(null)] int startIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&startIndex);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Substring_Private_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	static PasswordMap()
	{
		Il2CppClassPointerStore<PasswordMap>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "", "PasswordMap");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PasswordMap>.NativeClassPtr);
		NativeFieldInfoPtr_passCharacter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordMap>.NativeClassPtr, "passCharacter");
		NativeFieldInfoPtr_map = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordMap>.NativeClassPtr, "map");
		NativeFieldInfoPtr_additionalMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordMap>.NativeClassPtr, "additionalMap");
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PasswordMap>.NativeClassPtr, 100663297);
		NativeMethodInfoPtr_Substring_Private_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PasswordMap>.NativeClassPtr, 100663298);
	}

	public PasswordMap(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
public class UnitySourceGeneratedAssemblyMonoScriptTypes_v1 : Il2CppSystem.Object
{
	public sealed class MonoScriptData : Il2CppSystem.ValueType
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_FilePathsData;

		private static readonly System.IntPtr NativeFieldInfoPtr_TypesData;

		private static readonly System.IntPtr NativeFieldInfoPtr_TotalTypes;

		private static readonly System.IntPtr NativeFieldInfoPtr_TotalFiles;

		private static readonly System.IntPtr NativeFieldInfoPtr_IsEditorOnly;

		public unsafe Il2CppStructArray<byte> FilePathsData
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_FilePathsData);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_FilePathsData)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<byte> TypesData
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_TypesData);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_TypesData)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe int TotalTypes
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_TotalTypes);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_TotalTypes)) = num;
			}
		}

		public unsafe int TotalFiles
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_TotalFiles);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_TotalFiles)) = num;
			}
		}

		public unsafe bool IsEditorOnly
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_IsEditorOnly);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_IsEditorOnly)) = flag;
			}
		}

		static MonoScriptData()
		{
			Il2CppClassPointerStore<MonoScriptData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnitySourceGeneratedAssemblyMonoScriptTypes_v1>.NativeClassPtr, "MonoScriptData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoScriptData>.NativeClassPtr);
			NativeFieldInfoPtr_FilePathsData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoScriptData>.NativeClassPtr, "FilePathsData");
			NativeFieldInfoPtr_TypesData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoScriptData>.NativeClassPtr, "TypesData");
			NativeFieldInfoPtr_TotalTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoScriptData>.NativeClassPtr, "TotalTypes");
			NativeFieldInfoPtr_TotalFiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoScriptData>.NativeClassPtr, "TotalFiles");
			NativeFieldInfoPtr_IsEditorOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoScriptData>.NativeClassPtr, "IsEditorOnly");
		}

		public MonoScriptData(System.IntPtr pointer)
			: base(pointer)
		{
		}

		public MonoScriptData()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoScriptData>.NativeClassPtr))
		{
		}
	}

	private static readonly System.IntPtr NativeMethodInfoPtr_Get_Private_Static_MonoScriptData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706126, XrefRangeEnd = 706139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static MonoScriptData Get()
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
		System.IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Get_Private_Static_MonoScriptData_0, (System.IntPtr)0, (void**)ptr, ref intPtr);
		Il2CppException.RaiseExceptionIfNecessary(intPtr);
		return new MonoScriptData(pointer);
	}

	[CallerCount(1672)]
	[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnitySourceGeneratedAssemblyMonoScriptTypes_v1>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	static UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
	{
		Il2CppClassPointerStore<UnitySourceGeneratedAssemblyMonoScriptTypes_v1>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "", "UnitySourceGeneratedAssemblyMonoScriptTypes_v1");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnitySourceGeneratedAssemblyMonoScriptTypes_v1>.NativeClassPtr);
		NativeMethodInfoPtr_Get_Private_Static_MonoScriptData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitySourceGeneratedAssemblyMonoScriptTypes_v1>.NativeClassPtr, 100663300);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitySourceGeneratedAssemblyMonoScriptTypes_v1>.NativeClassPtr, 100663301);
	}

	public UnitySourceGeneratedAssemblyMonoScriptTypes_v1(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
namespace SeekableAesAssetBundle.Scripts
{
	public class SeekableAesStream : Stream
	{
		private static readonly System.IntPtr NativeFieldInfoPtr__baseStream;

		private static readonly System.IntPtr NativeFieldInfoPtr__aes;

		private static readonly System.IntPtr NativeFieldInfoPtr__encryptor;

		private static readonly System.IntPtr NativeFieldInfoPtr__AutoDisposeBaseStream_k__BackingField;

		private static readonly System.IntPtr NativeFieldInfoPtr__position;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_AutoDisposeBaseStream_Public_get_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_set_AutoDisposeBaseStream_Public_set_Void_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_String_Il2CppStructArray_1_Byte_Int32_CipherMode_PaddingMode_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Cipher_Private_Void_Il2CppStructArray_1_Byte_Int32_Int32_Int64_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Flush_Public_Virtual_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Int64_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		public unsafe Stream _baseStream
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__baseStream);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Stream>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__baseStream)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)stream));
			}
		}

		public unsafe RijndaelManaged _aes
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__aes);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RijndaelManaged>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__aes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rijndaelManaged));
			}
		}

		public unsafe ICryptoTransform _encryptor
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__encryptor);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ICryptoTransform>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__encryptor)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cryptoTransform));
			}
		}

		public unsafe bool _AutoDisposeBaseStream_k__BackingField
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__AutoDisposeBaseStream_k__BackingField);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__AutoDisposeBaseStream_k__BackingField)) = flag;
			}
		}

		public unsafe long _position
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__position);
				return *(long*)num;
			}
			set
			{
				*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__position)) = num;
			}
		}

		public unsafe bool AutoDisposeBaseStream
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_AutoDisposeBaseStream_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[param: DefaultParameterValue(null)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = (nint)(&value);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_AutoDisposeBaseStream_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		public unsafe override bool CanRead
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706183, XrefRangeEnd = 706184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		public unsafe override bool CanSeek
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706184, XrefRangeEnd = 706185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		public unsafe override bool CanWrite
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706185, XrefRangeEnd = 706186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		public unsafe override long Length
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706186, XrefRangeEnd = 706187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		public unsafe override long Position
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[param: DefaultParameterValue(null)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = (nint)(&value);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 706164, RefRangeEnd = 706168, XrefRangeStart = 706139, XrefRangeEnd = 706164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SeekableAesStream([DefaultParameterValue(null)] Stream baseStream, [DefaultParameterValue(null)] string password, [DefaultParameterValue(null)] Il2CppStructArray<byte> salt, int keySize = 128, CipherMode cipherMode = CipherMode.ECB, PaddingMode paddingMode = PaddingMode.None)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[6];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)baseStream);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)salt);
			*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &keySize;
			*(CipherMode**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &cipherMode;
			*(PaddingMode**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &paddingMode;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Stream_String_Il2CppStructArray_1_Byte_Int32_CipherMode_PaddingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 706179, RefRangeEnd = 706183, XrefRangeStart = 706168, XrefRangeEnd = 706179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cipher([DefaultParameterValue(null)] Il2CppStructArray<byte> buffer, [DefaultParameterValue(null)] int offset, [DefaultParameterValue(null)] int count, [DefaultParameterValue(null)] long streamPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[4];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)buffer);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
			*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &count;
			*(long**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &streamPos;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Cipher_Private_Void_Il2CppStructArray_1_Byte_Int32_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706187, XrefRangeEnd = 706188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Flush()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_Flush_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706188, XrefRangeEnd = 706189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetLength([DefaultParameterValue(null)] long value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&value);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706189, XrefRangeEnd = 706190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override long Seek([DefaultParameterValue(null)] long offset, [DefaultParameterValue(null)] SeekOrigin origin)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&offset);
			*(SeekOrigin**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &origin;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706190, XrefRangeEnd = 706191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Read([DefaultParameterValue(null)] Il2CppStructArray<byte> buffer, [DefaultParameterValue(null)] int offset, [DefaultParameterValue(null)] int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)buffer);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
			*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &count;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706191, XrefRangeEnd = 706192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Read([DefaultParameterValue(null)] Il2CppStructArray<byte> buffer, [DefaultParameterValue(null)] int offset, [DefaultParameterValue(null)] int count, [DefaultParameterValue(null)] long length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[4];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)buffer);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
			*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &count;
			*(long**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &length;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706192, XrefRangeEnd = 706193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Write([DefaultParameterValue(null)] Il2CppStructArray<byte> buffer, [DefaultParameterValue(null)] int offset, [DefaultParameterValue(null)] int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)buffer);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
			*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &count;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706193, XrefRangeEnd = 706199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose([DefaultParameterValue(null)] bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&disposing);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		static SeekableAesStream()
		{
			Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "SeekableAesAssetBundle.Scripts", "SeekableAesStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr);
			NativeFieldInfoPtr__baseStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, "_baseStream");
			NativeFieldInfoPtr__aes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, "_aes");
			NativeFieldInfoPtr__encryptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, "_encryptor");
			NativeFieldInfoPtr__AutoDisposeBaseStream_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, "<AutoDisposeBaseStream>k__BackingField");
			NativeFieldInfoPtr__position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, "_position");
			NativeMethodInfoPtr_get_AutoDisposeBaseStream_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663302);
			NativeMethodInfoPtr_set_AutoDisposeBaseStream_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663303);
			NativeMethodInfoPtr__ctor_Public_Void_Stream_String_Il2CppStructArray_1_Byte_Int32_CipherMode_PaddingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663304);
			NativeMethodInfoPtr_Cipher_Private_Void_Il2CppStructArray_1_Byte_Int32_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663305);
			NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663306);
			NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663307);
			NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663308);
			NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663309);
			NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663310);
			NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663311);
			NativeMethodInfoPtr_Flush_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663312);
			NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663313);
			NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663314);
			NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663315);
			NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663316);
			NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663317);
			NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeekableAesStream>.NativeClassPtr, 100663318);
		}

		public SeekableAesStream(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
namespace IKA9nt.Encrypter
{
	[System.Serializable]
	public class EncryptAsset<T> : Il2CppSystem.Object where T : UnityEngine.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_asset;

		private static readonly System.IntPtr NativeFieldInfoPtr_labelData;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_HasLabelData_Public_get_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_T_EncryptAsset_1_T_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_EncryptLabelData_EncryptAsset_1_T_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe T asset
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_asset);
				return IL2CPP.PointerToValueGeneric<T>((System.IntPtr)num, true, false);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				nint num2 = (nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_asset);
				System.Type typeFromHandle = typeof(T);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)((val is Il2CppObjectBase) ? val : null));
						if (intPtr != (System.IntPtr)0 && IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr)))
						{
							System.IntPtr intPtr2 = intPtr;
							// IL cpblk instruction
							System.Runtime.CompilerServices.Unsafe.CopyBlock(num2, IL2CPP.il2cpp_object_unbox(intPtr), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr2), ref *(uint*)null));
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)num2, intPtr);
						}
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)num2, IL2CPP.ManagedStringToIl2Cpp(val as string));
					}
				}
				else
				{
					System.Runtime.CompilerServices.Unsafe.Write((void*)num2, val);
				}
			}
		}

		public unsafe EncryptLabelData labelData
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labelData);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncryptLabelData>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labelData)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)encryptLabelData));
			}
		}

		public unsafe bool HasLabelData
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706199, XrefRangeEnd = 706200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_HasLabelData_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 706215, RefRangeEnd = 706216, XrefRangeStart = 706200, XrefRangeEnd = 706215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator T([DefaultParameterValue(null)] EncryptAsset<T> encryptAsset)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)encryptAsset);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_op_Implicit_Public_Static_T_EncryptAsset_1_T_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		[CallerCount(51)]
		[CachedScanResults(RefRangeStart = 23, RefRangeEnd = 74, XrefRangeStart = 23, XrefRangeEnd = 74, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator EncryptLabelData([DefaultParameterValue(null)] EncryptAsset<T> encryptAsset)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)encryptAsset);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_op_Implicit_Public_Static_EncryptLabelData_EncryptAsset_1_T_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncryptLabelData>(intPtr) : null;
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706216, XrefRangeEnd = 706224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncryptAsset()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncryptAsset<T>>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		static EncryptAsset()
		{
			Il2CppClassPointerStore<EncryptAsset<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "IKA9nt.Encrypter", "EncryptAsset`1"))).MakeGenericType(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EncryptAsset<T>>.NativeClassPtr);
			NativeFieldInfoPtr_asset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncryptAsset<T>>.NativeClassPtr, "asset");
			NativeFieldInfoPtr_labelData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncryptAsset<T>>.NativeClassPtr, "labelData");
			NativeMethodInfoPtr_get_HasLabelData_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncryptAsset<T>>.NativeClassPtr, 100663319);
			NativeMethodInfoPtr_op_Implicit_Public_Static_T_EncryptAsset_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncryptAsset<T>>.NativeClassPtr, 100663320);
			NativeMethodInfoPtr_op_Implicit_Public_Static_EncryptLabelData_EncryptAsset_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncryptAsset<T>>.NativeClassPtr, 100663321);
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncryptAsset<T>>.NativeClassPtr, 100663322);
		}

		public EncryptAsset(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}
	public class EncrypterAdditionalContentsData : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_labelName;

		private static readonly System.IntPtr NativeFieldInfoPtr_hash;

		private static readonly System.IntPtr NativeFieldInfoPtr_password;

		private static readonly System.IntPtr NativeFieldInfoPtr_fileSize;

		private static readonly System.IntPtr NativeFieldInfoPtr_fileHash;

		private static readonly System.IntPtr NativeFieldInfoPtr_assetPath;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe string labelName
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labelName);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labelName)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe long hash
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hash);
				return *(long*)num;
			}
			set
			{
				*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hash)) = num;
			}
		}

		public unsafe string password
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_password);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_password)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe long fileSize
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fileSize);
				return *(long*)num;
			}
			set
			{
				*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fileSize)) = num;
			}
		}

		public unsafe string fileHash
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fileHash);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fileHash)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string assetPath
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_assetPath);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_assetPath)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		[CallerCount(1672)]
		[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncrypterAdditionalContentsData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncrypterAdditionalContentsData>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		static EncrypterAdditionalContentsData()
		{
			Il2CppClassPointerStore<EncrypterAdditionalContentsData>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "IKA9nt.Encrypter", "EncrypterAdditionalContentsData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EncrypterAdditionalContentsData>.NativeClassPtr);
			NativeFieldInfoPtr_labelName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterAdditionalContentsData>.NativeClassPtr, "labelName");
			NativeFieldInfoPtr_hash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterAdditionalContentsData>.NativeClassPtr, "hash");
			NativeFieldInfoPtr_password = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterAdditionalContentsData>.NativeClassPtr, "password");
			NativeFieldInfoPtr_fileSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterAdditionalContentsData>.NativeClassPtr, "fileSize");
			NativeFieldInfoPtr_fileHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterAdditionalContentsData>.NativeClassPtr, "fileHash");
			NativeFieldInfoPtr_assetPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterAdditionalContentsData>.NativeClassPtr, "assetPath");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterAdditionalContentsData>.NativeClassPtr, 100663323);
		}

		public EncrypterAdditionalContentsData(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}
	public class EncrypterErrorDefine : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_ABundleCached_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_ABundleCached_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_ABundleNoCached_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_ABundleNoCached_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_ABundleAlreadyCleared_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_ABundleAlreadyCleared_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_ALabelisNull_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_ALabelisNull_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_BundleCached_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_BundleCached_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_BundleLoading_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_BundleLoading_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_FailedFileOpen_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_FailedFileOpen_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_FailedDecryptFile_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_FailedDecryptFile_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_FileNotFound_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_FileNotFound_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_KeyisNull_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_KeyisNull_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_LabelisNull_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_LabelisNull_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_LabelisNull2_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_LabelisNull2_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_UnloadedCache_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_UnloadedCache_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_NotBuildABundle_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_NotBuildABundle_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_NoEncryptBundle_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_NoEncryptBundle_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_NotFoundABundle_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_NotFoundABundle_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_NotFoundPasswordAddMap_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_NotFoundPasswordAddMap_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_NotFoundPasswordMap_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_NotFoundPasswordMap_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_NotLoadScene_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_NotLoadScene_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_RequestExtention_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_RequestExtention_E;

		private static readonly System.IntPtr NativeFieldInfoPtr_WarringUseAndroid_J;

		private static readonly System.IntPtr NativeFieldInfoPtr_WarringUseAndroid_E;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe static string ABundleCached_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ABundleCached_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ABundleCached_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string ABundleCached_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ABundleCached_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ABundleCached_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string ABundleNoCached_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ABundleNoCached_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ABundleNoCached_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string ABundleNoCached_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ABundleNoCached_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ABundleNoCached_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string ABundleAlreadyCleared_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ABundleAlreadyCleared_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ABundleAlreadyCleared_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string ABundleAlreadyCleared_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ABundleAlreadyCleared_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ABundleAlreadyCleared_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string ALabelisNull_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ALabelisNull_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ALabelisNull_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string ALabelisNull_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ALabelisNull_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ALabelisNull_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string BundleCached_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_BundleCached_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_BundleCached_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string BundleCached_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_BundleCached_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_BundleCached_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string BundleLoading_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_BundleLoading_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_BundleLoading_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string BundleLoading_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_BundleLoading_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_BundleLoading_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string FailedFileOpen_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_FailedFileOpen_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_FailedFileOpen_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string FailedFileOpen_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_FailedFileOpen_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_FailedFileOpen_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string FailedDecryptFile_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_FailedDecryptFile_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_FailedDecryptFile_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string FailedDecryptFile_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_FailedDecryptFile_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_FailedDecryptFile_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string FileNotFound_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_FileNotFound_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_FileNotFound_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string FileNotFound_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_FileNotFound_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_FileNotFound_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string KeyisNull_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_KeyisNull_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_KeyisNull_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string KeyisNull_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_KeyisNull_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_KeyisNull_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string LabelisNull_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_LabelisNull_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_LabelisNull_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string LabelisNull_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_LabelisNull_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_LabelisNull_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string LabelisNull2_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_LabelisNull2_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_LabelisNull2_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string LabelisNull2_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_LabelisNull2_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_LabelisNull2_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string UnloadedCache_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_UnloadedCache_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_UnloadedCache_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string UnloadedCache_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_UnloadedCache_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_UnloadedCache_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string NotBuildABundle_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_NotBuildABundle_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_NotBuildABundle_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string NotBuildABundle_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_NotBuildABundle_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_NotBuildABundle_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string NoEncryptBundle_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_NoEncryptBundle_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_NoEncryptBundle_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string NoEncryptBundle_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_NoEncryptBundle_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_NoEncryptBundle_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string NotFoundABundle_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_NotFoundABundle_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_NotFoundABundle_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string NotFoundABundle_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_NotFoundABundle_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_NotFoundABundle_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string NotFoundPasswordAddMap_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_NotFoundPasswordAddMap_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_NotFoundPasswordAddMap_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string NotFoundPasswordAddMap_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_NotFoundPasswordAddMap_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_NotFoundPasswordAddMap_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string NotFoundPasswordMap_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_NotFoundPasswordMap_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_NotFoundPasswordMap_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string NotFoundPasswordMap_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_NotFoundPasswordMap_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_NotFoundPasswordMap_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string NotLoadScene_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_NotLoadScene_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_NotLoadScene_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string NotLoadScene_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_NotLoadScene_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_NotLoadScene_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string RequestExtention_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_RequestExtention_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_RequestExtention_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string RequestExtention_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_RequestExtention_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_RequestExtention_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string WarringUseAndroid_J
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WarringUseAndroid_J, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WarringUseAndroid_J, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string WarringUseAndroid_E
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WarringUseAndroid_E, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WarringUseAndroid_E, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		[CallerCount(1672)]
		[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncrypterErrorDefine()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		static EncrypterErrorDefine()
		{
			Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "IKA9nt.Encrypter", "EncrypterErrorDefine");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr);
			NativeFieldInfoPtr_ABundleCached_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "ABundleCached_J");
			NativeFieldInfoPtr_ABundleCached_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "ABundleCached_E");
			NativeFieldInfoPtr_ABundleNoCached_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "ABundleNoCached_J");
			NativeFieldInfoPtr_ABundleNoCached_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "ABundleNoCached_E");
			NativeFieldInfoPtr_ABundleAlreadyCleared_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "ABundleAlreadyCleared_J");
			NativeFieldInfoPtr_ABundleAlreadyCleared_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "ABundleAlreadyCleared_E");
			NativeFieldInfoPtr_ALabelisNull_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "ALabelisNull_J");
			NativeFieldInfoPtr_ALabelisNull_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "ALabelisNull_E");
			NativeFieldInfoPtr_BundleCached_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "BundleCached_J");
			NativeFieldInfoPtr_BundleCached_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "BundleCached_E");
			NativeFieldInfoPtr_BundleLoading_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "BundleLoading_J");
			NativeFieldInfoPtr_BundleLoading_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "BundleLoading_E");
			NativeFieldInfoPtr_FailedFileOpen_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "FailedFileOpen_J");
			NativeFieldInfoPtr_FailedFileOpen_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "FailedFileOpen_E");
			NativeFieldInfoPtr_FailedDecryptFile_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "FailedDecryptFile_J");
			NativeFieldInfoPtr_FailedDecryptFile_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "FailedDecryptFile_E");
			NativeFieldInfoPtr_FileNotFound_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "FileNotFound_J");
			NativeFieldInfoPtr_FileNotFound_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "FileNotFound_E");
			NativeFieldInfoPtr_KeyisNull_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "KeyisNull_J");
			NativeFieldInfoPtr_KeyisNull_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "KeyisNull_E");
			NativeFieldInfoPtr_LabelisNull_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "LabelisNull_J");
			NativeFieldInfoPtr_LabelisNull_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "LabelisNull_E");
			NativeFieldInfoPtr_LabelisNull2_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "LabelisNull2_J");
			NativeFieldInfoPtr_LabelisNull2_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "LabelisNull2_E");
			NativeFieldInfoPtr_UnloadedCache_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "UnloadedCache_J");
			NativeFieldInfoPtr_UnloadedCache_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "UnloadedCache_E");
			NativeFieldInfoPtr_NotBuildABundle_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "NotBuildABundle_J");
			NativeFieldInfoPtr_NotBuildABundle_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "NotBuildABundle_E");
			NativeFieldInfoPtr_NoEncryptBundle_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "NoEncryptBundle_J");
			NativeFieldInfoPtr_NoEncryptBundle_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "NoEncryptBundle_E");
			NativeFieldInfoPtr_NotFoundABundle_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "NotFoundABundle_J");
			NativeFieldInfoPtr_NotFoundABundle_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "NotFoundABundle_E");
			NativeFieldInfoPtr_NotFoundPasswordAddMap_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "NotFoundPasswordAddMap_J");
			NativeFieldInfoPtr_NotFoundPasswordAddMap_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "NotFoundPasswordAddMap_E");
			NativeFieldInfoPtr_NotFoundPasswordMap_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "NotFoundPasswordMap_J");
			NativeFieldInfoPtr_NotFoundPasswordMap_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "NotFoundPasswordMap_E");
			NativeFieldInfoPtr_NotLoadScene_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "NotLoadScene_J");
			NativeFieldInfoPtr_NotLoadScene_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "NotLoadScene_E");
			NativeFieldInfoPtr_RequestExtention_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "RequestExtention_J");
			NativeFieldInfoPtr_RequestExtention_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "RequestExtention_E");
			NativeFieldInfoPtr_WarringUseAndroid_J = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "WarringUseAndroid_J");
			NativeFieldInfoPtr_WarringUseAndroid_E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, "WarringUseAndroid_E");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterErrorDefine>.NativeClassPtr, 100663324);
		}

		public EncrypterErrorDefine(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}
	public class EncrypterKeyData : ScriptableObject
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_keydataGUID;

		private static readonly System.IntPtr NativeFieldInfoPtr_fileName;

		private static readonly System.IntPtr NativeFieldInfoPtr_reference;

		private static readonly System.IntPtr NativeFieldInfoPtr__keys;

		private static readonly System.IntPtr NativeFieldInfoPtr__values;

		private static readonly System.IntPtr NativeFieldInfoPtr_allBundleList_Key;

		private static readonly System.IntPtr NativeFieldInfoPtr_allBundleList;

		private static readonly System.IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe string keydataGUID
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_keydataGUID);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_keydataGUID)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe int fileName
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fileName);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fileName)) = num;
			}
		}

		public unsafe Dictionary<string, EncrypterKeyReference> reference
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_reference);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, EncrypterKeyReference>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_reference)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
			}
		}

		public unsafe List<string> _keys
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__keys);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__keys)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		public unsafe List<EncrypterKeyReference> _values
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__values);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<EncrypterKeyReference>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__values)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		public unsafe List<string> allBundleList_Key
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_allBundleList_Key);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_allBundleList_Key)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		public unsafe Dictionary<string, int> allBundleList
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_allBundleList);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_allBundleList)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
			}
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706224, XrefRangeEnd = 706288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706288, XrefRangeEnd = 706319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706319, XrefRangeEnd = 706344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncrypterKeyData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncrypterKeyData>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		static EncrypterKeyData()
		{
			Il2CppClassPointerStore<EncrypterKeyData>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "IKA9nt.Encrypter", "EncrypterKeyData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EncrypterKeyData>.NativeClassPtr);
			NativeFieldInfoPtr_keydataGUID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterKeyData>.NativeClassPtr, "keydataGUID");
			NativeFieldInfoPtr_fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterKeyData>.NativeClassPtr, "fileName");
			NativeFieldInfoPtr_reference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterKeyData>.NativeClassPtr, "reference");
			NativeFieldInfoPtr__keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterKeyData>.NativeClassPtr, "_keys");
			NativeFieldInfoPtr__values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterKeyData>.NativeClassPtr, "_values");
			NativeFieldInfoPtr_allBundleList_Key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterKeyData>.NativeClassPtr, "allBundleList_Key");
			NativeFieldInfoPtr_allBundleList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterKeyData>.NativeClassPtr, "allBundleList");
			NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterKeyData>.NativeClassPtr, 100663325);
			NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterKeyData>.NativeClassPtr, 100663326);
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterKeyData>.NativeClassPtr, 100663327);
		}

		public EncrypterKeyData(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}
	[System.Serializable]
	public class EncrypterKeyReference : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_assetPath;

		private static readonly System.IntPtr NativeFieldInfoPtr_hash;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe string assetPath
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_assetPath);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_assetPath)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe long hash
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hash);
				return *(long*)num;
			}
			set
			{
				*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hash)) = num;
			}
		}

		[CallerCount(1672)]
		[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncrypterKeyReference()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncrypterKeyReference>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		static EncrypterKeyReference()
		{
			Il2CppClassPointerStore<EncrypterKeyReference>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "IKA9nt.Encrypter", "EncrypterKeyReference");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EncrypterKeyReference>.NativeClassPtr);
			NativeFieldInfoPtr_assetPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterKeyReference>.NativeClassPtr, "assetPath");
			NativeFieldInfoPtr_hash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterKeyReference>.NativeClassPtr, "hash");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterKeyReference>.NativeClassPtr, 100663328);
		}

		public EncrypterKeyReference(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}
	[System.Serializable]
	public class EncryptLabelData : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_labelName;

		private static readonly System.IntPtr NativeFieldInfoPtr_path;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_LabelName_Public_get_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_Path_Public_get_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_additionalData_Public_get_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		public unsafe string labelName
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labelName);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labelName)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string path
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_path);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_path)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string LabelName
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1428, RefRangeEnd = 1430, XrefRangeStart = 1428, XrefRangeEnd = 1430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_LabelName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		public unsafe string Path
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 57813, RefRangeEnd = 57818, XrefRangeStart = 57813, XrefRangeEnd = 57818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_Path_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		public unsafe bool additionalData
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706344, XrefRangeEnd = 706359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_additionalData_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 85425, RefRangeEnd = 85435, XrefRangeStart = 85425, XrefRangeEnd = 85435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncryptLabelData([DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] string path)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncryptLabelData>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(path);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		static EncryptLabelData()
		{
			Il2CppClassPointerStore<EncryptLabelData>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "IKA9nt.Encrypter", "EncryptLabelData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EncryptLabelData>.NativeClassPtr);
			NativeFieldInfoPtr_labelName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncryptLabelData>.NativeClassPtr, "labelName");
			NativeFieldInfoPtr_path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncryptLabelData>.NativeClassPtr, "path");
			NativeMethodInfoPtr_get_LabelName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncryptLabelData>.NativeClassPtr, 100663329);
			NativeMethodInfoPtr_get_Path_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncryptLabelData>.NativeClassPtr, 100663330);
			NativeMethodInfoPtr_get_additionalData_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncryptLabelData>.NativeClassPtr, 100663331);
			NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncryptLabelData>.NativeClassPtr, 100663332);
		}

		public EncryptLabelData(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}
	public class BridgeAndroidBundleRequest : Il2CppSystem.Object
	{
		[ObfuscatedName("IKA9nt.Encrypter.BridgeAndroidBundleRequest/<>c__DisplayClass36_0")]
		public sealed class __c__DisplayClass36_0 : Il2CppSystem.Object
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_bytes;

			private static readonly System.IntPtr NativeFieldInfoPtr___4__this;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__Update_b__0_Internal_Void_0;

			public unsafe Il2CppStructArray<byte> bytes
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bytes);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bytes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
				}
			}

			public unsafe BridgeAndroidBundleRequest __4__this
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BridgeAndroidBundleRequest>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bridgeAndroidBundleRequest));
				}
			}

			[CallerCount(1672)]
			[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass36_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass36_0>.NativeClassPtr))
			{
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706359, XrefRangeEnd = 706361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Update_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__Update_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			static __c__DisplayClass36_0()
			{
				Il2CppClassPointerStore<__c__DisplayClass36_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "<>c__DisplayClass36_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass36_0>.NativeClassPtr);
				NativeFieldInfoPtr_bytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass36_0>.NativeClassPtr, "bytes");
				NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass36_0>.NativeClassPtr, "<>4__this");
				NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass36_0>.NativeClassPtr, 100663348);
				NativeMethodInfoPtr__Update_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass36_0>.NativeClassPtr, 100663349);
			}

			public __c__DisplayClass36_0(System.IntPtr pointer)
				: base(pointer)
			{
			}
		}

		[ObfuscatedName("IKA9nt.Encrypter.BridgeAndroidBundleRequest/<Update>d__36")]
		public sealed class _Update_d__36 : Il2CppSystem.ValueType
		{
			private static readonly System.IntPtr NativeFieldInfoPtr___1__state;

			private static readonly System.IntPtr NativeFieldInfoPtr___t__builder;

			private static readonly System.IntPtr NativeFieldInfoPtr___4__this;

			private static readonly System.IntPtr NativeFieldInfoPtr___u__1;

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

			public unsafe Il2CppSystem.Runtime.CompilerServices.AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___t__builder);
					return new Il2CppSystem.Runtime.CompilerServices.AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Il2CppSystem.Runtime.CompilerServices.AsyncVoidMethodBuilder>.NativeClassPtr, (System.IntPtr)num));
				}
				set
				{
					// IL cpblk instruction
					System.Runtime.CompilerServices.Unsafe.CopyBlock((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)asyncVoidMethodBuilder)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Il2CppSystem.Runtime.CompilerServices.AsyncVoidMethodBuilder>.NativeClassPtr, ref *(uint*)null));
				}
			}

			public unsafe BridgeAndroidBundleRequest __4__this
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BridgeAndroidBundleRequest>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bridgeAndroidBundleRequest));
				}
			}

			public unsafe Il2CppSystem.Runtime.CompilerServices.TaskAwaiter __u__1
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___u__1);
					return new Il2CppSystem.Runtime.CompilerServices.TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Il2CppSystem.Runtime.CompilerServices.TaskAwaiter>.NativeClassPtr, (System.IntPtr)num));
				}
				set
				{
					// IL cpblk instruction
					System.Runtime.CompilerServices.Unsafe.CopyBlock((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)taskAwaiter)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Il2CppSystem.Runtime.CompilerServices.TaskAwaiter>.NativeClassPtr, ref *(uint*)null));
				}
			}

			static _Update_d__36()
			{
				Il2CppClassPointerStore<_Update_d__36>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "<Update>d__36");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<_Update_d__36>.NativeClassPtr);
				NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_Update_d__36>.NativeClassPtr, "<>1__state");
				NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_Update_d__36>.NativeClassPtr, "<>t__builder");
				NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_Update_d__36>.NativeClassPtr, "<>4__this");
				NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_Update_d__36>.NativeClassPtr, "<>u__1");
			}

			public _Update_d__36(System.IntPtr pointer)
				: base(pointer)
			{
			}

			public _Update_d__36()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<_Update_d__36>.NativeClassPtr))
			{
			}
		}

		private static readonly System.IntPtr NativeFieldInfoPtr_webRequest;

		private static readonly System.IntPtr NativeFieldInfoPtr_operation;

		private static readonly System.IntPtr NativeFieldInfoPtr__completed_k__BackingField;

		private static readonly System.IntPtr NativeFieldInfoPtr__completed2_k__BackingField;

		private static readonly System.IntPtr NativeFieldInfoPtr_bufferSize;

		private static readonly System.IntPtr NativeFieldInfoPtr_loadSpeed;

		private static readonly System.IntPtr NativeFieldInfoPtr_data;

		private static readonly System.IntPtr NativeFieldInfoPtr_password;

		private static readonly System.IntPtr NativeFieldInfoPtr_hash;

		private static readonly System.IntPtr NativeFieldInfoPtr__labelName_k__BackingField;

		private static readonly System.IntPtr NativeFieldInfoPtr__name_k__BackingField;

		private static readonly System.IntPtr NativeFieldInfoPtr__isDone;

		private static readonly System.IntPtr NativeFieldInfoPtr__operationDone;

		private static readonly System.IntPtr NativeFieldInfoPtr_fileLoadProgress;

		private static readonly System.IntPtr NativeFieldInfoPtr_decryptProgress;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_completed_Public_Virtual_Final_New_get_Action_1_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_set_completed_Public_Virtual_Final_New_set_Void_Action_1_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_completed2_Internal_get_Action_1_Il2CppStructArray_1_Byte_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_set_completed2_Internal_set_Void_Action_1_Il2CppStructArray_1_Byte_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_asset_Public_Virtual_Final_New_get_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_labelName_Public_Virtual_Final_New_get_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_set_labelName_Public_Virtual_Final_New_set_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_name_Public_Virtual_Final_New_get_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_set_name_Public_Virtual_Final_New_set_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_isDone_Public_Virtual_Final_New_get_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_progress_Public_Virtual_Final_New_get_Single_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_UInt32_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_StartLoad_Public_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_WaitDecrypt_Private_Void_Il2CppStructArray_1_Byte_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		public unsafe UnityWebRequest webRequest
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_webRequest);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_webRequest)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)unityWebRequest));
			}
		}

		public unsafe UnityWebRequestAsyncOperation operation
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_operation);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<UnityWebRequestAsyncOperation>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_operation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)unityWebRequestAsyncOperation));
			}
		}

		public unsafe Il2CppSystem.Action<UnityEngine.Object> _completed_k__BackingField
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__completed_k__BackingField);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<UnityEngine.Object>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__completed_k__BackingField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe Il2CppSystem.Action<Il2CppStructArray<byte>> _completed2_k__BackingField
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__completed2_k__BackingField);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<Il2CppStructArray<byte>>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__completed2_k__BackingField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe uint bufferSize
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bufferSize);
				return *(uint*)num;
			}
			set
			{
				*(uint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bufferSize)) = num;
			}
		}

		public unsafe int loadSpeed
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loadSpeed);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loadSpeed)) = num;
			}
		}

		public unsafe Il2CppStructArray<byte> data
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_data);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_data)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe string password
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_password);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_password)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string hash
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hash);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hash)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string _labelName_k__BackingField
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__labelName_k__BackingField);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__labelName_k__BackingField)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string _name_k__BackingField
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__name_k__BackingField);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__name_k__BackingField)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe bool _isDone
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__isDone);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__isDone)) = flag;
			}
		}

		public unsafe bool _operationDone
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__operationDone);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__operationDone)) = flag;
			}
		}

		public unsafe float fileLoadProgress
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fileLoadProgress);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fileLoadProgress)) = num;
			}
		}

		public unsafe float decryptProgress
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_decryptProgress);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_decryptProgress)) = num;
			}
		}

		public unsafe virtual Il2CppSystem.Action<UnityEngine.Object> completed
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 25677, RefRangeEnd = 25682, XrefRangeStart = 25677, XrefRangeEnd = 25682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_completed_Public_Virtual_Final_New_get_Action_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<UnityEngine.Object>>(intPtr) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			[param: DefaultParameterValue(null)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_completed_Public_Virtual_Final_New_set_Void_Action_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		public unsafe Il2CppSystem.Action<Il2CppStructArray<byte>> completed2
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 55921, RefRangeEnd = 55923, XrefRangeStart = 55921, XrefRangeEnd = 55923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_completed2_Internal_get_Action_1_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<Il2CppStructArray<byte>>>(intPtr) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			[param: DefaultParameterValue(null)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_completed2_Internal_set_Void_Action_1_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		public unsafe virtual UnityEngine.Object asset
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 66837, RefRangeEnd = 66856, XrefRangeStart = 66837, XrefRangeEnd = 66856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_asset_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<UnityEngine.Object>(intPtr) : null;
			}
		}

		public unsafe virtual string labelName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_labelName_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			[param: DefaultParameterValue(null)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_labelName_Public_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		public unsafe virtual string name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_name_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			[param: DefaultParameterValue(null)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_name_Public_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		public unsafe virtual bool isDone
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_isDone_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		public unsafe virtual float progress
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_progress_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706361, XrefRangeEnd = 706368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BridgeAndroidBundleRequest([DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] string password, [DefaultParameterValue(null)] string hash, [DefaultParameterValue(null)] uint bufferSize, [DefaultParameterValue(null)] int loadSpeed)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[5];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(hash);
			*(uint**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &bufferSize;
			*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadSpeed;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_String_UInt32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 706379, RefRangeEnd = 706380, XrefRangeStart = 706368, XrefRangeEnd = 706379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartLoad([DefaultParameterValue(null)] string path)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StartLoad_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 706404, RefRangeEnd = 706405, XrefRangeStart = 706380, XrefRangeEnd = 706404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WaitDecrypt([DefaultParameterValue(null)] Il2CppStructArray<byte> bytes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bytes);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WaitDecrypt_Private_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706405, XrefRangeEnd = 706411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		static BridgeAndroidBundleRequest()
		{
			Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "IKA9nt.Encrypter", "BridgeAndroidBundleRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr);
			NativeFieldInfoPtr_webRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "webRequest");
			NativeFieldInfoPtr_operation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "operation");
			NativeFieldInfoPtr__completed_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "<completed>k__BackingField");
			NativeFieldInfoPtr__completed2_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "<completed2>k__BackingField");
			NativeFieldInfoPtr_bufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "bufferSize");
			NativeFieldInfoPtr_loadSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "loadSpeed");
			NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "data");
			NativeFieldInfoPtr_password = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "password");
			NativeFieldInfoPtr_hash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "hash");
			NativeFieldInfoPtr__labelName_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "<labelName>k__BackingField");
			NativeFieldInfoPtr__name_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "<name>k__BackingField");
			NativeFieldInfoPtr__isDone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "_isDone");
			NativeFieldInfoPtr__operationDone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "_operationDone");
			NativeFieldInfoPtr_fileLoadProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "fileLoadProgress");
			NativeFieldInfoPtr_decryptProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, "decryptProgress");
			NativeMethodInfoPtr_get_completed_Public_Virtual_Final_New_get_Action_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663333);
			NativeMethodInfoPtr_set_completed_Public_Virtual_Final_New_set_Void_Action_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663334);
			NativeMethodInfoPtr_get_completed2_Internal_get_Action_1_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663335);
			NativeMethodInfoPtr_set_completed2_Internal_set_Void_Action_1_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663336);
			NativeMethodInfoPtr_get_asset_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663337);
			NativeMethodInfoPtr_get_labelName_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663338);
			NativeMethodInfoPtr_set_labelName_Public_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663339);
			NativeMethodInfoPtr_get_name_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663340);
			NativeMethodInfoPtr_set_name_Public_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663341);
			NativeMethodInfoPtr_get_isDone_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663342);
			NativeMethodInfoPtr_get_progress_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663343);
			NativeMethodInfoPtr__ctor_Public_Void_String_String_String_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663344);
			NativeMethodInfoPtr_StartLoad_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663345);
			NativeMethodInfoPtr_WaitDecrypt_Private_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663346);
			NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAndroidBundleRequest>.NativeClassPtr, 100663347);
		}

		public BridgeAndroidBundleRequest(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}
	public class BridgeAssetBundle : Il2CppSystem.Object
	{
		[ObfuscatedName("IKA9nt.Encrypter.BridgeAssetBundle/<>c__DisplayClass3_0")]
		public sealed class __c__DisplayClass3_0 : Il2CppSystem.Object
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_split;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__LoadAsset_b__0_Internal_Boolean_Object_0;

			public unsafe Il2CppStringArray split
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_split);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_split)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
				}
			}

			[CallerCount(1672)]
			[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass3_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass3_0>.NativeClassPtr))
			{
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706411, XrefRangeEnd = 706416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadAsset_b__0([DefaultParameterValue(null)] UnityEngine.Object item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)item);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__LoadAsset_b__0_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}

			static __c__DisplayClass3_0()
			{
				Il2CppClassPointerStore<__c__DisplayClass3_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass3_0>.NativeClassPtr);
				NativeFieldInfoPtr_split = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass3_0>.NativeClassPtr, "split");
				NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass3_0>.NativeClassPtr, 100663358);
				NativeMethodInfoPtr__LoadAsset_b__0_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass3_0>.NativeClassPtr, 100663359);
			}

			public __c__DisplayClass3_0(System.IntPtr pointer)
				: base(pointer)
			{
			}
		}

		[ObfuscatedName("IKA9nt.Encrypter.BridgeAssetBundle/<>c__DisplayClass4_0`1")]
		public sealed class __c__DisplayClass4_0<T> : Il2CppSystem.Object where T : UnityEngine.Object
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_split;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__LoadAsset_b__0_Internal_Boolean_T_0;

			public unsafe Il2CppStringArray split
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_split);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_split)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
				}
			}

			[CallerCount(1672)]
			[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass4_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass4_0<T>>.NativeClassPtr))
			{
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadAsset_b__0([DefaultParameterValue(null)] T item)
			{
				//IL_005b->IL0060: Incompatible stack types: I vs Ref
				//IL_004e->IL0060: Incompatible stack types: I vs Ref
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				ref T reference;
				if (!typeof(T).IsValueType)
				{
					T val = item;
					reference = ref *(?*)((!(val is string)) ? IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)((val is Il2CppObjectBase) ? val : null)) : IL2CPP.ManagedStringToIl2Cpp(val as string));
				}
				else
				{
					reference = ref item;
				}
				*ptr = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__LoadAsset_b__0_Internal_Boolean_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}

			static __c__DisplayClass4_0()
			{
				Il2CppClassPointerStore<__c__DisplayClass4_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr, "<>c__DisplayClass4_0`1"))).MakeGenericType(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass4_0<T>>.NativeClassPtr);
				NativeFieldInfoPtr_split = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass4_0<T>>.NativeClassPtr, "split");
				NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass4_0<T>>.NativeClassPtr, 100663360);
				NativeMethodInfoPtr__LoadAsset_b__0_Internal_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass4_0<T>>.NativeClassPtr, 100663361);
			}

			public __c__DisplayClass4_0(System.IntPtr pointer)
				: base(pointer)
			{
			}
		}

		private sealed class MethodInfoStoreGeneric_LoadAsset_Public_Virtual_Final_New_T_String_0<T>
		{
			internal static System.IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)new Il2CppSystem.Reflection.MethodInfo(IL2CPP.il2cpp_method_get_object(NativeMethodInfoPtr_LoadAsset_Public_Virtual_Final_New_T_String_0, Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		private sealed class MethodInfoStoreGeneric_LoadAssetAsync_Public_Virtual_Final_New_AssetBundleRequest_String_0<T>
		{
			internal static System.IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)new Il2CppSystem.Reflection.MethodInfo(IL2CPP.il2cpp_method_get_object(BridgeAssetBundle.NativeMethodInfoPtr_LoadAssetAsync_Public_Virtual_Final_New_AssetBundleRequest_String_0, Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		private static readonly System.IntPtr NativeFieldInfoPtr_assetBundle;

		private static readonly System.IntPtr NativeFieldInfoPtr_labelName;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_FamOrAssem_Void_AssetBundle_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAsset_Public_Virtual_Final_New_Object_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAsset_Public_Virtual_Final_New_T_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAssetAsync_Public_Virtual_Final_New_AssetBundleRequest_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAssetAsync_Public_Virtual_Final_New_AssetBundleRequest_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Unload_Public_Virtual_Final_New_Void_Boolean_0;

		public unsafe AssetBundle assetBundle
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_assetBundle);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AssetBundle>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_assetBundle)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)assetBundle));
			}
		}

		public unsafe string labelName
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labelName);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labelName)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 85425, RefRangeEnd = 85435, XrefRangeStart = 85425, XrefRangeEnd = 85435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BridgeAssetBundle([DefaultParameterValue(null)] AssetBundle assetBundle, [DefaultParameterValue(null)] string labelName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)assetBundle);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(labelName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_FamOrAssem_Void_AssetBundle_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706416, XrefRangeEnd = 706435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual UnityEngine.Object LoadAsset([DefaultParameterValue(null)] string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadAsset_Public_Virtual_Final_New_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<UnityEngine.Object>(intPtr) : null;
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706435, XrefRangeEnd = 706449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual T LoadAsset<T>([DefaultParameterValue(null)] string name) where T : UnityEngine.Object
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodInfoStoreGeneric_LoadAsset_Public_Virtual_Final_New_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706449, XrefRangeEnd = 706455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual AssetBundleRequest LoadAssetAsync([DefaultParameterValue(null)] string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BridgeAssetBundle.NativeMethodInfoPtr_LoadAssetAsync_Public_Virtual_Final_New_AssetBundleRequest_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AssetBundleRequest>(intPtr) : null;
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706455, XrefRangeEnd = 706462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual AssetBundleRequest LoadAssetAsync<T>([DefaultParameterValue(null)] string name) where T : UnityEngine.Object
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodInfoStoreGeneric_LoadAssetAsync_Public_Virtual_Final_New_AssetBundleRequest_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AssetBundleRequest>(intPtr) : null;
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706462, XrefRangeEnd = 706464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Unload([DefaultParameterValue(null)] bool unloadAllLoadedObjects)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&unloadAllLoadedObjects);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Unload_Public_Virtual_Final_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		static BridgeAssetBundle()
		{
			Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "IKA9nt.Encrypter", "BridgeAssetBundle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr);
			NativeFieldInfoPtr_assetBundle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr, "assetBundle");
			NativeFieldInfoPtr_labelName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr, "labelName");
			NativeMethodInfoPtr__ctor_FamOrAssem_Void_AssetBundle_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr, 100663352);
			NativeMethodInfoPtr_LoadAsset_Public_Virtual_Final_New_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr, 100663353);
			NativeMethodInfoPtr_LoadAsset_Public_Virtual_Final_New_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr, 100663354);
			BridgeAssetBundle.NativeMethodInfoPtr_LoadAssetAsync_Public_Virtual_Final_New_AssetBundleRequest_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr, 100663355);
			BridgeAssetBundle.NativeMethodInfoPtr_LoadAssetAsync_Public_Virtual_Final_New_AssetBundleRequest_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr, 100663356);
			NativeMethodInfoPtr_Unload_Public_Virtual_Final_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundle>.NativeClassPtr, 100663357);
		}

		public BridgeAssetBundle(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}
	public class BridgeAssetBundleRequest : Il2CppSystem.Object
	{
		[ObfuscatedName("IKA9nt.Encrypter.BridgeAssetBundleRequest/<>c__DisplayClass33_0")]
		public sealed class __c__DisplayClass33_0 : Il2CppSystem.Object
		{
			private static readonly System.IntPtr NativeFieldInfoPtr___4__this;

			private static readonly System.IntPtr NativeFieldInfoPtr_fileSize;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__Mode2_b__0_Internal_Void_0;

			public unsafe BridgeAssetBundleRequest __4__this
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BridgeAssetBundleRequest>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bridgeAssetBundleRequest));
				}
			}

			public unsafe long fileSize
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fileSize);
					return *(long*)num;
				}
				set
				{
					*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fileSize)) = num;
				}
			}

			[CallerCount(1672)]
			[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass33_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass33_0>.NativeClassPtr))
			{
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706464, XrefRangeEnd = 706475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Mode2_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__Mode2_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			static __c__DisplayClass33_0()
			{
				Il2CppClassPointerStore<__c__DisplayClass33_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "<>c__DisplayClass33_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass33_0>.NativeClassPtr);
				NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass33_0>.NativeClassPtr, "<>4__this");
				NativeFieldInfoPtr_fileSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass33_0>.NativeClassPtr, "fileSize");
				NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass33_0>.NativeClassPtr, 100663383);
				NativeMethodInfoPtr__Mode2_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass33_0>.NativeClassPtr, 100663384);
			}

			public __c__DisplayClass33_0(System.IntPtr pointer)
				: base(pointer)
			{
			}
		}

		[ObfuscatedName("IKA9nt.Encrypter.BridgeAssetBundleRequest/<>c__DisplayClass37_0`1")]
		public sealed class __c__DisplayClass37_0<T> : Il2CppSystem.Object where T : UnityEngine.Object
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_action;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__Set_b__0_Internal_Void_Object_0;

			public unsafe Il2CppSystem.Action<T> action
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_action);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<T>>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_action)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
				}
			}

			[CallerCount(1672)]
			[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass37_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass37_0<T>>.NativeClassPtr))
			{
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706475, XrefRangeEnd = 706480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Set_b__0([DefaultParameterValue(null)] UnityEngine.Object loadasset)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)loadasset);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__Set_b__0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			static __c__DisplayClass37_0()
			{
				Il2CppClassPointerStore<__c__DisplayClass37_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "<>c__DisplayClass37_0`1"))).MakeGenericType(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass37_0<T>>.NativeClassPtr);
				NativeFieldInfoPtr_action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass37_0<T>>.NativeClassPtr, "action");
				NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass37_0<T>>.NativeClassPtr, 100663385);
				NativeMethodInfoPtr__Set_b__0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass37_0<T>>.NativeClassPtr, 100663386);
			}

			public __c__DisplayClass37_0(System.IntPtr pointer)
				: base(pointer)
			{
			}
		}

		[ObfuscatedName("IKA9nt.Encrypter.BridgeAssetBundleRequest/<Mode2>d__33")]
		public sealed class _Mode2_d__33 : Il2CppSystem.ValueType
		{
			private static readonly System.IntPtr NativeFieldInfoPtr___1__state;

			private static readonly System.IntPtr NativeFieldInfoPtr___t__builder;

			private static readonly System.IntPtr NativeFieldInfoPtr___4__this;

			private static readonly System.IntPtr NativeFieldInfoPtr_fileSize;

			private static readonly System.IntPtr NativeFieldInfoPtr___u__1;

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

			public unsafe Il2CppSystem.Runtime.CompilerServices.AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___t__builder);
					return new Il2CppSystem.Runtime.CompilerServices.AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Il2CppSystem.Runtime.CompilerServices.AsyncVoidMethodBuilder>.NativeClassPtr, (System.IntPtr)num));
				}
				set
				{
					// IL cpblk instruction
					System.Runtime.CompilerServices.Unsafe.CopyBlock((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)asyncVoidMethodBuilder)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Il2CppSystem.Runtime.CompilerServices.AsyncVoidMethodBuilder>.NativeClassPtr, ref *(uint*)null));
				}
			}

			public unsafe BridgeAssetBundleRequest __4__this
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BridgeAssetBundleRequest>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bridgeAssetBundleRequest));
				}
			}

			public unsafe long fileSize
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fileSize);
					return *(long*)num;
				}
				set
				{
					*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fileSize)) = num;
				}
			}

			public unsafe Il2CppSystem.Runtime.CompilerServices.TaskAwaiter __u__1
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___u__1);
					return new Il2CppSystem.Runtime.CompilerServices.TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Il2CppSystem.Runtime.CompilerServices.TaskAwaiter>.NativeClassPtr, (System.IntPtr)num));
				}
				set
				{
					// IL cpblk instruction
					System.Runtime.CompilerServices.Unsafe.CopyBlock((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)taskAwaiter)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Il2CppSystem.Runtime.CompilerServices.TaskAwaiter>.NativeClassPtr, ref *(uint*)null));
				}
			}

			static _Mode2_d__33()
			{
				Il2CppClassPointerStore<_Mode2_d__33>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "<Mode2>d__33");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<_Mode2_d__33>.NativeClassPtr);
				NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_Mode2_d__33>.NativeClassPtr, "<>1__state");
				NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_Mode2_d__33>.NativeClassPtr, "<>t__builder");
				NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_Mode2_d__33>.NativeClassPtr, "<>4__this");
				NativeFieldInfoPtr_fileSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_Mode2_d__33>.NativeClassPtr, "fileSize");
				NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_Mode2_d__33>.NativeClassPtr, "<>u__1");
			}

			public _Mode2_d__33(System.IntPtr pointer)
				: base(pointer)
			{
			}

			public _Mode2_d__33()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<_Mode2_d__33>.NativeClassPtr))
			{
			}
		}

		private sealed class MethodInfoStoreGeneric_Set_Public_Void_Action_1_T_0<T>
		{
			internal static System.IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)new Il2CppSystem.Reflection.MethodInfo(IL2CPP.il2cpp_method_get_object(NativeMethodInfoPtr_Set_Public_Void_Action_1_T_0, Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		private static readonly System.IntPtr NativeFieldInfoPtr_assetBundleRequest;

		private static readonly System.IntPtr NativeFieldInfoPtr_assetBundleCreateRequest;

		private static readonly System.IntPtr NativeFieldInfoPtr_cryptStream;

		private static readonly System.IntPtr NativeFieldInfoPtr__labelName_k__BackingField;

		private static readonly System.IntPtr NativeFieldInfoPtr__name_k__BackingField;

		private static readonly System.IntPtr NativeFieldInfoPtr__isDone;

		private static readonly System.IntPtr NativeFieldInfoPtr__progress;

		private static readonly System.IntPtr NativeFieldInfoPtr__completed_k__BackingField;

		private static readonly System.IntPtr NativeFieldInfoPtr__completed2_k__BackingField;

		private static readonly System.IntPtr NativeFieldInfoPtr_bufferSize;

		private static readonly System.IntPtr NativeFieldInfoPtr_loadSpeed;

		private static readonly System.IntPtr NativeFieldInfoPtr_data;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_asset_Public_Virtual_Final_New_get_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_labelName_Public_Virtual_Final_New_get_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_set_labelName_Public_Virtual_Final_New_set_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_name_Public_Virtual_Final_New_get_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_set_name_Public_Virtual_Final_New_set_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_isDone_Public_Virtual_Final_New_get_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_progress_Public_Virtual_Final_New_get_Single_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_completed_Public_Virtual_Final_New_get_Action_1_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_set_completed_Public_Virtual_Final_New_set_Void_Action_1_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_completed2_Internal_get_Action_1_Il2CppStructArray_1_Byte_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_set_completed2_Internal_set_Void_Action_1_Il2CppStructArray_1_Byte_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Internal_Void_AssetBundleRequest_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SeekableAesStream_String_Int64_UInt32_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Internal_Void_AssetBundleCreateRequest_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Mode2_Private_Void_Int64_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadDataFromMemoryAsync_Private_Void_Int64_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Mode2Update_Private_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadComplete_Private_Void_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Set_Public_Void_Action_1_T_0;

		private static readonly System.IntPtr NativeMethodInfoPtr___ctor_b__30_0_Private_Void_AsyncOperation_0;

		private static readonly System.IntPtr NativeMethodInfoPtr___ctor_b__32_0_Private_Void_AsyncOperation_0;

		public unsafe AssetBundleRequest assetBundleRequest
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_assetBundleRequest);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AssetBundleRequest>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_assetBundleRequest)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)assetBundleRequest));
			}
		}

		public unsafe AssetBundleCreateRequest assetBundleCreateRequest
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_assetBundleCreateRequest);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AssetBundleCreateRequest>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_assetBundleCreateRequest)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)assetBundleCreateRequest));
			}
		}

		public unsafe SeekableAesStream cryptStream
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cryptStream);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SeekableAesStream>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cryptStream)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)seekableAesStream));
			}
		}

		public unsafe string _labelName_k__BackingField
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__labelName_k__BackingField);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__labelName_k__BackingField)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string _name_k__BackingField
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__name_k__BackingField);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__name_k__BackingField)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe bool _isDone
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__isDone);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__isDone)) = flag;
			}
		}

		public unsafe float _progress
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__progress);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__progress)) = num;
			}
		}

		public unsafe Il2CppSystem.Action<UnityEngine.Object> _completed_k__BackingField
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__completed_k__BackingField);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<UnityEngine.Object>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__completed_k__BackingField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe Il2CppSystem.Action<Il2CppStructArray<byte>> _completed2_k__BackingField
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__completed2_k__BackingField);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<Il2CppStructArray<byte>>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__completed2_k__BackingField)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe uint bufferSize
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bufferSize);
				return *(uint*)num;
			}
			set
			{
				*(uint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bufferSize)) = num;
			}
		}

		public unsafe int loadSpeed
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loadSpeed);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loadSpeed)) = num;
			}
		}

		public unsafe Il2CppStructArray<byte> data
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_data);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_data)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe virtual UnityEngine.Object asset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_asset_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<UnityEngine.Object>(intPtr) : null;
			}
		}

		public unsafe virtual string labelName
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 55921, RefRangeEnd = 55923, XrefRangeStart = 55921, XrefRangeEnd = 55923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_labelName_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			[param: DefaultParameterValue(null)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_labelName_Public_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		public unsafe virtual string name
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 25682, RefRangeEnd = 25683, XrefRangeStart = 25682, XrefRangeEnd = 25683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_name_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			[param: DefaultParameterValue(null)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_name_Public_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		public unsafe virtual bool isDone
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_isDone_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		public unsafe virtual float progress
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_progress_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		public unsafe virtual Il2CppSystem.Action<UnityEngine.Object> completed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_completed_Public_Virtual_Final_New_get_Action_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<UnityEngine.Object>>(intPtr) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			[param: DefaultParameterValue(null)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_completed_Public_Virtual_Final_New_set_Void_Action_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		public unsafe Il2CppSystem.Action<Il2CppStructArray<byte>> completed2
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_completed2_Internal_get_Action_1_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<Il2CppStructArray<byte>>>(intPtr) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			[param: DefaultParameterValue(null)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_completed2_Internal_set_Void_Action_1_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 706492, RefRangeEnd = 706493, XrefRangeStart = 706480, XrefRangeEnd = 706492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BridgeAssetBundleRequest([DefaultParameterValue(null)] AssetBundleRequest assetBundleRequest, [DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)assetBundleRequest);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(name);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Internal_Void_AssetBundleRequest_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706493, XrefRangeEnd = 706502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BridgeAssetBundleRequest([DefaultParameterValue(null)] SeekableAesStream cryptStream, [DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] long filesize, [DefaultParameterValue(null)] uint bufferSize, [DefaultParameterValue(null)] int loadSpeed)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[5];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cryptStream);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(long**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &filesize;
			*(uint**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &bufferSize;
			*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadSpeed;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Internal_Void_SeekableAesStream_String_Int64_UInt32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706502, XrefRangeEnd = 706513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BridgeAssetBundleRequest([DefaultParameterValue(null)] AssetBundleCreateRequest assetBundleCreateRequest, [DefaultParameterValue(null)] string labelName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)assetBundleCreateRequest);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(labelName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Internal_Void_AssetBundleCreateRequest_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706513, XrefRangeEnd = 706519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Mode2([DefaultParameterValue(null)] long fileSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&fileSize);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Mode2_Private_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706519, XrefRangeEnd = 706530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadDataFromMemoryAsync([DefaultParameterValue(null)] long fileSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&fileSize);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadDataFromMemoryAsync_Private_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706530, XrefRangeEnd = 706536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Mode2Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Mode2Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe void LoadComplete([DefaultParameterValue(null)] UnityEngine.Object asset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)asset);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadComplete_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 706551, RefRangeEnd = 706552, XrefRangeStart = 706536, XrefRangeEnd = 706551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Set<T>([DefaultParameterValue(null)] Il2CppSystem.Action<T> action) where T : UnityEngine.Object
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodInfoStoreGeneric_Set_Public_Void_Action_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706552, XrefRangeEnd = 706553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __ctor_b__30_0([DefaultParameterValue(null)] AsyncOperation n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)n);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr___ctor_b__30_0_Private_Void_AsyncOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706553, XrefRangeEnd = 706554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __ctor_b__32_0([DefaultParameterValue(null)] AsyncOperation n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)n);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr___ctor_b__32_0_Private_Void_AsyncOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		static BridgeAssetBundleRequest()
		{
			Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "IKA9nt.Encrypter", "BridgeAssetBundleRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr);
			NativeFieldInfoPtr_assetBundleRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "assetBundleRequest");
			NativeFieldInfoPtr_assetBundleCreateRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "assetBundleCreateRequest");
			NativeFieldInfoPtr_cryptStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "cryptStream");
			NativeFieldInfoPtr__labelName_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "<labelName>k__BackingField");
			NativeFieldInfoPtr__name_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "<name>k__BackingField");
			NativeFieldInfoPtr__isDone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "_isDone");
			NativeFieldInfoPtr__progress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "_progress");
			NativeFieldInfoPtr__completed_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "<completed>k__BackingField");
			NativeFieldInfoPtr__completed2_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "<completed2>k__BackingField");
			NativeFieldInfoPtr_bufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "bufferSize");
			NativeFieldInfoPtr_loadSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "loadSpeed");
			NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, "data");
			NativeMethodInfoPtr_get_asset_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663362);
			NativeMethodInfoPtr_get_labelName_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663363);
			NativeMethodInfoPtr_set_labelName_Public_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663364);
			NativeMethodInfoPtr_get_name_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663365);
			NativeMethodInfoPtr_set_name_Public_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663366);
			NativeMethodInfoPtr_get_isDone_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663367);
			NativeMethodInfoPtr_get_progress_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663368);
			NativeMethodInfoPtr_get_completed_Public_Virtual_Final_New_get_Action_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663369);
			NativeMethodInfoPtr_set_completed_Public_Virtual_Final_New_set_Void_Action_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663370);
			NativeMethodInfoPtr_get_completed2_Internal_get_Action_1_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663371);
			NativeMethodInfoPtr_set_completed2_Internal_set_Void_Action_1_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663372);
			NativeMethodInfoPtr__ctor_Internal_Void_AssetBundleRequest_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663373);
			NativeMethodInfoPtr__ctor_Internal_Void_SeekableAesStream_String_Int64_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663374);
			NativeMethodInfoPtr__ctor_Internal_Void_AssetBundleCreateRequest_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663375);
			NativeMethodInfoPtr_Mode2_Private_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663376);
			NativeMethodInfoPtr_LoadDataFromMemoryAsync_Private_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663377);
			NativeMethodInfoPtr_Mode2Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663378);
			NativeMethodInfoPtr_LoadComplete_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663379);
			NativeMethodInfoPtr_Set_Public_Void_Action_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663380);
			NativeMethodInfoPtr___ctor_b__30_0_Private_Void_AsyncOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663381);
			NativeMethodInfoPtr___ctor_b__32_0_Private_Void_AsyncOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BridgeAssetBundleRequest>.NativeClassPtr, 100663382);
		}

		public BridgeAssetBundleRequest(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}
	public class EncrypterBundle : Il2CppObjectBase
	{
		private sealed class MethodInfoStoreGeneric_LoadAsset_Public_Abstract_Virtual_New_T_String_0<T>
		{
			internal static System.IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)new Il2CppSystem.Reflection.MethodInfo(IL2CPP.il2cpp_method_get_object(NativeMethodInfoPtr_LoadAsset_Public_Abstract_Virtual_New_T_String_0, Il2CppClassPointerStore<EncrypterBundle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		private sealed class MethodInfoStoreGeneric_LoadAssetAsync_Public_Abstract_Virtual_New_AssetBundleRequest_String_0<T>
		{
			internal static System.IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)new Il2CppSystem.Reflection.MethodInfo(IL2CPP.il2cpp_method_get_object(EncrypterBundle.NativeMethodInfoPtr_LoadAssetAsync_Public_Abstract_Virtual_New_AssetBundleRequest_String_0, Il2CppClassPointerStore<EncrypterBundle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAsset_Public_Abstract_Virtual_New_Object_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAsset_Public_Abstract_Virtual_New_T_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAssetAsync_Public_Abstract_Virtual_New_AssetBundleRequest_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAssetAsync_Public_Abstract_Virtual_New_AssetBundleRequest_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Unload_Public_Abstract_Virtual_New_Void_Boolean_0;

		[CallerCount(0)]
		public unsafe virtual UnityEngine.Object LoadAsset([DefaultParameterValue(null)] string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_LoadAsset_Public_Abstract_Virtual_New_Object_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<UnityEngine.Object>(intPtr) : null;
		}

		[CallerCount(0)]
		public unsafe virtual T LoadAsset<T>([DefaultParameterValue(null)] string name) where T : UnityEngine.Object
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), MethodInfoStoreGeneric_LoadAsset_Public_Abstract_Virtual_New_T_String_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		[CallerCount(0)]
		public unsafe virtual AssetBundleRequest LoadAssetAsync([DefaultParameterValue(null)] string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), EncrypterBundle.NativeMethodInfoPtr_LoadAssetAsync_Public_Abstract_Virtual_New_AssetBundleRequest_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AssetBundleRequest>(intPtr) : null;
		}

		[CallerCount(0)]
		public unsafe virtual AssetBundleRequest LoadAssetAsync<T>([DefaultParameterValue(null)] string name) where T : UnityEngine.Object
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), MethodInfoStoreGeneric_LoadAssetAsync_Public_Abstract_Virtual_New_AssetBundleRequest_String_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AssetBundleRequest>(intPtr) : null;
		}

		[CallerCount(0)]
		public unsafe virtual void Unload([DefaultParameterValue(null)] bool unloadAllLoadedObjects)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&unloadAllLoadedObjects);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_Unload_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		static EncrypterBundle()
		{
			Il2CppClassPointerStore<EncrypterBundle>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "IKA9nt.Encrypter", "EncrypterBundle");
			NativeMethodInfoPtr_LoadAsset_Public_Abstract_Virtual_New_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterBundle>.NativeClassPtr, 100663389);
			NativeMethodInfoPtr_LoadAsset_Public_Abstract_Virtual_New_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterBundle>.NativeClassPtr, 100663390);
			EncrypterBundle.NativeMethodInfoPtr_LoadAssetAsync_Public_Abstract_Virtual_New_AssetBundleRequest_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterBundle>.NativeClassPtr, 100663391);
			EncrypterBundle.NativeMethodInfoPtr_LoadAssetAsync_Public_Abstract_Virtual_New_AssetBundleRequest_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterBundle>.NativeClassPtr, 100663392);
			NativeMethodInfoPtr_Unload_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterBundle>.NativeClassPtr, 100663393);
		}

		public EncrypterBundle(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}
	public class EncrypterRequest : Il2CppObjectBase
	{
		private static readonly System.IntPtr NativeMethodInfoPtr_get_asset_Public_Abstract_Virtual_New_get_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_labelName_Public_Abstract_Virtual_New_get_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_set_labelName_Public_Abstract_Virtual_New_set_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_name_Public_Abstract_Virtual_New_get_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_set_name_Public_Abstract_Virtual_New_set_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_progress_Public_Abstract_Virtual_New_get_Single_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_isDone_Public_Abstract_Virtual_New_get_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_completed_Public_Abstract_Virtual_New_get_Action_1_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_set_completed_Public_Abstract_Virtual_New_set_Void_Action_1_Object_0;

		public unsafe virtual UnityEngine.Object asset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_get_asset_Public_Abstract_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<UnityEngine.Object>(intPtr) : null;
			}
		}

		public unsafe virtual string labelName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_get_labelName_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[param: DefaultParameterValue(null)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_set_labelName_Public_Abstract_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		public unsafe virtual string name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_get_name_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[param: DefaultParameterValue(null)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_set_name_Public_Abstract_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		public unsafe virtual float progress
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_get_progress_Public_Abstract_Virtual_New_get_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		public unsafe virtual bool isDone
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_get_isDone_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		public unsafe virtual Il2CppSystem.Action<UnityEngine.Object> completed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_get_completed_Public_Abstract_Virtual_New_get_Action_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<UnityEngine.Object>>(intPtr) : null;
			}
			[CallerCount(0)]
			[param: DefaultParameterValue(null)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_set_completed_Public_Abstract_Virtual_New_set_Void_Action_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		static EncrypterRequest()
		{
			Il2CppClassPointerStore<EncrypterRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "IKA9nt.Encrypter", "EncrypterRequest");
			NativeMethodInfoPtr_get_asset_Public_Abstract_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterRequest>.NativeClassPtr, 100663394);
			NativeMethodInfoPtr_get_labelName_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterRequest>.NativeClassPtr, 100663395);
			NativeMethodInfoPtr_set_labelName_Public_Abstract_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterRequest>.NativeClassPtr, 100663396);
			NativeMethodInfoPtr_get_name_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterRequest>.NativeClassPtr, 100663397);
			NativeMethodInfoPtr_set_name_Public_Abstract_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterRequest>.NativeClassPtr, 100663398);
			NativeMethodInfoPtr_get_progress_Public_Abstract_Virtual_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterRequest>.NativeClassPtr, 100663399);
			NativeMethodInfoPtr_get_isDone_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterRequest>.NativeClassPtr, 100663400);
			NativeMethodInfoPtr_get_completed_Public_Abstract_Virtual_New_get_Action_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterRequest>.NativeClassPtr, 100663401);
			NativeMethodInfoPtr_set_completed_Public_Abstract_Virtual_New_set_Void_Action_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterRequest>.NativeClassPtr, 100663402);
		}

		public EncrypterRequest(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}
	public class EncrypterCore : MonoBehaviour
	{
		public class CacheData : Il2CppSystem.Object
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_bundle;

			private static readonly System.IntPtr NativeFieldInfoPtr_cryptSystem;

			private static readonly System.IntPtr NativeFieldInfoPtr_bundleRequest;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Internal_Void_EncrypterBundle_SeekableAesStream_EncrypterRequest_0;

			public unsafe EncrypterBundle bundle
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bundle);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncrypterBundle>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bundle)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)encrypterBundle));
				}
			}

			public unsafe SeekableAesStream cryptSystem
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cryptSystem);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SeekableAesStream>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cryptSystem)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)seekableAesStream));
				}
			}

			public unsafe EncrypterRequest bundleRequest
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bundleRequest);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncrypterRequest>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bundleRequest)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)encrypterRequest));
				}
			}

			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 470024, RefRangeEnd = 470029, XrefRangeStart = 470024, XrefRangeEnd = 470029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CacheData([DefaultParameterValue(null)] EncrypterBundle bundle, [DefaultParameterValue(null)] SeekableAesStream cryptSystem, [DefaultParameterValue(null)] EncrypterRequest bundleRequest)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CacheData>.NativeClassPtr))
			{
				System.IntPtr* ptr = stackalloc System.IntPtr[3];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bundle);
				*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cryptSystem);
				*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bundleRequest);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Internal_Void_EncrypterBundle_SeekableAesStream_EncrypterRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			static CacheData()
			{
				Il2CppClassPointerStore<CacheData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "CacheData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CacheData>.NativeClassPtr);
				NativeFieldInfoPtr_bundle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheData>.NativeClassPtr, "bundle");
				NativeFieldInfoPtr_cryptSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheData>.NativeClassPtr, "cryptSystem");
				NativeFieldInfoPtr_bundleRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheData>.NativeClassPtr, "bundleRequest");
				NativeMethodInfoPtr__ctor_Internal_Void_EncrypterBundle_SeekableAesStream_EncrypterRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheData>.NativeClassPtr, 100663485);
			}

			public CacheData(System.IntPtr pointer)
				: base(pointer)
			{
			}
		}

		[ObfuscatedName("IKA9nt.Encrypter.EncrypterCore/<>c__DisplayClass31_0")]
		public sealed class __c__DisplayClass31_0 : Il2CppSystem.Object
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_labelName;

			private static readonly System.IntPtr NativeFieldInfoPtr_completed;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__LoadBundleFromStreamAsync_b__0_Internal_Void_Object_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__LoadBundleFromStreamAsync_b__1_Internal_Void_Object_0;

			public unsafe string labelName
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labelName);
					return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labelName)), IL2CPP.ManagedStringToIl2Cpp(text));
				}
			}

			public unsafe Il2CppSystem.Action completed
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_completed);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_completed)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
				}
			}

			[CallerCount(1672)]
			[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass31_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass31_0>.NativeClassPtr))
			{
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706554, XrefRangeEnd = 706576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LoadBundleFromStreamAsync_b__0([DefaultParameterValue(null)] UnityEngine.Object data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)data);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__LoadBundleFromStreamAsync_b__0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LoadBundleFromStreamAsync_b__1([DefaultParameterValue(null)] UnityEngine.Object data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)data);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__LoadBundleFromStreamAsync_b__1_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			static __c__DisplayClass31_0()
			{
				Il2CppClassPointerStore<__c__DisplayClass31_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "<>c__DisplayClass31_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass31_0>.NativeClassPtr);
				NativeFieldInfoPtr_labelName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass31_0>.NativeClassPtr, "labelName");
				NativeFieldInfoPtr_completed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass31_0>.NativeClassPtr, "completed");
				NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass31_0>.NativeClassPtr, 100663486);
				NativeMethodInfoPtr__LoadBundleFromStreamAsync_b__0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass31_0>.NativeClassPtr, 100663487);
				NativeMethodInfoPtr__LoadBundleFromStreamAsync_b__1_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass31_0>.NativeClassPtr, 100663488);
			}

			public __c__DisplayClass31_0(System.IntPtr pointer)
				: base(pointer)
			{
			}
		}

		[ObfuscatedName("IKA9nt.Encrypter.EncrypterCore/<>c__DisplayClass35_0")]
		public sealed class __c__DisplayClass35_0 : Il2CppSystem.Object
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_labelName;

			private static readonly System.IntPtr NativeFieldInfoPtr_completed;

			private static readonly System.IntPtr NativeFieldInfoPtr_password;

			private static readonly System.IntPtr NativeFieldInfoPtr_loadBufferSize;

			private static readonly System.IntPtr NativeFieldInfoPtr_loadSpeed;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__LoadBundleFromMemoryAsync_b__1_Internal_Void_Il2CppStructArray_1_Byte_0;

			public unsafe string labelName
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labelName);
					return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labelName)), IL2CPP.ManagedStringToIl2Cpp(text));
				}
			}

			public unsafe Il2CppSystem.Action completed
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_completed);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_completed)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
				}
			}

			public unsafe string password
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_password);
					return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_password)), IL2CPP.ManagedStringToIl2Cpp(text));
				}
			}

			public unsafe uint loadBufferSize
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loadBufferSize);
					return *(uint*)num;
				}
				set
				{
					*(uint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loadBufferSize)) = num;
				}
			}

			public unsafe uint loadSpeed
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loadSpeed);
					return *(uint*)num;
				}
				set
				{
					*(uint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loadSpeed)) = num;
				}
			}

			[CallerCount(1672)]
			[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass35_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass35_0>.NativeClassPtr))
			{
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LoadBundleFromMemoryAsync_b__1([DefaultParameterValue(null)] Il2CppStructArray<byte> data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)data);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__LoadBundleFromMemoryAsync_b__1_Internal_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			static __c__DisplayClass35_0()
			{
				Il2CppClassPointerStore<__c__DisplayClass35_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "<>c__DisplayClass35_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass35_0>.NativeClassPtr);
				NativeFieldInfoPtr_labelName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass35_0>.NativeClassPtr, "labelName");
				NativeFieldInfoPtr_completed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass35_0>.NativeClassPtr, "completed");
				NativeFieldInfoPtr_password = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass35_0>.NativeClassPtr, "password");
				NativeFieldInfoPtr_loadBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass35_0>.NativeClassPtr, "loadBufferSize");
				NativeFieldInfoPtr_loadSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass35_0>.NativeClassPtr, "loadSpeed");
				NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass35_0>.NativeClassPtr, 100663489);
				NativeMethodInfoPtr__LoadBundleFromMemoryAsync_b__1_Internal_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass35_0>.NativeClassPtr, 100663490);
			}

			public __c__DisplayClass35_0(System.IntPtr pointer)
				: base(pointer)
			{
			}
		}

		[ObfuscatedName("IKA9nt.Encrypter.EncrypterCore/<>c__DisplayClass35_1")]
		public sealed class __c__DisplayClass35_1 : Il2CppSystem.Object
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_cryptStream;

			private static readonly System.IntPtr NativeFieldInfoPtr_field_Public___c__DisplayClass35_0_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__LoadBundleFromMemoryAsync_b__0_Internal_Void_Il2CppStructArray_1_Byte_0;

			public unsafe SeekableAesStream cryptStream
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cryptStream);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SeekableAesStream>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cryptStream)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)seekableAesStream));
				}
			}

			public unsafe __c__DisplayClass35_0 field_Public___c__DisplayClass35_0_0
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_field_Public___c__DisplayClass35_0_0);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<__c__DisplayClass35_0>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_field_Public___c__DisplayClass35_0_0)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_c__DisplayClass35_));
				}
			}

			[CallerCount(1672)]
			[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass35_1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass35_1>.NativeClassPtr))
			{
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706576, XrefRangeEnd = 706609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LoadBundleFromMemoryAsync_b__0([DefaultParameterValue(null)] Il2CppStructArray<byte> data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)data);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__LoadBundleFromMemoryAsync_b__0_Internal_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			static __c__DisplayClass35_1()
			{
				Il2CppClassPointerStore<__c__DisplayClass35_1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "<>c__DisplayClass35_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass35_1>.NativeClassPtr);
				NativeFieldInfoPtr_cryptStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass35_1>.NativeClassPtr, "cryptStream");
				NativeFieldInfoPtr_field_Public___c__DisplayClass35_0_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass35_1>.NativeClassPtr, "CS$<>8__locals1");
				NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass35_1>.NativeClassPtr, 100663491);
				NativeMethodInfoPtr__LoadBundleFromMemoryAsync_b__0_Internal_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass35_1>.NativeClassPtr, 100663492);
			}

			public __c__DisplayClass35_1(System.IntPtr pointer)
				: base(pointer)
			{
			}
		}

		[ObfuscatedName("IKA9nt.Encrypter.EncrypterCore/<>c__DisplayClass37_0")]
		public sealed class __c__DisplayClass37_0 : Il2CppSystem.Object
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_labelName;

			private static readonly System.IntPtr NativeFieldInfoPtr_completed;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__LoadBundleAsyncForAndroid_b__0_Internal_Void_Il2CppStructArray_1_Byte_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__LoadBundleAsyncForAndroid_b__1_Internal_Void_Il2CppStructArray_1_Byte_0;

			public unsafe string labelName
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labelName);
					return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labelName)), IL2CPP.ManagedStringToIl2Cpp(text));
				}
			}

			public unsafe Il2CppSystem.Action completed
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_completed);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_completed)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
				}
			}

			[CallerCount(1672)]
			[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass37_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass37_0>.NativeClassPtr))
			{
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706609, XrefRangeEnd = 706629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LoadBundleAsyncForAndroid_b__0([DefaultParameterValue(null)] Il2CppStructArray<byte> data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)data);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__LoadBundleAsyncForAndroid_b__0_Internal_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LoadBundleAsyncForAndroid_b__1([DefaultParameterValue(null)] Il2CppStructArray<byte> data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)data);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__LoadBundleAsyncForAndroid_b__1_Internal_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			static __c__DisplayClass37_0()
			{
				Il2CppClassPointerStore<__c__DisplayClass37_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "<>c__DisplayClass37_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass37_0>.NativeClassPtr);
				NativeFieldInfoPtr_labelName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass37_0>.NativeClassPtr, "labelName");
				NativeFieldInfoPtr_completed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass37_0>.NativeClassPtr, "completed");
				NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass37_0>.NativeClassPtr, 100663493);
				NativeMethodInfoPtr__LoadBundleAsyncForAndroid_b__0_Internal_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass37_0>.NativeClassPtr, 100663494);
				NativeMethodInfoPtr__LoadBundleAsyncForAndroid_b__1_Internal_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass37_0>.NativeClassPtr, 100663495);
			}

			public __c__DisplayClass37_0(System.IntPtr pointer)
				: base(pointer)
			{
			}
		}

		[ObfuscatedName("IKA9nt.Encrypter.EncrypterCore/<>c__DisplayClass42_0")]
		public sealed class __c__DisplayClass42_0 : Il2CppSystem.Object
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_res;

			private static readonly System.IntPtr NativeFieldInfoPtr_name;

			private static readonly System.IntPtr NativeFieldInfoPtr_completed;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__LoadAssetAsync_b__0_Internal_Void_Object_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__LoadAssetAsync_b__2_Internal_Void_Object_0;

			public unsafe AssetBundleRequest res
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_res);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AssetBundleRequest>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_res)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)assetBundleRequest));
				}
			}

			public unsafe string name
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_name)), IL2CPP.ManagedStringToIl2Cpp(text));
				}
			}

			public unsafe Il2CppSystem.Action<UnityEngine.Object> completed
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_completed);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<UnityEngine.Object>>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_completed)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
				}
			}

			[CallerCount(1672)]
			[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass42_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass42_0>.NativeClassPtr))
			{
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706629, XrefRangeEnd = 706648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LoadAssetAsync_b__0([DefaultParameterValue(null)] UnityEngine.Object n)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)n);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__LoadAssetAsync_b__0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706648, XrefRangeEnd = 706685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LoadAssetAsync_b__2([DefaultParameterValue(null)] UnityEngine.Object n)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)n);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__LoadAssetAsync_b__2_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			static __c__DisplayClass42_0()
			{
				Il2CppClassPointerStore<__c__DisplayClass42_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "<>c__DisplayClass42_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass42_0>.NativeClassPtr);
				NativeFieldInfoPtr_res = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass42_0>.NativeClassPtr, "res");
				NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass42_0>.NativeClassPtr, "name");
				NativeFieldInfoPtr_completed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass42_0>.NativeClassPtr, "completed");
				NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass42_0>.NativeClassPtr, 100663496);
				NativeMethodInfoPtr__LoadAssetAsync_b__0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass42_0>.NativeClassPtr, 100663497);
				NativeMethodInfoPtr__LoadAssetAsync_b__2_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass42_0>.NativeClassPtr, 100663498);
			}

			public __c__DisplayClass42_0(System.IntPtr pointer)
				: base(pointer)
			{
			}
		}

		[ObfuscatedName("IKA9nt.Encrypter.EncrypterCore/<>c__DisplayClass42_1")]
		public sealed class __c__DisplayClass42_1 : Il2CppSystem.Object
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_split;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__LoadAssetAsync_b__1_Internal_Boolean_Object_0;

			public unsafe Il2CppStringArray split
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_split);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_split)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
				}
			}

			[CallerCount(1672)]
			[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass42_1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass42_1>.NativeClassPtr))
			{
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadAssetAsync_b__1([DefaultParameterValue(null)] UnityEngine.Object item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)item);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__LoadAssetAsync_b__1_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}

			static __c__DisplayClass42_1()
			{
				Il2CppClassPointerStore<__c__DisplayClass42_1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "<>c__DisplayClass42_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass42_1>.NativeClassPtr);
				NativeFieldInfoPtr_split = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass42_1>.NativeClassPtr, "split");
				NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass42_1>.NativeClassPtr, 100663499);
				NativeMethodInfoPtr__LoadAssetAsync_b__1_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass42_1>.NativeClassPtr, 100663500);
			}

			public __c__DisplayClass42_1(System.IntPtr pointer)
				: base(pointer)
			{
			}
		}

		[ObfuscatedName("IKA9nt.Encrypter.EncrypterCore/<>c__DisplayClass44_0`1")]
		public sealed class __c__DisplayClass44_0<T> : Il2CppSystem.Object where T : UnityEngine.Object
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_res;

			private static readonly System.IntPtr NativeFieldInfoPtr_name;

			private static readonly System.IntPtr NativeFieldInfoPtr_completed;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__LoadAssetAsync_b__0_Internal_Void_Object_0;

			public unsafe AssetBundleRequest res
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_res);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AssetBundleRequest>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_res)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)assetBundleRequest));
				}
			}

			public unsafe string name
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_name)), IL2CPP.ManagedStringToIl2Cpp(text));
				}
			}

			public unsafe Il2CppSystem.Action<T> completed
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_completed);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<T>>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_completed)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
				}
			}

			[CallerCount(1672)]
			[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass44_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass44_0<T>>.NativeClassPtr))
			{
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706685, XrefRangeEnd = 706692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LoadAssetAsync_b__0([DefaultParameterValue(null)] UnityEngine.Object n)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)n);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__LoadAssetAsync_b__0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			static __c__DisplayClass44_0()
			{
				Il2CppClassPointerStore<__c__DisplayClass44_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "<>c__DisplayClass44_0`1"))).MakeGenericType(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass44_0<T>>.NativeClassPtr);
				NativeFieldInfoPtr_res = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass44_0<T>>.NativeClassPtr, "res");
				NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass44_0<T>>.NativeClassPtr, "name");
				NativeFieldInfoPtr_completed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass44_0<T>>.NativeClassPtr, "completed");
				NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass44_0<T>>.NativeClassPtr, 100663501);
				NativeMethodInfoPtr__LoadAssetAsync_b__0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass44_0<T>>.NativeClassPtr, 100663502);
			}

			public __c__DisplayClass44_0(System.IntPtr pointer)
				: base(pointer)
			{
			}
		}

		[ObfuscatedName("IKA9nt.Encrypter.EncrypterCore/<>c__DisplayClass44_1`1")]
		public sealed class __c__DisplayClass44_1<T> : Il2CppSystem.Object where T : UnityEngine.Object
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_split;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			private static readonly System.IntPtr NativeMethodInfoPtr__LoadAssetAsync_b__1_Internal_Boolean_Object_0;

			public unsafe Il2CppStringArray split
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_split);
					System.IntPtr intPtr = *(System.IntPtr*)num;
					return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_split)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
				}
			}

			[CallerCount(1672)]
			[CachedScanResults(RefRangeStart = 1802, RefRangeEnd = 3474, XrefRangeStart = 1802, XrefRangeEnd = 3474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass44_1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass44_1<T>>.NativeClassPtr))
			{
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadAssetAsync_b__1([DefaultParameterValue(null)] UnityEngine.Object item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)item);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__LoadAssetAsync_b__1_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}

			static __c__DisplayClass44_1()
			{
				Il2CppClassPointerStore<__c__DisplayClass44_1<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "<>c__DisplayClass44_1`1"))).MakeGenericType(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass44_1<T>>.NativeClassPtr);
				NativeFieldInfoPtr_split = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass44_1<T>>.NativeClassPtr, "split");
				NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass44_1<T>>.NativeClassPtr, 100663503);
				NativeMethodInfoPtr__LoadAssetAsync_b__1_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass44_1<T>>.NativeClassPtr, 100663504);
			}

			public __c__DisplayClass44_1(System.IntPtr pointer)
				: base(pointer)
			{
			}
		}

		private sealed class MethodInfoStoreGeneric_LoadAsset_Public_Static_T_EncryptAsset_1_T_String_0<T>
		{
			internal static System.IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)new Il2CppSystem.Reflection.MethodInfo(IL2CPP.il2cpp_method_get_object(NativeMethodInfoPtr_LoadAsset_Public_Static_T_EncryptAsset_1_T_String_0, Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		private sealed class MethodInfoStoreGeneric_LoadAsset_Public_Static_T_EncryptLabelData_String_0<T>
		{
			internal static System.IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)new Il2CppSystem.Reflection.MethodInfo(IL2CPP.il2cpp_method_get_object(NativeMethodInfoPtr_LoadAsset_Public_Static_T_EncryptLabelData_String_0, Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		private sealed class MethodInfoStoreGeneric_LoadAsset_Public_Static_T_String_String_String_0<T>
		{
			internal static System.IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)new Il2CppSystem.Reflection.MethodInfo(IL2CPP.il2cpp_method_get_object(NativeMethodInfoPtr_LoadAsset_Public_Static_T_String_String_String_0, Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		private sealed class MethodInfoStoreGeneric_LoadAssetAsync_Public_Static_EncrypterRequest_EncryptAsset_1_T_Action_1_T_String_0<T>
		{
			internal static System.IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)new Il2CppSystem.Reflection.MethodInfo(IL2CPP.il2cpp_method_get_object(NativeMethodInfoPtr_LoadAssetAsync_Public_Static_EncrypterRequest_EncryptAsset_1_T_Action_1_T_String_0, Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		private sealed class MethodInfoStoreGeneric_LoadAssetAsync_Public_Static_EncrypterRequest_String_String_Action_1_T_String_0<T>
		{
			internal static System.IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)new Il2CppSystem.Reflection.MethodInfo(IL2CPP.il2cpp_method_get_object(NativeMethodInfoPtr_LoadAssetAsync_Public_Static_EncrypterRequest_String_String_Action_1_T_String_0, Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		private static readonly System.IntPtr NativeFieldInfoPtr_loadedBundle;

		private static readonly System.IntPtr NativeFieldInfoPtr_loadedAdditionalBundle;

		private static readonly System.IntPtr NativeFieldInfoPtr_loadedAdditionalContents;

		private static readonly System.IntPtr NativeFieldInfoPtr_KeyData;

		private static readonly System.IntPtr NativeFieldInfoPtr_passwordMap;

		private static readonly System.IntPtr NativeFieldInfoPtr__loadBufferSize;

		private static readonly System.IntPtr NativeFieldInfoPtr__loadSpeedOnMemoryLoadAsync;

		private static readonly System.IntPtr NativeFieldInfoPtr_language;

		private static readonly System.IntPtr NativeFieldInfoPtr_customPath;

		private static readonly System.IntPtr NativeFieldInfoPtr_bundleLoadStartAsyncAction;

		private static readonly System.IntPtr NativeFieldInfoPtr_assetLoadStartAsyncAction;

		private static readonly System.IntPtr NativeFieldInfoPtr_afterInitAction;

		private static readonly System.IntPtr NativeFieldInfoPtr_keyData;

		private static readonly System.IntPtr NativeFieldInfoPtr_loadBufferSize;

		private static readonly System.IntPtr NativeFieldInfoPtr_loadSpeedOnMemoryLoadAsync;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_property_KeyData_Public_get_EncrypterKeyData_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_StaticReset_Private_Static_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_InvokeAfterInitAction_Public_Static_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetStaticVariants_Private_Static_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetStaticVariants_Private_Static_Void_EncrypterKeyData_UInt32_UInt32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetKeyData_Public_Static_Void_EncrypterKeyData_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadBundleFromStream_Public_Static_Boolean_EncryptLabelData_String_UInt32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadScene_Public_Static_Void_String_LoadSceneMode_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadSceneAsync_Public_Static_AsyncOperation_String_LoadSceneMode_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadBundleFromStream_Public_Static_Boolean_String_String_UInt32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadBundleFromStreamAsync_Public_Static_EncrypterRequest_EncryptLabelData_Action_String_UInt32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadBundleFromStreamAsync_Public_Static_EncrypterRequest_String_Action_String_UInt32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadBundleFromMemory_Public_Static_Boolean_EncryptLabelData_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadBundleFromMemory_Public_Static_Boolean_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadBundleFromMemoryAsync_Public_Static_EncrypterRequest_EncryptLabelData_Action_String_UInt32_UInt32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadBundleFromMemoryAsync_Public_Static_EncrypterRequest_String_Action_String_UInt32_UInt32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadBundleForAndroid_Private_Static_Boolean_String_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadBundleAsyncForAndroid_Private_Static_EncrypterRequest_String_String_String_Action_String_UInt32_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAsset_Public_Static_Object_String_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAsset_Public_Static_T_EncryptAsset_1_T_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAsset_Public_Static_T_EncryptLabelData_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAsset_Public_Static_T_String_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAssetAsync_Public_Static_EncrypterRequest_String_String_Action_1_Object_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAssetAsync_Public_Static_EncrypterRequest_EncryptAsset_1_T_Action_1_T_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAssetAsync_Public_Static_EncrypterRequest_String_String_Action_1_T_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetKeyReference_Private_Static_Void_String_byref_Boolean_byref_EncrypterKeyReference_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_UnloadAsset_Public_Static_Void_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_UnloadAssetImmediate_Public_Static_Void_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Unload_Public_Static_Void_EncryptLabelData_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Unload_Public_Static_Void_String_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_LoadAdditionalContents_Public_Static_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CheckAdditionalBundleLoaded_Public_Static_Boolean_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CheckAdditionalBundleLoaded_Public_Static_Boolean_EncryptLabelData_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_UnloadAdditionalContents_Public_Static_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_UnloadAdditionalContents_Public_Static_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CheckAddtionalFileHash_Public_Static_Boolean_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetAdditionalDataLabel_Public_Static_Il2CppStringArray_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetAllAdditionalDataLabel_Public_Static_Il2CppStringArray_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetAllInternalLabel_Public_Static_Il2CppStringArray_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetAdditionalContentsData_Public_Static_EncrypterAdditionalContentsData_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_RegistAfterInitAction_Public_Static_Void_Action_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ErrorCheck01_Private_Static_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ErrorCheck02_Private_Static_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ErrorCheck02_b_Private_Static_Boolean_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ErrorCheck03_Private_Static_Boolean_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ErrorCheck04_Private_Static_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ErrorCheck05_Private_Static_Boolean_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ErrorCheck06_Private_Static_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ErrorCheck07_Private_Static_Boolean_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ErrorCheck08_Private_Static_Void_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CheckBundleLoaded_Public_Static_Boolean_EncryptLabelData_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CheckBundleLoaded_Public_Static_Boolean_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetBundleLoadStartAsyncAction_Public_Static_Void_Action_1_EncrypterRequest_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_RemoveBundleLoadStartAsyncAction_Public_Static_Void_Action_1_EncrypterRequest_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ExeBundleLoadStartAsyncAction_Public_Static_Void_EncrypterRequest_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetAssetLoadStartAsyncAction_Public_Static_Void_Action_1_EncrypterRequest_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_RemoveAssetLoadStartAsyncAction_Public_Static_Void_Action_1_EncrypterRequest_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ExeAssetLoadStartAsyncAction_Public_Static_Void_EncrypterRequest_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPasswordFromMap_Private_Static_Void_byref_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CheckNoEncryptError_Private_Static_Void_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPasswordFromAdditionalMap_Private_Static_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_PasswordCharacterSubstring_Private_Static_String_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetSalt_Private_Static_Il2CppStructArray_1_Byte_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetStream_Private_Static_SeekableAesStream_EncrypterKeyData_String_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetBasePath_Private_Static_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPlatformPath_Public_Static_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetWindowsx86Path_Private_Static_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetCustomPath_Public_Static_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_PlatformIsWindows_Private_Static_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_PlatformIsAndroid_Private_Static_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetAssetBundlePath_Private_Static_String_EncrypterKeyReference_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetAssetBundlePathWinx86_Private_Static_String_EncrypterKeyReference_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetAssetBundlePathWinx86_Private_Static_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetFullAssetPath_Private_Static_String_EncrypterKeyReference_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_MultiLang_Internal_Static_String_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_MultiLangFormat_Internal_Static_String_String_String_Il2CppStringArray_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_MultiLangFormat_Internal_Static_String_String_String_String_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetLoadedAssetBundles_Public_Static_Il2CppStringArray_0;

		public unsafe static Dictionary<string, CacheData> loadedBundle
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_loadedBundle, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, CacheData>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_loadedBundle, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
			}
		}

		public unsafe static Dictionary<string, List<string>> loadedAdditionalBundle
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_loadedAdditionalBundle, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, List<string>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_loadedAdditionalBundle, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
			}
		}

		public unsafe static Dictionary<string, EncrypterAdditionalContentsData> loadedAdditionalContents
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_loadedAdditionalContents, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, EncrypterAdditionalContentsData>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_loadedAdditionalContents, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
			}
		}

		public unsafe static EncrypterKeyData KeyData
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_KeyData, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncrypterKeyData>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_KeyData, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)encrypterKeyData));
			}
		}

		public unsafe static PasswordMap passwordMap
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_passwordMap, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<PasswordMap>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_passwordMap, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)passwordMap));
			}
		}

		public unsafe static uint _loadBufferSize
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out uint result);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr__loadBufferSize, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr__loadBufferSize, (void*)(&num));
			}
		}

		public unsafe static uint _loadSpeedOnMemoryLoadAsync
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out uint result);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr__loadSpeedOnMemoryLoadAsync, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr__loadSpeedOnMemoryLoadAsync, (void*)(&num));
			}
		}

		public unsafe static int language
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out int result);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_language, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_language, (void*)(&num));
			}
		}

		public unsafe static string customPath
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_customPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_customPath, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static Il2CppSystem.Action<EncrypterRequest> bundleLoadStartAsyncAction
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_bundleLoadStartAsyncAction, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<EncrypterRequest>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_bundleLoadStartAsyncAction, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe static Il2CppSystem.Action<EncrypterRequest> assetLoadStartAsyncAction
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_assetLoadStartAsyncAction, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<EncrypterRequest>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_assetLoadStartAsyncAction, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe static Il2CppSystem.Action afterInitAction
		{
			get
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_afterInitAction, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_afterInitAction, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe EncrypterKeyData keyData
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_keyData);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncrypterKeyData>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_keyData)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)encrypterKeyData));
			}
		}

		public unsafe uint loadBufferSize
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loadBufferSize);
				return *(uint*)num;
			}
			set
			{
				*(uint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loadBufferSize)) = num;
			}
		}

		public unsafe uint loadSpeedOnMemoryLoadAsync
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loadSpeedOnMemoryLoadAsync);
				return *(uint*)num;
			}
			set
			{
				*(uint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loadSpeedOnMemoryLoadAsync)) = num;
			}
		}

		public unsafe EncrypterKeyData property_KeyData
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706692, XrefRangeEnd = 706696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_property_KeyData_Public_get_EncrypterKeyData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncrypterKeyData>(intPtr) : null;
			}
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706696, XrefRangeEnd = 706703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncrypterCore()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706703, XrefRangeEnd = 706744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StaticReset()
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StaticReset_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706744, XrefRangeEnd = 706762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706762, XrefRangeEnd = 706766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeAfterInitAction()
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InvokeAfterInitAction_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706766, XrefRangeEnd = 706783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetStaticVariants()
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetStaticVariants_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 706798, RefRangeEnd = 706801, XrefRangeStart = 706783, XrefRangeEnd = 706798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetStaticVariants([DefaultParameterValue(null)] EncrypterKeyData keyData, [DefaultParameterValue(null)] uint loadBufferSize, [DefaultParameterValue(null)] uint loadSpeedOnMemoryLoadAsync)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)keyData);
			*(uint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadBufferSize;
			*(uint**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadSpeedOnMemoryLoadAsync;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetStaticVariants_Private_Static_Void_EncrypterKeyData_UInt32_UInt32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706801, XrefRangeEnd = 706807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetKeyData([DefaultParameterValue(null)] EncrypterKeyData keyData)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)keyData);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetKeyData_Public_Static_Void_EncrypterKeyData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706807, XrefRangeEnd = 706818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706818, XrefRangeEnd = 706823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool LoadBundleFromStream([DefaultParameterValue(null)] EncryptLabelData labelData, string password = "", uint loadBufferSize = 0u)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)labelData);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			*(uint**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadBufferSize;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadBundleFromStream_Public_Static_Boolean_EncryptLabelData_String_UInt32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706823, XrefRangeEnd = 706827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadScene([DefaultParameterValue(null)] string sceneName, LoadSceneMode loadSceneMode = LoadSceneMode.Single)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(sceneName);
			*(LoadSceneMode**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadSceneMode;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadScene_Public_Static_Void_String_LoadSceneMode_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706827, XrefRangeEnd = 706837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsyncOperation LoadSceneAsync([DefaultParameterValue(null)] string sceneName, LoadSceneMode loadSceneMode = LoadSceneMode.Single)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(sceneName);
			*(LoadSceneMode**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadSceneMode;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadSceneAsync_Public_Static_AsyncOperation_String_LoadSceneMode_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AsyncOperation>(intPtr) : null;
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 706912, RefRangeEnd = 706914, XrefRangeStart = 706837, XrefRangeEnd = 706912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool LoadBundleFromStream([DefaultParameterValue(null)] string labelName, string password = "", uint loadBufferSize = 0u)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			*(uint**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadBufferSize;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadBundleFromStream_Public_Static_Boolean_String_String_UInt32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706914, XrefRangeEnd = 706919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EncrypterRequest LoadBundleFromStreamAsync([DefaultParameterValue(null)] EncryptLabelData labelData, [DefaultParameterValue(null)] Il2CppSystem.Action completed, string password = "", uint loadBufferSize = 0u)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[4];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)labelData);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)completed);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			*(uint**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadBufferSize;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadBundleFromStreamAsync_Public_Static_EncrypterRequest_EncryptLabelData_Action_String_UInt32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncrypterRequest>(intPtr) : null;
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707008, RefRangeEnd = 707009, XrefRangeStart = 706919, XrefRangeEnd = 707008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EncrypterRequest LoadBundleFromStreamAsync([DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] Il2CppSystem.Action completed, string password = "", uint loadBufferSize = 0u)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[4];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)completed);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			*(uint**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadBufferSize;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadBundleFromStreamAsync_Public_Static_EncrypterRequest_String_Action_String_UInt32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncrypterRequest>(intPtr) : null;
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707009, XrefRangeEnd = 707014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool LoadBundleFromMemory([DefaultParameterValue(null)] EncryptLabelData labelData, string password = "")
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)labelData);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadBundleFromMemory_Public_Static_Boolean_EncryptLabelData_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 707092, RefRangeEnd = 707095, XrefRangeStart = 707014, XrefRangeEnd = 707092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool LoadBundleFromMemory([DefaultParameterValue(null)] string labelName, string password = "")
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadBundleFromMemory_Public_Static_Boolean_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707095, XrefRangeEnd = 707100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EncrypterRequest LoadBundleFromMemoryAsync([DefaultParameterValue(null)] EncryptLabelData labelData, [DefaultParameterValue(null)] Il2CppSystem.Action completed, string password = "", uint loadBufferSize = 0u, uint loadSpeed = 0u)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[5];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)labelData);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)completed);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			*(uint**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadBufferSize;
			*(uint**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadSpeed;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadBundleFromMemoryAsync_Public_Static_EncrypterRequest_EncryptLabelData_Action_String_UInt32_UInt32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncrypterRequest>(intPtr) : null;
		}

		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 707199, RefRangeEnd = 707205, XrefRangeStart = 707100, XrefRangeEnd = 707199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EncrypterRequest LoadBundleFromMemoryAsync([DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] Il2CppSystem.Action completed, string password = "", uint loadBufferSize = 0u, uint loadSpeed = 0u)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[5];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)completed);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			*(uint**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadBufferSize;
			*(uint**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadSpeed;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadBundleFromMemoryAsync_Public_Static_EncrypterRequest_String_Action_String_UInt32_UInt32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncrypterRequest>(intPtr) : null;
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 707252, RefRangeEnd = 707254, XrefRangeStart = 707205, XrefRangeEnd = 707252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool LoadBundleForAndroid([DefaultParameterValue(null)] string filePath, [DefaultParameterValue(null)] string labelName, string password = "")
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadBundleForAndroid_Private_Static_Boolean_String_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 707310, RefRangeEnd = 707312, XrefRangeStart = 707254, XrefRangeEnd = 707310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EncrypterRequest LoadBundleAsyncForAndroid([DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] string password, [DefaultParameterValue(null)] string path, [DefaultParameterValue(null)] Il2CppSystem.Action completed, [DefaultParameterValue(null)] string hash, [DefaultParameterValue(null)] uint loadBufferSize, [DefaultParameterValue(null)] int loadSpeed)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[7];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(path);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)completed);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(hash);
			*(uint**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadBufferSize;
			*(int**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &loadSpeed;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadBundleAsyncForAndroid_Private_Static_EncrypterRequest_String_String_String_Action_String_UInt32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncrypterRequest>(intPtr) : null;
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707312, XrefRangeEnd = 707371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityEngine.Object LoadAsset([DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] string name, string password = "")
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(name);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadAsset_Public_Static_Object_String_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<UnityEngine.Object>(intPtr) : null;
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707371, XrefRangeEnd = 707381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T LoadAsset<T>([DefaultParameterValue(null)] EncryptAsset<T> encryptAsset, string password = "") where T : UnityEngine.Object
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)encryptAsset);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodInfoStoreGeneric_LoadAsset_Public_Static_T_EncryptAsset_1_T_String_0<T>.Pointer, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707381, XrefRangeEnd = 707387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T LoadAsset<T>([DefaultParameterValue(null)] EncryptLabelData labelData, string password = "") where T : UnityEngine.Object
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)labelData);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodInfoStoreGeneric_LoadAsset_Public_Static_T_EncryptLabelData_String_0<T>.Pointer, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 707429, RefRangeEnd = 707433, XrefRangeStart = 707387, XrefRangeEnd = 707429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T LoadAsset<T>([DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] string name, string password = "") where T : UnityEngine.Object
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(name);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodInfoStoreGeneric_LoadAsset_Public_Static_T_String_String_String_0<T>.Pointer, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707544, RefRangeEnd = 707545, XrefRangeStart = 707433, XrefRangeEnd = 707544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EncrypterRequest LoadAssetAsync([DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] string name, [DefaultParameterValue(null)] Il2CppSystem.Action<UnityEngine.Object> completed, string password = "")
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[4];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(name);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)completed);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadAssetAsync_Public_Static_EncrypterRequest_String_String_Action_1_Object_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncrypterRequest>(intPtr) : null;
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707545, XrefRangeEnd = 707550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EncrypterRequest LoadAssetAsync<T>([DefaultParameterValue(null)] EncryptAsset<T> encryptAsset, [DefaultParameterValue(null)] Il2CppSystem.Action<T> completed, string password = "") where T : UnityEngine.Object
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)encryptAsset);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)completed);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodInfoStoreGeneric_LoadAssetAsync_Public_Static_EncrypterRequest_EncryptAsset_1_T_Action_1_T_String_0<T>.Pointer, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncrypterRequest>(intPtr) : null;
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707622, RefRangeEnd = 707623, XrefRangeStart = 707550, XrefRangeEnd = 707622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EncrypterRequest LoadAssetAsync<T>([DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] string name, [DefaultParameterValue(null)] Il2CppSystem.Action<T> completed, string password = "") where T : UnityEngine.Object
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[4];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(name);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)completed);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodInfoStoreGeneric_LoadAssetAsync_Public_Static_EncrypterRequest_String_String_Action_1_T_String_0<T>.Pointer, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncrypterRequest>(intPtr) : null;
		}

		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 707678, RefRangeEnd = 707687, XrefRangeStart = 707623, XrefRangeEnd = 707678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetKeyReference([DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] out bool additional, [DefaultParameterValue(null)] out EncrypterKeyReference keyReference)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(void**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = System.Runtime.CompilerServices.Unsafe.AsPointer(ref additional);
			byte* num = (byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)));
			nint num2 = 0;
			*(nint**)num = &num2;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetKeyReference_Private_Static_Void_String_byref_Boolean_byref_EncrypterKeyReference_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			nint num3 = num2;
			keyReference = ((num3 == 0) ? null : new EncrypterKeyReference(num3));
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707687, XrefRangeEnd = 707692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnloadAsset([DefaultParameterValue(null)] UnityEngine.Object asset)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)asset);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UnloadAsset_Public_Static_Void_Object_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707692, XrefRangeEnd = 707697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnloadAssetImmediate([DefaultParameterValue(null)] UnityEngine.Object asset)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)asset);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UnloadAssetImmediate_Public_Static_Void_Object_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707697, XrefRangeEnd = 707702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Unload([DefaultParameterValue(null)] EncryptLabelData labelData, [DefaultParameterValue(null)] bool unloadAllLoadedObjects)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)labelData);
			*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &unloadAllLoadedObjects;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Unload_Public_Static_Void_EncryptLabelData_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 707749, RefRangeEnd = 707754, XrefRangeStart = 707702, XrefRangeEnd = 707749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Unload([DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] bool unloadAllLoadedObjects)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &unloadAllLoadedObjects;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Unload_Public_Static_Void_String_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 707883, RefRangeEnd = 707886, XrefRangeStart = 707754, XrefRangeEnd = 707883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadAdditionalContents([DefaultParameterValue(null)] string packageName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(packageName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadAdditionalContents_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 707894, RefRangeEnd = 707899, XrefRangeStart = 707886, XrefRangeEnd = 707894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckAdditionalBundleLoaded([DefaultParameterValue(null)] string packageName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(packageName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckAdditionalBundleLoaded_Public_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707899, XrefRangeEnd = 707907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckAdditionalBundleLoaded([DefaultParameterValue(null)] EncryptLabelData labelData)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)labelData);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckAdditionalBundleLoaded_Public_Static_Boolean_EncryptLabelData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707907, XrefRangeEnd = 707921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnloadAdditionalContents()
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UnloadAdditionalContents_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 707951, RefRangeEnd = 707954, XrefRangeStart = 707921, XrefRangeEnd = 707951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnloadAdditionalContents([DefaultParameterValue(null)] string packageName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(packageName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UnloadAdditionalContents_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 707998, RefRangeEnd = 708002, XrefRangeStart = 707954, XrefRangeEnd = 707998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckAddtionalFileHash([DefaultParameterValue(null)] string labelName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckAddtionalFileHash_Public_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 708030, RefRangeEnd = 708032, XrefRangeStart = 708002, XrefRangeEnd = 708030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetAdditionalDataLabel([DefaultParameterValue(null)] string packageName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(packageName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAdditionalDataLabel_Public_Static_Il2CppStringArray_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708032, XrefRangeEnd = 708043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetAllAdditionalDataLabel()
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAllAdditionalDataLabel_Public_Static_Il2CppStringArray_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708043, XrefRangeEnd = 708054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetAllInternalLabel()
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAllInternalLabel_Public_Static_Il2CppStringArray_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708082, RefRangeEnd = 708083, XrefRangeStart = 708054, XrefRangeEnd = 708082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EncrypterAdditionalContentsData GetAdditionalContentsData([DefaultParameterValue(null)] string labelName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAdditionalContentsData_Public_Static_EncrypterAdditionalContentsData_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<EncrypterAdditionalContentsData>(intPtr) : null;
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708083, XrefRangeEnd = 708098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegistAfterInitAction([DefaultParameterValue(null)] Il2CppSystem.Action action)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RegistAfterInitAction_Public_Static_Void_Action_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 708135, RefRangeEnd = 708144, XrefRangeStart = 708098, XrefRangeEnd = 708135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ErrorCheck01([DefaultParameterValue(null)] string labelName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ErrorCheck01_Private_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 708159, RefRangeEnd = 708167, XrefRangeStart = 708144, XrefRangeEnd = 708159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ErrorCheck02([DefaultParameterValue(null)] string filePath)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ErrorCheck02_Private_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 264650, RefRangeEnd = 264652, XrefRangeStart = 264650, XrefRangeEnd = 264652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ErrorCheck02_b([DefaultParameterValue(null)] string filePath)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ErrorCheck02_b_Private_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 708177, RefRangeEnd = 708181, XrefRangeStart = 708167, XrefRangeEnd = 708177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ErrorCheck03([DefaultParameterValue(null)] string labelName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ErrorCheck03_Private_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 708188, RefRangeEnd = 708192, XrefRangeStart = 708181, XrefRangeEnd = 708188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ErrorCheck04([DefaultParameterValue(null)] string labelName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ErrorCheck04_Private_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708192, XrefRangeEnd = 708199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ErrorCheck05([DefaultParameterValue(null)] string labelName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ErrorCheck05_Private_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 708207, RefRangeEnd = 708210, XrefRangeStart = 708199, XrefRangeEnd = 708207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ErrorCheck06()
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ErrorCheck06_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 708238, RefRangeEnd = 708242, XrefRangeStart = 708210, XrefRangeEnd = 708238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ErrorCheck07([DefaultParameterValue(null)] string labelName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ErrorCheck07_Private_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 708244, RefRangeEnd = 708247, XrefRangeStart = 708242, XrefRangeEnd = 708244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ErrorCheck08([DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] string assetPath)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(assetPath);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ErrorCheck08_Private_Static_Void_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708247, XrefRangeEnd = 708260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckBundleLoaded([DefaultParameterValue(null)] EncryptLabelData labelData)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)labelData);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckBundleLoaded_Public_Static_Boolean_EncryptLabelData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 708270, RefRangeEnd = 708278, XrefRangeStart = 708260, XrefRangeEnd = 708270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckBundleLoaded([DefaultParameterValue(null)] string labelName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckBundleLoaded_Public_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708278, XrefRangeEnd = 708314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetBundleLoadStartAsyncAction([DefaultParameterValue(null)] Il2CppSystem.Action<EncrypterRequest> action)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBundleLoadStartAsyncAction_Public_Static_Void_Action_1_EncrypterRequest_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708314, XrefRangeEnd = 708331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveBundleLoadStartAsyncAction([DefaultParameterValue(null)] Il2CppSystem.Action<EncrypterRequest> action)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveBundleLoadStartAsyncAction_Public_Static_Void_Action_1_EncrypterRequest_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708331, XrefRangeEnd = 708335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ExeBundleLoadStartAsyncAction([DefaultParameterValue(null)] EncrypterRequest encrypterBundle)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)encrypterBundle);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ExeBundleLoadStartAsyncAction_Public_Static_Void_EncrypterRequest_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708335, XrefRangeEnd = 708371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetAssetLoadStartAsyncAction([DefaultParameterValue(null)] Il2CppSystem.Action<EncrypterRequest> action)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetAssetLoadStartAsyncAction_Public_Static_Void_Action_1_EncrypterRequest_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708371, XrefRangeEnd = 708388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveAssetLoadStartAsyncAction([DefaultParameterValue(null)] Il2CppSystem.Action<EncrypterRequest> action)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveAssetLoadStartAsyncAction_Public_Static_Void_Action_1_EncrypterRequest_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708392, RefRangeEnd = 708393, XrefRangeStart = 708388, XrefRangeEnd = 708392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ExeAssetLoadStartAsyncAction([DefaultParameterValue(null)] EncrypterRequest encrypterBundle)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)encrypterBundle);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ExeAssetLoadStartAsyncAction_Public_Static_Void_EncrypterRequest_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 708441, RefRangeEnd = 708449, XrefRangeStart = 708393, XrefRangeEnd = 708441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetPasswordFromMap([DefaultParameterValue(null)] ref string password, [DefaultParameterValue(null)] string labelName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			System.IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(password);
			*ptr = (nint)(&intPtr);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(labelName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr3);
			System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPasswordFromMap_Private_Static_Void_byref_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			password = IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 708452, RefRangeEnd = 708461, XrefRangeStart = 708449, XrefRangeEnd = 708452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckNoEncryptError([DefaultParameterValue(null)] string password, [DefaultParameterValue(null)] string labelName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(password);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(labelName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckNoEncryptError_Private_Static_Void_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708490, RefRangeEnd = 708491, XrefRangeStart = 708461, XrefRangeEnd = 708490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPasswordFromAdditionalMap([DefaultParameterValue(null)] string packageName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(packageName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPasswordFromAdditionalMap_Private_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 708501, RefRangeEnd = 708503, XrefRangeStart = 708491, XrefRangeEnd = 708501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PasswordCharacterSubstring([DefaultParameterValue(null)] int startIndex)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&startIndex);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PasswordCharacterSubstring_Private_Static_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708529, RefRangeEnd = 708530, XrefRangeStart = 708503, XrefRangeEnd = 708529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetSalt([DefaultParameterValue(null)] string labelName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(labelName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSalt_Private_Static_Il2CppStructArray_1_Byte_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr) : null;
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708530, XrefRangeEnd = 708542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SeekableAesStream GetStream([DefaultParameterValue(null)] EncrypterKeyData KeyData, [DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] string assetBundlePath, [DefaultParameterValue(null)] string password)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[4];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)KeyData);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(assetBundlePath);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(password);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStream_Private_Static_SeekableAesStream_EncrypterKeyData_String_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SeekableAesStream>(intPtr) : null;
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708542, XrefRangeEnd = 708546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetBasePath()
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBasePath_Private_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 708591, RefRangeEnd = 708601, XrefRangeStart = 708546, XrefRangeEnd = 708591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPlatformPath()
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlatformPath_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708601, XrefRangeEnd = 708620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetWindowsx86Path()
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWindowsx86Path_Private_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708620, XrefRangeEnd = 708626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetCustomPath([DefaultParameterValue(null)] string path)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCustomPath_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 708630, RefRangeEnd = 708640, XrefRangeStart = 708626, XrefRangeEnd = 708630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool PlatformIsWindows()
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlatformIsWindows_Private_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708640, XrefRangeEnd = 708644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool PlatformIsAndroid()
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlatformIsAndroid_Private_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 708656, RefRangeEnd = 708658, XrefRangeStart = 708644, XrefRangeEnd = 708656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetAssetBundlePath([DefaultParameterValue(null)] EncrypterKeyReference reference, [DefaultParameterValue(null)] string labelName)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)reference);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(labelName);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAssetBundlePath_Private_Static_String_EncrypterKeyReference_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 708664, RefRangeEnd = 708666, XrefRangeStart = 708658, XrefRangeEnd = 708664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetAssetBundlePathWinx86([DefaultParameterValue(null)] EncrypterKeyReference reference)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)reference);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAssetBundlePathWinx86_Private_Static_String_EncrypterKeyReference_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 708692, RefRangeEnd = 708701, XrefRangeStart = 708666, XrefRangeEnd = 708692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetAssetBundlePathWinx86([DefaultParameterValue(null)] string hash)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(hash);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAssetBundlePathWinx86_Private_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 708703, RefRangeEnd = 708705, XrefRangeStart = 708701, XrefRangeEnd = 708703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFullAssetPath([DefaultParameterValue(null)] EncrypterKeyReference reference, [DefaultParameterValue(null)] string labelName, [DefaultParameterValue(null)] string name)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)reference);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(labelName);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(name);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFullAssetPath_Private_Static_String_EncrypterKeyReference_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 708716, RefRangeEnd = 708721, XrefRangeStart = 708705, XrefRangeEnd = 708716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MultiLang([DefaultParameterValue(null)] string japanese, [DefaultParameterValue(null)] string english)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(japanese);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(english);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MultiLang_Internal_Static_String_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 708727, RefRangeEnd = 708735, XrefRangeStart = 708721, XrefRangeEnd = 708727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MultiLangFormat([DefaultParameterValue(null)] string japanese, [DefaultParameterValue(null)] string english, Il2CppStringArray value = null)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Expected O, but got Unknown
			if (value == null)
			{
				value = new Il2CppStringArray(0L);
			}
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(japanese);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(english);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MultiLangFormat_Internal_Static_String_String_String_Il2CppStringArray_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708735, XrefRangeEnd = 708741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MultiLangFormat([DefaultParameterValue(null)] string japanese, [DefaultParameterValue(null)] string english, [DefaultParameterValue(null)] string value, [DefaultParameterValue(null)] string value2)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[4];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(japanese);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(english);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(value);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(value2);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MultiLangFormat_Internal_Static_String_String_String_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708741, XrefRangeEnd = 708752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetLoadedAssetBundles()
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLoadedAssetBundles_Public_Static_Il2CppStringArray_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
		}

		public static string MultiLangFormat(string japanese, string english, params string[] value)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			return MultiLangFormat(japanese, english, new Il2CppStringArray(value));
		}

		static EncrypterCore()
		{
			Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "IKA9nt.Encrypter", "EncrypterCore");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr);
			NativeFieldInfoPtr_loadedBundle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "loadedBundle");
			NativeFieldInfoPtr_loadedAdditionalBundle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "loadedAdditionalBundle");
			NativeFieldInfoPtr_loadedAdditionalContents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "loadedAdditionalContents");
			NativeFieldInfoPtr_KeyData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "KeyData");
			NativeFieldInfoPtr_passwordMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "passwordMap");
			NativeFieldInfoPtr__loadBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "_loadBufferSize");
			NativeFieldInfoPtr__loadSpeedOnMemoryLoadAsync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "_loadSpeedOnMemoryLoadAsync");
			NativeFieldInfoPtr_language = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "language");
			NativeFieldInfoPtr_customPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "customPath");
			NativeFieldInfoPtr_bundleLoadStartAsyncAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "bundleLoadStartAsyncAction");
			NativeFieldInfoPtr_assetLoadStartAsyncAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "assetLoadStartAsyncAction");
			NativeFieldInfoPtr_afterInitAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "afterInitAction");
			NativeFieldInfoPtr_keyData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "keyData");
			NativeFieldInfoPtr_loadBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "loadBufferSize");
			NativeFieldInfoPtr_loadSpeedOnMemoryLoadAsync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, "loadSpeedOnMemoryLoadAsync");
			NativeMethodInfoPtr_get_property_KeyData_Public_get_EncrypterKeyData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663403);
			NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663404);
			NativeMethodInfoPtr_StaticReset_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663405);
			NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663406);
			NativeMethodInfoPtr_InvokeAfterInitAction_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663407);
			NativeMethodInfoPtr_SetStaticVariants_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663408);
			NativeMethodInfoPtr_SetStaticVariants_Private_Static_Void_EncrypterKeyData_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663409);
			NativeMethodInfoPtr_SetKeyData_Public_Static_Void_EncrypterKeyData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663410);
			NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663411);
			NativeMethodInfoPtr_LoadBundleFromStream_Public_Static_Boolean_EncryptLabelData_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663412);
			NativeMethodInfoPtr_LoadScene_Public_Static_Void_String_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663413);
			NativeMethodInfoPtr_LoadSceneAsync_Public_Static_AsyncOperation_String_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663414);
			NativeMethodInfoPtr_LoadBundleFromStream_Public_Static_Boolean_String_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663415);
			NativeMethodInfoPtr_LoadBundleFromStreamAsync_Public_Static_EncrypterRequest_EncryptLabelData_Action_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663416);
			NativeMethodInfoPtr_LoadBundleFromStreamAsync_Public_Static_EncrypterRequest_String_Action_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663417);
			NativeMethodInfoPtr_LoadBundleFromMemory_Public_Static_Boolean_EncryptLabelData_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663418);
			NativeMethodInfoPtr_LoadBundleFromMemory_Public_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663419);
			NativeMethodInfoPtr_LoadBundleFromMemoryAsync_Public_Static_EncrypterRequest_EncryptLabelData_Action_String_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663420);
			NativeMethodInfoPtr_LoadBundleFromMemoryAsync_Public_Static_EncrypterRequest_String_Action_String_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663421);
			NativeMethodInfoPtr_LoadBundleForAndroid_Private_Static_Boolean_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663422);
			NativeMethodInfoPtr_LoadBundleAsyncForAndroid_Private_Static_EncrypterRequest_String_String_String_Action_String_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663423);
			NativeMethodInfoPtr_LoadAsset_Public_Static_Object_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663424);
			NativeMethodInfoPtr_LoadAsset_Public_Static_T_EncryptAsset_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663425);
			NativeMethodInfoPtr_LoadAsset_Public_Static_T_EncryptLabelData_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663426);
			NativeMethodInfoPtr_LoadAsset_Public_Static_T_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663427);
			NativeMethodInfoPtr_LoadAssetAsync_Public_Static_EncrypterRequest_String_String_Action_1_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663428);
			NativeMethodInfoPtr_LoadAssetAsync_Public_Static_EncrypterRequest_EncryptAsset_1_T_Action_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663429);
			NativeMethodInfoPtr_LoadAssetAsync_Public_Static_EncrypterRequest_String_String_Action_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663430);
			NativeMethodInfoPtr_GetKeyReference_Private_Static_Void_String_byref_Boolean_byref_EncrypterKeyReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663431);
			NativeMethodInfoPtr_UnloadAsset_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663432);
			NativeMethodInfoPtr_UnloadAssetImmediate_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663433);
			NativeMethodInfoPtr_Unload_Public_Static_Void_EncryptLabelData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663434);
			NativeMethodInfoPtr_Unload_Public_Static_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663435);
			NativeMethodInfoPtr_LoadAdditionalContents_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663436);
			NativeMethodInfoPtr_CheckAdditionalBundleLoaded_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663437);
			NativeMethodInfoPtr_CheckAdditionalBundleLoaded_Public_Static_Boolean_EncryptLabelData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663438);
			NativeMethodInfoPtr_UnloadAdditionalContents_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663439);
			NativeMethodInfoPtr_UnloadAdditionalContents_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663440);
			NativeMethodInfoPtr_CheckAddtionalFileHash_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663441);
			NativeMethodInfoPtr_GetAdditionalDataLabel_Public_Static_Il2CppStringArray_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663442);
			NativeMethodInfoPtr_GetAllAdditionalDataLabel_Public_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663443);
			NativeMethodInfoPtr_GetAllInternalLabel_Public_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663444);
			NativeMethodInfoPtr_GetAdditionalContentsData_Public_Static_EncrypterAdditionalContentsData_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663445);
			NativeMethodInfoPtr_RegistAfterInitAction_Public_Static_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663446);
			NativeMethodInfoPtr_ErrorCheck01_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663447);
			NativeMethodInfoPtr_ErrorCheck02_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663448);
			NativeMethodInfoPtr_ErrorCheck02_b_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663449);
			NativeMethodInfoPtr_ErrorCheck03_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663450);
			NativeMethodInfoPtr_ErrorCheck04_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663451);
			NativeMethodInfoPtr_ErrorCheck05_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663452);
			NativeMethodInfoPtr_ErrorCheck06_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663453);
			NativeMethodInfoPtr_ErrorCheck07_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663454);
			NativeMethodInfoPtr_ErrorCheck08_Private_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663455);
			NativeMethodInfoPtr_CheckBundleLoaded_Public_Static_Boolean_EncryptLabelData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663456);
			NativeMethodInfoPtr_CheckBundleLoaded_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663457);
			NativeMethodInfoPtr_SetBundleLoadStartAsyncAction_Public_Static_Void_Action_1_EncrypterRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663458);
			NativeMethodInfoPtr_RemoveBundleLoadStartAsyncAction_Public_Static_Void_Action_1_EncrypterRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663459);
			NativeMethodInfoPtr_ExeBundleLoadStartAsyncAction_Public_Static_Void_EncrypterRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663460);
			NativeMethodInfoPtr_SetAssetLoadStartAsyncAction_Public_Static_Void_Action_1_EncrypterRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663461);
			NativeMethodInfoPtr_RemoveAssetLoadStartAsyncAction_Public_Static_Void_Action_1_EncrypterRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663462);
			NativeMethodInfoPtr_ExeAssetLoadStartAsyncAction_Public_Static_Void_EncrypterRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663463);
			NativeMethodInfoPtr_GetPasswordFromMap_Private_Static_Void_byref_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663464);
			NativeMethodInfoPtr_CheckNoEncryptError_Private_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663465);
			NativeMethodInfoPtr_GetPasswordFromAdditionalMap_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663466);
			NativeMethodInfoPtr_PasswordCharacterSubstring_Private_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663467);
			NativeMethodInfoPtr_GetSalt_Private_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663468);
			NativeMethodInfoPtr_GetStream_Private_Static_SeekableAesStream_EncrypterKeyData_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663469);
			NativeMethodInfoPtr_GetBasePath_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663470);
			NativeMethodInfoPtr_GetPlatformPath_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663471);
			NativeMethodInfoPtr_GetWindowsx86Path_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663472);
			NativeMethodInfoPtr_SetCustomPath_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663473);
			NativeMethodInfoPtr_PlatformIsWindows_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663474);
			NativeMethodInfoPtr_PlatformIsAndroid_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663475);
			NativeMethodInfoPtr_GetAssetBundlePath_Private_Static_String_EncrypterKeyReference_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663476);
			NativeMethodInfoPtr_GetAssetBundlePathWinx86_Private_Static_String_EncrypterKeyReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663477);
			NativeMethodInfoPtr_GetAssetBundlePathWinx86_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663478);
			NativeMethodInfoPtr_GetFullAssetPath_Private_Static_String_EncrypterKeyReference_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663479);
			NativeMethodInfoPtr_MultiLang_Internal_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663480);
			NativeMethodInfoPtr_MultiLangFormat_Internal_Static_String_String_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663481);
			NativeMethodInfoPtr_MultiLangFormat_Internal_Static_String_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663482);
			NativeMethodInfoPtr_GetLoadedAssetBundles_Public_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterCore>.NativeClassPtr, 100663483);
		}

		public EncrypterCore(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}
	public class EncrypterStarter : MonoBehaviour
	{
		private static readonly System.IntPtr NativeMethodInfoPtr_Init_Private_Static_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708752, XrefRangeEnd = 708767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init()
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(56)]
		[CachedScanResults(RefRangeStart = 15262, RefRangeEnd = 15318, XrefRangeStart = 15262, XrefRangeEnd = 15318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncrypterStarter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncrypterStarter>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		static EncrypterStarter()
		{
			Il2CppClassPointerStore<EncrypterStarter>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "IKA9nt.Encrypter", "EncrypterStarter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EncrypterStarter>.NativeClassPtr);
			NativeMethodInfoPtr_Init_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterStarter>.NativeClassPtr, 100663505);
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncrypterStarter>.NativeClassPtr, 100663506);
		}

		public EncrypterStarter(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
[ObfuscatedName("<PrivateImplementationDetails>")]
public sealed class _PrivateImplementationDetails_ : Il2CppSystem.Object
{
	[StructLayout(LayoutKind.Explicit)]
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=644")]
	public struct ValueTypeNPrivateSealed0
	{
		static ValueTypeNPrivateSealed0()
		{
			Il2CppClassPointerStore<ValueTypeNPrivateSealed0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=644");
		}

		public unsafe Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTypeNPrivateSealed0>.NativeClassPtr, (System.IntPtr)(nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)));
		}
	}

	[StructLayout(LayoutKind.Explicit)]
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=1061")]
	public struct ValueTypeNPrivateSealed1
	{
		static ValueTypeNPrivateSealed1()
		{
			Il2CppClassPointerStore<ValueTypeNPrivateSealed1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=1061");
		}

		public unsafe Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTypeNPrivateSealed1>.NativeClassPtr, (System.IntPtr)(nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)));
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_65C1BC7DDE8489436697702C43F8915F154483FC8A20BB401C7E8027F85F948B;

	private static readonly System.IntPtr NativeFieldInfoPtr_AB02CE71FC8CFEE673E1B6ECCF43E2E6C8CC0483B6E474BDC7D8E58B2AA71EA7;

	public unsafe static ValueTypeNPrivateSealed0 65C1BC7DDE8489436697702C43F8915F154483FC8A20BB401C7E8027F85F948B
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ValueTypeNPrivateSealed0 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_65C1BC7DDE8489436697702C43F8915F154483FC8A20BB401C7E8027F85F948B, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_65C1BC7DDE8489436697702C43F8915F154483FC8A20BB401C7E8027F85F948B, (void*)(&valueTypeNPrivateSealed));
		}
	}

	public unsafe static ValueTypeNPrivateSealed1 AB02CE71FC8CFEE673E1B6ECCF43E2E6C8CC0483B6E474BDC7D8E58B2AA71EA7
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ValueTypeNPrivateSealed1 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_AB02CE71FC8CFEE673E1B6ECCF43E2E6C8CC0483B6E474BDC7D8E58B2AA71EA7, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_AB02CE71FC8CFEE673E1B6ECCF43E2E6C8CC0483B6E474BDC7D8E58B2AA71EA7, (void*)(&valueTypeNPrivateSealed));
		}
	}

	static _PrivateImplementationDetails_()
	{
		Il2CppClassPointerStore<_PrivateImplementationDetails_>.NativeClassPtr = IL2CPP.GetIl2CppClass("IKA9nt.Encrypter.dll", "", "<PrivateImplementationDetails>");
		NativeFieldInfoPtr_65C1BC7DDE8489436697702C43F8915F154483FC8A20BB401C7E8027F85F948B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_PrivateImplementationDetails_>.NativeClassPtr, "65C1BC7DDE8489436697702C43F8915F154483FC8A20BB401C7E8027F85F948B");
		NativeFieldInfoPtr_AB02CE71FC8CFEE673E1B6ECCF43E2E6C8CC0483B6E474BDC7D8E58B2AA71EA7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_PrivateImplementationDetails_>.NativeClassPtr, "AB02CE71FC8CFEE673E1B6ECCF43E2E6C8CC0483B6E474BDC7D8E58B2AA71EA7");
	}

	public _PrivateImplementationDetails_(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
