public class AnimatorManager : MonoBehaviour // TypeDefIndex: 1651
{
	// Fields
	public Animator BodyAnimator; // 0x20
	public List<Animator> FacialAnimatorList; // 0x28
	public uLipSyncBlendShape LipSync; // 0x30
	public List<string> LipSyncKeyList; // 0x38
	protected bool Love; // 0x40
	protected int LayerAdditional; // 0x44
	protected int LayerIndexHighSpeed; // 0x48
	protected int LayerIndexArrange; // 0x4C
	protected int LayerIndexArrangeHighSpeed; // 0x50
	protected int LayerIndexFacial; // 0x54
	protected int LayerIndexFacialEyeRing; // 0x58
	protected int LayerIndexFacialArrange; // 0x5C
	protected int LayerIndexFacialLove; // 0x60
	protected int LayerIndexFacialLoveArrange; // 0x64
	protected int LayerIndexFacialOverride; // 0x68
	protected int LayerOverdoes; // 0x6C
	protected int LayerOverdoesHighSpeed; // 0x70
	protected int LayerOverdoesArrange; // 0x74
	protected int LayerOverdoesArrangeHighSpeed; // 0x78
	protected int LayerLeftHand; // 0x7C
	protected int LayerRightHand; // 0x80
	protected int LayerLeftFoot; // 0x84
	protected int LayerRightFoot; // 0x88
	protected int LayerUpper; // 0x8C
	protected int LayerLower; // 0x90
	public AnimatorManager RootAnimatorManager; // 0x98
	protected float TargetSpeed; // 0xA0
	protected float TargetHightSpeedWeight; // 0xA4
	protected float TargetArrangeWeight; // 0xA8
	protected float TargetArrangeHighSpeedWeight; // 0xAC
	protected float TargetFacialOverrideWeight; // 0xB0
	protected float TargetAdditionalWeight; // 0xB4
	protected float TargetOverdoesWeight; // 0xB8
	protected float OverdoesMax; // 0xBC
	protected float AdditionalMax; // 0xC0
	protected Coroutine CrossFadeCoroutine; // 0xC8

	// Methods

	// RVA: 0x5D9520 Offset: 0x5D8320 VA: 0x1805D9520
	private void Awake() { }

	// RVA: 0x5DA450 Offset: 0x5D9250 VA: 0x1805DA450
	private void FixedUpdate() { }

	// RVA: 0x5DB010 Offset: 0x5D9E10 VA: 0x1805DB010
	public void GetUpdateParameter(ref float speed, ref float highspeedWeight, ref float arrangeWeight, ref float arrangeHighSpeedWeight, ref int stateHash, ref float nomalizedTime) { }

	// RVA: 0x5DB160 Offset: 0x5D9F60 VA: 0x1805DB160
	public void Init() { }

	// RVA: 0x5DB570 Offset: 0x5DA370 VA: 0x1805DB570
	public void Play(string targetState) { }

	[IteratorStateMachine(typeof(AnimatorManager.<PlayExec>d__40))]
	// RVA: 0x5DB3B0 Offset: 0x5DA1B0 VA: 0x1805DB3B0
	private IEnumerator PlayExec(string targetState) { }

	// RVA: 0x5DB440 Offset: 0x5DA240 VA: 0x1805DB440
	public void PlayFacialOverride(string facial, float fixedTime) { }

	// RVA: 0x5DB2F0 Offset: 0x5DA0F0 VA: 0x1805DB2F0
	public bool IsInTransition() { }

	// RVA: 0x5D9E50 Offset: 0x5D8C50 VA: 0x1805D9E50
	public void CrossfadeNormalizedSync(string targetState, float fixedTime) { }

	// RVA: 0x5D9AD0 Offset: 0x5D88D0 VA: 0x1805D9AD0
	public float CalcNormalizedDuration(float fixedTime) { }

	// RVA: 0x5DA230 Offset: 0x5D9030 VA: 0x1805DA230
	public void CrossfadeNormalizedZero(string targetState, float fixedTime, Action action, float targetNormalizedTime = 0) { }

	// RVA: 0x5DA330 Offset: 0x5D9130 VA: 0x1805DA330
	public void Crossfade(string targetState, float fixedTime) { }

	// RVA: 0x5DB320 Offset: 0x5DA120 VA: 0x1805DB320
	public void PlayAdditional(string key, float fixedTime) { }

	// RVA: 0x5D9C40 Offset: 0x5D8A40 VA: 0x1805D9C40
	public void ChangeAdditional(float weight) { }

	// RVA: 0x5D9E10 Offset: 0x5D8C10 VA: 0x1805D9E10
	public void ChangeOverdoes(float weight) { }

	// RVA: 0x5DBB60 Offset: 0x5DA960 VA: 0x1805DBB60
	public void SetParameta(float overdoesMax, float additionalMax) { }

	// RVA: 0x5D9CA0 Offset: 0x5D8AA0 VA: 0x1805D9CA0
	public void ChangeMotionSpeed(float speed, bool immediate) { }

	// RVA: 0x5D9C80 Offset: 0x5D8A80 VA: 0x1805D9C80
	public void ChangeArrange(float weight) { }

	// RVA: 0x5DAED0 Offset: 0x5D9CD0 VA: 0x1805DAED0
	public float GetAnimationSpeed() { }

	// RVA: 0x5DAEC0 Offset: 0x5D9CC0 VA: 0x1805DAEC0
	public float GetAnimationArrange() { }

	// RVA: 0x5DB6D0 Offset: 0x5DA4D0 VA: 0x1805DB6D0
	public void SetLayerWeightBody(IK_PARTS ikParts, string avatorMaskState, float fixedTime) { }

	// RVA: 0x5DBB40 Offset: 0x5DA940 VA: 0x1805DBB40
	public void SetLayerWeightFacial(bool love) { }

	// RVA: 0x5DB9B0 Offset: 0x5DA7B0 VA: 0x1805DB9B0
	protected void SetLayerWeightExec(int layer, float targetWeight, float duration) { }

	[IteratorStateMachine(typeof(AnimatorManager.<WaitLoopHeadAndCrossFade>d__59))]
	// RVA: 0x5DBC10 Offset: 0x5DAA10 VA: 0x1805DBC10
	private IEnumerator WaitLoopHeadAndCrossFade(string targetState, float fixedTime, Action action, float targetNormalizedTime) { }

	// RVA: 0x5DAEE0 Offset: 0x5D9CE0 VA: 0x1805DAEE0
	public float GetPhase() { }

	// RVA: 0x5D92D0 Offset: 0x5D80D0 VA: 0x1805D92D0
	public void ActivateLipSync(bool active) { }

	// RVA: 0x5DBCD0 Offset: 0x5DAAD0 VA: 0x1805DBCD0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x5DBBB0 Offset: 0x5DA9B0 VA: 0x1805DBBB0
	private void <Init>b__38_0(Animator f) { }
}