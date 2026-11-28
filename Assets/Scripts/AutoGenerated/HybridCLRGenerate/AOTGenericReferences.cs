using System.Collections.Generic;
public class AOTGenericReferences : UnityEngine.MonoBehaviour
{

    // {{ AOT assemblies
    public static readonly IReadOnlyList<string> PatchedAOTAssemblyList = new List<string>
    {
        "Frame_Base.dll",
        "Newtonsoft.Json.dll",
        "System.Core.dll",
        "UnityEngine.AndroidJNIModule.dll",
        "UnityEngine.AnimationModule.dll",
        "UnityEngine.CoreModule.dll",
        "UnityEngine.UI.dll",
        "mscorlib.dll",
    };
    // }}

    // {{ constraint implement type
    // }} 

    // {{ AOT generic types
    // System.Action<AssetBundleDebug>
    // System.Action<CheckLayer>
    // System.Action<DeadClick>
    // System.Action<FontSizeInfo>
    // System.Action<KeyPoint>
    // System.Action<PacketReceiveInfo>
    // System.Action<PacketSendInfo>
    // System.Action<ReceivedDataInfo>
    // System.Action<SafeDictionaryModify<int,object>>
    // System.Action<SafeDictionaryModify<long,object>>
    // System.Action<SafeDictionaryModify<object,object>>
    // System.Action<SafeHashSetModify<object>>
    // System.Action<SafeListModify<DeadClick>>
    // System.Action<SafeListModify<object>>
    // System.Action<SpriteData>
    // System.Action<System.Collections.Generic.KeyValuePair<int,object>>
    // System.Action<System.Collections.Generic.KeyValuePair<long,object>>
    // System.Action<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Action<TextImageLinkArea>
    // System.Action<UGUIAtlasDebug>
    // System.Action<UnityEngine.EventSystems.RaycastResult>
    // System.Action<UnityEngine.Rect>
    // System.Action<UnityEngine.RectInt>
    // System.Action<UnityEngine.UIVertex>
    // System.Action<UnityEngine.Vector2,UnityEngine.Vector3>
    // System.Action<UnityEngine.Vector2>
    // System.Action<UnityEngine.Vector2Int>
    // System.Action<UnityEngine.Vector3>
    // System.Action<UnityEngine.Vector3Int>
    // System.Action<UnityEngine.Vector4>
    // System.Action<Vector2UInt>
    // System.Action<Vector2UShort>
    // System.Action<byte>
    // System.Action<double>
    // System.Action<float>
    // System.Action<int,long,long,long,long>
    // System.Action<int>
    // System.Action<long>
    // System.Action<object,byte>
    // System.Action<object,int>
    // System.Action<object,object,object,object,object>
    // System.Action<object,object,object,object>
    // System.Action<object,object,object>
    // System.Action<object,object>
    // System.Action<object>
    // System.Action<sbyte>
    // System.Action<short>
    // System.Action<uint>
    // System.Action<ulong>
    // System.Action<ushort>
    // System.ArraySegment.Enumerator<UnityEngine.Vector3>
    // System.ArraySegment.Enumerator<UnityEngine.jvalue>
    // System.ArraySegment.Enumerator<byte>
    // System.ArraySegment.Enumerator<double>
    // System.ArraySegment.Enumerator<float>
    // System.ArraySegment.Enumerator<int>
    // System.ArraySegment.Enumerator<long>
    // System.ArraySegment.Enumerator<object>
    // System.ArraySegment.Enumerator<sbyte>
    // System.ArraySegment.Enumerator<short>
    // System.ArraySegment.Enumerator<uint>
    // System.ArraySegment.Enumerator<ulong>
    // System.ArraySegment.Enumerator<ushort>
    // System.ArraySegment<UnityEngine.Vector3>
    // System.ArraySegment<UnityEngine.jvalue>
    // System.ArraySegment<byte>
    // System.ArraySegment<double>
    // System.ArraySegment<float>
    // System.ArraySegment<int>
    // System.ArraySegment<long>
    // System.ArraySegment<object>
    // System.ArraySegment<sbyte>
    // System.ArraySegment<short>
    // System.ArraySegment<uint>
    // System.ArraySegment<ulong>
    // System.ArraySegment<ushort>
    // System.ByReference<UnityEngine.Vector3>
    // System.ByReference<UnityEngine.jvalue>
    // System.ByReference<byte>
    // System.ByReference<double>
    // System.ByReference<float>
    // System.ByReference<int>
    // System.ByReference<long>
    // System.ByReference<object>
    // System.ByReference<sbyte>
    // System.ByReference<short>
    // System.ByReference<uint>
    // System.ByReference<ulong>
    // System.ByReference<ushort>
    // System.Collections.Generic.ArraySortHelper<AssetBundleDebug>
    // System.Collections.Generic.ArraySortHelper<CheckLayer>
    // System.Collections.Generic.ArraySortHelper<DeadClick>
    // System.Collections.Generic.ArraySortHelper<FontSizeInfo>
    // System.Collections.Generic.ArraySortHelper<KeyPoint>
    // System.Collections.Generic.ArraySortHelper<PacketReceiveInfo>
    // System.Collections.Generic.ArraySortHelper<PacketSendInfo>
    // System.Collections.Generic.ArraySortHelper<ReceivedDataInfo>
    // System.Collections.Generic.ArraySortHelper<SafeDictionaryModify<int,object>>
    // System.Collections.Generic.ArraySortHelper<SafeDictionaryModify<long,object>>
    // System.Collections.Generic.ArraySortHelper<SafeDictionaryModify<object,object>>
    // System.Collections.Generic.ArraySortHelper<SafeHashSetModify<object>>
    // System.Collections.Generic.ArraySortHelper<SafeListModify<DeadClick>>
    // System.Collections.Generic.ArraySortHelper<SafeListModify<object>>
    // System.Collections.Generic.ArraySortHelper<SpriteData>
    // System.Collections.Generic.ArraySortHelper<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.ArraySortHelper<TextImageLinkArea>
    // System.Collections.Generic.ArraySortHelper<UGUIAtlasDebug>
    // System.Collections.Generic.ArraySortHelper<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.ArraySortHelper<UnityEngine.Rect>
    // System.Collections.Generic.ArraySortHelper<UnityEngine.RectInt>
    // System.Collections.Generic.ArraySortHelper<UnityEngine.UIVertex>
    // System.Collections.Generic.ArraySortHelper<UnityEngine.Vector2>
    // System.Collections.Generic.ArraySortHelper<UnityEngine.Vector2Int>
    // System.Collections.Generic.ArraySortHelper<UnityEngine.Vector3>
    // System.Collections.Generic.ArraySortHelper<UnityEngine.Vector3Int>
    // System.Collections.Generic.ArraySortHelper<UnityEngine.Vector4>
    // System.Collections.Generic.ArraySortHelper<Vector2UInt>
    // System.Collections.Generic.ArraySortHelper<Vector2UShort>
    // System.Collections.Generic.ArraySortHelper<byte>
    // System.Collections.Generic.ArraySortHelper<double>
    // System.Collections.Generic.ArraySortHelper<float>
    // System.Collections.Generic.ArraySortHelper<int>
    // System.Collections.Generic.ArraySortHelper<long>
    // System.Collections.Generic.ArraySortHelper<object>
    // System.Collections.Generic.ArraySortHelper<sbyte>
    // System.Collections.Generic.ArraySortHelper<short>
    // System.Collections.Generic.ArraySortHelper<uint>
    // System.Collections.Generic.ArraySortHelper<ulong>
    // System.Collections.Generic.ArraySortHelper<ushort>
    // System.Collections.Generic.Comparer<AssetBundleDebug>
    // System.Collections.Generic.Comparer<CheckLayer>
    // System.Collections.Generic.Comparer<DeadClick>
    // System.Collections.Generic.Comparer<FontSizeInfo>
    // System.Collections.Generic.Comparer<KeyPoint>
    // System.Collections.Generic.Comparer<PacketReceiveInfo>
    // System.Collections.Generic.Comparer<PacketSendInfo>
    // System.Collections.Generic.Comparer<ReceivedDataInfo>
    // System.Collections.Generic.Comparer<SafeDictionaryModify<int,object>>
    // System.Collections.Generic.Comparer<SafeDictionaryModify<long,object>>
    // System.Collections.Generic.Comparer<SafeDictionaryModify<object,object>>
    // System.Collections.Generic.Comparer<SafeHashSetModify<object>>
    // System.Collections.Generic.Comparer<SafeListModify<DeadClick>>
    // System.Collections.Generic.Comparer<SafeListModify<object>>
    // System.Collections.Generic.Comparer<SpriteData>
    // System.Collections.Generic.Comparer<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.Comparer<TextImageLinkArea>
    // System.Collections.Generic.Comparer<UGUIAtlasDebug>
    // System.Collections.Generic.Comparer<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.Comparer<UnityEngine.Rect>
    // System.Collections.Generic.Comparer<UnityEngine.RectInt>
    // System.Collections.Generic.Comparer<UnityEngine.UIVertex>
    // System.Collections.Generic.Comparer<UnityEngine.Vector2>
    // System.Collections.Generic.Comparer<UnityEngine.Vector2Int>
    // System.Collections.Generic.Comparer<UnityEngine.Vector3>
    // System.Collections.Generic.Comparer<UnityEngine.Vector3Int>
    // System.Collections.Generic.Comparer<UnityEngine.Vector4>
    // System.Collections.Generic.Comparer<Vector2UInt>
    // System.Collections.Generic.Comparer<Vector2UShort>
    // System.Collections.Generic.Comparer<byte>
    // System.Collections.Generic.Comparer<double>
    // System.Collections.Generic.Comparer<float>
    // System.Collections.Generic.Comparer<int>
    // System.Collections.Generic.Comparer<long>
    // System.Collections.Generic.Comparer<object>
    // System.Collections.Generic.Comparer<sbyte>
    // System.Collections.Generic.Comparer<short>
    // System.Collections.Generic.Comparer<uint>
    // System.Collections.Generic.Comparer<ulong>
    // System.Collections.Generic.Comparer<ushort>
    // System.Collections.Generic.Dictionary.Enumerator<DictionaryType,object>
    // System.Collections.Generic.Dictionary.Enumerator<byte,object>
    // System.Collections.Generic.Dictionary.Enumerator<float,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.Enumerator<float,float>
    // System.Collections.Generic.Dictionary.Enumerator<int,UnityEngine.Touch>
    // System.Collections.Generic.Dictionary.Enumerator<int,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.Enumerator<int,int>
    // System.Collections.Generic.Dictionary.Enumerator<int,object>
    // System.Collections.Generic.Dictionary.Enumerator<long,object>
    // System.Collections.Generic.Dictionary.Enumerator<object,LayoutRegisteInfo>
    // System.Collections.Generic.Dictionary.Enumerator<object,UnityEngine.Vector2Int>
    // System.Collections.Generic.Dictionary.Enumerator<object,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.Enumerator<object,UnityEngine.Vector3Int>
    // System.Collections.Generic.Dictionary.Enumerator<object,byte>
    // System.Collections.Generic.Dictionary.Enumerator<object,float>
    // System.Collections.Generic.Dictionary.Enumerator<object,int>
    // System.Collections.Generic.Dictionary.Enumerator<object,object>
    // System.Collections.Generic.Dictionary.Enumerator<object,ushort>
    // System.Collections.Generic.Dictionary.Enumerator<uint,object>
    // System.Collections.Generic.Dictionary.Enumerator<ulong,object>
    // System.Collections.Generic.Dictionary.Enumerator<ushort,object>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<DictionaryType,object>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<byte,object>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<float,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<float,float>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,UnityEngine.Touch>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,int>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,object>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<long,object>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,LayoutRegisteInfo>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,UnityEngine.Vector2Int>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,UnityEngine.Vector3Int>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,byte>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,float>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,int>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,object>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,ushort>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<uint,object>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<ulong,object>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<ushort,object>
    // System.Collections.Generic.Dictionary.KeyCollection<DictionaryType,object>
    // System.Collections.Generic.Dictionary.KeyCollection<byte,object>
    // System.Collections.Generic.Dictionary.KeyCollection<float,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.KeyCollection<float,float>
    // System.Collections.Generic.Dictionary.KeyCollection<int,UnityEngine.Touch>
    // System.Collections.Generic.Dictionary.KeyCollection<int,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.KeyCollection<int,int>
    // System.Collections.Generic.Dictionary.KeyCollection<int,object>
    // System.Collections.Generic.Dictionary.KeyCollection<long,object>
    // System.Collections.Generic.Dictionary.KeyCollection<object,LayoutRegisteInfo>
    // System.Collections.Generic.Dictionary.KeyCollection<object,UnityEngine.Vector2Int>
    // System.Collections.Generic.Dictionary.KeyCollection<object,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.KeyCollection<object,UnityEngine.Vector3Int>
    // System.Collections.Generic.Dictionary.KeyCollection<object,byte>
    // System.Collections.Generic.Dictionary.KeyCollection<object,float>
    // System.Collections.Generic.Dictionary.KeyCollection<object,int>
    // System.Collections.Generic.Dictionary.KeyCollection<object,object>
    // System.Collections.Generic.Dictionary.KeyCollection<object,ushort>
    // System.Collections.Generic.Dictionary.KeyCollection<uint,object>
    // System.Collections.Generic.Dictionary.KeyCollection<ulong,object>
    // System.Collections.Generic.Dictionary.KeyCollection<ushort,object>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<DictionaryType,object>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<byte,object>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<float,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<float,float>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,UnityEngine.Touch>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,int>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,object>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<long,object>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,LayoutRegisteInfo>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,UnityEngine.Vector2Int>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,UnityEngine.Vector3Int>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,byte>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,float>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,int>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,object>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,ushort>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<uint,object>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<ulong,object>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<ushort,object>
    // System.Collections.Generic.Dictionary.ValueCollection<DictionaryType,object>
    // System.Collections.Generic.Dictionary.ValueCollection<byte,object>
    // System.Collections.Generic.Dictionary.ValueCollection<float,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.ValueCollection<float,float>
    // System.Collections.Generic.Dictionary.ValueCollection<int,UnityEngine.Touch>
    // System.Collections.Generic.Dictionary.ValueCollection<int,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.ValueCollection<int,int>
    // System.Collections.Generic.Dictionary.ValueCollection<int,object>
    // System.Collections.Generic.Dictionary.ValueCollection<long,object>
    // System.Collections.Generic.Dictionary.ValueCollection<object,LayoutRegisteInfo>
    // System.Collections.Generic.Dictionary.ValueCollection<object,UnityEngine.Vector2Int>
    // System.Collections.Generic.Dictionary.ValueCollection<object,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.ValueCollection<object,UnityEngine.Vector3Int>
    // System.Collections.Generic.Dictionary.ValueCollection<object,byte>
    // System.Collections.Generic.Dictionary.ValueCollection<object,float>
    // System.Collections.Generic.Dictionary.ValueCollection<object,int>
    // System.Collections.Generic.Dictionary.ValueCollection<object,object>
    // System.Collections.Generic.Dictionary.ValueCollection<object,ushort>
    // System.Collections.Generic.Dictionary.ValueCollection<uint,object>
    // System.Collections.Generic.Dictionary.ValueCollection<ulong,object>
    // System.Collections.Generic.Dictionary.ValueCollection<ushort,object>
    // System.Collections.Generic.Dictionary<DictionaryType,object>
    // System.Collections.Generic.Dictionary<byte,object>
    // System.Collections.Generic.Dictionary<float,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary<float,float>
    // System.Collections.Generic.Dictionary<int,UnityEngine.Touch>
    // System.Collections.Generic.Dictionary<int,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary<int,int>
    // System.Collections.Generic.Dictionary<int,object>
    // System.Collections.Generic.Dictionary<long,object>
    // System.Collections.Generic.Dictionary<object,LayoutRegisteInfo>
    // System.Collections.Generic.Dictionary<object,UnityEngine.Vector2Int>
    // System.Collections.Generic.Dictionary<object,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary<object,UnityEngine.Vector3Int>
    // System.Collections.Generic.Dictionary<object,byte>
    // System.Collections.Generic.Dictionary<object,float>
    // System.Collections.Generic.Dictionary<object,int>
    // System.Collections.Generic.Dictionary<object,object>
    // System.Collections.Generic.Dictionary<object,ushort>
    // System.Collections.Generic.Dictionary<uint,object>
    // System.Collections.Generic.Dictionary<ulong,object>
    // System.Collections.Generic.Dictionary<ushort,object>
    // System.Collections.Generic.EqualityComparer<DeadClick>
    // System.Collections.Generic.EqualityComparer<DictionaryType>
    // System.Collections.Generic.EqualityComparer<LayoutRegisteInfo>
    // System.Collections.Generic.EqualityComparer<UnityEngine.Touch>
    // System.Collections.Generic.EqualityComparer<UnityEngine.Vector2Int>
    // System.Collections.Generic.EqualityComparer<UnityEngine.Vector3>
    // System.Collections.Generic.EqualityComparer<UnityEngine.Vector3Int>
    // System.Collections.Generic.EqualityComparer<byte>
    // System.Collections.Generic.EqualityComparer<float>
    // System.Collections.Generic.EqualityComparer<int>
    // System.Collections.Generic.EqualityComparer<long>
    // System.Collections.Generic.EqualityComparer<object>
    // System.Collections.Generic.EqualityComparer<uint>
    // System.Collections.Generic.EqualityComparer<ulong>
    // System.Collections.Generic.EqualityComparer<ushort>
    // System.Collections.Generic.HashSet.Enumerator<DeadClick>
    // System.Collections.Generic.HashSet.Enumerator<UnityEngine.Vector2Int>
    // System.Collections.Generic.HashSet.Enumerator<long>
    // System.Collections.Generic.HashSet.Enumerator<object>
    // System.Collections.Generic.HashSet<DeadClick>
    // System.Collections.Generic.HashSet<UnityEngine.Vector2Int>
    // System.Collections.Generic.HashSet<long>
    // System.Collections.Generic.HashSet<object>
    // System.Collections.Generic.HashSetEqualityComparer<DeadClick>
    // System.Collections.Generic.HashSetEqualityComparer<UnityEngine.Vector2Int>
    // System.Collections.Generic.HashSetEqualityComparer<long>
    // System.Collections.Generic.HashSetEqualityComparer<object>
    // System.Collections.Generic.ICollection<AssetBundleDebug>
    // System.Collections.Generic.ICollection<CheckLayer>
    // System.Collections.Generic.ICollection<DeadClick>
    // System.Collections.Generic.ICollection<FontSizeInfo>
    // System.Collections.Generic.ICollection<KeyPoint>
    // System.Collections.Generic.ICollection<PacketReceiveInfo>
    // System.Collections.Generic.ICollection<PacketSendInfo>
    // System.Collections.Generic.ICollection<ReceivedDataInfo>
    // System.Collections.Generic.ICollection<SafeDictionaryModify<int,object>>
    // System.Collections.Generic.ICollection<SafeDictionaryModify<long,object>>
    // System.Collections.Generic.ICollection<SafeDictionaryModify<object,object>>
    // System.Collections.Generic.ICollection<SafeHashSetModify<object>>
    // System.Collections.Generic.ICollection<SafeListModify<DeadClick>>
    // System.Collections.Generic.ICollection<SafeListModify<object>>
    // System.Collections.Generic.ICollection<SpriteData>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<DictionaryType,object>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<byte,object>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<float,UnityEngine.Vector3>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<float,float>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,UnityEngine.Touch>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,UnityEngine.Vector3>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,object>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<long,object>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,LayoutRegisteInfo>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector2Int>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector3>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector3Int>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,byte>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,float>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,int>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,ushort>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<uint,object>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<ulong,object>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<ushort,object>>
    // System.Collections.Generic.ICollection<TextImageLinkArea>
    // System.Collections.Generic.ICollection<UGUIAtlasDebug>
    // System.Collections.Generic.ICollection<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.ICollection<UnityEngine.Rect>
    // System.Collections.Generic.ICollection<UnityEngine.RectInt>
    // System.Collections.Generic.ICollection<UnityEngine.UIVertex>
    // System.Collections.Generic.ICollection<UnityEngine.Vector2>
    // System.Collections.Generic.ICollection<UnityEngine.Vector2Int>
    // System.Collections.Generic.ICollection<UnityEngine.Vector3>
    // System.Collections.Generic.ICollection<UnityEngine.Vector3Int>
    // System.Collections.Generic.ICollection<UnityEngine.Vector4>
    // System.Collections.Generic.ICollection<Vector2UInt>
    // System.Collections.Generic.ICollection<Vector2UShort>
    // System.Collections.Generic.ICollection<byte>
    // System.Collections.Generic.ICollection<double>
    // System.Collections.Generic.ICollection<float>
    // System.Collections.Generic.ICollection<int>
    // System.Collections.Generic.ICollection<long>
    // System.Collections.Generic.ICollection<object>
    // System.Collections.Generic.ICollection<sbyte>
    // System.Collections.Generic.ICollection<short>
    // System.Collections.Generic.ICollection<uint>
    // System.Collections.Generic.ICollection<ulong>
    // System.Collections.Generic.ICollection<ushort>
    // System.Collections.Generic.IComparer<AssetBundleDebug>
    // System.Collections.Generic.IComparer<CheckLayer>
    // System.Collections.Generic.IComparer<DeadClick>
    // System.Collections.Generic.IComparer<FontSizeInfo>
    // System.Collections.Generic.IComparer<KeyPoint>
    // System.Collections.Generic.IComparer<PacketReceiveInfo>
    // System.Collections.Generic.IComparer<PacketSendInfo>
    // System.Collections.Generic.IComparer<ReceivedDataInfo>
    // System.Collections.Generic.IComparer<SafeDictionaryModify<int,object>>
    // System.Collections.Generic.IComparer<SafeDictionaryModify<long,object>>
    // System.Collections.Generic.IComparer<SafeDictionaryModify<object,object>>
    // System.Collections.Generic.IComparer<SafeHashSetModify<object>>
    // System.Collections.Generic.IComparer<SafeListModify<DeadClick>>
    // System.Collections.Generic.IComparer<SafeListModify<object>>
    // System.Collections.Generic.IComparer<SpriteData>
    // System.Collections.Generic.IComparer<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.IComparer<TextImageLinkArea>
    // System.Collections.Generic.IComparer<UGUIAtlasDebug>
    // System.Collections.Generic.IComparer<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.IComparer<UnityEngine.Rect>
    // System.Collections.Generic.IComparer<UnityEngine.RectInt>
    // System.Collections.Generic.IComparer<UnityEngine.UIVertex>
    // System.Collections.Generic.IComparer<UnityEngine.Vector2>
    // System.Collections.Generic.IComparer<UnityEngine.Vector2Int>
    // System.Collections.Generic.IComparer<UnityEngine.Vector3>
    // System.Collections.Generic.IComparer<UnityEngine.Vector3Int>
    // System.Collections.Generic.IComparer<UnityEngine.Vector4>
    // System.Collections.Generic.IComparer<Vector2UInt>
    // System.Collections.Generic.IComparer<Vector2UShort>
    // System.Collections.Generic.IComparer<byte>
    // System.Collections.Generic.IComparer<double>
    // System.Collections.Generic.IComparer<float>
    // System.Collections.Generic.IComparer<int>
    // System.Collections.Generic.IComparer<long>
    // System.Collections.Generic.IComparer<object>
    // System.Collections.Generic.IComparer<sbyte>
    // System.Collections.Generic.IComparer<short>
    // System.Collections.Generic.IComparer<uint>
    // System.Collections.Generic.IComparer<ulong>
    // System.Collections.Generic.IComparer<ushort>
    // System.Collections.Generic.IEnumerable<AssetBundleDebug>
    // System.Collections.Generic.IEnumerable<CheckLayer>
    // System.Collections.Generic.IEnumerable<DeadClick>
    // System.Collections.Generic.IEnumerable<FontSizeInfo>
    // System.Collections.Generic.IEnumerable<KeyPoint>
    // System.Collections.Generic.IEnumerable<PacketReceiveInfo>
    // System.Collections.Generic.IEnumerable<PacketSendInfo>
    // System.Collections.Generic.IEnumerable<ReceivedDataInfo>
    // System.Collections.Generic.IEnumerable<SafeDictionaryModify<int,object>>
    // System.Collections.Generic.IEnumerable<SafeDictionaryModify<long,object>>
    // System.Collections.Generic.IEnumerable<SafeDictionaryModify<object,object>>
    // System.Collections.Generic.IEnumerable<SafeHashSetModify<object>>
    // System.Collections.Generic.IEnumerable<SafeListModify<DeadClick>>
    // System.Collections.Generic.IEnumerable<SafeListModify<object>>
    // System.Collections.Generic.IEnumerable<SpriteData>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<DictionaryType,object>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<byte,object>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<float,UnityEngine.Vector3>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<float,float>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,UnityEngine.Touch>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,UnityEngine.Vector3>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,object>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<long,object>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,LayoutRegisteInfo>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector2Int>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector3>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector3Int>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,byte>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,float>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,int>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,ushort>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<uint,object>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<ulong,object>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<ushort,object>>
    // System.Collections.Generic.IEnumerable<TextImageLinkArea>
    // System.Collections.Generic.IEnumerable<UGUIAtlasDebug>
    // System.Collections.Generic.IEnumerable<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.IEnumerable<UnityEngine.Rect>
    // System.Collections.Generic.IEnumerable<UnityEngine.RectInt>
    // System.Collections.Generic.IEnumerable<UnityEngine.UIVertex>
    // System.Collections.Generic.IEnumerable<UnityEngine.Vector2>
    // System.Collections.Generic.IEnumerable<UnityEngine.Vector2Int>
    // System.Collections.Generic.IEnumerable<UnityEngine.Vector3>
    // System.Collections.Generic.IEnumerable<UnityEngine.Vector3Int>
    // System.Collections.Generic.IEnumerable<UnityEngine.Vector4>
    // System.Collections.Generic.IEnumerable<Vector2UInt>
    // System.Collections.Generic.IEnumerable<Vector2UShort>
    // System.Collections.Generic.IEnumerable<byte>
    // System.Collections.Generic.IEnumerable<double>
    // System.Collections.Generic.IEnumerable<float>
    // System.Collections.Generic.IEnumerable<int>
    // System.Collections.Generic.IEnumerable<long>
    // System.Collections.Generic.IEnumerable<object>
    // System.Collections.Generic.IEnumerable<sbyte>
    // System.Collections.Generic.IEnumerable<short>
    // System.Collections.Generic.IEnumerable<uint>
    // System.Collections.Generic.IEnumerable<ulong>
    // System.Collections.Generic.IEnumerable<ushort>
    // System.Collections.Generic.IEnumerator<AssetBundleDebug>
    // System.Collections.Generic.IEnumerator<CheckLayer>
    // System.Collections.Generic.IEnumerator<DeadClick>
    // System.Collections.Generic.IEnumerator<FontSizeInfo>
    // System.Collections.Generic.IEnumerator<KeyPoint>
    // System.Collections.Generic.IEnumerator<PacketReceiveInfo>
    // System.Collections.Generic.IEnumerator<PacketSendInfo>
    // System.Collections.Generic.IEnumerator<ReceivedDataInfo>
    // System.Collections.Generic.IEnumerator<SafeDictionaryModify<int,object>>
    // System.Collections.Generic.IEnumerator<SafeDictionaryModify<long,object>>
    // System.Collections.Generic.IEnumerator<SafeDictionaryModify<object,object>>
    // System.Collections.Generic.IEnumerator<SafeHashSetModify<object>>
    // System.Collections.Generic.IEnumerator<SafeListModify<DeadClick>>
    // System.Collections.Generic.IEnumerator<SafeListModify<object>>
    // System.Collections.Generic.IEnumerator<SpriteData>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<DictionaryType,object>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<byte,object>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<float,UnityEngine.Vector3>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<float,float>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,UnityEngine.Touch>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,UnityEngine.Vector3>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,object>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<long,object>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,LayoutRegisteInfo>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector2Int>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector3>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector3Int>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,byte>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,float>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,int>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,ushort>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<uint,object>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<ulong,object>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<ushort,object>>
    // System.Collections.Generic.IEnumerator<TextImageLinkArea>
    // System.Collections.Generic.IEnumerator<UGUIAtlasDebug>
    // System.Collections.Generic.IEnumerator<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.IEnumerator<UnityEngine.Rect>
    // System.Collections.Generic.IEnumerator<UnityEngine.RectInt>
    // System.Collections.Generic.IEnumerator<UnityEngine.UIVertex>
    // System.Collections.Generic.IEnumerator<UnityEngine.Vector2>
    // System.Collections.Generic.IEnumerator<UnityEngine.Vector2Int>
    // System.Collections.Generic.IEnumerator<UnityEngine.Vector3>
    // System.Collections.Generic.IEnumerator<UnityEngine.Vector3Int>
    // System.Collections.Generic.IEnumerator<UnityEngine.Vector4>
    // System.Collections.Generic.IEnumerator<Vector2UInt>
    // System.Collections.Generic.IEnumerator<Vector2UShort>
    // System.Collections.Generic.IEnumerator<byte>
    // System.Collections.Generic.IEnumerator<double>
    // System.Collections.Generic.IEnumerator<float>
    // System.Collections.Generic.IEnumerator<int>
    // System.Collections.Generic.IEnumerator<long>
    // System.Collections.Generic.IEnumerator<object>
    // System.Collections.Generic.IEnumerator<sbyte>
    // System.Collections.Generic.IEnumerator<short>
    // System.Collections.Generic.IEnumerator<uint>
    // System.Collections.Generic.IEnumerator<ulong>
    // System.Collections.Generic.IEnumerator<ushort>
    // System.Collections.Generic.IEqualityComparer<DeadClick>
    // System.Collections.Generic.IEqualityComparer<DictionaryType>
    // System.Collections.Generic.IEqualityComparer<UnityEngine.Vector2Int>
    // System.Collections.Generic.IEqualityComparer<byte>
    // System.Collections.Generic.IEqualityComparer<float>
    // System.Collections.Generic.IEqualityComparer<int>
    // System.Collections.Generic.IEqualityComparer<long>
    // System.Collections.Generic.IEqualityComparer<object>
    // System.Collections.Generic.IEqualityComparer<uint>
    // System.Collections.Generic.IEqualityComparer<ulong>
    // System.Collections.Generic.IEqualityComparer<ushort>
    // System.Collections.Generic.IList<AssetBundleDebug>
    // System.Collections.Generic.IList<CheckLayer>
    // System.Collections.Generic.IList<DeadClick>
    // System.Collections.Generic.IList<FontSizeInfo>
    // System.Collections.Generic.IList<KeyPoint>
    // System.Collections.Generic.IList<PacketReceiveInfo>
    // System.Collections.Generic.IList<PacketSendInfo>
    // System.Collections.Generic.IList<ReceivedDataInfo>
    // System.Collections.Generic.IList<SafeDictionaryModify<int,object>>
    // System.Collections.Generic.IList<SafeDictionaryModify<long,object>>
    // System.Collections.Generic.IList<SafeDictionaryModify<object,object>>
    // System.Collections.Generic.IList<SafeHashSetModify<object>>
    // System.Collections.Generic.IList<SafeListModify<DeadClick>>
    // System.Collections.Generic.IList<SafeListModify<object>>
    // System.Collections.Generic.IList<SpriteData>
    // System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<float,UnityEngine.Vector3>>
    // System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<float,float>>
    // System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<ushort,object>>
    // System.Collections.Generic.IList<TextImageLinkArea>
    // System.Collections.Generic.IList<UGUIAtlasDebug>
    // System.Collections.Generic.IList<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.IList<UnityEngine.Rect>
    // System.Collections.Generic.IList<UnityEngine.RectInt>
    // System.Collections.Generic.IList<UnityEngine.UILineInfo>
    // System.Collections.Generic.IList<UnityEngine.UIVertex>
    // System.Collections.Generic.IList<UnityEngine.Vector2>
    // System.Collections.Generic.IList<UnityEngine.Vector2Int>
    // System.Collections.Generic.IList<UnityEngine.Vector3>
    // System.Collections.Generic.IList<UnityEngine.Vector3Int>
    // System.Collections.Generic.IList<UnityEngine.Vector4>
    // System.Collections.Generic.IList<Vector2UInt>
    // System.Collections.Generic.IList<Vector2UShort>
    // System.Collections.Generic.IList<byte>
    // System.Collections.Generic.IList<double>
    // System.Collections.Generic.IList<float>
    // System.Collections.Generic.IList<int>
    // System.Collections.Generic.IList<long>
    // System.Collections.Generic.IList<object>
    // System.Collections.Generic.IList<sbyte>
    // System.Collections.Generic.IList<short>
    // System.Collections.Generic.IList<uint>
    // System.Collections.Generic.IList<ulong>
    // System.Collections.Generic.IList<ushort>
    // System.Collections.Generic.KeyValuePair<DictionaryType,object>
    // System.Collections.Generic.KeyValuePair<byte,object>
    // System.Collections.Generic.KeyValuePair<float,UnityEngine.Vector3>
    // System.Collections.Generic.KeyValuePair<float,float>
    // System.Collections.Generic.KeyValuePair<int,UnityEngine.Touch>
    // System.Collections.Generic.KeyValuePair<int,UnityEngine.Vector3>
    // System.Collections.Generic.KeyValuePair<int,int>
    // System.Collections.Generic.KeyValuePair<int,object>
    // System.Collections.Generic.KeyValuePair<long,object>
    // System.Collections.Generic.KeyValuePair<object,LayoutRegisteInfo>
    // System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector2Int>
    // System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector3>
    // System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector3Int>
    // System.Collections.Generic.KeyValuePair<object,byte>
    // System.Collections.Generic.KeyValuePair<object,float>
    // System.Collections.Generic.KeyValuePair<object,int>
    // System.Collections.Generic.KeyValuePair<object,object>
    // System.Collections.Generic.KeyValuePair<object,ushort>
    // System.Collections.Generic.KeyValuePair<uint,object>
    // System.Collections.Generic.KeyValuePair<ulong,object>
    // System.Collections.Generic.KeyValuePair<ushort,object>
    // System.Collections.Generic.List.Enumerator<AssetBundleDebug>
    // System.Collections.Generic.List.Enumerator<CheckLayer>
    // System.Collections.Generic.List.Enumerator<DeadClick>
    // System.Collections.Generic.List.Enumerator<FontSizeInfo>
    // System.Collections.Generic.List.Enumerator<KeyPoint>
    // System.Collections.Generic.List.Enumerator<PacketReceiveInfo>
    // System.Collections.Generic.List.Enumerator<PacketSendInfo>
    // System.Collections.Generic.List.Enumerator<ReceivedDataInfo>
    // System.Collections.Generic.List.Enumerator<SafeDictionaryModify<int,object>>
    // System.Collections.Generic.List.Enumerator<SafeDictionaryModify<long,object>>
    // System.Collections.Generic.List.Enumerator<SafeDictionaryModify<object,object>>
    // System.Collections.Generic.List.Enumerator<SafeHashSetModify<object>>
    // System.Collections.Generic.List.Enumerator<SafeListModify<DeadClick>>
    // System.Collections.Generic.List.Enumerator<SafeListModify<object>>
    // System.Collections.Generic.List.Enumerator<SpriteData>
    // System.Collections.Generic.List.Enumerator<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.List.Enumerator<TextImageLinkArea>
    // System.Collections.Generic.List.Enumerator<UGUIAtlasDebug>
    // System.Collections.Generic.List.Enumerator<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.List.Enumerator<UnityEngine.Rect>
    // System.Collections.Generic.List.Enumerator<UnityEngine.RectInt>
    // System.Collections.Generic.List.Enumerator<UnityEngine.UIVertex>
    // System.Collections.Generic.List.Enumerator<UnityEngine.Vector2>
    // System.Collections.Generic.List.Enumerator<UnityEngine.Vector2Int>
    // System.Collections.Generic.List.Enumerator<UnityEngine.Vector3>
    // System.Collections.Generic.List.Enumerator<UnityEngine.Vector3Int>
    // System.Collections.Generic.List.Enumerator<UnityEngine.Vector4>
    // System.Collections.Generic.List.Enumerator<Vector2UInt>
    // System.Collections.Generic.List.Enumerator<Vector2UShort>
    // System.Collections.Generic.List.Enumerator<byte>
    // System.Collections.Generic.List.Enumerator<double>
    // System.Collections.Generic.List.Enumerator<float>
    // System.Collections.Generic.List.Enumerator<int>
    // System.Collections.Generic.List.Enumerator<long>
    // System.Collections.Generic.List.Enumerator<object>
    // System.Collections.Generic.List.Enumerator<sbyte>
    // System.Collections.Generic.List.Enumerator<short>
    // System.Collections.Generic.List.Enumerator<uint>
    // System.Collections.Generic.List.Enumerator<ulong>
    // System.Collections.Generic.List.Enumerator<ushort>
    // System.Collections.Generic.List<AssetBundleDebug>
    // System.Collections.Generic.List<CheckLayer>
    // System.Collections.Generic.List<DeadClick>
    // System.Collections.Generic.List<FontSizeInfo>
    // System.Collections.Generic.List<KeyPoint>
    // System.Collections.Generic.List<PacketReceiveInfo>
    // System.Collections.Generic.List<PacketSendInfo>
    // System.Collections.Generic.List<ReceivedDataInfo>
    // System.Collections.Generic.List<SafeDictionaryModify<int,object>>
    // System.Collections.Generic.List<SafeDictionaryModify<long,object>>
    // System.Collections.Generic.List<SafeDictionaryModify<object,object>>
    // System.Collections.Generic.List<SafeHashSetModify<object>>
    // System.Collections.Generic.List<SafeListModify<DeadClick>>
    // System.Collections.Generic.List<SafeListModify<object>>
    // System.Collections.Generic.List<SpriteData>
    // System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.List<TextImageLinkArea>
    // System.Collections.Generic.List<UGUIAtlasDebug>
    // System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.List<UnityEngine.Rect>
    // System.Collections.Generic.List<UnityEngine.RectInt>
    // System.Collections.Generic.List<UnityEngine.UIVertex>
    // System.Collections.Generic.List<UnityEngine.Vector2>
    // System.Collections.Generic.List<UnityEngine.Vector2Int>
    // System.Collections.Generic.List<UnityEngine.Vector3>
    // System.Collections.Generic.List<UnityEngine.Vector3Int>
    // System.Collections.Generic.List<UnityEngine.Vector4>
    // System.Collections.Generic.List<Vector2UInt>
    // System.Collections.Generic.List<Vector2UShort>
    // System.Collections.Generic.List<byte>
    // System.Collections.Generic.List<double>
    // System.Collections.Generic.List<float>
    // System.Collections.Generic.List<int>
    // System.Collections.Generic.List<long>
    // System.Collections.Generic.List<object>
    // System.Collections.Generic.List<sbyte>
    // System.Collections.Generic.List<short>
    // System.Collections.Generic.List<uint>
    // System.Collections.Generic.List<ulong>
    // System.Collections.Generic.List<ushort>
    // System.Collections.Generic.ObjectComparer<AssetBundleDebug>
    // System.Collections.Generic.ObjectComparer<CheckLayer>
    // System.Collections.Generic.ObjectComparer<DeadClick>
    // System.Collections.Generic.ObjectComparer<FontSizeInfo>
    // System.Collections.Generic.ObjectComparer<KeyPoint>
    // System.Collections.Generic.ObjectComparer<PacketReceiveInfo>
    // System.Collections.Generic.ObjectComparer<PacketSendInfo>
    // System.Collections.Generic.ObjectComparer<ReceivedDataInfo>
    // System.Collections.Generic.ObjectComparer<SafeDictionaryModify<int,object>>
    // System.Collections.Generic.ObjectComparer<SafeDictionaryModify<long,object>>
    // System.Collections.Generic.ObjectComparer<SafeDictionaryModify<object,object>>
    // System.Collections.Generic.ObjectComparer<SafeHashSetModify<object>>
    // System.Collections.Generic.ObjectComparer<SafeListModify<DeadClick>>
    // System.Collections.Generic.ObjectComparer<SafeListModify<object>>
    // System.Collections.Generic.ObjectComparer<SpriteData>
    // System.Collections.Generic.ObjectComparer<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.ObjectComparer<TextImageLinkArea>
    // System.Collections.Generic.ObjectComparer<UGUIAtlasDebug>
    // System.Collections.Generic.ObjectComparer<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.ObjectComparer<UnityEngine.Rect>
    // System.Collections.Generic.ObjectComparer<UnityEngine.RectInt>
    // System.Collections.Generic.ObjectComparer<UnityEngine.UIVertex>
    // System.Collections.Generic.ObjectComparer<UnityEngine.Vector2>
    // System.Collections.Generic.ObjectComparer<UnityEngine.Vector2Int>
    // System.Collections.Generic.ObjectComparer<UnityEngine.Vector3>
    // System.Collections.Generic.ObjectComparer<UnityEngine.Vector3Int>
    // System.Collections.Generic.ObjectComparer<UnityEngine.Vector4>
    // System.Collections.Generic.ObjectComparer<Vector2UInt>
    // System.Collections.Generic.ObjectComparer<Vector2UShort>
    // System.Collections.Generic.ObjectComparer<byte>
    // System.Collections.Generic.ObjectComparer<double>
    // System.Collections.Generic.ObjectComparer<float>
    // System.Collections.Generic.ObjectComparer<int>
    // System.Collections.Generic.ObjectComparer<long>
    // System.Collections.Generic.ObjectComparer<object>
    // System.Collections.Generic.ObjectComparer<sbyte>
    // System.Collections.Generic.ObjectComparer<short>
    // System.Collections.Generic.ObjectComparer<uint>
    // System.Collections.Generic.ObjectComparer<ulong>
    // System.Collections.Generic.ObjectComparer<ushort>
    // System.Collections.Generic.ObjectEqualityComparer<DeadClick>
    // System.Collections.Generic.ObjectEqualityComparer<DictionaryType>
    // System.Collections.Generic.ObjectEqualityComparer<LayoutRegisteInfo>
    // System.Collections.Generic.ObjectEqualityComparer<UnityEngine.Touch>
    // System.Collections.Generic.ObjectEqualityComparer<UnityEngine.Vector2Int>
    // System.Collections.Generic.ObjectEqualityComparer<UnityEngine.Vector3>
    // System.Collections.Generic.ObjectEqualityComparer<UnityEngine.Vector3Int>
    // System.Collections.Generic.ObjectEqualityComparer<byte>
    // System.Collections.Generic.ObjectEqualityComparer<float>
    // System.Collections.Generic.ObjectEqualityComparer<int>
    // System.Collections.Generic.ObjectEqualityComparer<long>
    // System.Collections.Generic.ObjectEqualityComparer<object>
    // System.Collections.Generic.ObjectEqualityComparer<uint>
    // System.Collections.Generic.ObjectEqualityComparer<ulong>
    // System.Collections.Generic.ObjectEqualityComparer<ushort>
    // System.Collections.Generic.Queue.Enumerator<PacketReceiveInfo>
    // System.Collections.Generic.Queue.Enumerator<PacketSendInfo>
    // System.Collections.Generic.Queue.Enumerator<PrefabPool.AsyncRequest>
    // System.Collections.Generic.Queue.Enumerator<System.ValueTuple<object,long>>
    // System.Collections.Generic.Queue.Enumerator<object>
    // System.Collections.Generic.Queue<PacketReceiveInfo>
    // System.Collections.Generic.Queue<PacketSendInfo>
    // System.Collections.Generic.Queue<PrefabPool.AsyncRequest>
    // System.Collections.Generic.Queue<System.ValueTuple<object,long>>
    // System.Collections.Generic.Queue<object>
    // System.Collections.Generic.Stack.Enumerator<object>
    // System.Collections.Generic.Stack<object>
    // System.Collections.ObjectModel.ReadOnlyCollection<AssetBundleDebug>
    // System.Collections.ObjectModel.ReadOnlyCollection<CheckLayer>
    // System.Collections.ObjectModel.ReadOnlyCollection<DeadClick>
    // System.Collections.ObjectModel.ReadOnlyCollection<FontSizeInfo>
    // System.Collections.ObjectModel.ReadOnlyCollection<KeyPoint>
    // System.Collections.ObjectModel.ReadOnlyCollection<PacketReceiveInfo>
    // System.Collections.ObjectModel.ReadOnlyCollection<PacketSendInfo>
    // System.Collections.ObjectModel.ReadOnlyCollection<ReceivedDataInfo>
    // System.Collections.ObjectModel.ReadOnlyCollection<SafeDictionaryModify<int,object>>
    // System.Collections.ObjectModel.ReadOnlyCollection<SafeDictionaryModify<long,object>>
    // System.Collections.ObjectModel.ReadOnlyCollection<SafeDictionaryModify<object,object>>
    // System.Collections.ObjectModel.ReadOnlyCollection<SafeHashSetModify<object>>
    // System.Collections.ObjectModel.ReadOnlyCollection<SafeListModify<DeadClick>>
    // System.Collections.ObjectModel.ReadOnlyCollection<SafeListModify<object>>
    // System.Collections.ObjectModel.ReadOnlyCollection<SpriteData>
    // System.Collections.ObjectModel.ReadOnlyCollection<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.ObjectModel.ReadOnlyCollection<TextImageLinkArea>
    // System.Collections.ObjectModel.ReadOnlyCollection<UGUIAtlasDebug>
    // System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Rect>
    // System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.RectInt>
    // System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.UIVertex>
    // System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Vector2>
    // System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Vector2Int>
    // System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Vector3>
    // System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Vector3Int>
    // System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Vector4>
    // System.Collections.ObjectModel.ReadOnlyCollection<Vector2UInt>
    // System.Collections.ObjectModel.ReadOnlyCollection<Vector2UShort>
    // System.Collections.ObjectModel.ReadOnlyCollection<byte>
    // System.Collections.ObjectModel.ReadOnlyCollection<double>
    // System.Collections.ObjectModel.ReadOnlyCollection<float>
    // System.Collections.ObjectModel.ReadOnlyCollection<int>
    // System.Collections.ObjectModel.ReadOnlyCollection<long>
    // System.Collections.ObjectModel.ReadOnlyCollection<object>
    // System.Collections.ObjectModel.ReadOnlyCollection<sbyte>
    // System.Collections.ObjectModel.ReadOnlyCollection<short>
    // System.Collections.ObjectModel.ReadOnlyCollection<uint>
    // System.Collections.ObjectModel.ReadOnlyCollection<ulong>
    // System.Collections.ObjectModel.ReadOnlyCollection<ushort>
    // System.Comparison<AssetBundleDebug>
    // System.Comparison<CheckLayer>
    // System.Comparison<DeadClick>
    // System.Comparison<FontSizeInfo>
    // System.Comparison<KeyPoint>
    // System.Comparison<PacketReceiveInfo>
    // System.Comparison<PacketSendInfo>
    // System.Comparison<ReceivedDataInfo>
    // System.Comparison<SafeDictionaryModify<int,object>>
    // System.Comparison<SafeDictionaryModify<long,object>>
    // System.Comparison<SafeDictionaryModify<object,object>>
    // System.Comparison<SafeHashSetModify<object>>
    // System.Comparison<SafeListModify<DeadClick>>
    // System.Comparison<SafeListModify<object>>
    // System.Comparison<SpriteData>
    // System.Comparison<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Comparison<TextImageLinkArea>
    // System.Comparison<UGUIAtlasDebug>
    // System.Comparison<UnityEngine.EventSystems.RaycastResult>
    // System.Comparison<UnityEngine.Rect>
    // System.Comparison<UnityEngine.RectInt>
    // System.Comparison<UnityEngine.UIVertex>
    // System.Comparison<UnityEngine.Vector2>
    // System.Comparison<UnityEngine.Vector2Int>
    // System.Comparison<UnityEngine.Vector3>
    // System.Comparison<UnityEngine.Vector3Int>
    // System.Comparison<UnityEngine.Vector4>
    // System.Comparison<Vector2UInt>
    // System.Comparison<Vector2UShort>
    // System.Comparison<byte>
    // System.Comparison<double>
    // System.Comparison<float>
    // System.Comparison<int>
    // System.Comparison<long>
    // System.Comparison<object>
    // System.Comparison<sbyte>
    // System.Comparison<short>
    // System.Comparison<uint>
    // System.Comparison<ulong>
    // System.Comparison<ushort>
    // System.Func<object,object,object>
    // System.Func<object,object>
    // System.Func<object>
    // System.IComparable<object>
    // System.IEquatable<Complex>
    // System.IEquatable<DictionaryType>
    // System.IEquatable<MostSafeFloat>
    // System.IEquatable<MostSafeInt>
    // System.IEquatable<MostSafeLong>
    // System.IEquatable<Point>
    // System.IEquatable<SafeFloat>
    // System.IEquatable<SafeInt>
    // System.IEquatable<SafeLong>
    // System.IEquatable<Vector2IntMy>
    // System.IEquatable<Vector2Short>
    // System.IEquatable<Vector2UInt>
    // System.IEquatable<Vector2UShort>
    // System.IEquatable<Vector4Int>
    // System.IEquatable<object>
    // System.Nullable<System.DateTime>
    // System.Nullable<int>
    // System.Nullable<ushort>
    // System.Predicate<AssetBundleDebug>
    // System.Predicate<CheckLayer>
    // System.Predicate<DeadClick>
    // System.Predicate<FontSizeInfo>
    // System.Predicate<KeyPoint>
    // System.Predicate<PacketReceiveInfo>
    // System.Predicate<PacketSendInfo>
    // System.Predicate<ReceivedDataInfo>
    // System.Predicate<SafeDictionaryModify<int,object>>
    // System.Predicate<SafeDictionaryModify<long,object>>
    // System.Predicate<SafeDictionaryModify<object,object>>
    // System.Predicate<SafeHashSetModify<object>>
    // System.Predicate<SafeListModify<DeadClick>>
    // System.Predicate<SafeListModify<object>>
    // System.Predicate<SpriteData>
    // System.Predicate<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Predicate<TextImageLinkArea>
    // System.Predicate<UGUIAtlasDebug>
    // System.Predicate<UnityEngine.EventSystems.RaycastResult>
    // System.Predicate<UnityEngine.Rect>
    // System.Predicate<UnityEngine.RectInt>
    // System.Predicate<UnityEngine.UIVertex>
    // System.Predicate<UnityEngine.Vector2>
    // System.Predicate<UnityEngine.Vector2Int>
    // System.Predicate<UnityEngine.Vector3>
    // System.Predicate<UnityEngine.Vector3Int>
    // System.Predicate<UnityEngine.Vector4>
    // System.Predicate<Vector2UInt>
    // System.Predicate<Vector2UShort>
    // System.Predicate<byte>
    // System.Predicate<double>
    // System.Predicate<float>
    // System.Predicate<int>
    // System.Predicate<long>
    // System.Predicate<object>
    // System.Predicate<sbyte>
    // System.Predicate<short>
    // System.Predicate<uint>
    // System.Predicate<ulong>
    // System.Predicate<ushort>
    // System.ReadOnlySpan.Enumerator<UnityEngine.Vector3>
    // System.ReadOnlySpan.Enumerator<UnityEngine.jvalue>
    // System.ReadOnlySpan.Enumerator<byte>
    // System.ReadOnlySpan.Enumerator<double>
    // System.ReadOnlySpan.Enumerator<float>
    // System.ReadOnlySpan.Enumerator<int>
    // System.ReadOnlySpan.Enumerator<long>
    // System.ReadOnlySpan.Enumerator<object>
    // System.ReadOnlySpan.Enumerator<sbyte>
    // System.ReadOnlySpan.Enumerator<short>
    // System.ReadOnlySpan.Enumerator<uint>
    // System.ReadOnlySpan.Enumerator<ulong>
    // System.ReadOnlySpan.Enumerator<ushort>
    // System.ReadOnlySpan<UnityEngine.Vector3>
    // System.ReadOnlySpan<UnityEngine.jvalue>
    // System.ReadOnlySpan<byte>
    // System.ReadOnlySpan<double>
    // System.ReadOnlySpan<float>
    // System.ReadOnlySpan<int>
    // System.ReadOnlySpan<long>
    // System.ReadOnlySpan<object>
    // System.ReadOnlySpan<sbyte>
    // System.ReadOnlySpan<short>
    // System.ReadOnlySpan<uint>
    // System.ReadOnlySpan<ulong>
    // System.ReadOnlySpan<ushort>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<object>
    // System.Runtime.CompilerServices.TaskAwaiter<object>
    // System.Span.Enumerator<UnityEngine.Vector3>
    // System.Span.Enumerator<UnityEngine.jvalue>
    // System.Span.Enumerator<byte>
    // System.Span.Enumerator<double>
    // System.Span.Enumerator<float>
    // System.Span.Enumerator<int>
    // System.Span.Enumerator<long>
    // System.Span.Enumerator<object>
    // System.Span.Enumerator<sbyte>
    // System.Span.Enumerator<short>
    // System.Span.Enumerator<uint>
    // System.Span.Enumerator<ulong>
    // System.Span.Enumerator<ushort>
    // System.Span<UnityEngine.Vector3>
    // System.Span<UnityEngine.jvalue>
    // System.Span<byte>
    // System.Span<double>
    // System.Span<float>
    // System.Span<int>
    // System.Span<long>
    // System.Span<object>
    // System.Span<sbyte>
    // System.Span<short>
    // System.Span<uint>
    // System.Span<ulong>
    // System.Span<ushort>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<object>
    // System.Threading.Tasks.Task<object>
    // System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<object>
    // System.Threading.Tasks.TaskFactory<object>
    // System.ValueTuple<object,long>
    // UnityEngine.EventSystems.ExecuteEvents.EventFunction<object>
    // UnityEngine.Events.InvokableCall<object>
    // UnityEngine.Events.UnityAction<object>
    // UnityEngine.Events.UnityEvent<object>
    // UnityEngine.Pool.CollectionPool.<>c<object,object>
    // UnityEngine.Pool.CollectionPool<object,object>
    // }}

    public void RefMethods()
    {
        // System.Void FrameBaseUtility.destroyComponent<object>(UnityEngine.GameObject)
        // System.Void FrameBaseUtility.destroyUnityObject<object>(object&,bool,bool)
        // bool FrameBaseUtility.getOrAddComponent<object>(UnityEngine.GameObject,object&)
        // object FrameBaseUtility.getOrAddComponent<object>(UnityEngine.GameObject)
        // object FrameBaseUtility.loadAssetAtPath<object>(string)
        // object Newtonsoft.Json.JsonConvert.DeserializeObject<object>(string)
        // object Newtonsoft.Json.JsonConvert.DeserializeObject<object>(string,Newtonsoft.Json.JsonSerializerSettings)
        // object System.Activator.CreateInstance<object>()
        // object[] System.Array.Empty<object>()
        // System.Void System.Array.Fill<UnityEngine.Vector3>(UnityEngine.Vector3[],UnityEngine.Vector3)
        // System.Void System.Array.Fill<byte>(byte[],byte)
        // System.Void System.Array.Fill<float>(float[],float)
        // System.Void System.Array.Fill<int>(int[],int)
        // System.Void System.Array.Fill<object>(object[],object)
        // System.Void System.Array.Resize<InterfaceDetails>(InterfaceDetails[]&,int)
        // System.Void System.Array.Sort<object>(object[])
        // System.Void System.Array.Sort<object>(object[],System.Comparison<object>)
        // System.Void System.Array.Sort<object>(object[],int,int,System.Collections.Generic.IComparer<object>)
        // System.Collections.Generic.KeyValuePair<float,UnityEngine.Vector3> System.Linq.Enumerable.First<System.Collections.Generic.KeyValuePair<float,UnityEngine.Vector3>>(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<float,UnityEngine.Vector3>>)
        // System.Collections.Generic.KeyValuePair<float,float> System.Linq.Enumerable.First<System.Collections.Generic.KeyValuePair<float,float>>(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<float,float>>)
        // System.Collections.Generic.KeyValuePair<object,object> System.Linq.Enumerable.First<System.Collections.Generic.KeyValuePair<object,object>>(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,object>>)
        // System.Collections.Generic.KeyValuePair<ushort,object> System.Linq.Enumerable.First<System.Collections.Generic.KeyValuePair<ushort,object>>(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<ushort,object>>)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,NetConnectWebSocket.<clearSocket>d__32>(System.Runtime.CompilerServices.TaskAwaiter&,NetConnectWebSocket.<clearSocket>d__32&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,NetConnectWebSocket.<doSend>d__37>(System.Runtime.CompilerServices.TaskAwaiter&,NetConnectWebSocket.<doSend>d__37&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,NetConnectWebSocket.<startConnect>d__25>(System.Runtime.CompilerServices.TaskAwaiter&,NetConnectWebSocket.<startConnect>d__25&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,NetConnectWebSocketWebGL.<clearSocket>d__29>(System.Runtime.CompilerServices.TaskAwaiter&,NetConnectWebSocketWebGL.<clearSocket>d__29&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,NetConnectWebSocketWebGL.<doSend>d__33>(System.Runtime.CompilerServices.TaskAwaiter&,NetConnectWebSocketWebGL.<doSend>d__33&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,NetConnectWebSocketWebGL.<startConnect>d__22>(System.Runtime.CompilerServices.TaskAwaiter&,NetConnectWebSocketWebGL.<startConnect>d__22&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,HttpUtility.<httpRequestAsync>d__39>(System.Runtime.CompilerServices.TaskAwaiter<object>&,HttpUtility.<httpRequestAsync>d__39&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,NetConnectWebSocket.<receiveThread>d__38>(System.Runtime.CompilerServices.TaskAwaiter<object>&,NetConnectWebSocket.<receiveThread>d__38&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<HttpUtility.<httpRequestAsync>d__39>(HttpUtility.<httpRequestAsync>d__39&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<NetConnectWebSocket.<clearSocket>d__32>(NetConnectWebSocket.<clearSocket>d__32&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<NetConnectWebSocket.<doSend>d__37>(NetConnectWebSocket.<doSend>d__37&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<NetConnectWebSocket.<receiveThread>d__38>(NetConnectWebSocket.<receiveThread>d__38&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<NetConnectWebSocket.<startConnect>d__25>(NetConnectWebSocket.<startConnect>d__25&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<NetConnectWebSocketWebGL.<clearSocket>d__29>(NetConnectWebSocketWebGL.<clearSocket>d__29&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<NetConnectWebSocketWebGL.<doSend>d__33>(NetConnectWebSocketWebGL.<doSend>d__33&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<NetConnectWebSocketWebGL.<startConnect>d__22>(NetConnectWebSocketWebGL.<startConnect>d__22&)
        // int System.Runtime.InteropServices.Marshal.SizeOf<SP_DEVICE_INTERFACE_DATA>(SP_DEVICE_INTERFACE_DATA)
        // int System.Runtime.InteropServices.Marshal.SizeOf<SP_DEVICE_INTERFACE_DETAIL_DATA>(SP_DEVICE_INTERFACE_DETAIL_DATA)
        // int System.Runtime.InteropServices.Marshal.SizeOf<SP_DEVINFO_DATA>(SP_DEVINFO_DATA)
        // int System.Runtime.InteropServices.Marshal.SizeOf<STARTUPINFO>()
        // int Unity.Collections.LowLevel.Unsafe.UnsafeUtility.SizeOf<SpriteVertex>()
        // byte UnityEngine.AndroidJNIHelper.ConvertFromJNIArray<byte>(System.IntPtr)
        // int UnityEngine.AndroidJNIHelper.ConvertFromJNIArray<int>(System.IntPtr)
        // object UnityEngine.AndroidJNIHelper.ConvertFromJNIArray<object>(System.IntPtr)
        // System.IntPtr UnityEngine.AndroidJNIHelper.GetFieldID<object>(System.IntPtr,string,bool)
        // System.IntPtr UnityEngine.AndroidJNIHelper.GetMethodID<byte>(System.IntPtr,string,object[],bool)
        // System.IntPtr UnityEngine.AndroidJNIHelper.GetMethodID<int>(System.IntPtr,string,object[],bool)
        // System.IntPtr UnityEngine.AndroidJNIHelper.GetMethodID<object>(System.IntPtr,string,object[],bool)
        // byte UnityEngine.AndroidJavaObject.Call<byte>(string,object[])
        // int UnityEngine.AndroidJavaObject.Call<int>(string,object[])
        // object UnityEngine.AndroidJavaObject.Call<object>(string,object[])
        // byte UnityEngine.AndroidJavaObject.CallStatic<byte>(string,object[])
        // int UnityEngine.AndroidJavaObject.CallStatic<int>(string,object[])
        // object UnityEngine.AndroidJavaObject.CallStatic<object>(string,object[])
        // byte UnityEngine.AndroidJavaObject.FromJavaArrayDeleteLocalRef<byte>(System.IntPtr)
        // int UnityEngine.AndroidJavaObject.FromJavaArrayDeleteLocalRef<int>(System.IntPtr)
        // object UnityEngine.AndroidJavaObject.FromJavaArrayDeleteLocalRef<object>(System.IntPtr)
        // object UnityEngine.AndroidJavaObject.Get<object>(string)
        // object UnityEngine.AndroidJavaObject.GetStatic<object>(string)
        // byte UnityEngine.AndroidJavaObject._Call<byte>(System.IntPtr,object[])
        // byte UnityEngine.AndroidJavaObject._Call<byte>(string,object[])
        // int UnityEngine.AndroidJavaObject._Call<int>(System.IntPtr,object[])
        // int UnityEngine.AndroidJavaObject._Call<int>(string,object[])
        // object UnityEngine.AndroidJavaObject._Call<object>(System.IntPtr,object[])
        // object UnityEngine.AndroidJavaObject._Call<object>(string,object[])
        // byte UnityEngine.AndroidJavaObject._CallStatic<byte>(System.IntPtr,object[])
        // byte UnityEngine.AndroidJavaObject._CallStatic<byte>(string,object[])
        // int UnityEngine.AndroidJavaObject._CallStatic<int>(System.IntPtr,object[])
        // int UnityEngine.AndroidJavaObject._CallStatic<int>(string,object[])
        // object UnityEngine.AndroidJavaObject._CallStatic<object>(System.IntPtr,object[])
        // object UnityEngine.AndroidJavaObject._CallStatic<object>(string,object[])
        // object UnityEngine.AndroidJavaObject._Get<object>(System.IntPtr)
        // object UnityEngine.AndroidJavaObject._Get<object>(string)
        // object UnityEngine.AndroidJavaObject._GetStatic<object>(System.IntPtr)
        // object UnityEngine.AndroidJavaObject._GetStatic<object>(string)
        // object UnityEngine.Animator.GetBehaviour<object>()
        // System.Void UnityEngine.Camera.SubmitRenderRequest<object>(object)
        // object UnityEngine.Component.GetComponent<object>()
        // System.Void UnityEngine.Component.GetComponentsInChildren<object>(System.Collections.Generic.List<object>)
        // System.Void UnityEngine.Component.GetComponentsInChildren<object>(bool,System.Collections.Generic.List<object>)
        // bool UnityEngine.Component.TryGetComponent<object>(object&)
        // bool UnityEngine.EventSystems.ExecuteEvents.Execute<object>(UnityEngine.GameObject,UnityEngine.EventSystems.BaseEventData,UnityEngine.EventSystems.ExecuteEvents.EventFunction<object>)
        // System.Void UnityEngine.EventSystems.ExecuteEvents.GetEventList<object>(UnityEngine.GameObject,System.Collections.Generic.IList<UnityEngine.EventSystems.IEventSystemHandler>)
        // bool UnityEngine.EventSystems.ExecuteEvents.ShouldSendToComponent<object>(UnityEngine.Component)
        // object UnityEngine.GameObject.AddComponent<object>()
        // object UnityEngine.GameObject.GetComponent<object>()
        // object UnityEngine.GameObject.GetComponentInChildren<object>()
        // object UnityEngine.GameObject.GetComponentInChildren<object>(bool)
        // System.Void UnityEngine.GameObject.GetComponents<object>(System.Collections.Generic.List<object>)
        // object[] UnityEngine.GameObject.GetComponents<object>()
        // System.Void UnityEngine.GameObject.GetComponentsInChildren<object>(System.Collections.Generic.List<object>)
        // System.Void UnityEngine.GameObject.GetComponentsInChildren<object>(bool,System.Collections.Generic.List<object>)
        // object[] UnityEngine.GameObject.GetComponentsInChildren<object>()
        // object[] UnityEngine.GameObject.GetComponentsInChildren<object>(bool)
        // bool UnityEngine.GameObject.TryGetComponent<object>(object&)
        // System.Void UnityEngine.Mesh.SetVertexBufferData<SpriteVertex>(SpriteVertex[],int,int,int,int,UnityEngine.Rendering.MeshUpdateFlags)
        // object UnityEngine.Object.Instantiate<object>(object)
        // bool UnityEngine.Rendering.RenderPipeline.IsRenderRequestSupported<object>(UnityEngine.Camera,object)
        // System.Void UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest<object>(UnityEngine.Camera,object)
        // bool UnityEngine.Rendering.RenderPipeline.SupportsRenderRequest<object>(UnityEngine.Camera,object)
        // UnityEngine.ResourceRequest UnityEngine.Resources.LoadAsync<object>(string)
        // byte UnityEngine._AndroidJNIHelper.ConvertFromJNIArray<byte>(System.IntPtr)
        // int UnityEngine._AndroidJNIHelper.ConvertFromJNIArray<int>(System.IntPtr)
        // object UnityEngine._AndroidJNIHelper.ConvertFromJNIArray<object>(System.IntPtr)
        // System.IntPtr UnityEngine._AndroidJNIHelper.GetFieldID<object>(System.IntPtr,string,bool)
        // System.IntPtr UnityEngine._AndroidJNIHelper.GetMethodID<byte>(System.IntPtr,string,object[],bool)
        // System.IntPtr UnityEngine._AndroidJNIHelper.GetMethodID<int>(System.IntPtr,string,object[],bool)
        // System.IntPtr UnityEngine._AndroidJNIHelper.GetMethodID<object>(System.IntPtr,string,object[],bool)
        // string UnityEngine._AndroidJNIHelper.GetSignature<byte>(object[])
        // string UnityEngine._AndroidJNIHelper.GetSignature<int>(object[])
        // string UnityEngine._AndroidJNIHelper.GetSignature<object>(object[])
    }
}
