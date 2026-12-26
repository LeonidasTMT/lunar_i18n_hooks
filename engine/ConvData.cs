public class ConvData // TypeDefIndex: 1672
{
	// Fields
	public CHARACTER Who; // 0x10
	[TextArea(2, 10)]
	public List<string> What; // 0x18
	public AudioClip Voice; // 0x20
	public string MotionDetail; // 0x28
	public string FacialOverride; // 0x30
	public EMOTION Emotion; // 0x38
	public float EmotionDelay; // 0x3C
	public string ArmIk; // 0x40
	public string LegIk; // 0x48
	[TextArea(2, 10)]
	public List<string> WhatLove; // 0x50
	public AudioClip VoiceLove; // 0x58
	public string MotionDetailLove; // 0x60
	public string FacialOverrideLove; // 0x68
	public EMOTION EmotionLove; // 0x70
	public float EmotionDelayLove; // 0x74
	public string ArmIkLove; // 0x78
	public string LegIkLove; // 0x80
	public float MotionSpeed; // 0x88
	public float MotionArrange; // 0x8C
	public float MotionFixedTime; // 0x90

	// Methods

	// RVA: 0x5EDB40 Offset: 0x5EC940 VA: 0x1805EDB40
	public void .ctor() { }
}