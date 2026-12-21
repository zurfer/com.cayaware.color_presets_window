#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cayaware.ColorPresetsWindow.EditorTools
{
    /// <summary>
    /// Unity 6 Editor Window displaying all static UnityEngine.Color presets in a searchable,
    /// sortable UI Toolkit MultiColumnListView table with quick copy actions.
    /// Place this script inside any "Editor" folder (e.g., Assets/Editor/ColorPresetsWindow.cs).
    /// </summary>
    public sealed class ColorPresetsWindow : EditorWindow
    {
        [MenuItem("Tools/Cayaware/Color Presets Table")]
        public static void ShowWindow()
        {
            var window = GetWindow<ColorPresetsWindow>();
            window.titleContent = new GUIContent("Color Presets", EditorGUIUtility.IconContent("ColorPicker.ColorCycle").image);
            window.minSize = new Vector2(880f, 520f);
            window.Show();
        }

        private sealed class ColorPresetEntry
        {
            public readonly string Name;
            public readonly Color ColorValue;
            public readonly Color32 Color32Value;
            public readonly string RgbaPresetText;
            public readonly string RgbaFloatArgs;
            public readonly string HexRgba;
            public readonly float Hue;
            public readonly float Saturation;
            public readonly float Brightness;
            public readonly float Luminance;
            public readonly bool ExistsOnUnityColor;

            public ColorPresetEntry(string name, float r, float g, float b, float a, string rgbaFloatArgs, HashSet<string> unityColorProps)
            {
                Name = name;
                ColorValue = new Color(r, g, b, a);
                Color32Value = ColorValue;
                RgbaFloatArgs = rgbaFloatArgs;
                RgbaPresetText = $"RGBA({rgbaFloatArgs})";
                HexRgba = $"#{ColorUtility.ToHtmlStringRGBA(ColorValue)}";
                Color.RGBToHSV(ColorValue, out Hue, out Saturation, out Brightness);
                Luminance = 0.2126f * r + 0.7152f * g + 0.0722f * b;
                ExistsOnUnityColor = unityColorProps.Contains(name);
            }
        }

        private static List<ColorPresetEntry> s_allPresets;

        private static List<ColorPresetEntry> GetAllPresets()
        {
            if (s_allPresets != null)
                return s_allPresets;

            var publicStaticProps = new HashSet<string>(
                typeof(Color)
                    .GetProperties(BindingFlags.Public | BindingFlags.Static)
                    .Where(p => p.PropertyType == typeof(Color))
                    .Select(p => p.Name),
                StringComparer.Ordinal
            );

            static ColorPresetEntry E(string name, float r, float g, float b, float a, string args, HashSet<string> props)
                => new ColorPresetEntry(name, r, g, b, a, args, props);

            s_allPresets = new List<ColorPresetEntry>(160)
            {
                E("aliceBlue", 0.9411765f, 0.9725491f, 1f, 1f, "0.9411765f, 0.9725491f, 1f, 1f", publicStaticProps),
                E("antiqueWhite", 0.9803922f, 0.9215687f, 0.8431373f, 1f, "0.9803922f, 0.9215687f, 0.8431373f, 1f", publicStaticProps),
                E("aquamarine", 0.4980392f, 1f, 0.8313726f, 1f, "0.4980392f, 1f, 0.8313726f, 1f", publicStaticProps),
                E("azure", 0.9411765f, 1f, 1f, 1f, "0.9411765f, 1f, 1f, 1f", publicStaticProps),
                E("beige", 0.9607844f, 0.9607844f, 0.8627452f, 1f, "0.9607844f, 0.9607844f, 0.8627452f, 1f", publicStaticProps),
                E("bisque", 1f, 0.8941177f, 0.7686275f, 1f, "1f, 0.8941177f, 0.7686275f, 1f", publicStaticProps),
                E("black", 0f, 0f, 0f, 1f, "0f, 0f, 0f, 1f", publicStaticProps),
                E("blanchedAlmond", 1f, 0.9215687f, 0.8039216f, 1f, "1f, 0.9215687f, 0.8039216f, 1f", publicStaticProps),
                E("blue", 0f, 0f, 1f, 1f, "0f, 0f, 1f, 1f", publicStaticProps),
                E("blueViolet", 0.5411765f, 0.1686275f, 0.8862746f, 1f, "0.5411765f, 0.1686275f, 0.8862746f, 1f", publicStaticProps),
                E("brown", 0.6470588f, 0.1647059f, 0.1647059f, 1f, "0.6470588f, 0.1647059f, 0.1647059f, 1f", publicStaticProps),
                E("burlywood", 0.8705883f, 0.7215686f, 0.5294118f, 1f, "0.8705883f, 0.7215686f, 0.5294118f, 1f", publicStaticProps),
                E("cadetBlue", 0.372549f, 0.6196079f, 0.627451f, 1f, "0.372549f, 0.6196079f, 0.627451f, 1f", publicStaticProps),
                E("chartreuse", 0.4980392f, 1f, 0f, 1f, "0.4980392f, 1f, 0f, 1f", publicStaticProps),
                E("chocolate", 0.8235295f, 0.4117647f, 0.1176471f, 1f, "0.8235295f, 0.4117647f, 0.1176471f, 1f", publicStaticProps),
                E("clear", 0f, 0f, 0f, 0f, "0f, 0f, 0f, 0f", publicStaticProps),
                E("coral", 1f, 0.4980392f, 0.3137255f, 1f, "1f, 0.4980392f, 0.3137255f, 1f", publicStaticProps),
                E("cornflowerBlue", 0.3921569f, 0.5843138f, 0.9294118f, 1f, "0.3921569f, 0.5843138f, 0.9294118f, 1f", publicStaticProps),
                E("cornsilk", 1f, 0.9725491f, 0.8627452f, 1f, "1f, 0.9725491f, 0.8627452f, 1f", publicStaticProps),
                E("crimson", 0.8627452f, 0.07843138f, 0.2352941f, 1f, "0.8627452f, 0.07843138f, 0.2352941f, 1f", publicStaticProps),
                E("cyan", 0f, 1f, 1f, 1f, "0f, 1f, 1f, 1f", publicStaticProps),
                E("darkBlue", 0f, 0f, 0.5450981f, 1f, "0f, 0f, 0.5450981f, 1f", publicStaticProps),
                E("darkCyan", 0f, 0.5450981f, 0.5450981f, 1f, "0f, 0.5450981f, 0.5450981f, 1f", publicStaticProps),
                E("darkGoldenRod", 0.7215686f, 0.5254902f, 0.04313726f, 1f, "0.7215686f, 0.5254902f, 0.04313726f, 1f", publicStaticProps),
                E("darkGray", 0.6627451f, 0.6627451f, 0.6627451f, 1f, "0.6627451f, 0.6627451f, 0.6627451f, 1f", publicStaticProps),
                E("darkGreen", 0f, 0.3921569f, 0f, 1f, "0f, 0.3921569f, 0f, 1f", publicStaticProps),
                E("darkKhaki", 0.7411765f, 0.7176471f, 0.4196079f, 1f, "0.7411765f, 0.7176471f, 0.4196079f, 1f", publicStaticProps),
                E("darkMagenta", 0.5450981f, 0f, 0.5450981f, 1f, "0.5450981f, 0f, 0.5450981f, 1f", publicStaticProps),
                E("darkOliveGreen", 0.3333333f, 0.4196079f, 0.1843137f, 1f, "0.3333333f, 0.4196079f, 0.1843137f, 1f", publicStaticProps),
                E("darkOrange", 1f, 0.5490196f, 0f, 1f, "1f, 0.5490196f, 0f, 1f", publicStaticProps),
                E("darkOrchid", 0.6f, 0.1960784f, 0.8000001f, 1f, "0.6f, 0.1960784f, 0.8000001f, 1f", publicStaticProps),
                E("darkRed", 0.5450981f, 0f, 0f, 1f, "0.5450981f, 0f, 0f, 1f", publicStaticProps),
                E("darkSalmon", 0.9137256f, 0.5882353f, 0.4784314f, 1f, "0.9137256f, 0.5882353f, 0.4784314f, 1f", publicStaticProps),
                E("darkSeaGreen", 0.5607843f, 0.7372549f, 0.5607843f, 1f, "0.5607843f, 0.7372549f, 0.5607843f, 1f", publicStaticProps),
                E("darkSlateBlue", 0.282353f, 0.2392157f, 0.5450981f, 1f, "0.282353f, 0.2392157f, 0.5450981f, 1f", publicStaticProps),
                E("darkSlateGray", 0.1843137f, 0.3098039f, 0.3098039f, 1f, "0.1843137f, 0.3098039f, 0.3098039f, 1f", publicStaticProps),
                E("darkTurquoise", 0f, 0.8078432f, 0.8196079f, 1f, "0f, 0.8078432f, 0.8196079f, 1f", publicStaticProps),
                E("darkViolet", 0.5803922f, 0f, 0.8274511f, 1f, "0.5803922f, 0f, 0.8274511f, 1f", publicStaticProps),
                E("deepPink", 1f, 0.07843138f, 0.5764706f, 1f, "1f, 0.07843138f, 0.5764706f, 1f", publicStaticProps),
                E("deepSkyBlue", 0f, 0.7490196f, 1f, 1f, "0f, 0.7490196f, 1f, 1f", publicStaticProps),
                E("dimGray", 0.4117647f, 0.4117647f, 0.4117647f, 1f, "0.4117647f, 0.4117647f, 0.4117647f, 1f", publicStaticProps),
                E("dodgerBlue", 0.1176471f, 0.5647059f, 1f, 1f, "0.1176471f, 0.5647059f, 1f, 1f", publicStaticProps),
                E("firebrick", 0.6980392f, 0.1333333f, 0.1333333f, 1f, "0.6980392f, 0.1333333f, 0.1333333f, 1f", publicStaticProps),
                E("floralWhite", 1f, 0.9803922f, 0.9411765f, 1f, "1f, 0.9803922f, 0.9411765f, 1f", publicStaticProps),
                E("forestGreen", 0.1333333f, 0.5450981f, 0.1333333f, 1f, "0.1333333f, 0.5450981f, 0.1333333f, 1f", publicStaticProps),
                E("gainsboro", 0.8627452f, 0.8627452f, 0.8627452f, 1f, "0.8627452f, 0.8627452f, 0.8627452f, 1f", publicStaticProps),
                E("ghostWhite", 0.9725491f, 0.9725491f, 1f, 1f, "0.9725491f, 0.9725491f, 1f, 1f", publicStaticProps),
                E("gold", 1f, 0.8431373f, 0f, 1f, "1f, 0.8431373f, 0f, 1f", publicStaticProps),
                E("goldenRod", 0.854902f, 0.6470588f, 0.1254902f, 1f, "0.854902f, 0.6470588f, 0.1254902f, 1f", publicStaticProps),
                E("gray", 0.5f, 0.5f, 0.5f, 1f, "0.5f, 0.5f, 0.5f, 1f", publicStaticProps),
                E("gray1", 0.1f, 0.1f, 0.1f, 1f, "0.1f, 0.1f, 0.1f, 1f", publicStaticProps),
                E("gray2", 0.2f, 0.2f, 0.2f, 1f, "0.2f, 0.2f, 0.2f, 1f", publicStaticProps),
                E("gray3", 0.3f, 0.3f, 0.3f, 1f, "0.3f, 0.3f, 0.3f, 1f", publicStaticProps),
                E("gray4", 0.4f, 0.4f, 0.4f, 1f, "0.4f, 0.4f, 0.4f, 1f", publicStaticProps),
                E("gray5", 0.5f, 0.5f, 0.5f, 1f, "0.5f, 0.5f, 0.5f, 1f", publicStaticProps),
                E("gray6", 0.6f, 0.6f, 0.6f, 1f, "0.6f, 0.6f, 0.6f, 1f", publicStaticProps),
                E("gray7", 0.7f, 0.7f, 0.7f, 1f, "0.7f, 0.7f, 0.7f, 1f", publicStaticProps),
                E("gray8", 0.8f, 0.8f, 0.8f, 1f, "0.8f, 0.8f, 0.8f, 1f", publicStaticProps),
                E("gray9", 0.9f, 0.9f, 0.9f, 1f, "0.9f, 0.9f, 0.9f, 1f", publicStaticProps),
                E("green", 0f, 1f, 0f, 1f, "0f, 1f, 0f, 1f", publicStaticProps),
                E("greenYellow", 0.6784314f, 1f, 0.1843137f, 1f, "0.6784314f, 1f, 0.1843137f, 1f", publicStaticProps),
                E("grey", 0.5f, 0.5f, 0.5f, 1f, "0.5f, 0.5f, 0.5f, 1f", publicStaticProps),
                E("honeydew", 0.9411765f, 1f, 0.9411765f, 1f, "0.9411765f, 1f, 0.9411765f, 1f", publicStaticProps),
                E("hotPink", 1f, 0.4117647f, 0.7058824f, 1f, "1f, 0.4117647f, 0.7058824f, 1f", publicStaticProps),
                E("indianRed", 0.8039216f, 0.3607843f, 0.3607843f, 1f, "0.8039216f, 0.3607843f, 0.3607843f, 1f", publicStaticProps),
                E("indigo", 0.2941177f, 0f, 0.509804f, 1f, "0.2941177f, 0f, 0.509804f, 1f", publicStaticProps),
                E("ivory", 1f, 1f, 0.9411765f, 1f, "1f, 1f, 0.9411765f, 1f", publicStaticProps),
                E("khaki", 0.9411765f, 0.9019608f, 0.5490196f, 1f, "0.9411765f, 0.9019608f, 0.5490196f, 1f", publicStaticProps),
                E("lavender", 0.9019608f, 0.9019608f, 0.9803922f, 1f, "0.9019608f, 0.9019608f, 0.9803922f, 1f", publicStaticProps),
                E("lavenderBlush", 1f, 0.9411765f, 0.9607844f, 1f, "1f, 0.9411765f, 0.9607844f, 1f", publicStaticProps),
                E("lawnGreen", 0.4862745f, 0.9882354f, 0f, 1f, "0.4862745f, 0.9882354f, 0f, 1f", publicStaticProps),
                E("lemonChiffon", 1f, 0.9803922f, 0.8039216f, 1f, "1f, 0.9803922f, 0.8039216f, 1f", publicStaticProps),
                E("lightBlue", 0.6784314f, 0.8470589f, 0.9019608f, 1f, "0.6784314f, 0.8470589f, 0.9019608f, 1f", publicStaticProps),
                E("lightCoral", 0.9411765f, 0.5019608f, 0.5019608f, 1f, "0.9411765f, 0.5019608f, 0.5019608f, 1f", publicStaticProps),
                E("lightCyan", 0.8784314f, 1f, 1f, 1f, "0.8784314f, 1f, 1f, 1f", publicStaticProps),
                E("lightGoldenRod", 0.9333334f, 0.8666667f, 0.509804f, 1f, "0.9333334f, 0.8666667f, 0.509804f, 1f", publicStaticProps),
                E("lightGoldenRodYellow", 0.9803922f, 0.9803922f, 0.8235295f, 1f, "0.9803922f, 0.9803922f, 0.8235295f, 1f", publicStaticProps),
                E("lightGray", 0.8274511f, 0.8274511f, 0.8274511f, 1f, "0.8274511f, 0.8274511f, 0.8274511f, 1f", publicStaticProps),
                E("lightGreen", 0.5647059f, 0.9333334f, 0.5647059f, 1f, "0.5647059f, 0.9333334f, 0.5647059f, 1f", publicStaticProps),
                E("lightPink", 1f, 0.7137255f, 0.7568628f, 1f, "1f, 0.7137255f, 0.7568628f, 1f", publicStaticProps),
                E("lightSalmon", 1f, 0.627451f, 0.4784314f, 1f, "1f, 0.627451f, 0.4784314f, 1f", publicStaticProps),
                E("lightSeaGreen", 0.1254902f, 0.6980392f, 0.6666667f, 1f, "0.1254902f, 0.6980392f, 0.6666667f, 1f", publicStaticProps),
                E("lightSkyBlue", 0.5294118f, 0.8078432f, 0.9803922f, 1f, "0.5294118f, 0.8078432f, 0.9803922f, 1f", publicStaticProps),
                E("lightSlateBlue", 0.5176471f, 0.4392157f, 1f, 1f, "0.5176471f, 0.4392157f, 1f, 1f", publicStaticProps),
                E("lightSlateGray", 0.4666667f, 0.5333334f, 0.6f, 1f, "0.4666667f, 0.5333334f, 0.6f, 1f", publicStaticProps),
                E("lightSteelBlue", 0.6901961f, 0.7686275f, 0.8705883f, 1f, "0.6901961f, 0.7686275f, 0.8705883f, 1f", publicStaticProps),
                E("lightYellow", 1f, 1f, 0.8784314f, 1f, "1f, 1f, 0.8784314f, 1f", publicStaticProps),
                E("limeGreen", 0.1960784f, 0.8039216f, 0.1960784f, 1f, "0.1960784f, 0.8039216f, 0.1960784f, 1f", publicStaticProps),
                E("linen", 0.9803922f, 0.9411765f, 0.9019608f, 1f, "0.9803922f, 0.9411765f, 0.9019608f, 1f", publicStaticProps),
                E("magenta", 1f, 0f, 1f, 1f, "1f, 0f, 1f, 1f", publicStaticProps),
                E("maroon", 0.6901961f, 0.1882353f, 0.3764706f, 1f, "0.6901961f, 0.1882353f, 0.3764706f, 1f", publicStaticProps),
                E("mediumAquamarine", 0.4f, 0.8039216f, 0.6666667f, 1f, "0.4f, 0.8039216f, 0.6666667f, 1f", publicStaticProps),
                E("mediumBlue", 0f, 0f, 0.8039216f, 1f, "0f, 0f, 0.8039216f, 1f", publicStaticProps),
                E("mediumOrchid", 0.7294118f, 0.3333333f, 0.8274511f, 1f, "0.7294118f, 0.3333333f, 0.8274511f, 1f", publicStaticProps),
                E("mediumPurple", 0.5764706f, 0.4392157f, 0.8588236f, 1f, "0.5764706f, 0.4392157f, 0.8588236f, 1f", publicStaticProps),
                E("mediumSeaGreen", 0.2352941f, 0.7019608f, 0.4431373f, 1f, "0.2352941f, 0.7019608f, 0.4431373f, 1f", publicStaticProps),
                E("mediumSlateBlue", 0.482353f, 0.4078432f, 0.9333334f, 1f, "0.482353f, 0.4078432f, 0.9333334f, 1f", publicStaticProps),
                E("mediumSpringGreen", 0f, 0.9803922f, 0.6039216f, 1f, "0f, 0.9803922f, 0.6039216f, 1f", publicStaticProps),
                E("mediumTurquoise", 0.282353f, 0.8196079f, 0.8000001f, 1f, "0.282353f, 0.8196079f, 0.8000001f, 1f", publicStaticProps),
                E("mediumVioletRed", 0.7803922f, 0.08235294f, 0.5215687f, 1f, "0.7803922f, 0.08235294f, 0.5215687f, 1f", publicStaticProps),
                E("midnightBlue", 0.09803922f, 0.09803922f, 0.4392157f, 1f, "0.09803922f, 0.09803922f, 0.4392157f, 1f", publicStaticProps),
                E("mintCream", 0.9607844f, 1f, 0.9803922f, 1f, "0.9607844f, 1f, 0.9803922f, 1f", publicStaticProps),
                E("mistyRose", 1f, 0.8941177f, 0.882353f, 1f, "1f, 0.8941177f, 0.882353f, 1f", publicStaticProps),
                E("moccasin", 1f, 0.8941177f, 0.7098039f, 1f, "1f, 0.8941177f, 0.7098039f, 1f", publicStaticProps),
                E("navajoWhite", 1f, 0.8705883f, 0.6784314f, 1f, "1f, 0.8705883f, 0.6784314f, 1f", publicStaticProps),
                E("navyBlue", 0f, 0f, 0.5019608f, 1f, "0f, 0f, 0.5019608f, 1f", publicStaticProps),
                E("oldLace", 0.9921569f, 0.9607844f, 0.9019608f, 1f, "0.9921569f, 0.9607844f, 0.9019608f, 1f", publicStaticProps),
                E("olive", 0.5019608f, 0.5019608f, 0f, 1f, "0.5019608f, 0.5019608f, 0f, 1f", publicStaticProps),
                E("oliveDrab", 0.4196079f, 0.5568628f, 0.1372549f, 1f, "0.4196079f, 0.5568628f, 0.1372549f, 1f", publicStaticProps),
                E("orange", 1f, 0.6470588f, 0f, 1f, "1f, 0.6470588f, 0f, 1f", publicStaticProps),
                E("orangeRed", 1f, 0.2705882f, 0f, 1f, "1f, 0.2705882f, 0f, 1f", publicStaticProps),
                E("orchid", 0.854902f, 0.4392157f, 0.8392158f, 1f, "0.854902f, 0.4392157f, 0.8392158f, 1f", publicStaticProps),
                E("paleGoldenRod", 0.9333334f, 0.909804f, 0.6666667f, 1f, "0.9333334f, 0.909804f, 0.6666667f, 1f", publicStaticProps),
                E("paleGreen", 0.5960785f, 0.9843138f, 0.5960785f, 1f, "0.5960785f, 0.9843138f, 0.5960785f, 1f", publicStaticProps),
                E("paleTurquoise", 0.6862745f, 0.9333334f, 0.9333334f, 1f, "0.6862745f, 0.9333334f, 0.9333334f, 1f", publicStaticProps),
                E("paleVioletRed", 0.8588236f, 0.4392157f, 0.5764706f, 1f, "0.8588236f, 0.4392157f, 0.5764706f, 1f", publicStaticProps),
                E("papayaWhip", 1f, 0.937255f, 0.8352942f, 1f, "1f, 0.937255f, 0.8352942f, 1f", publicStaticProps),
                E("peachPuff", 1f, 0.854902f, 0.7254902f, 1f, "1f, 0.854902f, 0.7254902f, 1f", publicStaticProps),
                E("peru", 0.8039216f, 0.5215687f, 0.2470588f, 1f, "0.8039216f, 0.5215687f, 0.2470588f, 1f", publicStaticProps),
                E("pink", 1f, 0.7529413f, 0.7960785f, 1f, "1f, 0.7529413f, 0.7960785f, 1f", publicStaticProps),
                E("plum", 0.8666667f, 0.627451f, 0.8666667f, 1f, "0.8666667f, 0.627451f, 0.8666667f, 1f", publicStaticProps),
                E("powderBlue", 0.6901961f, 0.8784314f, 0.9019608f, 1f, "0.6901961f, 0.8784314f, 0.9019608f, 1f", publicStaticProps),
                E("purple", 0.627451f, 0.1254902f, 0.9411765f, 1f, "0.627451f, 0.1254902f, 0.9411765f, 1f", publicStaticProps),
                E("rebeccaPurple", 0.4f, 0.2f, 0.6f, 1f, "0.4f, 0.2f, 0.6f, 1f", publicStaticProps),
                E("red", 1f, 0f, 0f, 1f, "1f, 0f, 0f, 1f", publicStaticProps),
                E("rosyBrown", 0.7372549f, 0.5607843f, 0.5607843f, 1f, "0.7372549f, 0.5607843f, 0.5607843f, 1f", publicStaticProps),
                E("royalBlue", 0.254902f, 0.4117647f, 0.882353f, 1f, "0.254902f, 0.4117647f, 0.882353f, 1f", publicStaticProps),
                E("saddleBrown", 0.5450981f, 0.2705882f, 0.07450981f, 1f, "0.5450981f, 0.2705882f, 0.07450981f, 1f", publicStaticProps),
                E("salmon", 0.9803922f, 0.5019608f, 0.4470589f, 1f, "0.9803922f, 0.5019608f, 0.4470589f, 1f", publicStaticProps),
                E("sandyBrown", 0.9568628f, 0.6431373f, 0.3764706f, 1f, "0.9568628f, 0.6431373f, 0.3764706f, 1f", publicStaticProps),
                E("seaGreen", 0.1803922f, 0.5450981f, 0.3411765f, 1f, "0.1803922f, 0.5450981f, 0.3411765f, 1f", publicStaticProps),
                E("seashell", 1f, 0.9607844f, 0.9333334f, 1f, "1f, 0.9607844f, 0.9333334f, 1f", publicStaticProps),
                E("sienna", 0.627451f, 0.3215686f, 0.1764706f, 1f, "0.627451f, 0.3215686f, 0.1764706f, 1f", publicStaticProps),
                E("silver", 0.7529413f, 0.7529413f, 0.7529413f, 1f, "0.7529413f, 0.7529413f, 0.7529413f, 1f", publicStaticProps),
                E("skyBlue", 0.5294118f, 0.8078432f, 0.9215687f, 1f, "0.5294118f, 0.8078432f, 0.9215687f, 1f", publicStaticProps),
                E("slateBlue", 0.4156863f, 0.3529412f, 0.8039216f, 1f, "0.4156863f, 0.3529412f, 0.8039216f, 1f", publicStaticProps),
                E("slateGray", 0.4392157f, 0.5019608f, 0.5647059f, 1f, "0.4392157f, 0.5019608f, 0.5647059f, 1f", publicStaticProps),
                E("snow", 1f, 0.9803922f, 0.9803922f, 1f, "1f, 0.9803922f, 0.9803922f, 1f", publicStaticProps),
                E("softBlue", 0.1882353f, 0.682353f, 0.7490196f, 1f, "0.1882353f, 0.682353f, 0.7490196f, 1f", publicStaticProps),
                E("softGreen", 0.5490196f, 0.7882354f, 0.1411765f, 1f, "0.5490196f, 0.7882354f, 0.1411765f, 1f", publicStaticProps),
                E("softRed", 0.8627452f, 0.1921569f, 0.1960784f, 1f, "0.8627452f, 0.1921569f, 0.1960784f, 1f", publicStaticProps),
                E("softYellow", 1f, 0.9333334f, 0.5490196f, 1f, "1f, 0.9333334f, 0.5490196f, 1f", publicStaticProps),
                E("springGreen", 0f, 1f, 0.4980392f, 1f, "0f, 1f, 0.4980392f, 1f", publicStaticProps),
                E("steelBlue", 0.2745098f, 0.509804f, 0.7058824f, 1f, "0.2745098f, 0.509804f, 0.7058824f, 1f", publicStaticProps),
                E("tan", 0.8235295f, 0.7058824f, 0.5490196f, 1f, "0.8235295f, 0.7058824f, 0.5490196f, 1f", publicStaticProps),
                E("teal", 0f, 0.5019608f, 0.5019608f, 1f, "0f, 0.5019608f, 0.5019608f, 1f", publicStaticProps),
                E("thistle", 0.8470589f, 0.7490196f, 0.8470589f, 1f, "0.8470589f, 0.7490196f, 0.8470589f, 1f", publicStaticProps),
                E("tomato", 1f, 0.3882353f, 0.2784314f, 1f, "1f, 0.3882353f, 0.2784314f, 1f", publicStaticProps),
                E("turquoise", 0.2509804f, 0.8784314f, 0.8156863f, 1f, "0.2509804f, 0.8784314f, 0.8156863f, 1f", publicStaticProps),
                E("violet", 0.9333334f, 0.509804f, 0.9333334f, 1f, "0.9333334f, 0.509804f, 0.9333334f, 1f", publicStaticProps),
                E("violetRed", 0.8156863f, 0.1254902f, 0.5647059f, 1f, "0.8156863f, 0.1254902f, 0.5647059f, 1f", publicStaticProps),
                E("wheat", 0.9607844f, 0.8705883f, 0.7019608f, 1f, "0.9607844f, 0.8705883f, 0.7019608f, 1f", publicStaticProps),
                E("white", 1f, 1f, 1f, 1f, "1f, 1f, 1f, 1f", publicStaticProps),
                E("whiteSmoke", 0.9607844f, 0.9607844f, 0.9607844f, 1f, "0.9607844f, 0.9607844f, 0.9607844f, 1f", publicStaticProps),
                E("yellow", 1f, 0.92f, 0.016f, 1f, "1f, 0.92f, 0.016f, 1f", publicStaticProps),
                E("yellowGreen", 0.6039216f, 0.8039216f, 0.1960784f, 1f, "0.6039216f, 0.8039216f, 0.1960784f, 1f", publicStaticProps),
                E("yellowNice", 1f, 0.92f, 0.016f, 1f, "1f, 0.92f, 0.016f, 1f", publicStaticProps),
            };

            return s_allPresets;
        }

        private readonly List<ColorPresetEntry> _filteredPresets = new List<ColorPresetEntry>(160);
        private MultiColumnListView _tableView;
        private Label _countLabel;
        private Label _footerStatusLabel;
        private ColorField _footerColorField;
        private string _searchQuery = string.Empty;
        private Texture2D _checkerTexture;

        private void OnDisable()
        {
            if (_checkerTexture != null)
            {
                DestroyImmediate(_checkerTexture);
                _checkerTexture = null;
            }
        }

        public void CreateGUI()
        {
            var root = rootVisualElement;
            root.style.flexGrow = 1f;
            root.style.flexDirection = FlexDirection.Column;

            EnsureCheckerTexture();

            // 1. Top Toolbar
            var toolbar = new Toolbar();
            toolbar.style.paddingLeft = 6f;
            toolbar.style.paddingRight = 6f;
            toolbar.style.alignItems = Align.Center;

            var searchField = new ToolbarSearchField();
            searchField.style.width = 260f;
            searchField.style.marginRight = 8f;
            searchField.tooltip = "Filter by color name, hex (#RRGGBBAA), or RGBA value";
            searchField.RegisterValueChangedCallback(evt =>
            {
                _searchQuery = evt.newValue ?? string.Empty;
                ApplyFilterAndSort();
            });
            toolbar.Add(searchField);

            var resetSortBtn = new ToolbarButton(() =>
            {
                _tableView.sortColumnDescriptions.Clear();
                searchField.value = string.Empty;
                _searchQuery = string.Empty;
                ApplyFilterAndSort();
            })
            {
                text = "Reset"
            };
            toolbar.Add(resetSortBtn);

            var spacer = new ToolbarSpacer { flex = true };
            toolbar.Add(spacer);

            _countLabel = new Label();
            _countLabel.style.unityTextAlign = TextAnchor.MiddleRight;
            _countLabel.style.opacity = 0.8f;
            toolbar.Add(_countLabel);

            root.Add(toolbar);

            // 2. MultiColumnListView Table
            _tableView = new MultiColumnListView
            {
                fixedItemHeight = 30f,
                showAlternatingRowBackgrounds = AlternatingRowBackground.ContentOnly,
                showBorder = true,
                selectionType = SelectionType.Single,
                sortingMode = ColumnSortingMode.Custom,
                reorderable = false
            };
            _tableView.style.flexGrow = 1f;

            BuildColumns();

            _tableView.columnSortingChanged += ApplyFilterAndSort;
            _tableView.selectionChanged += OnSelectionChanged;
            _tableView.itemsSource = _filteredPresets;

            root.Add(_tableView);

            // 3. Bottom Inspector / Status Footer
            var footer = new VisualElement();
            footer.style.flexDirection = FlexDirection.Row;
            footer.style.minHeight = 25f;            
            footer.style.alignItems = Align.Center;
            footer.style.paddingLeft = 8f;
            footer.style.paddingRight = 8f;
            footer.style.paddingTop = 4f;
            footer.style.paddingBottom = 4f;
            footer.style.borderTopWidth = 1f;
            footer.style.borderTopColor = new Color(0f, 0f, 0f, 0.25f);

            _footerColorField = new ColorField
            {
                showAlpha = true,
                showEyeDropper = false,
                value = Color.aliceBlue
            };
            _footerColorField.style.width = 120f;
            _footerColorField.style.marginRight = 10f;
            footer.Add(_footerColorField);

            _footerStatusLabel = new Label("Click any row to inspect or use the Copy buttons.");
            _footerStatusLabel.style.flexGrow = 1f;
            _footerStatusLabel.style.unityTextAlign = TextAnchor.MiddleLeft;
            footer.Add(_footerStatusLabel);

            root.Add(footer);

            ApplyFilterAndSort();
        }

        private void BuildColumns()
        {
            // Column 1: Color Swatch
            _tableView.columns.Add(new Column
            {
                name = "swatch",
                title = "Swatch",
                width = 70f,
                minWidth = 56f,
                maxWidth = 90f,
                sortable = true,
                makeCell = MakeSwatchCell,
                bindCell = BindSwatchCell
            });

            // Column 2: Static Property Name
            _tableView.columns.Add(new Column
            {
                name = "name",
                title = "Name",
                width = 165f,
                minWidth = 120f,
                sortable = true,
                makeCell = () => CreateCellLabel(FontStyle.Bold),
                bindCell = (el, i) => ((Label)el).text = _filteredPresets[i].Name
            });

            // Column 3: Hex (#RRGGBBAA)
            _tableView.columns.Add(new Column
            {
                name = "hex",
                title = "Hex (RGBA)",
                width = 100f,
                minWidth = 85f,
                sortable = true,
                makeCell = () => CreateCellLabel(FontStyle.Normal),
                bindCell = (el, i) => ((Label)el).text = _filteredPresets[i].HexRgba
            });

            // Column 4: Exact Preset RGBA(r, g, b, a)
            _tableView.columns.Add(new Column
            {
                name = "rgba",
                title = "Color Preset Value",
                width = 310f,
                minWidth = 200f,
                stretchable = true,
                sortable = true,
                makeCell = () => CreateCellLabel(FontStyle.Normal),
                bindCell = (el, i) => ((Label)el).text = $"Color Preset of {_filteredPresets[i].RgbaPresetText}"
            });

            // Column 5: 8-bit Color32 (0-255)
            _tableView.columns.Add(new Column
            {
                name = "rgb255",
                title = "RGBA (0-255)",
                width = 125f,
                minWidth = 105f,
                sortable = true,
                makeCell = () => CreateCellLabel(FontStyle.Normal),
                bindCell = (el, i) =>
                {
                    var c32 = _filteredPresets[i].Color32Value;
                    ((Label)el).text = $"{c32.r}, {c32.g}, {c32.b}, {c32.a}";
                }
            });

            // Column 6: Quick Copy Actions
            _tableView.columns.Add(new Column
            {
                name = "actions",
                title = "Copy C# / Hex",
                width = 155f,
                minWidth = 145f,
                sortable = false,
                makeCell = MakeActionsCell,
                bindCell = BindActionsCell
            });
        }

        private VisualElement MakeSwatchCell()
        {
            var container = new VisualElement();
            container.style.flexGrow = 1f;
            container.style.justifyContent = Justify.Center;
            container.style.paddingLeft = 6f;
            container.style.paddingRight = 6f;
            container.style.paddingTop = 4f;
            container.style.paddingBottom = 4f;

            var checkerBg = new VisualElement { name = "checker" };
            checkerBg.style.flexGrow = 1f;
            checkerBg.style.borderTopLeftRadius = 4f;
            checkerBg.style.borderTopRightRadius = 4f;
            checkerBg.style.borderBottomLeftRadius = 4f;
            checkerBg.style.borderBottomRightRadius = 4f;
            checkerBg.style.overflow = Overflow.Hidden;
            checkerBg.style.borderTopWidth = 1f;
            checkerBg.style.borderBottomWidth = 1f;
            checkerBg.style.borderLeftWidth = 1f;
            checkerBg.style.borderRightWidth = 1f;
            checkerBg.style.borderTopColor = new Color(0f, 0f, 0f, 0.35f);
            checkerBg.style.borderBottomColor = new Color(0f, 0f, 0f, 0.35f);
            checkerBg.style.borderLeftColor = new Color(0f, 0f, 0f, 0.35f);
            checkerBg.style.borderRightColor = new Color(0f, 0f, 0f, 0.35f);
            checkerBg.style.backgroundImage = Background.FromTexture2D(_checkerTexture);
            checkerBg.style.backgroundRepeat = new BackgroundRepeat(Repeat.Repeat, Repeat.Repeat);
            checkerBg.style.backgroundSize = new BackgroundSize(8f, 8f);

            var colorOverlay = new VisualElement { name = "overlay" };
            colorOverlay.style.flexGrow = 1f;
            checkerBg.Add(colorOverlay);
            container.Add(checkerBg);

            return container;
        }

        private void BindSwatchCell(VisualElement element, int index)
        {
            var entry = _filteredPresets[index];
            var overlay = element.Q<VisualElement>("overlay");
            overlay.style.backgroundColor = entry.ColorValue;
            element.tooltip = $"{entry.Name} — {entry.HexRgba}";
        }

        private static Label CreateCellLabel(FontStyle fontStyle)
        {
            var label = new Label();
            label.style.unityFontStyleAndWeight = fontStyle;
            label.style.unityTextAlign = TextAnchor.MiddleLeft;
            label.style.paddingLeft = 6f;
            label.style.paddingRight = 6f;
            label.style.flexGrow = 1f;
            label.style.overflow = Overflow.Hidden;
            label.style.textOverflow = TextOverflow.Ellipsis;
            return label;
        }

        private VisualElement MakeActionsCell()
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.justifyContent = Justify.FlexStart;
            row.style.flexGrow = 1f;
            row.style.paddingLeft = 4f;

            var propBtn = new Button { name = "copyProp", text = "Color.*" };
            propBtn.style.height = 20f;
            propBtn.style.marginRight = 3f;

            var rgbaBtn = new Button { name = "copyRgba", text = "RGBA" };
            rgbaBtn.style.height = 20f;
            rgbaBtn.style.marginRight = 3f;

            var hexBtn = new Button { name = "copyHex", text = "Hex" };
            hexBtn.style.height = 20f;

            row.Add(propBtn);
            row.Add(rgbaBtn);
            row.Add(hexBtn);
            return row;
        }

        private void BindActionsCell(VisualElement element, int index)
        {
            var entry = _filteredPresets[index];

            var propBtn = element.Q<Button>("copyProp");
            string propCode = entry.ExistsOnUnityColor
                ? $"Color.{entry.Name}"
                : $"new Color({entry.RgbaFloatArgs})";
            propBtn.tooltip = $"Copy: {propCode}";
            propBtn.clickable = new Clickable(() => CopyToClipboard(propCode));

            var rgbaBtn = element.Q<Button>("copyRgba");
            string rgbaCode = $"new Color({entry.RgbaFloatArgs})";
            rgbaBtn.tooltip = $"Copy: {rgbaCode}";
            rgbaBtn.clickable = new Clickable(() => CopyToClipboard(rgbaCode));

            var hexBtn = element.Q<Button>("copyHex");
            hexBtn.tooltip = $"Copy: {entry.HexRgba}";
            hexBtn.clickable = new Clickable(() => CopyToClipboard(entry.HexRgba));
        }

        private void CopyToClipboard(string text)
        {
            EditorGUIUtility.systemCopyBuffer = text;
            _footerStatusLabel.text = $"Copied to clipboard: {text}";
            ShowNotification(new GUIContent($"Copied: {text}"), 1.2);
        }

        private void OnSelectionChanged(IEnumerable<object> selectedItems)
        {
            if (selectedItems?.FirstOrDefault() is ColorPresetEntry entry)
            {
                _footerColorField.SetValueWithoutNotify(entry.ColorValue);
                _footerStatusLabel.text =
                    $"Color.{entry.Name}  |  {entry.HexRgba}  |  new Color({entry.RgbaFloatArgs})";
            }
        }

        private void ApplyFilterAndSort()
        {
            var all = GetAllPresets();
            IEnumerable<ColorPresetEntry> query = all;

            if (!string.IsNullOrWhiteSpace(_searchQuery))
            {
                string q = _searchQuery.Trim();
                query = query.Where(e =>
                    e.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    e.HexRgba.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    e.RgbaPresetText.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            var sortDesc = _tableView.sortedColumns.FirstOrDefault();
            if (sortDesc != null)
            {
                bool asc = sortDesc.direction == SortDirection.Ascending;
                query = sortDesc.columnName switch
                {
                    "swatch" => asc
                        ? query.OrderBy(e => e.Hue).ThenBy(e => e.Saturation).ThenBy(e => e.Brightness)
                        : query.OrderByDescending(e => e.Hue).ThenByDescending(e => e.Saturation).ThenByDescending(e => e.Brightness),
                    "name" => asc
                        ? query.OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
                        : query.OrderByDescending(e => e.Name, StringComparer.OrdinalIgnoreCase),
                    "hex" => asc
                        ? query.OrderBy(e => e.HexRgba, StringComparer.OrdinalIgnoreCase)
                        : query.OrderByDescending(e => e.HexRgba, StringComparer.OrdinalIgnoreCase),
                    "rgba" or "rgb255" => asc
                        ? query.OrderBy(e => e.Luminance).ThenBy(e => e.ColorValue.a)
                        : query.OrderByDescending(e => e.Luminance).ThenByDescending(e => e.ColorValue.a),
                    _ => query
                };
            }

            _filteredPresets.Clear();
            _filteredPresets.AddRange(query);

            _countLabel.text = $"Showing {_filteredPresets.Count} / {all.Count} colors";
            _tableView.Rebuild();
        }

        private void EnsureCheckerTexture()
        {
            if (_checkerTexture != null)
                return;

            _checkerTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat
            };

            Color c1 = new Color(0.75f, 0.75f, 0.75f, 1f);
            Color c2 = new Color(0.45f, 0.45f, 0.45f, 1f);
            _checkerTexture.SetPixels(new[] { c1, c2, c2, c1 });
            _checkerTexture.Apply();
        }
    }
}
#endif
