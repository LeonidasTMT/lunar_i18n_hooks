public class HorizontalSelector : MonoBehaviour // TypeDefIndex: 2126
{
	// Fields
	public TextMeshProUGUI label; // 0x20
	public TextMeshProUGUI labelHelper; // 0x28
	public Image labelIcon; // 0x30
	public Image labelIconHelper; // 0x38
	public Transform indicatorParent; // 0x40
	public GameObject indicatorObject; // 0x48
	public Animator selectorAnimator; // 0x50
	public HorizontalLayoutGroup contentLayout; // 0x58
	public HorizontalLayoutGroup contentLayoutHelper; // 0x60
	private string newItemTitle; // 0x68
	public bool enableIcon; // 0x70
	public bool saveSelected; // 0x71
	public string saveKey; // 0x78
	public bool enableIndicators; // 0x80
	public bool invokeAtStart; // 0x81
	public bool invertAnimation; // 0x82
	public bool loopSelection; // 0x83
	[Range(0.25, 2.5)]
	public float iconScale; // 0x84
	[Range(1, 50)]
	public int contentSpacing; // 0x88
	public int defaultIndex; // 0x8C
	[HideInInspector]
	public int index; // 0x90
	public List<HorizontalSelector.Item> items; // 0x98
	public HorizontalSelector.SelectorEvent onValueChanged; // 0xA0
	public HorizontalSelector.ItemTextChangedEvent onItemTextChanged; // 0xA8

	// Methods

	// RVA: 0x7031A0 Offset: 0x701FA0 VA: 0x1807031A0
	private void Awake() { }

	// RVA: 0x703DD0 Offset: 0x702BD0 VA: 0x180703DD0
	private void OnEnable() { }

	// RVA: 0x704700 Offset: 0x703500 VA: 0x180704700
	public void SetupSelector() { }

	// RVA: 0x703E50 Offset: 0x702C50 VA: 0x180703E50
	public void PreviousItem() { }

	// RVA: 0x703620 Offset: 0x702420 VA: 0x180703620
	public void NextItem() { }

	// RVA: 0x703E40 Offset: 0x702C40 VA: 0x180703E40
	public void PreviousClick() { }

	// RVA: 0x703610 Offset: 0x702410 VA: 0x180703610
	public void ForwardClick() { }

	// RVA: 0x703380 Offset: 0x702180 VA: 0x180703380
	public void CreateNewItem(string title) { }

	// RVA: 0x703490 Offset: 0x702290 VA: 0x180703490
	public void CreateNewItem(string title, Sprite icon) { }

	// RVA: 0x7045E0 Offset: 0x7033E0 VA: 0x1807045E0
	public void RemoveItem(string itemTitle) { }

	// RVA: 0x705120 Offset: 0x703F20 VA: 0x180705120
	public void UpdateUI() { }

	// RVA: 0x704CA0 Offset: 0x703AA0 VA: 0x180704CA0
	public void UpdateIndicators() { }

	// RVA: 0x704A70 Offset: 0x703870 VA: 0x180704A70
	public void UpdateContentLayout() { }

	[IteratorStateMachine(typeof(HorizontalSelector.<DisableAnimator>d__40))]
	// RVA: 0x7035A0 Offset: 0x7023A0 VA: 0x1807035A0
	private IEnumerator DisableAnimator() { }

	// RVA: 0x7052B0 Offset: 0x7040B0 VA: 0x1807052B0
	public void .ctor() { }
}