public class ScenarioController : MonoBehaviour // TypeDefIndex: 1878
{
	// Fields
	public string ScenarioName; // 0x20
	public Animator Scenario; // 0x28
	public CHARACTER MainHiroine; // 0x30
	public GameObject BatchingRoot; // 0x38
	public AudioClip MusicClip; // 0x40
	public int StateCntMax; // 0x48
	public bool IgnoreEnvScore; // 0x4C
	public ActionManager Manager; // 0x50
	protected EventStateBehaviour CurrentEventData; // 0x58
	protected List<EventStateBehaviour> EventDataHistory; // 0x60
	protected bool ConvNext; // 0x68
	protected bool IsPlaying; // 0x69
	protected SCENARIO_ROUTE Route; // 0x6C
	protected Stopwatch ConvStopWatch; // 0x70

	// Methods

	// RVA: 0x6BDDC0 Offset: 0x6BCBC0 VA: 0x1806BDDC0
	private void Awake() { }

	// RVA: 0x6BE760 Offset: 0x6BD560 VA: 0x1806BE760
	public void StartScenario(SCENARIO_ROUTE route) { }

	// RVA: 0x6BE5A0 Offset: 0x6BD3A0 VA: 0x1806BE5A0
	public void PlayPause() { }

	// RVA: 0x6BE5D0 Offset: 0x6BD3D0 VA: 0x1806BE5D0
	public void PlayResume() { }

	// RVA: 0x6BDEE0 Offset: 0x6BCCE0 VA: 0x1806BDEE0
	public void ChangeLayerWeight(SCENARIO_LAYER layer, float weight) { }

	// RVA: 0x6BE150 Offset: 0x6BCF50 VA: 0x1806BE150
	public void OnEventEnter(EventStateBehaviour eventState) { }

	// RVA: 0x6BE140 Offset: 0x6BCF40 VA: 0x1806BE140
	public void OnEventEnterRepeat() { }

	// RVA: 0x6BDFE0 Offset: 0x6BCDE0 VA: 0x1806BDFE0
	public void OnEventEnterPrev() { }

	// RVA: 0x6BDF90 Offset: 0x6BCD90 VA: 0x1806BDF90
	public void FinishTimeline() { }

	// RVA: 0x6BE6D0 Offset: 0x6BD4D0 VA: 0x1806BE6D0
	public void QuestExit(string trigger) { }

	// RVA: 0x6BE6F0 Offset: 0x6BD4F0 VA: 0x1806BE6F0
	public void SelectChoice(int choiceNo) { }

	[IteratorStateMachine(typeof(ScenarioController.<WaitExec>d__24))]
	// RVA: 0x6BEE90 Offset: 0x6BDC90 VA: 0x1806BEE90
	private IEnumerator WaitExec(float duration) { }

	[IteratorStateMachine(typeof(ScenarioController.<ConversationExec>d__25))]
	// RVA: 0x6BDF00 Offset: 0x6BCD00 VA: 0x1806BDF00
	private IEnumerator ConversationExec(EventStateBehaviour eventState) { }

	// RVA: 0x6BE540 Offset: 0x6BD340 VA: 0x1806BE540
	protected void OverrideConvWhat(ref List<string> what, List<string> whatOverride) { }

	// RVA: 0x6BE500 Offset: 0x6BD300 VA: 0x1806BE500
	protected void OverrideConvMotion(ref string motion, string motionOverride) { }

	// RVA: 0x6BE500 Offset: 0x6BD300 VA: 0x1806BE500
	protected void OverrideConvFacial(ref string facial, string facialOverride) { }

	// RVA: 0x6BED90 Offset: 0x6BDB90 VA: 0x1806BED90
	public void UISubmit() { }

	// RVA: 0x6BE680 Offset: 0x6BD480 VA: 0x1806BE680
	public void ProcessFinish() { }

	// RVA: 0x6BE450 Offset: 0x6BD250 VA: 0x1806BE450
	public void OnLodiingComplete() { }

	// RVA: 0x6BE8C0 Offset: 0x6BD6C0 VA: 0x1806BE8C0
	protected void SystemExec(EventStateBehaviour eventState) { }

	// RVA: 0x458200 Offset: 0x457000 VA: 0x180458200
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6BED60 Offset: 0x6BDB60 VA: 0x1806BED60
	internal static bool <ConversationExec>g__IsEllipsisPunct|25_0(char c) { }
}