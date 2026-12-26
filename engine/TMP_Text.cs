public abstract class TMP_Text : MaskableGraphic // TypeDefIndex: 9136
{
	// Fields
	[TextArea(5, 10)]
	[SerializeField]
	protected string m_text; // 0xE0
	private bool m_IsTextBackingStringDirty; // 0xE8
	[SerializeField]
	protected ITextPreprocessor m_TextPreprocessor; // 0xF0
	[SerializeField]
	protected bool m_isRightToLeft; // 0xF8
	[SerializeField]
	protected TMP_FontAsset m_fontAsset; // 0x100
	protected TMP_FontAsset m_currentFontAsset; // 0x108
	protected bool m_isSDFShader; // 0x110
	[SerializeField]
	protected Material m_sharedMaterial; // 0x118
	protected Material m_currentMaterial; // 0x120
	protected static MaterialReference[] m_materialReferences; // 0x0
	protected static Dictionary<int, int> m_materialReferenceIndexLookup; // 0x8
	protected static TMP_TextProcessingStack<MaterialReference> m_materialReferenceStack; // 0x10
	protected int m_currentMaterialIndex; // 0x128
	[SerializeField]
	protected Material[] m_fontSharedMaterials; // 0x130
	[SerializeField]
	protected Material m_fontMaterial; // 0x138
	[SerializeField]
	protected Material[] m_fontMaterials; // 0x140
	protected bool m_isMaterialDirty; // 0x148
	[SerializeField]
	protected Color32 m_fontColor32; // 0x14C
	[SerializeField]
	protected Color m_fontColor; // 0x150
	protected static Color32 s_colorWhite; // 0x68
	protected Color32 m_underlineColor; // 0x160
	protected Color32 m_strikethroughColor; // 0x164
	[SerializeField]
	protected bool m_enableVertexGradient; // 0x168
	[SerializeField]
	protected ColorMode m_colorMode; // 0x16C
	[SerializeField]
	protected VertexGradient m_fontColorGradient; // 0x170
	[SerializeField]
	protected TMP_ColorGradient m_fontColorGradientPreset; // 0x1B0
	[SerializeField]
	protected TMP_SpriteAsset m_spriteAsset; // 0x1B8
	[SerializeField]
	protected bool m_tintAllSprites; // 0x1C0
	protected bool m_tintSprite; // 0x1C1
	protected Color32 m_spriteColor; // 0x1C4
	[SerializeField]
	protected TMP_StyleSheet m_StyleSheet; // 0x1C8
	internal TMP_Style m_TextStyle; // 0x1D0
	[SerializeField]
	protected int m_TextStyleHashCode; // 0x1D8
	[SerializeField]
	protected bool m_overrideHtmlColors; // 0x1DC
	[SerializeField]
	protected Color32 m_faceColor; // 0x1E0
	protected Color32 m_outlineColor; // 0x1E4
	protected float m_outlineWidth; // 0x1E8
	[SerializeField]
	protected float m_fontSize; // 0x1EC
	protected float m_currentFontSize; // 0x1F0
	[SerializeField]
	protected float m_fontSizeBase; // 0x1F4
	protected TMP_TextProcessingStack<float> m_sizeStack; // 0x1F8
	[SerializeField]
	protected FontWeight m_fontWeight; // 0x218
	protected FontWeight m_FontWeightInternal; // 0x21C
	protected TMP_TextProcessingStack<FontWeight> m_FontWeightStack; // 0x220
	[SerializeField]
	protected bool m_enableAutoSizing; // 0x240
	protected float m_maxFontSize; // 0x244
	protected float m_minFontSize; // 0x248
	protected int m_AutoSizeIterationCount; // 0x24C
	protected int m_AutoSizeMaxIterationCount; // 0x250
	protected bool m_IsAutoSizePointSizeSet; // 0x254
	[SerializeField]
	protected float m_fontSizeMin; // 0x258
	[SerializeField]
	protected float m_fontSizeMax; // 0x25C
	[SerializeField]
	protected FontStyles m_fontStyle; // 0x260
	protected FontStyles m_FontStyleInternal; // 0x264
	protected TMP_FontStyleStack m_fontStyleStack; // 0x268
	protected bool m_isUsingBold; // 0x272
	[SerializeField]
	protected HorizontalAlignmentOptions m_HorizontalAlignment; // 0x274
	[SerializeField]
	protected VerticalAlignmentOptions m_VerticalAlignment; // 0x278
	[SerializeField]
	[FormerlySerializedAs("m_lineJustification")]
	protected TextAlignmentOptions m_textAlignment; // 0x27C
	protected HorizontalAlignmentOptions m_lineJustification; // 0x280
	protected TMP_TextProcessingStack<HorizontalAlignmentOptions> m_lineJustificationStack; // 0x288
	protected Vector3[] m_textContainerLocalCorners; // 0x2A8
	[SerializeField]
	protected float m_characterSpacing; // 0x2B0
	protected float m_cSpacing; // 0x2B4
	protected float m_monoSpacing; // 0x2B8
	[SerializeField]
	protected float m_wordSpacing; // 0x2BC
	[SerializeField]
	protected float m_lineSpacing; // 0x2C0
	protected float m_lineSpacingDelta; // 0x2C4
	protected float m_lineHeight; // 0x2C8
	protected bool m_IsDrivenLineSpacing; // 0x2CC
	[SerializeField]
	protected float m_lineSpacingMax; // 0x2D0
	[SerializeField]
	protected float m_paragraphSpacing; // 0x2D4
	[SerializeField]
	protected float m_charWidthMaxAdj; // 0x2D8
	protected float m_charWidthAdjDelta; // 0x2DC
	[SerializeField]
	protected bool m_enableWordWrapping; // 0x2E0
	protected bool m_isCharacterWrappingEnabled; // 0x2E1
	protected bool m_isNonBreakingSpace; // 0x2E2
	protected bool m_isIgnoringAlignment; // 0x2E3
	[SerializeField]
	protected float m_wordWrappingRatios; // 0x2E4
	[SerializeField]
	protected TextOverflowModes m_overflowMode; // 0x2E8
	protected int m_firstOverflowCharacterIndex; // 0x2EC
	[SerializeField]
	protected TMP_Text m_linkedTextComponent; // 0x2F0
	[SerializeField]
	internal TMP_Text parentLinkedComponent; // 0x2F8
	protected bool m_isTextTruncated; // 0x300
	[SerializeField]
	protected bool m_enableKerning; // 0x301
	protected float m_GlyphHorizontalAdvanceAdjustment; // 0x304
	[SerializeField]
	protected bool m_enableExtraPadding; // 0x308
	[SerializeField]
	protected bool checkPaddingRequired; // 0x309
	[SerializeField]
	protected bool m_isRichText; // 0x30A
	[SerializeField]
	protected bool m_parseCtrlCharacters; // 0x30B
	protected bool m_isOverlay; // 0x30C
	[SerializeField]
	protected bool m_isOrthographic; // 0x30D
	[SerializeField]
	protected bool m_isCullingEnabled; // 0x30E
	protected bool m_isMaskingEnabled; // 0x30F
	protected bool isMaskUpdateRequired; // 0x310
	protected bool m_ignoreCulling; // 0x311
	[SerializeField]
	protected TextureMappingOptions m_horizontalMapping; // 0x314
	[SerializeField]
	protected TextureMappingOptions m_verticalMapping; // 0x318
	[SerializeField]
	protected float m_uvLineOffset; // 0x31C
	protected TextRenderFlags m_renderMode; // 0x320
	[SerializeField]
	protected VertexSortingOrder m_geometrySortingOrder; // 0x324
	[SerializeField]
	protected bool m_IsTextObjectScaleStatic; // 0x328
	[SerializeField]
	protected bool m_VertexBufferAutoSizeReduction; // 0x329
	protected int m_firstVisibleCharacter; // 0x32C
	protected int m_maxVisibleCharacters; // 0x330
	protected int m_maxVisibleWords; // 0x334
	protected int m_maxVisibleLines; // 0x338
	[SerializeField]
	protected bool m_useMaxVisibleDescender; // 0x33C
	[SerializeField]
	protected int m_pageToDisplay; // 0x340
	protected bool m_isNewPage; // 0x344
	[SerializeField]
	protected Vector4 m_margin; // 0x348
	protected float m_marginLeft; // 0x358
	protected float m_marginRight; // 0x35C
	protected float m_marginWidth; // 0x360
	protected float m_marginHeight; // 0x364
	protected float m_width; // 0x368
	protected TMP_TextInfo m_textInfo; // 0x370
	protected bool m_havePropertiesChanged; // 0x378
	[SerializeField]
	protected bool m_isUsingLegacyAnimationComponent; // 0x379
	protected Transform m_transform; // 0x380
	protected RectTransform m_rectTransform; // 0x388
	protected Vector2 m_PreviousRectTransformSize; // 0x390
	protected Vector2 m_PreviousPivotPosition; // 0x398
	[CompilerGenerated]
	private bool <autoSizeTextContainer>k__BackingField; // 0x3A0
	protected bool m_autoSizeTextContainer; // 0x3A1
	protected Mesh m_mesh; // 0x3A8
	[SerializeField]
	protected bool m_isVolumetricText; // 0x3B0
	[CompilerGenerated]
	private static Func<int, string, TMP_FontAsset> OnFontAssetRequest; // 0x70
	[CompilerGenerated]
	private static Func<int, string, TMP_SpriteAsset> OnSpriteAssetRequest; // 0x78
	[CompilerGenerated]
	private Action<TMP_TextInfo> OnPreRenderText; // 0x3B8
	protected TMP_SpriteAnimator m_spriteAnimator; // 0x3C0
	protected float m_flexibleHeight; // 0x3C8
	protected float m_flexibleWidth; // 0x3CC
	protected float m_minWidth; // 0x3D0
	protected float m_minHeight; // 0x3D4
	protected float m_maxWidth; // 0x3D8
	protected float m_maxHeight; // 0x3DC
	protected LayoutElement m_LayoutElement; // 0x3E0
	protected float m_preferredWidth; // 0x3E8
	protected float m_renderedWidth; // 0x3EC
	protected bool m_isPreferredWidthDirty; // 0x3F0
	protected float m_preferredHeight; // 0x3F4
	protected float m_renderedHeight; // 0x3F8
	protected bool m_isPreferredHeightDirty; // 0x3FC
	protected bool m_isCalculatingPreferredValues; // 0x3FD
	protected int m_layoutPriority; // 0x400
	protected bool m_isLayoutDirty; // 0x404
	protected bool m_isAwake; // 0x405
	internal bool m_isWaitingOnResourceLoad; // 0x406
	internal TMP_Text.TextInputSources m_inputSource; // 0x408
	protected float m_fontScaleMultiplier; // 0x40C
	private static char[] m_htmlTag; // 0x80
	private static RichTextTagAttribute[] m_xmlAttribute; // 0x88
	private static float[] m_attributeParameterValues; // 0x90
	protected float tag_LineIndent; // 0x410
	protected float tag_Indent; // 0x414
	protected TMP_TextProcessingStack<float> m_indentStack; // 0x418
	protected bool tag_NoParsing; // 0x438
	protected bool m_isParsingText; // 0x439
	protected Matrix4x4 m_FXMatrix; // 0x43C
	protected bool m_isFXMatrixSet; // 0x47C
	internal TMP_Text.UnicodeChar[] m_TextProcessingArray; // 0x480
	internal int m_InternalTextProcessingArraySize; // 0x488
	private TMP_CharacterInfo[] m_internalCharacterInfo; // 0x490
	protected int m_totalCharacterCount; // 0x498
	protected static WordWrapState m_SavedWordWrapState; // 0x98
	protected static WordWrapState m_SavedLineState; // 0x410
	protected static WordWrapState m_SavedEllipsisState; // 0x788
	protected static WordWrapState m_SavedLastValidState; // 0xB00
	protected static WordWrapState m_SavedSoftLineBreakState; // 0xE78
	internal static TMP_TextProcessingStack<WordWrapState> m_EllipsisInsertionCandidateStack; // 0x11F0
	protected int m_characterCount; // 0x49C
	protected int m_firstCharacterOfLine; // 0x4A0
	protected int m_firstVisibleCharacterOfLine; // 0x4A4
	protected int m_lastCharacterOfLine; // 0x4A8
	protected int m_lastVisibleCharacterOfLine; // 0x4AC
	protected int m_lineNumber; // 0x4B0
	protected int m_lineVisibleCharacterCount; // 0x4B4
	protected int m_pageNumber; // 0x4B8
	protected float m_PageAscender; // 0x4BC
	protected float m_maxTextAscender; // 0x4C0
	protected float m_maxCapHeight; // 0x4C4
	protected float m_ElementAscender; // 0x4C8
	protected float m_ElementDescender; // 0x4CC
	protected float m_maxLineAscender; // 0x4D0
	protected float m_maxLineDescender; // 0x4D4
	protected float m_startOfLineAscender; // 0x4D8
	protected float m_startOfLineDescender; // 0x4DC
	protected float m_lineOffset; // 0x4E0
	protected Extents m_meshExtents; // 0x4E4
	protected Color32 m_htmlColor; // 0x4F4
	protected TMP_TextProcessingStack<Color32> m_colorStack; // 0x4F8
	protected TMP_TextProcessingStack<Color32> m_underlineColorStack; // 0x518
	protected TMP_TextProcessingStack<Color32> m_strikethroughColorStack; // 0x538
	protected TMP_TextProcessingStack<HighlightState> m_HighlightStateStack; // 0x558
	protected TMP_ColorGradient m_colorGradientPreset; // 0x588
	protected TMP_TextProcessingStack<TMP_ColorGradient> m_colorGradientStack; // 0x590
	protected bool m_colorGradientPresetIsTinted; // 0x5B8
	protected float m_tabSpacing; // 0x5BC
	protected float m_spacing; // 0x5C0
	protected TMP_TextProcessingStack<int>[] m_TextStyleStacks; // 0x5C8
	protected int m_TextStyleStackDepth; // 0x5D0
	protected TMP_TextProcessingStack<int> m_ItalicAngleStack; // 0x5D8
	protected int m_ItalicAngle; // 0x5F8
	protected TMP_TextProcessingStack<int> m_actionStack; // 0x600
	protected float m_padding; // 0x620
	protected float m_baselineOffset; // 0x624
	protected TMP_TextProcessingStack<float> m_baselineOffsetStack; // 0x628
	protected float m_xAdvance; // 0x648
	protected TMP_TextElementType m_textElementType; // 0x64C
	protected TMP_TextElement m_cached_TextElement; // 0x650
	protected TMP_Text.SpecialCharacter m_Ellipsis; // 0x658
	protected TMP_Text.SpecialCharacter m_Underline; // 0x678
	protected TMP_SpriteAsset m_defaultSpriteAsset; // 0x698
	protected TMP_SpriteAsset m_currentSpriteAsset; // 0x6A0
	protected int m_spriteCount; // 0x6A8
	protected int m_spriteIndex; // 0x6AC
	protected int m_spriteAnimationID; // 0x6B0
	private static ProfilerMarker k_ParseTextMarker; // 0x1588
	private static ProfilerMarker k_InsertNewLineMarker; // 0x1590
	protected bool m_ignoreActiveState; // 0x6B4
	private TMP_Text.TextBackingContainer m_TextBackingArray; // 0x6B8
	private readonly Decimal[] k_Power; // 0x6C8
	protected static Vector2 k_LargePositiveVector2; // 0x1598
	protected static Vector2 k_LargeNegativeVector2; // 0x15A0
	protected static float k_LargePositiveFloat; // 0x15A8
	protected static float k_LargeNegativeFloat; // 0x15AC
	protected static int k_LargePositiveInt; // 0x15B0
	protected static int k_LargeNegativeInt; // 0x15B4

	// Properties
	public virtual string text { get; set; }
	public ITextPreprocessor textPreprocessor { get; set; }
	public bool isRightToLeftText { get; set; }
	public TMP_FontAsset font { get; set; }
	public virtual Material fontSharedMaterial { get; set; }
	public virtual Material[] fontSharedMaterials { get; set; }
	public Material fontMaterial { get; set; }
	public virtual Material[] fontMaterials { get; set; }
	public override Color color { get; set; }
	public float alpha { get; set; }
	public bool enableVertexGradient { get; set; }
	public VertexGradient colorGradient { get; set; }
	public TMP_ColorGradient colorGradientPreset { get; set; }
	public TMP_SpriteAsset spriteAsset { get; set; }
	public bool tintAllSprites { get; set; }
	public TMP_StyleSheet styleSheet { get; set; }
	public TMP_Style textStyle { get; set; }
	public bool overrideColorTags { get; set; }
	public Color32 faceColor { get; set; }
	public Color32 outlineColor { get; set; }
	public float outlineWidth { get; set; }
	public float fontSize { get; set; }
	public FontWeight fontWeight { get; set; }
	public float pixelsPerUnit { get; }
	public bool enableAutoSizing { get; set; }
	public float fontSizeMin { get; set; }
	public float fontSizeMax { get; set; }
	public FontStyles fontStyle { get; set; }
	public bool isUsingBold { get; }
	public HorizontalAlignmentOptions horizontalAlignment { get; set; }
	public VerticalAlignmentOptions verticalAlignment { get; set; }
	public TextAlignmentOptions alignment { get; set; }
	public float characterSpacing { get; set; }
	public float wordSpacing { get; set; }
	public float lineSpacing { get; set; }
	public float lineSpacingAdjustment { get; set; }
	public float paragraphSpacing { get; set; }
	public float characterWidthAdjustment { get; set; }
	public bool enableWordWrapping { get; set; }
	public float wordWrappingRatios { get; set; }
	public TextOverflowModes overflowMode { get; set; }
	public bool isTextOverflowing { get; }
	public int firstOverflowCharacterIndex { get; }
	public TMP_Text linkedTextComponent { get; set; }
	public bool isTextTruncated { get; }
	public bool enableKerning { get; set; }
	public bool extraPadding { get; set; }
	public bool richText { get; set; }
	public bool parseCtrlCharacters { get; set; }
	public bool isOverlay { get; set; }
	public bool isOrthographic { get; set; }
	public bool enableCulling { get; set; }
	public bool ignoreVisibility { get; set; }
	public TextureMappingOptions horizontalMapping { get; set; }
	public TextureMappingOptions verticalMapping { get; set; }
	public float mappingUvLineOffset { get; set; }
	public TextRenderFlags renderMode { get; set; }
	public VertexSortingOrder geometrySortingOrder { get; set; }
	public bool isTextObjectScaleStatic { get; set; }
	public bool vertexBufferAutoSizeReduction { get; set; }
	public int firstVisibleCharacter { get; set; }
	public int maxVisibleCharacters { get; set; }
	public int maxVisibleWords { get; set; }
	public int maxVisibleLines { get; set; }
	public bool useMaxVisibleDescender { get; set; }
	public int pageToDisplay { get; set; }
	public virtual Vector4 margin { get; set; }
	public TMP_TextInfo textInfo { get; }
	public bool havePropertiesChanged { get; set; }
	public bool isUsingLegacyAnimationComponent { get; set; }
	public Transform transform { get; }
	public RectTransform rectTransform { get; }
	public virtual bool autoSizeTextContainer { get; set; }
	public virtual Mesh mesh { get; }
	public bool isVolumetricText { get; set; }
	public Bounds bounds { get; }
	public Bounds textBounds { get; }
	protected TMP_SpriteAnimator spriteAnimator { get; }
	public float flexibleHeight { get; }
	public float flexibleWidth { get; }
	public float minWidth { get; }
	public float minHeight { get; }
	public float maxWidth { get; }
	public float maxHeight { get; }
	protected LayoutElement layoutElement { get; }
	public virtual float preferredWidth { get; }
	public virtual float preferredHeight { get; }
	public virtual float renderedWidth { get; }
	public virtual float renderedHeight { get; }
	public int layoutPriority { get; }

	// Methods

	// RVA: 0x1DB12E0 Offset: 0x1DB00E0 VA: 0x181DB12E0 Slot: 65
	public virtual string get_text() { }

	// RVA: 0x1DB2A80 Offset: 0x1DB1880 VA: 0x181DB2A80 Slot: 66
	public virtual void set_text(string value) { }

	// RVA: 0x4F67E0 Offset: 0x4F55E0 VA: 0x1804F67E0
	public ITextPreprocessor get_textPreprocessor() { }

	// RVA: 0x4F6F50 Offset: 0x4F5D50 VA: 0x1804F6F50
	public void set_textPreprocessor(ITextPreprocessor value) { }

	// RVA: 0x1537D60 Offset: 0x1536B60 VA: 0x181537D60
	public bool get_isRightToLeftText() { }

	// RVA: 0x1DB2230 Offset: 0x1DB1030 VA: 0x181DB2230
	public void set_isRightToLeftText(bool value) { }

	// RVA: 0xBE3C00 Offset: 0xBE2A00 VA: 0x180BE3C00
	public TMP_FontAsset get_font() { }

	// RVA: 0x1DB2020 Offset: 0x1DB0E20 VA: 0x181DB2020
	public void set_font(TMP_FontAsset value) { }

	// RVA: 0x1A93A60 Offset: 0x1A92860 VA: 0x181A93A60 Slot: 67
	public virtual Material get_fontSharedMaterial() { }

	// RVA: 0x1DB1DB0 Offset: 0x1DB0BB0 VA: 0x181DB1DB0 Slot: 68
	public virtual void set_fontSharedMaterial(Material value) { }

	// RVA: 0x1DB09B0 Offset: 0x1DAF7B0 VA: 0x181DB09B0 Slot: 69
	public virtual Material[] get_fontSharedMaterials() { }

	// RVA: 0x1DB1D60 Offset: 0x1DB0B60 VA: 0x181DB1D60 Slot: 70
	public virtual void set_fontSharedMaterials(Material[] value) { }

	// RVA: 0x1DB0970 Offset: 0x1DAF770 VA: 0x181DB0970
	public Material get_fontMaterial() { }

	// RVA: 0x1DB1C60 Offset: 0x1DB0A60 VA: 0x181DB1C60
	public void set_fontMaterial(Material value) { }

	// RVA: 0x1DB0990 Offset: 0x1DAF790 VA: 0x181DB0990 Slot: 71
	public virtual Material[] get_fontMaterials() { }

	// RVA: 0x1DB1D60 Offset: 0x1DB0B60 VA: 0x181DB1D60 Slot: 72
	public virtual void set_fontMaterials(Material[] value) { }

	// RVA: 0x1DB0800 Offset: 0x1DAF600 VA: 0x181DB0800 Slot: 22
	public override Color get_color() { }

	// RVA: 0x1DB1970 Offset: 0x1DB0770 VA: 0x181DB1970 Slot: 23
	public override void set_color(Color value) { }

	// RVA: 0x1DB06E0 Offset: 0x1DAF4E0 VA: 0x181DB06E0
	public float get_alpha() { }

	// RVA: 0x1DB17E0 Offset: 0x1DB05E0 VA: 0x181DB17E0
	public void set_alpha(float value) { }

	// RVA: 0x1DB0830 Offset: 0x1DAF630 VA: 0x181DB0830
	public bool get_enableVertexGradient() { }

	// RVA: 0x1DB1AE0 Offset: 0x1DB08E0 VA: 0x181DB1AE0
	public void set_enableVertexGradient(bool value) { }

	// RVA: 0x1DB07D0 Offset: 0x1DAF5D0 VA: 0x181DB07D0
	public VertexGradient get_colorGradient() { }

	// RVA: 0x1DB1920 Offset: 0x1DB0720 VA: 0x181DB1920
	public void set_colorGradient(VertexGradient value) { }

	// RVA: 0x75A4A0 Offset: 0x7592A0 VA: 0x18075A4A0
	public TMP_ColorGradient get_colorGradientPreset() { }

	// RVA: 0x1DB18E0 Offset: 0x1DB06E0 VA: 0x181DB18E0
	public void set_colorGradientPreset(TMP_ColorGradient value) { }

	// RVA: 0x75A4B0 Offset: 0x7592B0 VA: 0x18075A4B0
	public TMP_SpriteAsset get_spriteAsset() { }

	// RVA: 0x1DB2970 Offset: 0x1DB1770 VA: 0x181DB2970
	public void set_spriteAsset(TMP_SpriteAsset value) { }

	// RVA: 0x1DB13D0 Offset: 0x1DB01D0 VA: 0x181DB13D0
	public bool get_tintAllSprites() { }

	// RVA: 0x1DB2B30 Offset: 0x1DB1930 VA: 0x181DB2B30
	public void set_tintAllSprites(bool value) { }

	// RVA: 0x1A514B0 Offset: 0x1A502B0 VA: 0x181A514B0
	public TMP_StyleSheet get_styleSheet() { }

	// RVA: 0x1DB29C0 Offset: 0x1DB17C0 VA: 0x181DB29C0
	public void set_styleSheet(TMP_StyleSheet value) { }

	// RVA: 0x1DB1260 Offset: 0x1DB0060 VA: 0x181DB1260
	public TMP_Style get_textStyle() { }

	// RVA: 0x1DB2A10 Offset: 0x1DB1810 VA: 0x181DB2A10
	public void set_textStyle(TMP_Style value) { }

	// RVA: 0x1DB0D80 Offset: 0x1DAFB80 VA: 0x181DB0D80
	public bool get_overrideColorTags() { }

	// RVA: 0x1DB27F0 Offset: 0x1DB15F0 VA: 0x181DB27F0
	public void set_overrideColorTags(bool value) { }

	// RVA: 0x1DB0860 Offset: 0x1DAF660 VA: 0x181DB0860
	public Color32 get_faceColor() { }

	// RVA: 0x1DB1BB0 Offset: 0x1DB09B0 VA: 0x181DB1BB0
	public void set_faceColor(Color32 value) { }

	// RVA: 0x1DB0BC0 Offset: 0x1DAF9C0 VA: 0x181DB0BC0
	public Color32 get_outlineColor() { }

	// RVA: 0x1DB26D0 Offset: 0x1DB14D0 VA: 0x181DB26D0
	public void set_outlineColor(Color32 value) { }

	// RVA: 0x1DB0CB0 Offset: 0x1DAFAB0 VA: 0x181DB0CB0
	public float get_outlineWidth() { }

	// RVA: 0x1DB2740 Offset: 0x1DB1540 VA: 0x181DB2740
	public void set_outlineWidth(float value) { }

	// RVA: 0x1DB09F0 Offset: 0x1DAF7F0 VA: 0x181DB09F0
	public float get_fontSize() { }

	// RVA: 0x1DB1F10 Offset: 0x1DB0D10 VA: 0x181DB1F10
	public void set_fontSize(float value) { }

	// RVA: 0x1DB0A10 Offset: 0x1DAF810 VA: 0x181DB0A10
	public FontWeight get_fontWeight() { }

	// RVA: 0x1DB1FD0 Offset: 0x1DB0DD0 VA: 0x181DB1FD0
	public void set_fontWeight(FontWeight value) { }

	// RVA: 0x1DB0DB0 Offset: 0x1DAFBB0 VA: 0x181DB0DB0
	public float get_pixelsPerUnit() { }

	// RVA: 0x1DB0810 Offset: 0x1DAF610 VA: 0x181DB0810
	public bool get_enableAutoSizing() { }

	// RVA: 0x1DB1A00 Offset: 0x1DB0800 VA: 0x181DB1A00
	public void set_enableAutoSizing(bool value) { }

	// RVA: 0x1DB09E0 Offset: 0x1DAF7E0 VA: 0x181DB09E0
	public float get_fontSizeMin() { }

	// RVA: 0x1DB1EC0 Offset: 0x1DB0CC0 VA: 0x181DB1EC0
	public void set_fontSizeMin(float value) { }

	// RVA: 0x1DB09D0 Offset: 0x1DAF7D0 VA: 0x181DB09D0
	public float get_fontSizeMax() { }

	// RVA: 0x1DB1E70 Offset: 0x1DB0C70 VA: 0x181DB1E70
	public void set_fontSizeMax(float value) { }

	// RVA: 0x1DB0A00 Offset: 0x1DAF800 VA: 0x181DB0A00
	public FontStyles get_fontStyle() { }

	// RVA: 0x1DB1F80 Offset: 0x1DB0D80 VA: 0x181DB1F80
	public void set_fontStyle(FontStyles value) { }

	// RVA: 0x1DB0A80 Offset: 0x1DAF880 VA: 0x181DB0A80
	public bool get_isUsingBold() { }

	// RVA: 0x67F5C0 Offset: 0x67E3C0 VA: 0x18067F5C0
	public HorizontalAlignmentOptions get_horizontalAlignment() { }

	// RVA: 0x1DB2130 Offset: 0x1DB0F30 VA: 0x181DB2130
	public void set_horizontalAlignment(HorizontalAlignmentOptions value) { }

	// RVA: 0x1DB14A0 Offset: 0x1DB02A0 VA: 0x181DB14A0
	public VerticalAlignmentOptions get_verticalAlignment() { }

	// RVA: 0x1DB2BB0 Offset: 0x1DB19B0 VA: 0x181DB2BB0
	public void set_verticalAlignment(VerticalAlignmentOptions value) { }

	// RVA: 0x1DB06D0 Offset: 0x1DAF4D0 VA: 0x181DB06D0
	public TextAlignmentOptions get_alignment() { }

	// RVA: 0x1DB17A0 Offset: 0x1DB05A0 VA: 0x181DB17A0
	public void set_alignment(TextAlignmentOptions value) { }

	// RVA: 0x1DB07C0 Offset: 0x1DAF5C0 VA: 0x181DB07C0
	public float get_characterSpacing() { }

	// RVA: 0x1DB1820 Offset: 0x1DB0620 VA: 0x181DB1820
	public void set_characterSpacing(float value) { }

	// RVA: 0x67F950 Offset: 0x67E750 VA: 0x18067F950
	public float get_wordSpacing() { }

	// RVA: 0x1DB2C10 Offset: 0x1DB1A10 VA: 0x181DB2C10
	public void set_wordSpacing(float value) { }

	// RVA: 0x1DB0B60 Offset: 0x1DAF960 VA: 0x181DB0B60
	public float get_lineSpacing() { }

	// RVA: 0x1DB23F0 Offset: 0x1DB11F0 VA: 0x181DB23F0
	public void set_lineSpacing(float value) { }

	// RVA: 0x67FB50 Offset: 0x67E950 VA: 0x18067FB50
	public float get_lineSpacingAdjustment() { }

	// RVA: 0x1DB2390 Offset: 0x1DB1190 VA: 0x181DB2390
	public void set_lineSpacingAdjustment(float value) { }

	// RVA: 0x67FA10 Offset: 0x67E810 VA: 0x18067FA10
	public float get_paragraphSpacing() { }

	// RVA: 0x1DB2850 Offset: 0x1DB1650 VA: 0x181DB2850
	public void set_paragraphSpacing(float value) { }

	// RVA: 0x67F9F0 Offset: 0x67E7F0 VA: 0x18067F9F0
	public float get_characterWidthAdjustment() { }

	// RVA: 0x1DB1880 Offset: 0x1DB0680 VA: 0x181DB1880
	public void set_characterWidthAdjustment(float value) { }

	// RVA: 0x1DB0840 Offset: 0x1DAF640 VA: 0x181DB0840
	public bool get_enableWordWrapping() { }

	// RVA: 0x1DB1B10 Offset: 0x1DB0910 VA: 0x181DB1B10
	public void set_enableWordWrapping(bool value) { }

	// RVA: 0x1DB14C0 Offset: 0x1DB02C0 VA: 0x181DB14C0
	public float get_wordWrappingRatios() { }

	// RVA: 0x1DB2C70 Offset: 0x1DB1A70 VA: 0x181DB2C70
	public void set_wordWrappingRatios(float value) { }

	// RVA: 0x67F9C0 Offset: 0x67E7C0 VA: 0x18067F9C0
	public TextOverflowModes get_overflowMode() { }

	// RVA: 0x1DB27A0 Offset: 0x1DB15A0 VA: 0x181DB27A0
	public void set_overflowMode(TextOverflowModes value) { }

	// RVA: 0x1DB0A70 Offset: 0x1DAF870 VA: 0x181DB0A70
	public bool get_isTextOverflowing() { }

	// RVA: 0x1DB0950 Offset: 0x1DAF750 VA: 0x181DB0950
	public int get_firstOverflowCharacterIndex() { }

	// RVA: 0x1DB0B70 Offset: 0x1DAF970 VA: 0x181DB0B70
	public TMP_Text get_linkedTextComponent() { }

	// RVA: 0x1DB2450 Offset: 0x1DB1250 VA: 0x181DB2450
	public void set_linkedTextComponent(TMP_Text value) { }

	// RVA: 0x67FAC0 Offset: 0x67E8C0 VA: 0x18067FAC0
	public bool get_isTextTruncated() { }

	// RVA: 0x67FAB0 Offset: 0x67E8B0 VA: 0x18067FAB0
	public bool get_enableKerning() { }

	// RVA: 0x1DB1A90 Offset: 0x1DB0890 VA: 0x181DB1A90
	public void set_enableKerning(bool value) { }

	// RVA: 0x1DB0850 Offset: 0x1DAF650 VA: 0x181DB0850
	public bool get_extraPadding() { }

	// RVA: 0x1DB1B60 Offset: 0x1DB0960 VA: 0x181DB1B60
	public void set_extraPadding(bool value) { }

	// RVA: 0x1DB10E0 Offset: 0x1DAFEE0 VA: 0x181DB10E0
	public bool get_richText() { }

	// RVA: 0x1DB2920 Offset: 0x1DB1720 VA: 0x181DB2920
	public void set_richText(bool value) { }

	// RVA: 0x1DB0DA0 Offset: 0x1DAFBA0 VA: 0x181DB0DA0
	public bool get_parseCtrlCharacters() { }

	// RVA: 0x1DB28B0 Offset: 0x1DB16B0 VA: 0x181DB28B0
	public void set_parseCtrlCharacters(bool value) { }

	// RVA: 0x67F9B0 Offset: 0x67E7B0 VA: 0x18067F9B0
	public bool get_isOverlay() { }

	// RVA: 0x1DB21E0 Offset: 0x1DB0FE0 VA: 0x181DB21E0
	public void set_isOverlay(bool value) { }

	// RVA: 0x1DB0A50 Offset: 0x1DAF850 VA: 0x181DB0A50
	public bool get_isOrthographic() { }

	// RVA: 0x1DB21B0 Offset: 0x1DB0FB0 VA: 0x181DB21B0
	public void set_isOrthographic(bool value) { }

	// RVA: 0x1DB0820 Offset: 0x1DAF620 VA: 0x181DB0820
	public bool get_enableCulling() { }

	// RVA: 0x1DB1A50 Offset: 0x1DB0850 VA: 0x181DB1A50
	public void set_enableCulling(bool value) { }

	// RVA: 0x1DB0A40 Offset: 0x1DAF840 VA: 0x181DB0A40
	public bool get_ignoreVisibility() { }

	// RVA: 0x1DB2190 Offset: 0x1DB0F90 VA: 0x181DB2190
	public void set_ignoreVisibility(bool value) { }

	// RVA: 0x1DB0A30 Offset: 0x1DAF830 VA: 0x181DB0A30
	public TextureMappingOptions get_horizontalMapping() { }

	// RVA: 0x1DB2160 Offset: 0x1DB0F60 VA: 0x181DB2160
	public void set_horizontalMapping(TextureMappingOptions value) { }

	// RVA: 0x1DB14B0 Offset: 0x1DB02B0 VA: 0x181DB14B0
	public TextureMappingOptions get_verticalMapping() { }

	// RVA: 0x1DB2BE0 Offset: 0x1DB19E0 VA: 0x181DB2BE0
	public void set_verticalMapping(TextureMappingOptions value) { }

	// RVA: 0x67FAF0 Offset: 0x67E8F0 VA: 0x18067FAF0
	public float get_mappingUvLineOffset() { }

	// RVA: 0x1DB2560 Offset: 0x1DB1360 VA: 0x181DB2560
	public void set_mappingUvLineOffset(float value) { }

	// RVA: 0x1DB10D0 Offset: 0x1DAFED0 VA: 0x181DB10D0
	public TextRenderFlags get_renderMode() { }

	// RVA: 0x1DB2900 Offset: 0x1DB1700 VA: 0x181DB2900
	public void set_renderMode(TextRenderFlags value) { }

	// RVA: 0x67FA60 Offset: 0x67E860 VA: 0x18067FA60
	public VertexSortingOrder get_geometrySortingOrder() { }

	// RVA: 0x1DB20F0 Offset: 0x1DB0EF0 VA: 0x181DB20F0
	public void set_geometrySortingOrder(VertexSortingOrder value) { }

	// RVA: 0x1DB0A60 Offset: 0x1DAF860 VA: 0x181DB0A60
	public bool get_isTextObjectScaleStatic() { }

	// RVA: 0x1DB2280 Offset: 0x1DB1080 VA: 0x181DB2280
	public void set_isTextObjectScaleStatic(bool value) { }

	// RVA: 0x1DB1490 Offset: 0x1DB0290 VA: 0x181DB1490
	public bool get_vertexBufferAutoSizeReduction() { }

	// RVA: 0x1DB2B90 Offset: 0x1DB1990 VA: 0x181DB2B90
	public void set_vertexBufferAutoSizeReduction(bool value) { }

	// RVA: 0x1DB0960 Offset: 0x1DAF760 VA: 0x181DB0960
	public int get_firstVisibleCharacter() { }

	// RVA: 0x1DB1C30 Offset: 0x1DB0A30 VA: 0x181DB1C30
	public void set_firstVisibleCharacter(int value) { }

	// RVA: 0x1DB0B90 Offset: 0x1DAF990 VA: 0x181DB0B90
	public int get_maxVisibleCharacters() { }

	// RVA: 0x1DB2640 Offset: 0x1DB1440 VA: 0x181DB2640
	public void set_maxVisibleCharacters(int value) { }

	// RVA: 0x1DB0BB0 Offset: 0x1DAF9B0 VA: 0x181DB0BB0
	public int get_maxVisibleWords() { }

	// RVA: 0x1DB26A0 Offset: 0x1DB14A0 VA: 0x181DB26A0
	public void set_maxVisibleWords(int value) { }

	// RVA: 0x1DB0BA0 Offset: 0x1DAF9A0 VA: 0x181DB0BA0
	public int get_maxVisibleLines() { }

	// RVA: 0x1DB2670 Offset: 0x1DB1470 VA: 0x181DB2670
	public void set_maxVisibleLines(int value) { }

	// RVA: 0x1DB1480 Offset: 0x1DB0280 VA: 0x181DB1480
	public bool get_useMaxVisibleDescender() { }

	// RVA: 0x1DB2B60 Offset: 0x1DB1960 VA: 0x181DB2B60
	public void set_useMaxVisibleDescender(bool value) { }

	// RVA: 0x1DB0D90 Offset: 0x1DAFB90 VA: 0x181DB0D90
	public int get_pageToDisplay() { }

	// RVA: 0x1DB2820 Offset: 0x1DB1620 VA: 0x181DB2820
	public void set_pageToDisplay(int value) { }

	// RVA: 0x1DB0B80 Offset: 0x1DAF980 VA: 0x181DB0B80 Slot: 73
	public virtual Vector4 get_margin() { }

	// RVA: 0x1DB2590 Offset: 0x1DB1390 VA: 0x181DB2590 Slot: 74
	public virtual void set_margin(Vector4 value) { }

	// RVA: 0x1DB1250 Offset: 0x1DB0050 VA: 0x181DB1250
	public TMP_TextInfo get_textInfo() { }

	// RVA: 0x1DB0A20 Offset: 0x1DAF820 VA: 0x181DB0A20
	public bool get_havePropertiesChanged() { }

	// RVA: 0x1DB2110 Offset: 0x1DB0F10 VA: 0x181DB2110
	public void set_havePropertiesChanged(bool value) { }

	// RVA: 0x1DB0A90 Offset: 0x1DAF890 VA: 0x181DB0A90
	public bool get_isUsingLegacyAnimationComponent() { }

	// RVA: 0x1DB2310 Offset: 0x1DB1110 VA: 0x181DB2310
	public void set_isUsingLegacyAnimationComponent(bool value) { }

	// RVA: 0x1DB13E0 Offset: 0x1DB01E0 VA: 0x181DB13E0
	public Transform get_transform() { }

	// RVA: 0x1DB1030 Offset: 0x1DAFE30 VA: 0x181DB1030
	public RectTransform get_rectTransform() { }

	[CompilerGenerated]
	// RVA: 0x1DB06F0 Offset: 0x1DAF4F0 VA: 0x181DB06F0 Slot: 75
	public virtual bool get_autoSizeTextContainer() { }

	[CompilerGenerated]
	// RVA: 0x1DB1810 Offset: 0x1DB0610 VA: 0x181DB1810 Slot: 76
	public virtual void set_autoSizeTextContainer(bool value) { }

	// RVA: 0x1D69150 Offset: 0x1D67F50 VA: 0x181D69150 Slot: 77
	public virtual Mesh get_mesh() { }

	// RVA: 0x1DB0AA0 Offset: 0x1DAF8A0 VA: 0x181DB0AA0
	public bool get_isVolumetricText() { }

	// RVA: 0x1DB2320 Offset: 0x1DB1120 VA: 0x181DB2320
	public void set_isVolumetricText(bool value) { }

	// RVA: 0x1DB0700 Offset: 0x1DAF500 VA: 0x181DB0700
	public Bounds get_bounds() { }

	// RVA: 0x1DB1200 Offset: 0x1DB0000 VA: 0x181DB1200
	public Bounds get_textBounds() { }

	[CompilerGenerated]
	// RVA: 0x1DB0400 Offset: 0x1DAF200 VA: 0x181DB0400
	public static void add_OnFontAssetRequest(Func<int, string, TMP_FontAsset> value) { }

	[CompilerGenerated]
	// RVA: 0x1DB14D0 Offset: 0x1DB02D0 VA: 0x181DB14D0
	public static void remove_OnFontAssetRequest(Func<int, string, TMP_FontAsset> value) { }

	[CompilerGenerated]
	// RVA: 0x1DB05C0 Offset: 0x1DAF3C0 VA: 0x181DB05C0
	public static void add_OnSpriteAssetRequest(Func<int, string, TMP_SpriteAsset> value) { }

	[CompilerGenerated]
	// RVA: 0x1DB1690 Offset: 0x1DB0490 VA: 0x181DB1690
	public static void remove_OnSpriteAssetRequest(Func<int, string, TMP_SpriteAsset> value) { }

	[CompilerGenerated]
	// RVA: 0x1DB0510 Offset: 0x1DAF310 VA: 0x181DB0510 Slot: 78
	public virtual void add_OnPreRenderText(Action<TMP_TextInfo> value) { }

	[CompilerGenerated]
	// RVA: 0x1DB15E0 Offset: 0x1DB03E0 VA: 0x181DB15E0 Slot: 79
	public virtual void remove_OnPreRenderText(Action<TMP_TextInfo> value) { }

	// RVA: 0x1DB10F0 Offset: 0x1DAFEF0 VA: 0x181DB10F0
	protected TMP_SpriteAnimator get_spriteAnimator() { }

	// RVA: 0x6801E0 Offset: 0x67EFE0 VA: 0x1806801E0 Slot: 80
	public float get_flexibleHeight() { }

	// RVA: 0x6801D0 Offset: 0x67EFD0 VA: 0x1806801D0 Slot: 81
	public float get_flexibleWidth() { }

	// RVA: 0x6801C0 Offset: 0x67EFC0 VA: 0x1806801C0 Slot: 82
	public float get_minWidth() { }

	// RVA: 0x680210 Offset: 0x67F010 VA: 0x180680210 Slot: 83
	public float get_minHeight() { }

	// RVA: 0x680200 Offset: 0x67F000 VA: 0x180680200
	public float get_maxWidth() { }

	// RVA: 0x6801F0 Offset: 0x67EFF0 VA: 0x1806801F0
	public float get_maxHeight() { }

	// RVA: 0x1DB0AB0 Offset: 0x1DAF8B0 VA: 0x181DB0AB0
	protected LayoutElement get_layoutElement() { }

	// RVA: 0x1DB1010 Offset: 0x1DAFE10 VA: 0x181DB1010 Slot: 84
	public virtual float get_preferredWidth() { }

	// RVA: 0x1DB0FF0 Offset: 0x1DAFDF0 VA: 0x181DB0FF0 Slot: 85
	public virtual float get_preferredHeight() { }

	// RVA: 0x1D9DDA0 Offset: 0x1D9CBA0 VA: 0x181D9DDA0 Slot: 86
	public virtual float get_renderedWidth() { }

	// RVA: 0x1D9DCC0 Offset: 0x1D9CAC0 VA: 0x181D9DCC0 Slot: 87
	public virtual float get_renderedHeight() { }

	// RVA: 0x1DB0B50 Offset: 0x1DAF950 VA: 0x181DB0B50 Slot: 88
	public int get_layoutPriority() { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 89
	protected virtual void LoadFontAsset() { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 90
	protected virtual void SetSharedMaterial(Material mat) { }

	// RVA: 0x4D7540 Offset: 0x4D6340 VA: 0x1804D7540 Slot: 91
	protected virtual Material GetMaterial(Material mat) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 92
	protected virtual void SetFontBaseMaterial(Material mat) { }

	// RVA: 0x4D7540 Offset: 0x4D6340 VA: 0x1804D7540 Slot: 93
	protected virtual Material[] GetSharedMaterials() { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 94
	protected virtual void SetSharedMaterials(Material[] materials) { }

	// RVA: 0x4D7540 Offset: 0x4D6340 VA: 0x1804D7540 Slot: 95
	protected virtual Material[] GetMaterials(Material[] mats) { }

	// RVA: 0x1D99390 Offset: 0x1D98190 VA: 0x181D99390 Slot: 96
	protected virtual Material CreateMaterialInstance(Material source) { }

	// RVA: 0x1DA82D0 Offset: 0x1DA70D0 VA: 0x181DA82D0
	protected void SetVertexColorGradient(TMP_ColorGradient gradient) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0
	protected void SetTextSortingOrder(VertexSortingOrder order) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0
	protected void SetTextSortingOrder(int[] order) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 97
	protected virtual void SetFaceColor(Color32 color) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 98
	protected virtual void SetOutlineColor(Color32 color) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 99
	protected virtual void SetOutlineThickness(float thickness) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 100
	protected virtual void SetShaderDepth() { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 101
	protected virtual void SetCulling() { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 102
	internal virtual void UpdateCulling() { }

	// RVA: 0x1D9D060 Offset: 0x1D9BE60 VA: 0x181D9D060 Slot: 103
	protected virtual float GetPaddingForMaterial() { }

	// RVA: 0x1D9D1B0 Offset: 0x1D9BFB0 VA: 0x181D9D1B0 Slot: 104
	protected virtual float GetPaddingForMaterial(Material mat) { }

	// RVA: 0x4D7540 Offset: 0x4D6340 VA: 0x1804D7540 Slot: 105
	protected virtual Vector3[] GetTextContainerLocalCorners() { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 106
	public virtual void ForceMeshUpdate(bool ignoreActiveState = False, bool forceTextReparsing = False) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 107
	public virtual void UpdateGeometry(Mesh mesh, int index) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 108
	public virtual void UpdateVertexData(TMP_VertexDataUpdateFlags flags) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 109
	public virtual void UpdateVertexData() { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 110
	public virtual void SetVertices(Vector3[] vertices) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 111
	public virtual void UpdateMeshPadding() { }

	// RVA: 0x1D994C0 Offset: 0x1D982C0 VA: 0x181D994C0 Slot: 47
	public override void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha) { }

	// RVA: 0x1D99450 Offset: 0x1D98250 VA: 0x181D99450 Slot: 49
	public override void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 112
	protected virtual void InternalCrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 113
	protected virtual void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale) { }

	// RVA: 0x1DA1D90 Offset: 0x1DA0B90 VA: 0x181DA1D90
	protected void ParseInputText() { }

	// RVA: 0x1DA2260 Offset: 0x1DA1060 VA: 0x181DA2260
	private void PopulateTextBackingArray(string sourceText) { }

	// RVA: 0x1DA2090 Offset: 0x1DA0E90 VA: 0x181DA2090
	private void PopulateTextBackingArray(string sourceText, int start, int length) { }

	// RVA: 0x1DA1F60 Offset: 0x1DA0D60 VA: 0x181DA1F60
	private void PopulateTextBackingArray(StringBuilder sourceText, int start, int length) { }

	// RVA: 0x1DA2170 Offset: 0x1DA0F70 VA: 0x181DA2170
	private void PopulateTextBackingArray(char[] sourceText, int start, int length) { }

	// RVA: 0x1DA2310 Offset: 0x1DA1110 VA: 0x181DA2310
	private void PopulateTextProcessingArray() { }

	// RVA: 0x1DA78F0 Offset: 0x1DA66F0 VA: 0x181DA78F0
	private void SetTextInternal(string sourceText) { }

	// RVA: 0x1DA7E20 Offset: 0x1DA6C20 VA: 0x181DA7E20
	public void SetText(string sourceText, bool syncTextInputBox = True) { }

	// RVA: 0x1DA8100 Offset: 0x1DA6F00 VA: 0x181DA8100
	public void SetText(string sourceText, float arg0) { }

	// RVA: 0x1DA79D0 Offset: 0x1DA67D0 VA: 0x181DA79D0
	public void SetText(string sourceText, float arg0, float arg1) { }

	// RVA: 0x1DA8060 Offset: 0x1DA6E60 VA: 0x181DA8060
	public void SetText(string sourceText, float arg0, float arg1, float arg2) { }

	// RVA: 0x1DA80B0 Offset: 0x1DA6EB0 VA: 0x181DA80B0
	public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3) { }

	// RVA: 0x1DA8000 Offset: 0x1DA6E00 VA: 0x181DA8000
	public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4) { }

	// RVA: 0x1DA7F30 Offset: 0x1DA6D30 VA: 0x181DA7F30
	public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5) { }

	// RVA: 0x1DA7F90 Offset: 0x1DA6D90 VA: 0x181DA7F90
	public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6) { }

	// RVA: 0x1DA7B80 Offset: 0x1DA6980 VA: 0x181DA7B80
	public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7) { }

	// RVA: 0x1DA7A10 Offset: 0x1DA6810 VA: 0x181DA7A10
	public void SetText(StringBuilder sourceText) { }

	// RVA: 0x1DA8150 Offset: 0x1DA6F50 VA: 0x181DA8150
	private void SetText(StringBuilder sourceText, int start, int length) { }

	// RVA: 0x1DA77E0 Offset: 0x1DA65E0 VA: 0x181DA77E0
	public void SetText(char[] sourceText) { }

	// RVA: 0x1DA8140 Offset: 0x1DA6F40 VA: 0x181DA8140
	public void SetText(char[] sourceText, int start, int length) { }

	// RVA: 0x1DA77E0 Offset: 0x1DA65E0 VA: 0x181DA77E0
	public void SetCharArray(char[] sourceText) { }

	// RVA: 0x1DA76A0 Offset: 0x1DA64A0 VA: 0x181DA76A0
	public void SetCharArray(char[] sourceText, int start, int length) { }

	// RVA: 0x1D9DFC0 Offset: 0x1D9CDC0 VA: 0x181D9DFC0
	private TMP_Style GetStyle(int hashCode) { }

	// RVA: 0x1DA3F80 Offset: 0x1DA2D80 VA: 0x181DA3F80
	private bool ReplaceOpeningStyleTag(ref TMP_Text.TextBackingContainer sourceText, int srcIndex, out int srcOffset, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex) { }

	// RVA: 0x1DA47D0 Offset: 0x1DA35D0 VA: 0x181DA47D0
	private bool ReplaceOpeningStyleTag(ref int[] sourceText, int srcIndex, out int srcOffset, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex) { }

	// RVA: 0x1DA3410 Offset: 0x1DA2210 VA: 0x181DA3410
	private void ReplaceClosingStyleTag(ref TMP_Text.TextBackingContainer sourceText, int srcIndex, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex) { }

	// RVA: 0x1DA3BA0 Offset: 0x1DA29A0 VA: 0x181DA3BA0
	private void ReplaceClosingStyleTag(ref int[] sourceText, int srcIndex, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex) { }

	// RVA: 0x1DA1080 Offset: 0x1D9FE80 VA: 0x181DA1080
	private bool InsertOpeningStyleTag(TMP_Style style, int srcIndex, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex) { }

	// RVA: 0x1DA0010 Offset: 0x1D9EE10 VA: 0x181DA0010
	private void InsertClosingStyleTag(ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex) { }

	// RVA: 0x1D9CED0 Offset: 0x1D9BCD0 VA: 0x181D9CED0
	private int GetMarkupTagHashCode(int[] tagDefinition, int readIndex) { }

	// RVA: 0x1D9CFA0 Offset: 0x1D9BDA0 VA: 0x181D9CFA0
	private int GetMarkupTagHashCode(TMP_Text.TextBackingContainer tagDefinition, int readIndex) { }

	// RVA: 0x1D9DE00 Offset: 0x1D9CC00 VA: 0x181D9DE00
	private int GetStyleHashCode(ref int[] text, int index, out int closeIndex) { }

	// RVA: 0x1D9DED0 Offset: 0x1D9CCD0 VA: 0x181D9DED0
	private int GetStyleHashCode(ref TMP_Text.TextBackingContainer text, int index, out int closeIndex) { }

	// RVA: -1 Offset: -1
	private void ResizeInternalArray<T>(ref T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xAD0240 Offset: 0xACF040 VA: 0x180AD0240
	|-TMP_Text.ResizeInternalArray<__Il2CppFullySharedGenericType>
	|
	|-RVA: 0xAD02A0 Offset: 0xACF0A0 VA: 0x180AD02A0
	|-TMP_Text.ResizeInternalArray<TMP_Text.UnicodeChar>
	*/

	// RVA: -1 Offset: -1
	private void ResizeInternalArray<T>(ref T[] array, int size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xAD01E0 Offset: 0xACEFE0 VA: 0x180AD01E0
	|-TMP_Text.ResizeInternalArray<__Il2CppFullySharedGenericType>
	|
	|-RVA: 0xAD0300 Offset: 0xACF100 VA: 0x180AD0300
	|-TMP_Text.ResizeInternalArray<TMP_Text.UnicodeChar>
	*/

	// RVA: 0x1D956A0 Offset: 0x1D944A0 VA: 0x181D956A0
	private void AddFloatToInternalTextBackingArray(float value, int padding, int precision, ref int writeIndex) { }

	// RVA: 0x1D95B70 Offset: 0x1D94970 VA: 0x181D95B70
	private void AddIntegerToInternalTextBackingArray(double number, int padding, ref int writeIndex) { }

	// RVA: 0x1DA1800 Offset: 0x1DA0600 VA: 0x181DA1800
	private string InternalTextBackingArrayToString() { }

	// RVA: 0x4D7540 Offset: 0x4D6340 VA: 0x1804D7540 Slot: 114
	internal virtual int SetArraySizes(TMP_Text.UnicodeChar[] unicodeChars) { }

	// RVA: 0x1D9DA20 Offset: 0x1D9C820 VA: 0x181D9DA20
	public Vector2 GetPreferredValues() { }

	// RVA: 0x1D9D680 Offset: 0x1D9C480 VA: 0x181D9D680
	public Vector2 GetPreferredValues(float width, float height) { }

	// RVA: 0x1D9D700 Offset: 0x1D9C500 VA: 0x181D9D700
	public Vector2 GetPreferredValues(string text) { }

	// RVA: 0x1D9D8C0 Offset: 0x1D9C6C0 VA: 0x181D9D8C0
	public Vector2 GetPreferredValues(string text, float width, float height) { }

	// RVA: 0x1D9DA80 Offset: 0x1D9C880 VA: 0x181D9DA80
	protected float GetPreferredWidth() { }

	// RVA: 0x1D9DC10 Offset: 0x1D9CA10 VA: 0x181D9DC10
	private float GetPreferredWidth(Vector2 margin) { }

	// RVA: 0x1D9D480 Offset: 0x1D9C280 VA: 0x181D9D480
	protected float GetPreferredHeight() { }

	// RVA: 0x1D9D3C0 Offset: 0x1D9C1C0 VA: 0x181D9D3C0
	private float GetPreferredHeight(Vector2 margin) { }

	// RVA: 0x1D9DD30 Offset: 0x1D9CB30 VA: 0x181D9DD30
	public Vector2 GetRenderedValues() { }

	// RVA: 0x1D9DCF0 Offset: 0x1D9CAF0 VA: 0x181D9DCF0
	public Vector2 GetRenderedValues(bool onlyVisibleCharacters) { }

	// RVA: 0x1D9DDA0 Offset: 0x1D9CBA0 VA: 0x181D9DDA0
	private float GetRenderedWidth() { }

	// RVA: 0x1D9DD70 Offset: 0x1D9CB70 VA: 0x181D9DD70
	protected float GetRenderedWidth(bool onlyVisibleCharacters) { }

	// RVA: 0x1D9DCC0 Offset: 0x1D9CAC0 VA: 0x181D9DCC0
	private float GetRenderedHeight() { }

	// RVA: 0x1D9DC90 Offset: 0x1D9CA90 VA: 0x181D9DC90
	protected float GetRenderedHeight(bool onlyVisibleCharacters) { }

	// RVA: 0x1D961D0 Offset: 0x1D94FD0 VA: 0x181D961D0 Slot: 115
	protected virtual Vector2 CalculatePreferredValues(ref float fontSize, Vector2 marginSize, bool isTextAutoSizingEnabled, bool isWordWrappingEnabled) { }

	// RVA: 0x1488F70 Offset: 0x1487D70 VA: 0x181488F70 Slot: 116
	protected virtual Bounds GetCompoundBounds() { }

	// RVA: 0x1D9CB60 Offset: 0x1D9B960 VA: 0x181D9CB60 Slot: 117
	internal virtual Rect GetCanvasSpaceClippingRect() { }

	// RVA: 0x1D9E3F0 Offset: 0x1D9D1F0 VA: 0x181D9E3F0
	protected Bounds GetTextBounds() { }

	// RVA: 0x1D9E0A0 Offset: 0x1D9CEA0 VA: 0x181D9E0A0
	protected Bounds GetTextBounds(bool onlyVisibleCharacters) { }

	// RVA: 0x1D95D00 Offset: 0x1D94B00 VA: 0x181D95D00
	protected void AdjustLineOffset(int startIndex, int endIndex, float offset) { }

	// RVA: 0x1DA4CC0 Offset: 0x1DA3AC0 VA: 0x181DA4CC0
	protected void ResizeLineExtents(int size) { }

	// RVA: 0x4D7540 Offset: 0x4D6340 VA: 0x1804D7540 Slot: 118
	public virtual TMP_TextInfo GetTextInfo(string text) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 119
	public virtual void ComputeMarginSize() { }

	// RVA: 0x1DA0780 Offset: 0x1D9F580 VA: 0x181DA0780
	protected void InsertNewLine(int i, float baseScale, float currentElementScale, float currentEmScale, float glyphAdjustment, float boldSpacingAdjustment, float characterSpacingAdjustment, float width, float lineGap, ref bool isMaxVisibleDescenderSet, ref float maxVisibleDescender) { }

	// RVA: 0x1DA7130 Offset: 0x1DA5F30 VA: 0x181DA7130
	protected void SaveWordWrappingState(ref WordWrapState state, int index, int count) { }

	// RVA: 0x1DA4F20 Offset: 0x1DA3D20 VA: 0x181DA4F20
	protected int RestoreWordWrappingState(ref WordWrapState state) { }

	// RVA: 0x1DA5520 Offset: 0x1DA4320 VA: 0x181DA5520 Slot: 120
	protected virtual void SaveGlyphVertexInfo(float padding, float style_padding, Color32 vertexColor) { }

	// RVA: 0x1DA6790 Offset: 0x1DA5590 VA: 0x181DA6790 Slot: 121
	protected virtual void SaveSpriteVertexInfo(Color32 vertexColor) { }

	// RVA: 0x1D9AA80 Offset: 0x1D99880 VA: 0x181D9AA80 Slot: 122
	protected virtual void FillCharacterVertexBuffers(int i, int index_X4) { }

	// RVA: 0x1D9B360 Offset: 0x1D9A160 VA: 0x181D9B360 Slot: 123
	protected virtual void FillCharacterVertexBuffers(int i, int index_X4, bool isVolumetric) { }

	// RVA: 0x1D9C1C0 Offset: 0x1D9AFC0 VA: 0x181D9C1C0 Slot: 124
	protected virtual void FillSpriteVertexBuffers(int i, int index_X4) { }

	// RVA: 0x1D99AE0 Offset: 0x1D988E0 VA: 0x181D99AE0 Slot: 125
	protected virtual void DrawUnderlineMesh(Vector3 start, Vector3 end, ref int index, float startScale, float endScale, float maxScale, float sdfScale, Color32 underlineColor) { }

	// RVA: 0x1D99550 Offset: 0x1D98350 VA: 0x181D99550 Slot: 126
	protected virtual void DrawTextHighlight(Vector3 start, Vector3 end, ref int index, Color32 highlightColor) { }

	// RVA: 0x1DA19C0 Offset: 0x1DA07C0 VA: 0x181DA19C0
	protected void LoadDefaultSettings() { }

	// RVA: 0x1D9DDD0 Offset: 0x1D9CBD0 VA: 0x181D9DDD0
	protected void GetSpecialCharacters(TMP_FontAsset fontAsset) { }

	// RVA: 0x1D9CB90 Offset: 0x1D9B990 VA: 0x181D9CB90
	protected void GetEllipsisSpecialCharacter(TMP_FontAsset fontAsset) { }

	// RVA: 0x1D9F450 Offset: 0x1D9E250 VA: 0x181D9F450
	protected void GetUnderlineSpecialCharacter(TMP_FontAsset fontAsset) { }

	// RVA: 0x1DA4C60 Offset: 0x1DA3A60 VA: 0x181DA4C60
	protected void ReplaceTagWithCharacter(int[] chars, int insertionIndex, int tagLength, char c) { }

	// RVA: 0x1D9CE40 Offset: 0x1D9BC40 VA: 0x181D9CE40
	protected TMP_FontAsset GetFontAssetForWeight(int fontWeight) { }

	// RVA: 0x1D9E6D0 Offset: 0x1D9D4D0 VA: 0x181D9E6D0
	internal TMP_TextElement GetTextElement(uint unicode, TMP_FontAsset fontAsset, FontStyles fontStyle, FontWeight fontWeight, out bool isUsingAlternativeTypeface) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 127
	protected virtual void SetActiveSubMeshes(bool state) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 128
	protected virtual void DestroySubMeshObjects() { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 129
	public virtual void ClearMesh() { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 130
	public virtual void ClearMesh(bool uploadGeometry) { }

	// RVA: 0x1D9D2D0 Offset: 0x1D9C0D0 VA: 0x181D9D2D0 Slot: 131
	public virtual string GetParsedText() { }

	// RVA: 0x1DA18D0 Offset: 0x1DA06D0 VA: 0x181DA18D0
	internal bool IsSelfOrLinkedAncestor(TMP_Text targetTextComponent) { }

	// RVA: 0x1DA32D0 Offset: 0x1DA20D0 VA: 0x181DA32D0
	internal void ReleaseLinkedTextComponent(TMP_Text targetTextComponent) { }

	// RVA: 0x1DA1D50 Offset: 0x1DA0B50 VA: 0x181DA1D50
	protected Vector2 PackUV(float x, float y, float scale) { }

	// RVA: 0x1DA1D10 Offset: 0x1DA0B10 VA: 0x181DA1D10
	protected float PackUV(float x, float y) { }

	// RVA: 0x4593E0 Offset: 0x4581E0 VA: 0x1804593E0 Slot: 132
	internal virtual void InternalUpdate() { }

	// RVA: 0x1D9FEF0 Offset: 0x1D9ECF0 VA: 0x181D9FEF0
	protected int HexToInt(char hex) { }

	// RVA: 0x1D9ECC0 Offset: 0x1D9DAC0 VA: 0x181D9ECC0
	protected int GetUTF16(string text, int i) { }

	// RVA: 0x1D9EBF0 Offset: 0x1D9D9F0 VA: 0x181D9EBF0
	protected int GetUTF16(int[] text, int i) { }

	// RVA: 0x1D9EBF0 Offset: 0x1D9D9F0 VA: 0x181D9EBF0
	internal int GetUTF16(uint[] text, int i) { }

	// RVA: 0x1D9EB10 Offset: 0x1D9D910 VA: 0x181D9EB10
	protected int GetUTF16(StringBuilder text, int i) { }

	// RVA: 0x1D9EDA0 Offset: 0x1D9DBA0 VA: 0x181D9EDA0
	private int GetUTF16(TMP_Text.TextBackingContainer text, int i) { }

	// RVA: 0x1D9EE50 Offset: 0x1D9DC50 VA: 0x181D9EE50
	protected int GetUTF32(string text, int i) { }

	// RVA: 0x1D9EFE0 Offset: 0x1D9DDE0 VA: 0x181D9EFE0
	protected int GetUTF32(int[] text, int i) { }

	// RVA: 0x1D9EFE0 Offset: 0x1D9DDE0 VA: 0x181D9EFE0
	internal int GetUTF32(uint[] text, int i) { }

	// RVA: 0x1D9F2C0 Offset: 0x1D9E0C0 VA: 0x181D9F2C0
	protected int GetUTF32(StringBuilder text, int i) { }

	// RVA: 0x1D9F160 Offset: 0x1D9DF60 VA: 0x181D9F160
	private int GetUTF32(TMP_Text.TextBackingContainer text, int i) { }

	// RVA: 0x1D9F880 Offset: 0x1D9E680 VA: 0x181D9F880
	protected Color32 HexCharsToColor(char[] hexChars, int tagCount) { }

	// RVA: 0x1D9F5B0 Offset: 0x1D9E3B0 VA: 0x181D9F5B0
	protected Color32 HexCharsToColor(char[] hexChars, int startIndex, int length) { }

	// RVA: 0x1D9CAA0 Offset: 0x1D9B8A0 VA: 0x181D9CAA0
	private int GetAttributeParameters(char[] chars, int startIndex, int length, ref float[] parameters) { }

	// RVA: 0x1D99360 Offset: 0x1D98160 VA: 0x181D99360
	protected float ConvertToFloat(char[] chars, int startIndex, int length) { }

	// RVA: 0x1D991D0 Offset: 0x1D97FD0 VA: 0x181D991D0
	protected float ConvertToFloat(char[] chars, int startIndex, int length, out int lastIndex) { }

	// RVA: 0x1DA8380 Offset: 0x1DA7180 VA: 0x181DA8380
	internal bool ValidateHtmlTag(TMP_Text.UnicodeChar[] chars, int startIndex, out int endIndex) { }

	// RVA: 0x1DAF7F0 Offset: 0x1DAE5F0 VA: 0x181DAF7F0
	protected void .ctor() { }

	// RVA: 0x1DAF230 Offset: 0x1DAE030 VA: 0x181DAF230
	private static void .cctor() { }
}