public class SettingsElement : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler, ISubmitHandler // TypeDefIndex: 2451
{
	// Fields
	[SerializeField]
	private CanvasGroup highlightCG; // 0x20
	public bool isInteractable; // 0x28
	public bool useSounds; // 0x29
	[Range(1, 15)]
	public float fadingMultiplier; // 0x2C
	public bool useUINavigation; // 0x30
	public Navigation.Mode navigationMode; // 0x34
	public GameObject selectOnUp; // 0x38
	public GameObject selectOnDown; // 0x40
	public GameObject selectOnLeft; // 0x48
	public GameObject selectOnRight; // 0x50
	public bool wrapAround; // 0x58
	public UnityEvent onClick; // 0x60
	public UnityEvent onHover; // 0x68
	public UnityEvent onLeave; // 0x70
	private Button targetButton; // 0x78

	// Methods

	// RVA: 0x617310 Offset: 0x616110 VA: 0x180617310
	private void Start() { }

	// RVA: 0x616D60 Offset: 0x615B60 VA: 0x180616D60
	private void OnEnable() { }

	// RVA: 0x616C50 Offset: 0x615A50 VA: 0x180616C50
	public void Interactable(bool value) { }

	// RVA: 0x616930 Offset: 0x615730 VA: 0x180616930
	public void AddUINavigation() { }

	// RVA: 0x616B20 Offset: 0x615920 VA: 0x180616B20
	public void DisableUINavigation() { }

	// RVA: 0x616F40 Offset: 0x615D40 VA: 0x180616F40 Slot: 4
	public void OnPointerClick(PointerEventData eventData) { }

	// RVA: 0x616FE0 Offset: 0x615DE0 VA: 0x180616FE0 Slot: 5
	public void OnPointerEnter(PointerEventData eventData) { }

	// RVA: 0x617090 Offset: 0x615E90 VA: 0x180617090 Slot: 6
	public void OnPointerExit(PointerEventData eventData) { }

	// RVA: 0x6170F0 Offset: 0x615EF0 VA: 0x1806170F0 Slot: 7
	public void OnSelect(BaseEventData eventData) { }

	// RVA: 0x616CC0 Offset: 0x615AC0 VA: 0x180616CC0 Slot: 8
	public void OnDeselect(BaseEventData eventData) { }

	// RVA: 0x6171A0 Offset: 0x615FA0 VA: 0x1806171A0 Slot: 9
	public void OnSubmit(BaseEventData eventData) { }

	[IteratorStateMachine(typeof(SettingsElement.<SetNormal>d__26))]
	// RVA: 0x6172A0 Offset: 0x6160A0 VA: 0x1806172A0
	private IEnumerator SetNormal() { }

	[IteratorStateMachine(typeof(SettingsElement.<SetHighlight>d__27))]
	// RVA: 0x617230 Offset: 0x616030 VA: 0x180617230
	private IEnumerator SetHighlight() { }

	[IteratorStateMachine(typeof(SettingsElement.<InitUINavigation>d__28))]
	// RVA: 0x616BB0 Offset: 0x6159B0 VA: 0x180616BB0
	private IEnumerator InitUINavigation(Navigation nav) { }

	// RVA: 0x617650 Offset: 0x616450 VA: 0x180617650
	public void .ctor() { }
}