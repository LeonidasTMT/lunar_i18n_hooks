public class ConversationUIRectXController : MonoBehaviour // TypeDefIndex: 1694
{
	// Fields
	[SerializeField]
	private RectTransform conversationRect; // 0x20
	[Tooltip("ワールド座標をスクリーンに投影する基準（キャラの頭など）")]
	[SerializeField]
	private Transform characterAnchor; // 0x28
	[SerializeField]
	[Tooltip("未設定時は Camera.main")]
	private Camera worldCamera; // 0x30
	[Tooltip("スクリーン座標での X 距離（会話UIのX − キャラ基準のスクリーンX）。ピクセル。マイナスでキャラより左")]
	[SerializeField]
	private float screenOffsetX; // 0x38
	[Tooltip("平面ディスプレイ時の補正基準解像度（横）")]
	[SerializeField]
	private float flatBaseWidth; // 0x3C
	[Tooltip("平面ディスプレイ時の補正基準解像度（縦）")]
	[SerializeField]
	private float flatBaseHeight; // 0x40
	[Tooltip("UI width in screen pixels for clamp; pivot is horizontal center. 0 = no clamp.")]
	[SerializeField]
	private float uiWidthScreenPixels; // 0x44
	[Header("XR（ワールドスペース）")]
	[Tooltip("前方向: アンカー→カメラ か 親のローカル軸。ParentLocal ではカメラ不要")]
	[SerializeField]
	private XrPlacementForwardMode xrPlacementForwardMode; // 0x48
	[Tooltip("AnchorToXrCamera のみ必須（HMD 等）。worldCamera とは別指定")]
	[SerializeField]
	private Camera xrCamera; // 0x50
	[SerializeField]
	[Tooltip("ParentLocal: 前へ進める量（親のローカル +Z）。AnchorToXrCamera: アンカー→カメラ方向へ")]
	private float xrForwardDistance; // 0x58
	[Tooltip("AnchorToXrCamera: ワールド上方向。ParentLocal: 親のローカル +Y")]
	[SerializeField]
	private float xrHeightOffset; // 0x5C
	[SerializeField]
	[Tooltip("ParentLocal 時: 前・横・高さの基準となる親。未設定は conversationRect の親")]
	private Transform xrPlacementParent; // 0x60
	[Tooltip("screenOffsetX を横方向ワールドオフセットへ換算する係数（メートル/ピクセル）")]
	[SerializeField]
	private float xrMetersPerScreenPixel; // 0x68
	[SerializeField]
	[Tooltip("Y軸回頭の向き補正。1 = そのまま、-1 = 反転（裏返り対策）")]
	private int xrYawSign; // 0x6C
	[Tooltip("XR 時に会話UIがコライダーへめり込む場合、最短方向へ退避させる")]
	[Header("XR 衝突回避")]
	[SerializeField]
	private bool xrAvoidColliderPenetration; // 0x70
	[Tooltip("衝突判定に使うレイヤー")]
	[SerializeField]
	private LayerMask xrCollisionLayers; // 0x74
	[Tooltip("衝突判定で Trigger を含める")]
	[SerializeField]
	private bool xrIncludeTriggerColliders; // 0x78
	[Tooltip("会話UIのローカル前後厚み（メートル）")]
	[SerializeField]
	private float xrCollisionThickness; // 0x7C
	[Tooltip("最短退避探索の初期ステップ（メートル）")]
	[SerializeField]
	private float xrEscapeProbeStep; // 0x80
	[SerializeField]
	[Tooltip("最短退避探索の最大移動量（メートル）")]
	private float xrMaxEscapeDistance; // 0x84
	[SerializeField]
	[Tooltip("退避後に追加する余白（メートル）")]
	private float xrEscapePadding; // 0x88
	[Tooltip("退避距離の二分探索回数")]
	[SerializeField]
	private int xrEscapeBinaryIterations; // 0x8C
	private Canvas rootCanvas; // 0x90
	private readonly Collider[] xrOverlapBuffer; // 0x98
	private int xrAppliedYawSign; // 0xA0

	// Methods

	// RVA: 0x5EDC90 Offset: 0x5ECA90 VA: 0x1805EDC90
	private void Awake() { }

	// RVA: 0x5EF1B0 Offset: 0x5EDFB0 VA: 0x1805EF1B0
	private void Start() { }

	[IteratorStateMachine(typeof(ConversationUIRectXController.<WaitXRCheckedThenRefreshXrCamera>d__27))]
	// RVA: 0x5F03B0 Offset: 0x5EF1B0 VA: 0x1805F03B0
	private IEnumerator WaitXRCheckedThenRefreshXrCamera() { }

	// RVA: 0x5EF230 Offset: 0x5EE030 VA: 0x1805EF230
	public void SyncToCharacterScreenX() { }

	// RVA: 0x5EDDC0 Offset: 0x5ECBC0 VA: 0x1805EDDC0
	private float ClampScreenXToSafeArea(float pivotScreenX) { }

	// RVA: 0x5EE080 Offset: 0x5ECE80 VA: 0x1805EE080
	private float GetScaledScreenOffsetXForFlatDisplay() { }

	// RVA: 0x5EDEA0 Offset: 0x5ECCA0 VA: 0x1805EDEA0
	private Camera GetCanvasCamera() { }

	// RVA: 0x5F00C0 Offset: 0x5EEEC0 VA: 0x1805F00C0
	private bool Validate() { }

	// RVA: 0x5EF670 Offset: 0x5EE470 VA: 0x1805EF670
	private void SyncToCharacterWorldXR() { }

	// RVA: 0x5F00B0 Offset: 0x5EEEB0 VA: 0x1805F00B0
	private bool UsesXrCameraForPlacement() { }

	// RVA: 0x5EE250 Offset: 0x5ED050 VA: 0x1805EE250
	private Transform GetXrPlacementParent() { }

	// RVA: 0x5EE9E0 Offset: 0x5ED7E0 VA: 0x1805EE9E0
	private static Vector3 OrthonormalRightTowardCamera(Vector3 faceForward, Transform cameraTransform) { }

	// RVA: 0x5EDB60 Offset: 0x5EC960 VA: 0x1805EDB60
	private void ApplyXrYawSignFromCurrentRotation(int yawSign) { }

	// RVA: 0x5EEBC0 Offset: 0x5ED9C0 VA: 0x1805EEBC0
	private Vector3 ResolveXrPenetrationPosition(Vector3 desiredPos, Vector3 anchorPos) { }

	// RVA: 0x5EE170 Offset: 0x5ECF70 VA: 0x1805EE170
	private Vector3 GetVisualForwardForEscape() { }

	// RVA: 0x5EFD80 Offset: 0x5EEB80 VA: 0x1805EFD80
	private bool TryFindEscapeDistance(Vector3 origin, Vector3 direction, out float escapeDistance) { }

	// RVA: 0x5EE310 Offset: 0x5ED110 VA: 0x1805EE310
	private bool HasBlockingOverlapAt(Vector3 worldPos) { }

	// RVA: 0x5EDFA0 Offset: 0x5ECDA0 VA: 0x1805EDFA0
	private Vector3 GetConversationHalfExtentsWorld() { }

	// RVA: 0x5EE610 Offset: 0x5ED410 VA: 0x1805EE610
	private bool MovesTowardAnchor(Vector3 moveDirection, Vector3 fromPos, Vector3 anchorPos) { }

	// RVA: 0x5F0420 Offset: 0x5EF220 VA: 0x1805F0420
	public void .ctor() { }
}