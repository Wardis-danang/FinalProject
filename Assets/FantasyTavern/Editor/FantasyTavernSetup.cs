using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace FantasyTavern
{
    /// Builds materials, prefabs and the demo scene for the active render pipeline.
    /// Runs by itself after import and again if the project's pipeline changes.
    [InitializeOnLoad]
    public static class FantasyTavernSetup
    {
        const string Root = "Assets/FantasyTavern";

        struct Def
        {
            public string name, set;
            public Color color, emission;
            public float metal, smooth;
            public bool transparent;
            public int queue;

            public Def(string name, string set, float r, float g, float b, float a, float metal, float smooth,
                       float er, float eg, float eb, bool transparent, int queue)
            {
                this.name = name;
                this.set = set;
                color = new Color(r, g, b, a);
                emission = new Color(er, eg, eb);
                this.metal = metal;
                this.smooth = smooth;
                this.transparent = transparent;
                this.queue = queue;
            }
        }

        static readonly Def[] Materials =
        {
            new Def("M_WoodLight", "wood", 0.6196f, 0.4706f, 0.3137f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_WoodFine", "wood_fine", 0.6745f, 0.5098f, 0.3373f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_WoodFineDark", "wood_fine", 0.2824f, 0.1961f, 0.1412f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_WoodMid", "wood", 0.4549f, 0.3216f, 0.2118f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_WoodRed", "wood", 0.3765f, 0.2353f, 0.1647f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_WoodDark", "wood", 0.2196f, 0.1529f, 0.1137f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Iron", "metal", 0.5412f, 0.5412f, 0.549f, 1.0f, 1.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_IronDark", "metal", 0.2745f, 0.2745f, 0.2902f, 1.0f, 1.0f, 0.817f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Gold", "brass", 0.9255f, 0.7294f, 0.4078f, 1.0f, 1.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Cork", "fine", 0.6745f, 0.5176f, 0.3608f, 1.0f, 0.0f, 0.6f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Wax", "fine", 0.9098f, 0.8627f, 0.7529f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Foam", "fine", 0.949f, 0.9255f, 0.8706f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Paper", "fine", 0.8392f, 0.7765f, 0.6353f, 1.0f, 0.0f, 0.6f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_PaperEdge", "fine", 0.5882f, 0.4941f, 0.3608f, 1.0f, 0.0f, 0.6f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Seal", "fine", 0.502f, 0.0941f, 0.1255f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_String", "fine", 0.5882f, 0.3294f, 0.2431f, 1.0f, 0.0f, 0.4f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Leather", "leather", 0.4392f, 0.1176f, 0.1412f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_LeatherDark", "leather", 0.2431f, 0.0863f, 0.102f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Glass", "", 0.8039f, 0.9098f, 0.9216f, 0.22f, 0.0f, 0.94f, 0.0f, 0.0f, 0.0f, true, 3001),
            new Def("M_PotionRed", "", 0.8824f, 0.0706f, 0.1333f, 0.72f, 0.0f, 0.76f, 0.13f, 0.004f, 0.01f, true, 3000),
            new Def("M_PotionBlue", "", 0.102f, 0.3608f, 0.9412f, 0.72f, 0.0f, 0.76f, 0.006f, 0.03f, 0.14f, true, 3000),
            new Def("M_PotionPurple", "", 0.5176f, 0.1333f, 0.8627f, 0.72f, 0.0f, 0.76f, 0.07f, 0.008f, 0.14f, true, 3000),
            new Def("M_PotionAmber", "", 0.8863f, 0.5412f, 0.0863f, 0.72f, 0.0f, 0.76f, 0.14f, 0.07f, 0.008f, true, 3000),
            new Def("M_PotionTeal", "", 0.0863f, 0.7451f, 0.6667f, 0.72f, 0.0f, 0.76f, 0.008f, 0.11f, 0.1f, true, 3000),
            new Def("M_PotionGreen", "", 0.1333f, 0.3765f, 0.1098f, 1.0f, 0.0f, 0.84f, 0.012f, 0.075f, 0.01f, false, -1),
            new Def("M_PotionFoam", "", 0.3765f, 0.6667f, 0.2353f, 1.0f, 0.0f, 0.75f, 0.05f, 0.16f, 0.02f, false, -1),
            new Def("M_Flame", "", 1.0f, 0.6667f, 0.2353f, 1.0f, 0.0f, 0.4f, 2.2f, 1.1f, 0.22f, false, -1),
            new Def("M_FlameCore", "", 1.0f, 0.4314f, 0.1176f, 1.0f, 0.0f, 0.4f, 2.2f, 0.528f, 0.044f, false, -1),
            new Def("M_GemCyan", "", 0.0392f, 0.4314f, 0.4392f, 1.0f, 0.0f, 0.9f, 0.0f, 0.07f, 0.07f, false, -1),
            new Def("M_GemRed", "", 0.5098f, 0.0392f, 0.1176f, 1.0f, 0.0f, 0.9f, 0.08f, 0.0f, 0.015f, false, -1),
            new Def("M_Burlap", "cloth", 0.5412f, 0.4314f, 0.298f, 1.0f, 0.0f, 0.3f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_BurlapDark", "cloth", 0.3294f, 0.2588f, 0.1804f, 1.0f, 0.0f, 0.3f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Rope", "rope", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Stone", "stone", 0.5333f, 0.5176f, 0.4941f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_StoneDark", "stone", 0.3216f, 0.3137f, 0.3059f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Bread", "fine", 0.8863f, 0.7451f, 0.5255f, 1.0f, 0.0f, 0.4f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_BreadCrust", "fine", 0.6196f, 0.3608f, 0.1569f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Cheese", "fine", 0.9098f, 0.7294f, 0.3294f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_CheeseRind", "fine", 0.7686f, 0.5725f, 0.2431f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_CheeseHole", "fine", 0.7294f, 0.5333f, 0.2118f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Pages", "pages", 0.9098f, 0.8549f, 0.7294f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Soil", "stone", 0.2118f, 0.1569f, 0.1176f, 1.0f, 0.0f, 0.544f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Herb", "fine", 0.3059f, 0.4078f, 0.1882f, 1.0f, 0.0f, 0.4f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_HerbDry", "fine", 0.502f, 0.4863f, 0.2353f, 1.0f, 0.0f, 0.6f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_LeatherBlue", "leather", 0.1333f, 0.2118f, 0.3608f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_LeatherGreen", "leather", 0.1412f, 0.2745f, 0.1961f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Water", "", 0.1176f, 0.2118f, 0.2353f, 1.0f, 0.0f, 0.95f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Wine", "", 0.2196f, 0.0235f, 0.0627f, 1.0f, 0.0f, 0.7f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_GlassGreen", "", 0.1569f, 0.3529f, 0.2196f, 0.22f, 0.0f, 0.92f, 0.0f, 0.0f, 0.0f, true, 3001),
            new Def("M_MushroomGlow", "", 0.4706f, 0.2353f, 0.7451f, 1.0f, 0.0f, 0.5f, 0.44f, 0.132f, 0.924f, false, -1),
            new Def("M_GemViolet", "", 0.3137f, 0.0863f, 0.549f, 1.0f, 0.0f, 0.9f, 0.14f, 0.02f, 0.3f, false, -1),
            new Def("M_Clay", "fine", 0.6667f, 0.4f, 0.2667f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_ClayDark", "fine", 0.4235f, 0.2353f, 0.1647f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Ceramic", "", 0.7686f, 0.7843f, 0.7451f, 1.0f, 0.0f, 0.7f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Straw", "cloth", 0.7686f, 0.6353f, 0.3843f, 1.0f, 0.0f, 0.3f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Bark", "stone", 0.2902f, 0.2118f, 0.1569f, 1.0f, 0.0f, 0.544f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_FabricRed", "cloth", 0.502f, 0.1255f, 0.1569f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_FabricBlue", "cloth", 0.1569f, 0.2275f, 0.4f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Linen", "cloth", 0.8784f, 0.8392f, 0.7529f, 1.0f, 0.0f, 0.65f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Steel", "brass", 0.7686f, 0.7765f, 0.8f, 1.0f, 1.0f, 0.955f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_StoneWarm", "stone", 0.5961f, 0.5333f, 0.4471f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Ash", "fine", 0.2275f, 0.2196f, 0.2118f, 1.0f, 0.0f, 0.4f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Ember", "", 0.4706f, 0.1569f, 0.0471f, 1.0f, 0.0f, 0.2f, 2.2f, 0.704f, 0.11f, false, -1),
            new Def("M_StrawDark", "cloth", 0.5098f, 0.3922f, 0.2275f, 1.0f, 0.0f, 0.3f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_LeatherBrown", "leather", 0.4078f, 0.2588f, 0.1569f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Grain", "stone", 0.8078f, 0.6745f, 0.4078f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_CeramicBlue", "", 0.2039f, 0.3137f, 0.5333f, 1.0f, 0.0f, 0.7f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Apple", "", 0.6118f, 0.0941f, 0.1176f, 1.0f, 0.0f, 0.7f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_AppleGreen", "", 0.4627f, 0.5569f, 0.1804f, 1.0f, 0.0f, 0.7f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_AppleYellow", "fine", 0.7686f, 0.6431f, 0.2745f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Leaf", "fine", 0.2431f, 0.4f, 0.1647f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Meat", "fine", 0.6196f, 0.2824f, 0.2431f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Fat", "fine", 0.9098f, 0.8078f, 0.7059f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Ham", "fine", 0.4863f, 0.2431f, 0.149f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Bone", "fine", 0.8863f, 0.8392f, 0.7373f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Sausage", "", 0.4549f, 0.2039f, 0.149f, 1.0f, 0.0f, 0.66f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Fish", "", 0.3765f, 0.4549f, 0.4941f, 1.0f, 0.0f, 0.7f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_FishBelly", "", 0.8392f, 0.8471f, 0.8078f, 1.0f, 0.0f, 0.7f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Carrot", "fine", 0.8471f, 0.4392f, 0.1255f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_CarrotCore", "fine", 0.9098f, 0.6196f, 0.2745f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Onion", "fine", 0.6588f, 0.4078f, 0.1804f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_OnionRoot", "fine", 0.4706f, 0.3608f, 0.2353f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Pastry", "fine", 0.8157f, 0.5961f, 0.3373f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_PastryDark", "fine", 0.5882f, 0.3608f, 0.1725f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Jam", "", 0.3529f, 0.0549f, 0.102f, 1.0f, 0.0f, 0.8f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Stew", "", 0.3294f, 0.1804f, 0.0863f, 1.0f, 0.0f, 0.5f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_BottleDark", "", 0.0863f, 0.1725f, 0.1176f, 1.0f, 0.0f, 0.88f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Sand", "stone", 0.8157f, 0.698f, 0.4784f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Feather", "fine", 0.9098f, 0.8941f, 0.8627f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_AppleSkin", "apple", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_AppleSkinGreen", "apple_g", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_BreadCrustFood", "crust", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Baguette", "baguette", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_FishSkin", "fish", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_FishFin", "fin", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_HamGlaze", "ham", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_MeatCut", "meat", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_SausageSkin", "sausage", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_CarrotSkin", "carrot", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_OnionSkin", "onion", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_CheeseCut", "cheese", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_CheeseRindFood", "rind", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_PastryFood", "pastry", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_JamFood", "jam", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_StewFood", "stew", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_LeafFood", "leaf", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_FeatherVane", "feather", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Fire", "fire", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 2.2f, 2.2f, 2.2f, false, -1),
            new Def("M_FireMagic", "fire_magic", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 2.2f, 2.2f, 2.2f, false, -1),
            new Def("M_Potato", "fine", 0.8392f, 0.7373f, 0.5098f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Masonry", "masonry", 0.9255f, 0.9098f, 0.8784f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_MasonryDark", "masonry", 0.5882f, 0.5725f, 0.549f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Plaster", "plaster", 0.9255f, 0.8941f, 0.8235f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Thatch", "thatch", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_ThatchDark", "thatch", 0.6902f, 0.651f, 0.5882f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Slate", "shingle", 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_WindowPane", "", 0.102f, 0.1176f, 0.1569f, 1.0f, 0.0f, 0.88f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_FabricRedDark", "cloth", 0.3059f, 0.0706f, 0.0941f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_FabricGreen", "cloth", 0.1804f, 0.3216f, 0.2275f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_FabricGreenDark", "cloth", 0.0941f, 0.1725f, 0.1176f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_FabricGold", "cloth", 0.698f, 0.5255f, 0.2431f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, false, -1),
            new Def("M_Rune", "", 0.1176f, 0.6667f, 0.6275f, 1.0f, 0.0f, 0.6f, 0.77f, 2.2f, 2.024f, false, -1),
            new Def("M_Wisp", "", 0.6667f, 0.9608f, 0.9412f, 1.0f, 0.0f, 0.5f, 0.748f, 1.892f, 1.848f, false, -1),
            new Def("M_Spark", "", 1.0f, 0.7843f, 0.4314f, 1.0f, 0.0f, 0.5f, 1.98f, 1.232f, 0.308f, false, -1),
            new Def("M_WispViolet", "", 0.7843f, 0.549f, 1.0f, 1.0f, 0.0f, 0.5f, 1.1f, 0.44f, 1.98f, false, -1),
            new Def("M_MagicFlame", "", 0.4706f, 0.902f, 1.0f, 1.0f, 0.0f, 0.4f, 0.066f, 1.21f, 2.2f, false, -1),
            new Def("M_MagicCore", "", 0.6667f, 0.9412f, 1.0f, 1.0f, 0.0f, 0.4f, 0.77f, 1.98f, 2.2f, false, -1),
        };

        // x, y, z, rotation around Y for the demo scene.
        static readonly Dictionary<string, float[]> Layout = new Dictionary<string, float[]>
        {
            { "Table", new[] { 0f, 0f, 0f, 0f } },
            { "Stool", new[] { 0.15f, 0f, 0.72f, 20f } },
            { "Barrel", new[] { -1.25f, 0f, -0.35f, 30f } },
            { "Chest", new[] { 1.95f, 0f, -0.55f, -35f } },
            { "Chest_Open", new[] { 1.3f, 0f, 0.5f, -28f } },
            { "Cauldron", new[] { -1.2f, 0f, 0.72f, 0f } },
            { "Tankard", new[] { -0.42f, 0.762f, 0.12f, 200f } },
            { "Candle", new[] { 0.02f, 0.762f, -0.13f, 40f } },
            { "Spellbook", new[] { 0.42f, 0.762f, 0.08f, -18f } },
            { "Potion_Round", new[] { -0.14f, 0.762f, 0.18f, 0f } },
            { "Potion_Tall", new[] { 0.1f, 0.762f, 0.22f, 0f } },
            { "Potion_Flask", new[] { -0.3f, 0.762f, -0.18f, 0f } },
            { "Shelf", new[] { 0f, 0f, -1.5f, 0f } },
            { "Bench", new[] { 0f, 0f, -0.76f, 0f } },
            { "Crate", new[] { -2.15f, 0f, -0.85f, 18f } },
            { "Sack", new[] { -2.2f, 0f, 0.15f, 40f } },
            { "Bucket", new[] { -0.5f, 0f, 1.05f, 0f } },
            { "Crystal_Cluster", new[] { 2.3f, 0f, 0.65f, 0f } },
            { "Lantern", new[] { -1.25f, 0.862f, -0.35f, 0f } },
            { "Bread_Plate", new[] { -2.15f, 0.625f, -0.85f, 10f } },
            { "Mortar", new[] { 0.32f, 0.762f, -0.28f, 0f } },
            { "Goblet", new[] { -0.56f, 0.762f, -0.1f, 0f } },
            { "Wine_Bottle", new[] { -0.6f, 0.762f, 0.2f, 0f } },
            { "Scroll", new[] { 0.58f, 0.762f, -0.22f, 90f } },
            { "Books_Stack", new[] { -0.35f, 0.54f, -1.5f, 8f } },
            { "Jar_Mushrooms", new[] { 0.35f, 0.54f, -1.5f, 0f } },
        };

        static FantasyTavernSetup()
        {
            EditorApplication.delayCall += AutoRun;
        }

        static void AutoRun()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !AssetDatabase.IsValidFolder(Root))
                return;
            var probe = AssetDatabase.LoadAssetAtPath<Material>(Root + "/Materials/M_WoodMid.mat");
            var shader = LitShader();
            if (shader != null && (probe == null || probe.shader != shader))
                Run();
        }

        static bool IsUrp
        {
            get
            {
                var rp = GraphicsSettings.currentRenderPipeline;
                return rp != null && rp.GetType().Name.Contains("Universal");
            }
        }

        static Shader LitShader()
        {
            var rp = GraphicsSettings.currentRenderPipeline;
            if (rp == null)
                return Shader.Find("Standard");
            if (IsUrp)
                return Shader.Find("Universal Render Pipeline/Lit");
            Debug.LogWarning("Fantasy Tavern: this render pipeline is not supported. Use Built-in or URP.");
            return null;
        }

        [MenuItem("Tools/Fantasy Tavern/Rebuild Materials and Prefabs")]
        public static void Run()
        {
            var shader = LitShader();
            if (shader == null)
                return;
            foreach (var folder in new[] { "Materials", "Prefabs", "Scenes" })
                if (!AssetDatabase.IsValidFolder(Root + "/" + folder))
                    AssetDatabase.CreateFolder(Root, folder);
            SetupTextures();
            var mats = BuildMaterials(shader);
            var models = SetupModels(mats);
            BuildPrefabs(models);
            if (AssetDatabase.LoadAssetAtPath<Material>(Root + "/Materials/M_DemoFloor.mat") != null)
                FloorMaterial();
            AssetDatabase.SaveAssets();
            Debug.Log("Fantasy Tavern: ready for " + (IsUrp ? "URP" : "Built-in") + ".");
        }

        static void SetupTextures()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Root + "/Textures" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var imp = (TextureImporter)AssetImporter.GetAtPath(path);
                var normal = path.Contains("_normal");
                var data = path.Contains("_metallic");
                imp.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                imp.sRGBTexture = !normal && !data;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.anisoLevel = 4;
                imp.alphaSource = data ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None;
                imp.SaveAndReimport();
            }
        }

        static Texture2D Tex(string set, string kind)
        {
            return AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Textures/T_" + set + "_" + kind + ".png");
        }

        static Dictionary<string, Material> BuildMaterials(Shader shader)
        {
            var result = new Dictionary<string, Material>();
            foreach (var def in Materials)
            {
                var path = Root + "/Materials/" + def.name + ".mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null)
                {
                    mat = new Material(shader);
                    AssetDatabase.CreateAsset(mat, path);
                }
                mat.shader = shader;
                mat.shaderKeywords = new string[0];
                if (IsUrp)
                    ApplyUrp(mat, def);
                else
                    ApplyStandard(mat, def);
                if (def.emission.maxColorComponent > 0)
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", def.emission);
                    if (!string.IsNullOrEmpty(def.set))
                        mat.SetTexture("_EmissionMap", Tex(def.set, "albedo"));
                    mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                }
                EditorUtility.SetDirty(mat);
                result[def.name] = mat;
            }
            return result;
        }

        static void ApplyShared(Material mat, Def def)
        {
            mat.SetFloat("_Metallic", def.metal);
            if (string.IsNullOrEmpty(def.set))
                return;
            mat.SetTexture("_BumpMap", Tex(def.set, "normal"));
            mat.SetTexture("_MetallicGlossMap", Tex(def.set, "metallic"));
            mat.EnableKeyword("_NORMALMAP");
        }

        static void Blend(Material mat, Def def)
        {
            mat.SetOverrideTag("RenderType", def.transparent ? "Transparent" : "Opaque");
            mat.SetInt("_SrcBlend", (int)BlendMode.One);
            mat.SetInt("_DstBlend", (int)(def.transparent ? BlendMode.OneMinusSrcAlpha : BlendMode.Zero));
            mat.SetInt("_ZWrite", def.transparent ? 0 : 1);
            mat.renderQueue = def.transparent ? def.queue : -1;
            if (def.transparent)
                mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
        }

        static void ApplyStandard(Material mat, Def def)
        {
            mat.SetColor("_Color", def.color);
            if (!string.IsNullOrEmpty(def.set))
                mat.SetTexture("_MainTex", Tex(def.set, "albedo"));
            ApplyShared(mat, def);
            if (!string.IsNullOrEmpty(def.set))
            {
                mat.EnableKeyword("_METALLICGLOSSMAP");
                mat.SetFloat("_GlossMapScale", def.smooth);
            }
            mat.SetFloat("_Glossiness", def.smooth);
            mat.SetFloat("_Mode", def.transparent ? 3 : 0);
            Blend(mat, def);
        }

        static void ApplyUrp(Material mat, Def def)
        {
            mat.SetColor("_BaseColor", def.color);
            if (!string.IsNullOrEmpty(def.set))
                mat.SetTexture("_BaseMap", Tex(def.set, "albedo"));
            ApplyShared(mat, def);
            if (!string.IsNullOrEmpty(def.set))
                mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            mat.SetFloat("_Smoothness", def.smooth);
            mat.SetFloat("_Surface", def.transparent ? 1 : 0);
            mat.SetFloat("_Blend", def.transparent ? 1 : 0);
            Blend(mat, def);
            if (def.transparent)
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        }

        static List<string> SetupModels(Dictionary<string, Material> mats)
        {
            var names = new List<string>();
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { Root + "/Models" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var imp = (ModelImporter)AssetImporter.GetAtPath(path);
                imp.importCameras = false;
                imp.importLights = false;
                imp.importAnimation = false;
                imp.animationType = ModelImporterAnimationType.None;
                imp.importNormals = ModelImporterNormals.Import;
                imp.importTangents = ModelImporterTangents.CalculateMikk;
                imp.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
                imp.materialLocation = ModelImporterMaterialLocation.InPrefab;
                foreach (var pair in mats)
                    imp.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), pair.Key), pair.Value);
                imp.SaveAndReimport();
                names.Add(System.IO.Path.GetFileNameWithoutExtension(path));
            }
            return names;
        }

        static void Box(GameObject go, Vector3 center, Vector3 size, Vector3 tilt = default)
        {
            var host = go;
            if (tilt != Vector3.zero)
            {
                host = new GameObject("Collider");
                host.transform.SetParent(go.transform, false);
                host.transform.localPosition = center;
                host.transform.localEulerAngles = tilt;
                center = Vector3.zero;
            }
            var box = host.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }

        static void Capsule(GameObject go, float radius, float height)
        {
            var c = go.AddComponent<CapsuleCollider>();
            c.radius = radius;
            c.height = height;
            c.center = new Vector3(0, height / 2, 0);
        }

        static void AddColliders(string prop, GameObject go)
        {
            switch (prop)
            {
                case "Table":
                    Box(go, new Vector3(0, 0.73f, 0), new Vector3(1.44f, 0.06f, 0.84f));
                    Box(go, new Vector3(-0.47f, 0.35f, 0), new Vector3(0.12f, 0.7f, 0.7f));
                    Box(go, new Vector3(0.47f, 0.35f, 0), new Vector3(0.12f, 0.7f, 0.7f));
                    break;
                case "Chest":
                    Box(go, new Vector3(0, 0.29f, 0), new Vector3(0.86f, 0.58f, 0.56f));
                    break;
                case "Chest_Open":
                    Box(go, new Vector3(0, 0.17f, 0), new Vector3(0.86f, 0.34f, 0.56f));
                    Box(go, new Vector3(0, 0.56f, -0.36f), new Vector3(0.86f, 0.54f, 0.14f), new Vector3(-22, 0, 0));
                    break;
                case "Spellbook":
                    Box(go, new Vector3(0, 0.055f, 0), new Vector3(0.29f, 0.11f, 0.36f));
                    break;
                case "Candle":
                    Box(go, new Vector3(0, 0.14f, 0), new Vector3(0.24f, 0.28f, 0.24f));
                    break;
                case "Barrel": Capsule(go, 0.34f, 0.91f); break;
                case "Cauldron": Capsule(go, 0.31f, 0.58f); break;
                case "Stool": Capsule(go, 0.18f, 0.47f); break;
                case "Tankard": Capsule(go, 0.08f, 0.23f); break;
                case "Potion_Round": Capsule(go, 0.1f, 0.25f); break;
                case "Potion_Tall": Capsule(go, 0.07f, 0.35f); break;
                case "Potion_Flask": Capsule(go, 0.105f, 0.26f); break;
                case "Castle":
                case "Hut":
                    // Walk-in buildings: collide with the real shape (LOD0 only), not a box around it.
                    var group = go.GetComponentInChildren<LODGroup>();
                    var parts = group != null ? group.GetLODs()[0].renderers : go.GetComponentsInChildren<Renderer>();
                    foreach (var part in parts)
                    {
                        var mf = part.GetComponent<MeshFilter>();
                        if (mf != null)
                            mf.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;
                    }
                    break;
                default:
                    var bounds = new Bounds();
                    var first = true;
                    foreach (var r in go.GetComponentsInChildren<Renderer>())
                    {
                        if (first) bounds = r.bounds;
                        else bounds.Encapsulate(r.bounds);
                        first = false;
                    }
                    Box(go, bounds.center, bounds.size);
                    break;
            }
        }

        static void AddLight(GameObject go, Color color, float y, float range, float intensity)
        {
            var host = new GameObject("Glow");
            host.transform.SetParent(go.transform, false);
            host.transform.localPosition = new Vector3(0, y, 0);
            var light = host.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.range = range;
            light.intensity = intensity;
        }

        static void BuildPrefabs(List<string> models)
        {
            foreach (var model in models)
            {
                var prop = model.Replace("SM_", "");
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Models/" + model + ".fbx");
                var root = new GameObject(prop);
                // Heavy models carry SM_X_LOD0..2 children: Unity's importer already gives them a LODGroup.
                var mesh = (GameObject)PrefabUtility.InstantiatePrefab(asset);
                mesh.transform.SetParent(root.transform, false);
                AddColliders(prop, root);
                if (prop == "Candle")
                    AddLight(root, new Color(0.38f, 0.9f, 1f), 0.3f, 2.5f, 1.2f);
                if (prop == "Cauldron")
                    AddLight(root, new Color(0.45f, 1f, 0.42f), 0.72f, 3f, 1.6f);
                if (prop == "Lantern")
                    AddLight(root, new Color(0.38f, 0.9f, 1f), 0.13f, 3f, 1.4f);
                if (prop == "Crystal_Cluster")
                    AddLight(root, new Color(0.35f, 0.95f, 0.9f), 0.45f, 3f, 1.2f);
                if (prop == "Fireplace")
                    AddLight(root, new Color(1f, 0.55f, 0.2f), 0.4f, 5f, 2f);
                if (prop == "Crystal_Ball")
                    AddLight(root, new Color(0.7f, 0.42f, 1f), 0.19f, 1.5f, 0.7f);
                if (prop == "Torch" || prop == "Wall_Sconce" || prop == "Floor_Candelabra" || prop == "Candle_Single")
                    AddLight(root, prop == "Torch" ? new Color(1f, 0.6f, 0.25f) : new Color(0.38f, 0.9f, 1f), prop == "Floor_Candelabra" ? 1.6f : 0.3f, 3f, 1.2f);
                if (prop == "Jar_Mushrooms")
                    AddLight(root, new Color(0.7f, 0.42f, 1f), 0.1f, 1.5f, 0.7f);
                PrefabUtility.SaveAsPrefabAsset(root, Root + "/Prefabs/" + prop + ".prefab");
                Object.DestroyImmediate(root);
            }
        }

        /// Dark planks for the 12 m demo floor: the shared wood material tiled about once per metre
        /// (the plane's own UVs stretch one texture over the whole floor).
        /// Updated in place (never recreated) so the demo scene keeps its reference after a pipeline switch.
        static Material FloorMaterial()
        {
            var path = Root + "/Materials/M_DemoFloor.mat";
            var wood = AssetDatabase.LoadAssetAtPath<Material>(Root + "/Materials/M_WoodDark.mat");
            var floor = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (floor == null)
            {
                floor = new Material(wood);
                AssetDatabase.CreateAsset(floor, path);
            }
            floor.shader = wood.shader;
            floor.CopyPropertiesFromMaterial(wood);
            floor.shaderKeywords = wood.shaderKeywords;
            var tiling = new Vector2(10, 10);
            foreach (var prop in new[] { "_MainTex", "_BaseMap" })
                if (floor.HasProperty(prop))
                    floor.SetTextureScale(prop, tiling);
            EditorUtility.SetDirty(floor);
            return floor;
        }

        [MenuItem("Tools/Fantasy Tavern/Create Demo Scene")]
        public static void BuildDemoScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            if (AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Table.prefab") == null)
                Run();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.transform.localScale = new Vector3(1.2f, 1, 1.2f);
            floor.GetComponent<Renderer>().sharedMaterial = FloorMaterial();
            foreach (var pair in Layout)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/" + pair.Key + ".prefab");
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                go.transform.position = new Vector3(pair.Value[0], pair.Value[1], pair.Value[2]);
                go.transform.rotation = Quaternion.Euler(0, -pair.Value[3], 0);
            }
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 0.9f;
            sun.color = new Color(1f, 0.9f, 0.76f);
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(52, -35, 0);
            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.07f, 0.1f);
            cam.fieldOfView = 34;
            cam.transform.position = new Vector3(1.9f, 2.3f, 5.2f);
            cam.transform.LookAt(new Vector3(0.2f, 0.45f, 0));
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.5f, 0.47f, 0.45f);
            RenderSettings.ambientEquatorColor = new Color(0.3f, 0.27f, 0.28f);
            RenderSettings.ambientGroundColor = new Color(0.12f, 0.1f, 0.1f);
            EditorSceneManager.SaveScene(scene, Root + "/Scenes/Demo.unity");
        }
    }
}
