public class AnimatedIconHandler : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler // TypeDefIndex: 2128
{
	// Fields
	[Header("Settings")]
	public AnimatedIconHandler.PlayType playType; // 0x20
	public Animator iconAnimator; // 0x28
	private bool isClicked; // 0x30

	// Methods

	// RVA: 0x6F8D40 Offset: 0x6F7B40 VA: 0x1806F8D40
	private void Start() { }

	// RVA: 0x6F8CA0 Offset: 0x6F7AA0 VA: 0x1806F8CA0
	public void PlayIn() { }

	// RVA: 0x6F8CF0 Offset: 0x6F7AF0 VA: 0x1806F8CF0
	public void PlayOut() { }

	// RVA: 0x6F8AA0 Offset: 0x6F78A0 VA: 0x1806F8AA0
	public void ClickEvent() { }

	// RVA: 0x6F8B40 Offset: 0x6F7940 VA: 0x1806F8B40 Slot: 6
	public void OnPointerClick(PointerEventData eventData) { }

	// RVA: 0x6F8BE0 Offset: 0x6F79E0 VA: 0x1806F8BE0 Slot: 4
	public void OnPointerEnter(PointerEventData eventData) { }

	// RVA: 0x6F8C40 Offset: 0x6F7A40 VA: 0x1806F8C40 Slot: 5
	public void OnPointerExit(PointerEventData eventData) { }

	// RVA: 0x458200 Offset: 0x457000 VA: 0x180458200
	public void .ctor() { }
}