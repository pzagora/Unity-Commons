#if UNITY_EDITOR && !ZAGORA_UNITEXT
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    // ReSharper disable once InconsistentNaming
    public class TextBakerCJK : EditorWindow
    {
        private Font _targetFont;

        // Language options
        private bool _includeChinese;
        private bool _includeJapanese;
        private bool _includeKorean;

        // CJK kanji options
        private bool _includeCjkUnified; // 4E00~9FBF
        private bool _includeCjkExtensionB; // U+20000~U+2A6DF
        private bool _includeCjkCompatibility; // U+F900~U+FAFF
        private bool _includeCjkCompatibilitySupplement; // U+2F800~U+2FA1F
        private bool _includeCjkRadicals; // U+2E80~U+2EFF

        // Korean options
        private bool _includeKs1001; // KS-1001
        private bool _includeFullHangul; // Full Hangul
        private bool _includeHangulJamo; // Hangul Jamo
        private bool _includeHangulCompatibilityJamo; // Hangul Compatibility Jamo
        private bool _includeHangulJamoExtendedA; // Hangul Jamo Extended-A
        private bool _includeHangulJamoExtendedB; // Hangul Jamo Extended-B

        // Japanese options
        private bool _includeHiragana; // U+3040~U+309F
        private bool _includeKatakana; // U+30A0~U+30FF
        private bool _includeKatakanaPhoneticExt; // U+31F0~U+31FF
        
        // Chinese options
        private bool _includeCommon3500;
        private bool _includeCommon7000;

        // Output settings
        private string _outputFolderPath = "Assets";
        private string _outputFileName = "GeneratedFont.asset";

        // Debug output
        private bool _outputMissingCharactersAsTxtFile;

        // Constants
        private const int AtlasSize = 2048;
        private const int CharacterSize = 100;
        private const float PaddingRatio = 0.1f;
        private const string Korean2350Characters = "korean_2350";
        private const string ChineseCommon3500Characters = "chinese_common_3500";
        private const string ChineseCommon7000Characters = "chinese_common_7000";

        private readonly Dictionary<string, (int start, int end)> _predefinedRanges = new()
        {
            // Korean
            { "KS X 1001 Hangul", (0x0000, 0x0000) }, // Use .txt file.
            { "Full Hangul Syllables (KS1001 included)", (0xAC00, 0xD7A3) },
            { "Hangul Jamo", (0x1100, 0x11FF) },
            { "Hangul Compatibility Jamo", (0x3130, 0x318F) },
            { "Hangul Jamo Extended-A", (0xA960, 0xA97F) },
            { "Hangul Jamo Extended-B", (0xD7B0, 0xD7FF) },

            // Japanese
            { "Hiragana", (0x3040, 0x309F) },
            { "Katakana", (0x30A0, 0x30FF) },
            { "KatakanaPhoneticExt", (0x31F0, 0x31FF) },
            
            // Chinese
            { "Common 3500", (0x0000, 0x0000) }, // Use .txt file.
            { "Common 7000", (0x0000, 0x0000) }, // Use .txt file.

            // CJK
            { "CJK Unified Ideographs", (0x4E00, 0x9FBF) },
            { "CJK Unified Ideographs Extension B", (0x20000, 0x2A6DF) },
            { "CJK Compatibility Ideographs", (0xF900, 0xFAFF) },
            { "CJK Compatibility Ideographs Supplement", (0x2F800, 0x2FA1F) },
            { "CJK Radicals Supplement", (0x2E80, 0x2EFF) }
        };

        [MenuItem("Window/TextMeshPro/Font Asset Creator CJK", false, 2026)]
        public static void ShowWindow()
        {
            GetWindow<TextBakerCJK>("Font Atlas Generator");
        }

        private void CreateGUI()
        {
            var scroll = InspectorLayout.AddSettingsScrollView(rootVisualElement);
            var root = InspectorLayout.Create(projectSettings: true);
            scroll.Add(root);

            var font = InspectorLayout.AddSection(root, "Font Atlas Generator");
            var target = InspectorLayout.AlignField(new ObjectField("Target Font") { objectType = typeof(Font), value = _targetFont });
            target.RegisterValueChangedCallback(evt => _targetFont = evt.newValue as Font);
            font.Add(target);
            var languages = InspectorLayout.AddSection(root, "Languages");
            var cjk = InspectorLayout.AddSection(root, "CJK Options");
            var korean = InspectorLayout.AddSection(root, "Korean Options");
            var japanese = InspectorLayout.AddSection(root, "Japanese Options");
            var chinese = InspectorLayout.AddSection(root, "Chinese Options");
            AddToggle(languages, "Chinese", _includeChinese, value => { _includeChinese = value; Refresh(); });
            AddToggle(languages, "Japanese", _includeJapanese, value => { _includeJapanese = value; Refresh(); });
            AddToggle(languages, "Korean", _includeKorean, value => { _includeKorean = value; Refresh(); });

            AddToggle(cjk, "CJK Unified Ideographs", _includeCjkUnified, value => _includeCjkUnified = value);
            AddToggle(cjk, "CJK Unified Ideographs Extension B", _includeCjkExtensionB, value => _includeCjkExtensionB = value);
            AddToggle(cjk, "CJK Compatibility Ideographs", _includeCjkCompatibility, value => _includeCjkCompatibility = value);
            AddToggle(cjk, "CJK Compatibility Ideographs Supplement", _includeCjkCompatibilitySupplement, value => _includeCjkCompatibilitySupplement = value);
            AddToggle(cjk, "CJK Radicals Supplement", _includeCjkRadicals, value => _includeCjkRadicals = value);

            AddToggle(korean, "KS-1001 (B0A0-C8FF)", _includeKs1001, value => _includeKs1001 = value);
            AddToggle(korean, "Full Hangul (AC00-D7A3)", _includeFullHangul, value => _includeFullHangul = value);
            AddToggle(korean, "Hangul Jamo (1100-11FF)", _includeHangulJamo, value => _includeHangulJamo = value);
            AddToggle(korean, "Hangul Compatibility Jamo (3130-318F)", _includeHangulCompatibilityJamo, value => _includeHangulCompatibilityJamo = value);
            AddToggle(korean, "Hangul Jamo Extended-A (A960-A97F)", _includeHangulJamoExtendedA, value => _includeHangulJamoExtendedA = value);
            AddToggle(korean, "Hangul Jamo Extended-B (D7B0-D7FF)", _includeHangulJamoExtendedB, value => _includeHangulJamoExtendedB = value);

            AddToggle(japanese, "Hiragana (3040-309F)", _includeHiragana, value => _includeHiragana = value);
            AddToggle(japanese, "Katakana (30A0-30FF)", _includeKatakana, value => _includeKatakana = value);
            AddToggle(japanese, "Katakana Phonetic Extensions (31F0-31FF)", _includeKatakanaPhoneticExt, value => _includeKatakanaPhoneticExt = value);

            var common = new InspectorDropdown("Common Characters");
            common.SetOptions(new[] { new InspectorDropdown.Option("None"), new InspectorDropdown.Option("3,500"), new InspectorDropdown.Option("7,000") },
                _includeCommon3500 ? 1 : _includeCommon7000 ? 2 : 0);
            common.RegisterValueChangedCallback(evt =>
            {
                _includeCommon3500 = evt.newValue == 1;
                _includeCommon7000 = evt.newValue == 2;
            });
            chinese.Add(common);

            var output = InspectorLayout.AddSection(root, "Output Settings");
            var folder = InspectorLayout.AlignField(new TextField("Output Folder Path") { value = _outputFolderPath });
            folder.RegisterValueChangedCallback(evt => _outputFolderPath = evt.newValue);
            output.Add(folder);
            output.Add(InspectorLayout.ActionButton("Browse", () =>
            {
                var selected = EditorUtility.OpenFolderPanel("Select Output Folder", Application.dataPath, "");
                if (string.IsNullOrEmpty(selected))
                    return;

                folder.value = selected.StartsWith(Application.dataPath)
                    ? "Assets" + selected.Substring(Application.dataPath.Length) : selected;
            }));
            var file = InspectorLayout.AlignField(new TextField("Output File Name") { value = _outputFileName });
            file.RegisterValueChangedCallback(evt => _outputFileName = evt.newValue);
            output.Add(file);
            AddToggle(output, "Output Missing Characters as TXT File", _outputMissingCharactersAsTxtFile, value => _outputMissingCharactersAsTxtFile = value);
            output.Add(InspectorLayout.ActionButton("Generate Font Atlas", GenerateAtlases, primary: true));
            Refresh();

            void Refresh()
            {
                SetVisible(cjk, _includeChinese || _includeJapanese || _includeKorean);
                SetVisible(korean, _includeKorean);
                SetVisible(japanese, _includeJapanese);
                SetVisible(chinese, _includeChinese);
            }
        }

        private static void SetVisible(VisualElement section, bool visible)
            => section.parent.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;

        private static void AddToggle(VisualElement section, string label, bool value, System.Action<bool> changed)
        {
            var toggle = InspectorLayout.AlignField(new Toggle(label) { value = value });
            toggle.AddToClassList("zagora-checkbox");
            toggle.RegisterValueChangedCallback(evt => changed(evt.newValue));
            section.Add(toggle);
        }

        private void GenerateAtlases()
        {
            if (_targetFont == null)
            {
                CommonsLog.Error(nameof(TextBakerCJK), "Target Font must be assigned!");
                return;
            }

            if (string.IsNullOrEmpty(_outputFolderPath) || string.IsNullOrEmpty(_outputFileName))
            {
                CommonsLog.Error(nameof(TextBakerCJK), "Output folder path and file name must be specified!");
                return;
            }

            var codePoints = new HashSet<int>();

            // Korean
            if (_includeKorean)
            {
                if (_includeKs1001)
                {
                    string korean2350Characters = LoadCharactersFromTxt(Korean2350Characters);
                    foreach (char c in korean2350Characters)
                    {
                        codePoints.Add(c);
                    }
                }

                if (_includeFullHangul)
                    AddCharactersFromRange(_predefinedRanges["Full Hangul Syllables (KS1001 included)"], codePoints);

                if (_includeHangulJamo)
                    AddCharactersFromRange(_predefinedRanges["Hangul Jamo"], codePoints);

                if (_includeHangulCompatibilityJamo)
                    AddCharactersFromRange(_predefinedRanges["Hangul Compatibility Jamo"], codePoints);

                if (_includeHangulJamoExtendedA)
                    AddCharactersFromRange(_predefinedRanges["Hangul Jamo Extended-A"], codePoints);

                if (_includeHangulJamoExtendedB)
                    AddCharactersFromRange(_predefinedRanges["Hangul Jamo Extended-B"], codePoints);
            }

            // Japanese
            if (_includeJapanese)
            {
                if (_includeHiragana)
                    AddCharactersFromRange(_predefinedRanges["Hiragana"], codePoints);

                if (_includeKatakana)
                    AddCharactersFromRange(_predefinedRanges["Katakana"], codePoints);

                if (_includeKatakanaPhoneticExt)
                    AddCharactersFromRange(_predefinedRanges["KatakanaPhoneticExt"], codePoints);
            }

            // Chinese
            if (_includeChinese)
            {
                if (_includeCommon3500)
                {
                    string common3500Characters = LoadCharactersFromTxt(ChineseCommon3500Characters);
                    foreach (char c in common3500Characters)
                    {
                        codePoints.Add(c);
                    }
                }

                if (_includeCommon7000)
                {
                    string common7000Characters = LoadCharactersFromTxt(ChineseCommon7000Characters);
                    foreach (char c in common7000Characters)
                    {
                        codePoints.Add(c);
                    }
                }

                // 여기서 CJK Unified 등도 추가 가능하지만, 이미 아래 CJK 섹션에 있음.
            }

            // CJK
            if (_includeChinese || _includeJapanese || _includeKorean)
            {
                if (_includeCjkUnified)
                    AddCharactersFromRange(_predefinedRanges["CJK Unified Ideographs"], codePoints);

                if (_includeCjkExtensionB)
                    AddCharactersFromRange(_predefinedRanges["CJK Unified Ideographs Extension B"], codePoints);

                if (_includeCjkCompatibility)
                    AddCharactersFromRange(_predefinedRanges["CJK Compatibility Ideographs"], codePoints);

                if (_includeCjkCompatibilitySupplement)
                    AddCharactersFromRange(_predefinedRanges["CJK Compatibility Ideographs Supplement"], codePoints);

                if (_includeCjkRadicals)
                    AddCharactersFromRange(_predefinedRanges["CJK Radicals Supplement"], codePoints);
            }

            // int -> uint
            uint[] unicodeArray = codePoints.Select(cp => (uint)cp).ToArray();

            // Create font asset in dynamic mode with multi atlas support = true
            int padding = Mathf.CeilToInt(CharacterSize * PaddingRatio);
            
            TMP_FontAsset tmpFontAsset = TMP_FontAsset.CreateFontAsset(
                _targetFont,
                CharacterSize,
                padding,
                GlyphRenderMode.SDFAA,
                AtlasSize,
                AtlasSize,
                AtlasPopulationMode.Dynamic, // Dynamic mode
                true // multiAtlasSupport enabled
            );

            Debug.Assert(tmpFontAsset != null, "Failed to create TMP_FontAsset!");

            // In dynamic mode, atlas and material are not automatically created at edit-time.
            // Let's create an initial empty atlas and material to avoid missing references.
            CreateInitialAtlasAndMaterial(tmpFontAsset);

            // Save the font asset
            string assetPath = Path.Combine(_outputFolderPath, _outputFileName);
            if (!assetPath.StartsWith("Assets"))
            {
                CommonsLog.Error(nameof(TextBakerCJK), "Output path must be inside the Assets folder.");
                return;
            }

            AssetDatabase.CreateAsset(tmpFontAsset, assetPath);

            // Add the created atlas texture and material as sub assets
            var atlasTexture = tmpFontAsset.atlasTextures != null && tmpFontAsset.atlasTextures.Length > 0
                ? tmpFontAsset.atlasTextures[0]
                : null;
            if (atlasTexture != null)
                AssetDatabase.AddObjectToAsset(atlasTexture, tmpFontAsset);

            if (tmpFontAsset.material != null)
                AssetDatabase.AddObjectToAsset(tmpFontAsset.material, tmpFontAsset);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            tmpFontAsset.ReadFontAssetDefinition();
            
            // Call HasCharacters with tryAddCharacter = true to populate as many chars as possible.
            bool success = tmpFontAsset.HasCharacters(UnicodeUintArrayToString(unicodeArray), out uint[] missingCharacters, false, true);

            CommonsLog.Event(nameof(TextBakerCJK), $"Font atlas generation completed! Saved at {assetPath}");

            if (!success && missingCharacters != null && missingCharacters.Length > 0 && _outputMissingCharactersAsTxtFile)
            {
                string missingCharactersFilePath = Path.Combine(_outputFolderPath, $"{_outputFileName}_MissingCharacters.txt");
                var missingCharactersString = UnicodeUintArrayToString(missingCharacters);
                File.WriteAllText(missingCharactersFilePath, missingCharactersString);
                CommonsLog.Event(nameof(TextBakerCJK), $"Missing characters saved at {missingCharactersFilePath}");
                AssetDatabase.Refresh();
            }
        }

        private void CreateInitialAtlasAndMaterial(TMP_FontAsset fontAsset)
        {
            // If atlasTextures is null or empty, create a minimal placeholder atlas.
            if (fontAsset.atlasTextures == null || fontAsset.atlasTextures.Length == 0)
            {
                // Create a small empty texture (e.g. 64x64) as initial atlas
                Texture2D placeholderAtlas = new Texture2D(64, 64, TextureFormat.Alpha8, false, true);
                // Fill with transparent pixels
                var fill = new Color32[64 * 64];
                for (int i = 0; i < fill.Length; i++) fill[i] = new Color32(0,0,0,0);
                placeholderAtlas.SetPixels32(fill);
                placeholderAtlas.Apply(false, false);
                placeholderAtlas.name = "Placeholder Atlas";

                fontAsset.atlasTextures = new[] { placeholderAtlas };
            }

            // If material is null, create a default material referencing the atlas
            if (fontAsset.material == null)
            {
                Shader sdfShader = Shader.Find("TextMeshPro/Distance Field");
                Material mat = new Material(sdfShader);
                mat.name = "Font Material";
                mat.SetTexture(ShaderUtilities.ID_MainTex, fontAsset.atlasTextures[0]);
                fontAsset.material = mat;
            }
        }

        private string LoadCharactersFromTxt(string fileName)
        {
            TextAsset txt = Resources.Load<TextAsset>(fileName);
            if (txt == null)
            {
                CommonsLog.Error(nameof(TextBakerCJK), $"{fileName}.txt not found in Resources!");
                return string.Empty;
            }

            return txt.text;
        }

        private string UnicodeUintArrayToString(uint[] unicodeArray)
        {
            Debug.Assert(unicodeArray != null, "Unicode array is null!");

            return string.Join("", unicodeArray.Select(cp => char.ConvertFromUtf32((int)cp)));
        }

        private void AddCharactersFromRange((int start, int end) range, HashSet<int> characters)
        {
            for (int i = range.start; i <= range.end; i++)
            {
                characters.Add(i);
            }
        }
    }
}
#endif
