using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds the upper-floor corridor of the İYTE library out of grey boxes: Tools > Library > Build Floor.
/// All dimensions and positions are at the top of this file; change them and run the menu again.
/// X: west to east, Z: south to north, Y: up. Origin: south-west inner corner, floor surface.
/// </summary>
public static class LibraryFloorBuilder
{
    // =====================================================================
    //  PARAMETERS
    // =====================================================================

    // --- Base dimensions (m) ---
    const float L = 54.6f;              // corridor length (91 ceiling tiles)
    const float W = 4.8f;               // corridor depth (8 ceiling tiles)
    const float H = 3.5f;               // height
    const float WALL = 0.3f;            // wall thickness (outwards)
    const float SLAB = 0.2f;            // floor and ceiling slab thickness
    const float FLOOR_TILE = 0.38f;
    const float CEILING_TILE = 0.6f;
    const float WALL_BOTTOM = -SLAB;
    const float WALL_TOP = H + SLAB;

    // --- North wall ---
    const float TOILET = 3.04f;
    const float THICK_COLUMN = 5 * FLOOR_TILE;      // east-west size of the thick columns
    const float PASSAGE_WIDTH = 1.33f;
    const float PASSAGE_LENGTH = 3.04f;
    const float PASSAGE_ARM = 2.0f;                 // arm on each side of the T junction
    const float WEST_PASSAGE_X = 3.705f;            // passage axes
    const float EAST_PASSAGE_X = L - WEST_PASSAGE_X;    // east passage mirrors the west one

    // --- South wall recesses ---
    const float RECESS = 0.57f;                     // recess depth
    const float COLUMN = 0.57f;                     // side of the column carrying the sign
    const float WEST_RECESS_X0 = 7.42f;
    const float WEST_RECESS_WIDTH = 6.66f;
    const float EAST_RECESS_WIDTH = 4.19f;
    const float EAST_RECESS_GAP = 0.2f;             // between the east recess and the east thick column
    const float WEST_RECESS_X1 = WEST_RECESS_X0 + WEST_RECESS_WIDTH;    // the sign column starts here
    const float EAST_RECESS_X1 = L - TOILET - PASSAGE_WIDTH - THICK_COLUMN - EAST_RECESS_GAP;
    const float EAST_RECESS_X0 = EAST_RECESS_X1 - EAST_RECESS_WIDTH;

    // --- Stairs (run along x; the descending flight in front/south, the ascending one behind/north) ---
    const int STEP_COUNT = 9;
    const float RISER = 0.20f;
    const float TREAD = 0.28f;
    const float STAIR_WIDTH = 2.5f;
    const float MIDDLE_RAILING_GAP = 0.05f;         // space between the two flights
    const float LANDING_LENGTH = 2.5f;
    const float FLIGHT_LENGTH = STEP_COUNT * TREAD;
    const float RISE = STEP_COUNT * RISER;
    const float PIT_BOTTOM = -2.1f;
    const float NICHE_LENGTH = FLIGHT_LENGTH + LANDING_LENGTH;                  // x
    const float NICHE_DEPTH = 2 * STAIR_WIDTH + MIDDLE_RAILING_GAP;             // z
    const float NICHE_CEILING = 3.8f;
    const float REFERENCE_TABLE_X = 5.158f;         // Table_WestPair2_N and S
    const int TABLE_STAIR_TILES = 15;               // floor tiles between that table's east chairs and the first step
    const float NICHE_X0 = REFERENCE_TABLE_X + TABLE_WIDTH / 2 - SEAT_INSET + SEAT
                           + TABLE_STAIR_TILES * FLOOR_TILE;    // first step of the west stairs
    const float EAST_NICHE_X0 = L - NICHE_X0 - NICHE_LENGTH;    // the east niche mirrors the west one

    // --- Open area beside the thick column (stair entrance) ---
    const float COLUMN_DEPTH = PASSAGE_LENGTH - WALL;           // its back rests on the passage's T arm
    const float COLUMN_Z1 = W + COLUMN_DEPTH;
    const float OPEN_X0 = WEST_PASSAGE_X + PASSAGE_WIDTH / 2 + THICK_COLUMN;                // east face of the column
    const float OPEN_BACK_X0 = WEST_PASSAGE_X + PASSAGE_WIDTH / 2 + PASSAGE_ARM + WALL;     // end wall of the T arm
    const float BACK_FILLER_Z0 = W + PASSAGE_LENGTH + PASSAGE_WIDTH + WALL;                 // north of the T junction
    const float OPEN_Z1 = W + NICHE_DEPTH;

    // --- Railing ---
    const float RAILING_HEIGHT = 1.0f;              // vertical
    const float RAILING_THICKNESS = 0.05f;

    // --- Visibility test ---
    const float EYE_HEIGHT = 1.2f;
    static readonly string[] EYE_CHAIRS = { "Chair_Table_WestPair2_N_NW", "Chair_Table_WestPair2_N_SW" };

    // --- Table (x: TABLE_WIDTH, z: TABLE_DEPTH) ---
    const float TABLE_WIDTH = 1.0f;
    const float TABLE_DEPTH = 1.5f;
    const float TABLE_HEIGHT = 0.60f;
    const float TABLE_TOP = 0.04f;
    const float TABLE_LEG = 0.05f;

    // --- Chair ---
    const float SEAT = 0.42f;
    const float SEAT_THICKNESS = 0.04f;
    const float SEAT_HEIGHT = 0.45f;
    const float CHAIR_LEG = 0.03f;
    const float CHAIR_LEG_INSET = 0.03f;
    const float BACKREST_HEIGHT = 0.40f;
    const float BACKREST_THICKNESS = 0.03f;
    const float SEAT_INSET = 0.10f;                 // how far the seat's front edge goes under the table

    // --- Door ---
    const float DOOR_WIDTH = 0.8f;
    const float DOOR_HEIGHT = 2.0f;
    const float DOOR_PANEL = 0.04f;
    const float DOOR_FRAME = 0.10f;
    const float DOOR_FRAME_DEPTH = 0.06f;

    // --- Sign ---
    const float SIGN_WIDTH = 0.52f;
    const float SIGN_HEIGHT = 0.30f;
    const float SIGN_THICKNESS = 0.02f;
    const float SIGN_ABOVE_DOOR_BOTTOM = 2.15f;     // lower edge of signs above doors
    const float SIGN_ON_COLUMN_Y = 1.5f;            // centre of the sign on the column

    // --- Light panels ---
    const float PANEL = 0.6f;
    const float PANEL_THICKNESS = 0.02f;
    const float PANEL_Y = H + 0.005f;               // bottom face 5 mm below the ceiling
    const float LIGHT_FIRST_X = 0.9f;
    const float LIGHT_SPACING = 2.4f;
    const int LIGHT_COUNT = (int)((L - 2 * LIGHT_FIRST_X) / LIGHT_SPACING + 0.5f) + 1;   // per row, symmetric at both ends
    const float LIGHT_D_NORTH = 0.9f;               // distance from the north wall
    const float LIGHT_D_SOUTH = 3.3f;

    // --- Ambient light (set to true if the scene is too dark) ---
    static readonly bool SET_AMBIENT_LIGHT = false;
    static readonly Color AMBIENT_COLOR = new Color(0.5f, 0.5f, 0.5f);

    // --- Old test objects (not deleted, disabled under Legacy_Test) ---
    static readonly string[] LEGACY_NAMES = { "Floor", "Corner", "Corner (1)", "Directional Light" };

    // --- Colours ---
    const string COLOR_CEILING = "#E8DCC0";
    const string COLOR_DOOR_PANEL = "#6B4226";
    const string COLOR_DOOR_FRAME = "#4A2C17";
    const string COLOR_SIGN = "#D4AF37";
    const string COLOR_TABLE = "#B08355";
    const string COLOR_CHAIR = "#4A4A4A";
    const string COLOR_RAILING = "#3C3C3C";
    static readonly Color COLOR_LIGHT = new Color(1.0f, 0.94f, 0.82f);
    const float LIGHT_INTENSITY = 2f;
    const float GROUT_GREY = 0.45f;

    // =====================================================================
    //  DATA: where every piece goes
    // =====================================================================

    // Material key: "Wall", "Floor:<surface>" or "Ceiling:<surface>"
    struct Box
    {
        public string group, name, mat;
        public float x0, x1, y0, y1, z0, z1;

        public Box(string group, string name, float x0, float x1, float y0, float y1, float z0, float z1, string mat = "Wall")
        {
            this.group = group; this.name = name; this.mat = mat;
            this.x0 = x0; this.x1 = x1; this.y0 = y0; this.y1 = y1; this.z0 = z0; this.z1 = z1;
        }
    }

    static Box Wall(string group, string name, float x0, float x1, float z0, float z1)
    {
        return new Box(group, name, x0, x1, WALL_BOTTOM, WALL_TOP, z0, z1);
    }

    static readonly Box[] BOXES =
    {
        // Floor
        new Box("Floor", "Floor_Corridor", 0, L, -SLAB, 0, 0, W, "Floor:Corridor"),
        new Box("Floor", "Floor_RecessWest", WEST_RECESS_X0, WEST_RECESS_X1, -SLAB, 0, -RECESS, 0, "Floor:RecessWest"),
        new Box("Floor", "Floor_RecessEast", EAST_RECESS_X0, EAST_RECESS_X1, -SLAB, 0, -RECESS, 0, "Floor:RecessEast"),

        // Ceiling
        new Box("Ceiling", "Ceiling_Corridor", 0, L, H, H + SLAB, 0, W, "Ceiling:Corridor"),
        new Box("Ceiling", "Ceiling_RecessWest", WEST_RECESS_X0, WEST_RECESS_X1, H, H + SLAB, -RECESS, 0, "Ceiling:RecessWest"),
        new Box("Ceiling", "Ceiling_RecessEast", EAST_RECESS_X0, EAST_RECESS_X1, H, H + SLAB, -RECESS, 0, "Ceiling:RecessEast"),

        // End walls
        Wall("Walls", "Wall_West", -WALL, 0, -WALL, W + WALL),
        Wall("Walls", "Wall_East", L, L + WALL, -WALL, W + WALL),

        // North wall face (the gaps: passages, and the open areas between the thick columns and the stairs)
        Wall("NorthWall", "NorthWall_ToiletWest", 0, TOILET, W, W + WALL),
        Wall("NorthWall", "NorthWall_ThickColumnWest", OPEN_X0 - THICK_COLUMN, OPEN_X0, W, COLUMN_Z1),
        Wall("NorthWall", "NorthWall_Middle", NICHE_X0 + NICHE_LENGTH + WALL, EAST_NICHE_X0 - WALL, W, W + WALL),
        Wall("NorthWall", "NorthWall_ThickColumnEast", L - OPEN_X0, L - OPEN_X0 + THICK_COLUMN, W, COLUMN_Z1),
        Wall("NorthWall", "NorthWall_ToiletEast", L - TOILET, L, W, W + WALL),

        // South wall and hall entrances
        Wall("SouthWallAndEntrances", "SouthWall_Straight1", 0, WEST_RECESS_X0 - WALL, -WALL, 0),
        Wall("SouthWallAndEntrances", "SouthWall_RecessWest_WestSide", WEST_RECESS_X0 - WALL, WEST_RECESS_X0, -RECESS - WALL, 0),
        Wall("SouthWallAndEntrances", "SouthWall_RecessWest_Back", WEST_RECESS_X0 - WALL, WEST_RECESS_X1 + COLUMN, -RECESS - WALL, -RECESS),
        Wall("SouthWallAndEntrances", "SouthWall_SignColumn", WEST_RECESS_X1, WEST_RECESS_X1 + COLUMN, -RECESS, 0),
        Wall("SouthWallAndEntrances", "SouthWall_Straight2", WEST_RECESS_X1 + COLUMN, EAST_RECESS_X0 - WALL, -WALL, 0),
        Wall("SouthWallAndEntrances", "SouthWall_RecessEast_WestSide", EAST_RECESS_X0 - WALL, EAST_RECESS_X0, -RECESS - WALL, 0),
        Wall("SouthWallAndEntrances", "SouthWall_RecessEast_Back", EAST_RECESS_X0 - WALL, EAST_RECESS_X1 + WALL, -RECESS - WALL, -RECESS),
        Wall("SouthWallAndEntrances", "SouthWall_RecessEast_EastSide", EAST_RECESS_X1, EAST_RECESS_X1 + WALL, -RECESS - WALL, 0),
        Wall("SouthWallAndEntrances", "SouthWall_Straight3", EAST_RECESS_X1 + WALL, L, -WALL, 0),
    };

    // Open area east of the thick column. Only the WEST side is listed; the east one mirrors it (x -> L - x).
    static readonly Box[] WEST_OPEN_AREA =
    {
        new Box("StairNiches", "OpenArea_Floor_Front", OPEN_X0, NICHE_X0, -SLAB, 0, W, COLUMN_Z1, "Floor:OpenAreaFront"),
        new Box("StairNiches", "OpenArea_Floor_Back", OPEN_BACK_X0, NICHE_X0, -SLAB, 0, COLUMN_Z1, OPEN_Z1, "Floor:OpenAreaBack"),
        new Box("StairNiches", "OpenArea_Ceiling_Front", OPEN_X0, NICHE_X0, H, H + SLAB, W, COLUMN_Z1, "Ceiling:OpenAreaFront"),
        new Box("StairNiches", "OpenArea_Ceiling_Back", OPEN_BACK_X0, NICHE_X0, H, H + SLAB, COLUMN_Z1, OPEN_Z1, "Ceiling:OpenAreaBack"),
        Wall("StairNiches", "OpenArea_Wall_Back", OPEN_BACK_X0 - WALL, NICHE_X0, OPEN_Z1, OPEN_Z1 + WALL),
        Wall("StairNiches", "OpenArea_Filler_West", OPEN_BACK_X0 - WALL, OPEN_BACK_X0, BACK_FILLER_Z0, OPEN_Z1 + WALL),
    };

    static List<Box> AllOpenAreaBoxes()
    {
        var all = new List<Box>(WEST_OPEN_AREA);
        foreach (Box b in WEST_OPEN_AREA)
            all.Add(new Box(b.group, b.name + "_Mirror", L - b.x1, L - b.x0, b.y0, b.y1, b.z0, b.z1, b.mat));
        return all;
    }

    // Passage prefab (local space: axis x=0, inner face of the corridor wall z=0, +z north)
    const float P_HALF = PASSAGE_WIDTH / 2;
    const float P_JUNCTION_HALF = P_HALF + PASSAGE_ARM;
    const float P_Z1 = PASSAGE_LENGTH;
    const float P_Z2 = PASSAGE_LENGTH + PASSAGE_WIDTH;

    static readonly Box[] PASSAGE_BOXES =
    {
        new Box("", "Floor_Stem", -P_HALF, P_HALF, -SLAB, 0, 0, P_Z1, "Floor:PassageStem"),
        new Box("", "Floor_Junction", -P_JUNCTION_HALF, P_JUNCTION_HALF, -SLAB, 0, P_Z1, P_Z2, "Floor:PassageJunction"),
        new Box("", "Ceiling_Stem", -P_HALF, P_HALF, H, H + SLAB, 0, P_Z1, "Ceiling:PassageStem"),
        new Box("", "Ceiling_Junction", -P_JUNCTION_HALF, P_JUNCTION_HALF, H, H + SLAB, P_Z1, P_Z2, "Ceiling:PassageJunction"),
        Wall("", "Wall_StemWest", -P_HALF - WALL, -P_HALF, WALL, P_Z1),
        Wall("", "Wall_StemEast", P_HALF, P_HALF + WALL, WALL, P_Z1),
        Wall("", "Wall_ArmWestSouth", -P_JUNCTION_HALF - WALL, -P_HALF - WALL, P_Z1 - WALL, P_Z1),
        Wall("", "Wall_ArmEastSouth", P_HALF + WALL, P_JUNCTION_HALF + WALL, P_Z1 - WALL, P_Z1),
        Wall("", "Wall_JunctionNorth", -P_JUNCTION_HALF - WALL, P_JUNCTION_HALF + WALL, P_Z2, P_Z2 + WALL),
        Wall("", "Wall_ArmWestEnd", -P_JUNCTION_HALF - WALL, -P_JUNCTION_HALF, P_Z1, P_Z2),
        Wall("", "Wall_ArmEastEnd", P_JUNCTION_HALF, P_JUNCTION_HALF + WALL, P_Z1, P_Z2),
    };

    const float JUNCTION_CENTER_Z = PASSAGE_LENGTH + PASSAGE_WIDTH / 2;    // local

    static readonly (string name, float x)[] PASSAGES =
    {
        ("Passage_West", WEST_PASSAGE_X),
        ("Passage_East", EAST_PASSAGE_X),
    };

    // Tables: centre x and distance d from the north wall (Z = W - d). Chairs are derived from the table.
    // Only the WEST half (x <= L/2) is listed; the east half mirrors it (x -> L - x, same z).
    static readonly (string name, float x, float d)[] WEST_TABLES =
    {
        ("Table_WestPair1_N", 1.951f, 2.34f), ("Table_WestPair1_S", 1.951f, 3.84f),
        ("Table_WestPair2_N", REFERENCE_TABLE_X, 2.489f), ("Table_WestPair2_S", REFERENCE_TABLE_X, 3.989f),
        ("Table_N1", 17.840f, 0.84f), ("Table_N2", 21.865f, 0.84f), ("Table_N3", 25.890f, 0.84f),
        ("Table_S1", 17.840f, 4.05f), ("Table_S2", 21.865f, 4.05f), ("Table_S3", 25.890f, 4.05f),
    };

    // West list plus its eastern mirrors. A table sitting on L/2 is counted once.
    static List<(string name, float x, float d)> AllTables()
    {
        var all = new List<(string name, float x, float d)>();
        foreach (var t in WEST_TABLES)
        {
            all.Add(t);
            if (Mathf.Abs(t.x - L / 2) < 0.001f) continue;
            if (t.x > L / 2)
                Debug.LogWarning("[Build Floor] " + t.name + " is in the west list but x > L/2.");
            all.Add((t.name + "_Mirror", L - t.x, t.d));
        }
        return all;
    }

    // Doors: rotY 0 = faces north, 180 = faces south
    static readonly (string group, string name, float x, float z, float rotY)[] DOORS =
    {
        ("NorthWall", "Door_ToiletWest", TOILET / 2, W, 180),
        ("NorthWall", "Door_ToiletEast", L - TOILET / 2, W, 180),
        ("SouthWallAndEntrances", "Door_RecessWest", (WEST_RECESS_X0 + WEST_RECESS_X1) / 2, -RECESS, 0),
        ("SouthWallAndEntrances", "Door_RecessEast", (EAST_RECESS_X0 + EAST_RECESS_X1) / 2, -RECESS, 0),
    };

    static readonly (string name, string text, float x, float y, float z, float rotY)[] SIGNS =
    {
        ("Sign_ToiletWest", "TOILET", TOILET / 2, SIGN_ABOVE_DOOR_BOTTOM + SIGN_HEIGHT / 2, W, 180),
        ("Sign_ToiletEast", "TOILET", L - TOILET / 2, SIGN_ABOVE_DOOR_BOTTOM + SIGN_HEIGHT / 2, W, 180),
        ("Sign_SilentStudy_Door", "Silent Study Area", (EAST_RECESS_X0 + EAST_RECESS_X1) / 2, SIGN_ABOVE_DOOR_BOTTOM + SIGN_HEIGHT / 2, -RECESS, 0),
        ("Sign_SilentStudy_Column", "Silent Study Area", WEST_RECESS_X1 + COLUMN / 2, SIGN_ON_COLUMN_Y, 0, 0),
    };

    // Stair niche prefab (local space: x=0 first step, +x stair direction, z=0 inner face of the corridor wall,
    // +z north, y=0 corridor floor). The east prefab is built from the same data flipped in x.
    const float UP_Z0 = STAIR_WIDTH + MIDDLE_RAILING_GAP;
    const float NICHE_TOP = NICHE_CEILING + SLAB;

    static readonly Box[] NICHE_BOXES =
    {
        new Box("", "Lower_Landing", FLIGHT_LENGTH, NICHE_LENGTH, PIT_BOTTOM, -RISE, 0, STAIR_WIDTH, "Floor:Landing"),
        new Box("", "Middle_Wall", 0, NICHE_LENGTH, PIT_BOTTOM, 0, STAIR_WIDTH, UP_Z0),
        new Box("", "Upper_Landing_Body", FLIGHT_LENGTH, NICHE_LENGTH, -SLAB, RISE - SLAB, UP_Z0, NICHE_DEPTH),
        new Box("", "Upper_Landing_Floor", FLIGHT_LENGTH, NICHE_LENGTH, RISE - SLAB, RISE, UP_Z0, NICHE_DEPTH, "Floor:Landing"),
        new Box("", "Pit_Wall_South", 0, NICHE_LENGTH, PIT_BOTTOM, -SLAB, -WALL, 0),
        new Box("", "Pit_Wall_Entry", -WALL, 0, PIT_BOTTOM, -SLAB, 0, STAIR_WIDTH),
        new Box("", "Wall_End", NICHE_LENGTH, NICHE_LENGTH + WALL, PIT_BOTTOM, NICHE_TOP, 0, NICHE_DEPTH + WALL),
        new Box("", "Wall_Back", 0, NICHE_LENGTH + WALL, PIT_BOTTOM, NICHE_TOP, NICHE_DEPTH, NICHE_DEPTH + WALL),
        new Box("", "Beam_Corridor", 0, NICHE_LENGTH, H, NICHE_CEILING, 0, WALL),
        new Box("", "Beam_Entry", 0, WALL, H, NICHE_CEILING, WALL, NICHE_DEPTH),
        new Box("", "Ceiling", 0, NICHE_LENGTH, NICHE_CEILING, NICHE_TOP, 0, NICHE_DEPTH, "Ceiling:Niche"),
    };

    // Railing lines (local): fixed z, running along x. landingY = 0 gives a flat panel; otherwise the lower
    // line starts at y=0 at x=0, follows the stairs to landingY and continues flat along the landing.
    static readonly (string name, float z, float landingY)[] NICHE_RAILINGS =
    {
        ("Railing_Corridor", RAILING_THICKNESS / 2, 0),
        ("Railing_Middle", STAIR_WIDTH + MIDDLE_RAILING_GAP / 2, RISE),
        ("Railing_Back", NICHE_DEPTH - RAILING_THICKNESS / 2, RISE),
    };

    // Markers (in the middle of the passage junctions)
    static readonly Vector3 PLAYER_START = new Vector3(WEST_PASSAGE_X, 0, W + JUNCTION_CENTER_Z);
    const float PLAYER_START_ROT_Y = 180;           // south, facing the corridor
    static readonly Vector3 LOOP_END = new Vector3(EAST_PASSAGE_X, 0, W + JUNCTION_CENTER_Z);
    static readonly Vector3 LOOP_END_SIZE = new Vector3(PASSAGE_WIDTH, 2.5f, PASSAGE_WIDTH);

    static readonly string[] GROUPS =
    {
        "Floor", "Ceiling", "Walls", "NorthWall", "SouthWallAndEntrances", "Passages",
        "StairNiches", "Tables", "Chairs", "Lights", "Signs", "Markers",
    };

    // =====================================================================
    //  BUILD
    // =====================================================================

    const string ROOT_NAME = "Generated";
    const string LEGACY_ROOT = "Legacy_Test";
    const string TEXTURE_PATH = "Assets/_Project/Art/Textures/T_Tile.png";
    const string MATERIAL_FOLDER = "Assets/_Project/Art/Materials";
    const string SURFACE_FOLDER = MATERIAL_FOLDER + "/Generated";
    const string PREFAB_FOLDER = "Assets/_Project/Prefabs/Environment";
    const string FONT_PATH = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

    static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
    static Texture2D tileTexture;
    static TMP_FontAsset font;

    [MenuItem("Tools/Library/Build Floor")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Build Floor", "Exit Play mode first.", "OK");
            return;
        }

        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FONT_PATH);
        if (font == null)
        {
            EditorUtility.DisplayDialog("Build Floor",
                "TextMeshPro resources are missing.\nRun Window > TextMeshPro > Import TMP Essential Resources first.", "OK");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (!EditorUtility.DisplayDialog("Build Floor",
                "Scene: " + scene.name + "\n\n" +
                "The 'Generated' root will be deleted and rebuilt; manual changes under it are lost.\n\n" +
                "Material, texture and prefab files are rewritten; Undo does not revert them.",
                "Build", "Cancel"))
            return;

        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Build Floor");
        int undoGroup = Undo.GetCurrentGroup();

        DeleteOldRoot(scene);
        MoveLegacyObjects(scene);

        materials.Clear();
        CreateTileTexture();
        CreateMaterials();

        GameObject lightPrefab = LightPanelPrefab();
        GameObject tablePrefab = TablePrefab();
        GameObject chairPrefab = ChairPrefab();
        GameObject doorPrefab = DoorPrefab();
        GameObject signPrefab = SignPrefab();
        GameObject railingPrefab = RailingPrefab();
        GameObject passagePrefab = PassagePrefab(lightPrefab);
        GameObject nichePrefab = StairNichePrefab("StairNiche", railingPrefab, false);
        GameObject mirrorNichePrefab = StairNichePrefab("StairNiche_Mirror", railingPrefab, true);
        AssetDatabase.SaveAssets();

        var root = new GameObject(ROOT_NAME);
        var groups = new Dictionary<string, Transform>();
        foreach (string name in GROUPS)
        {
            var g = new GameObject(name);
            g.transform.SetParent(root.transform, false);
            groups[name] = g.transform;
        }

        foreach (Box b in BOXES)
            CreateBox(b, groups[b.group]);
        foreach (Box b in AllOpenAreaBoxes())
            CreateBox(b, groups[b.group]);

        foreach (var p in PASSAGES)
            Place(passagePrefab, groups["Passages"], p.name, new Vector3(p.x, 0, W), 0);

        foreach (var d in DOORS)
            Place(doorPrefab, groups[d.group], d.name, new Vector3(d.x, 0, d.z), d.rotY);

        Place(nichePrefab, groups["StairNiches"], "StairNiche_West", new Vector3(NICHE_X0, 0, W), 0);
        Place(mirrorNichePrefab, groups["StairNiches"], "StairNiche_East", new Vector3(EAST_NICHE_X0, 0, W), 0);

        PlaceTablesAndChairs(tablePrefab, chairPrefab, groups["Tables"], groups["Chairs"]);
        PlaceLights(lightPrefab, groups["Lights"]);

        foreach (var s in SIGNS)
        {
            GameObject sign = Place(signPrefab, groups["Signs"], s.name, new Vector3(s.x, s.y, s.z), s.rotY);
            var label = sign.GetComponentInChildren<TextMeshPro>();
            label.text = s.text;
            PrefabUtility.RecordPrefabInstancePropertyModifications(label);
        }

        CreateMarkers(groups["Markers"]);

        // Registered last so that Redo restores the whole hierarchy.
        Undo.RegisterCreatedObjectUndo(root, "Build Floor");

        if (SET_AMBIENT_LIGHT)
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = AMBIENT_COLOR;
        }

        Undo.CollapseUndoOperations(undoGroup);
        EditorSceneManager.MarkSceneDirty(scene);

        int tableCount = AllTables().Count;
        LogCounts(root,
            ("Table", tablePrefab, tableCount), ("Chair", chairPrefab, 4 * tableCount),
            ("LightPanel", lightPrefab, 2 * LIGHT_COUNT + PASSAGES.Length),
            ("Door", doorPrefab, DOORS.Length), ("Sign", signPrefab, SIGNS.Length),
            ("Passage", passagePrefab, PASSAGES.Length), ("StairNiche", nichePrefab, 1), ("StairNiche_Mirror", mirrorNichePrefab, 1),
            ("Railing", railingPrefab, 2 * NicheRailingCount()));
    }

    static void DeleteOldRoot(Scene scene)
    {
        foreach (GameObject go in scene.GetRootGameObjects())
            if (go.name == ROOT_NAME)
                Undo.DestroyObjectImmediate(go);
    }

    static void MoveLegacyObjects(Scene scene)
    {
        GameObject legacy = null;
        var toMove = new List<GameObject>();
        foreach (GameObject go in scene.GetRootGameObjects())
        {
            if (go.name == LEGACY_ROOT) legacy = go;
            else if (System.Array.IndexOf(LEGACY_NAMES, go.name) >= 0) toMove.Add(go);
        }
        if (toMove.Count == 0) return;

        if (legacy == null)
        {
            legacy = new GameObject(LEGACY_ROOT);
            Undo.RegisterCreatedObjectUndo(legacy, "Build Floor");
        }
        foreach (GameObject go in toMove)
        {
            Undo.SetTransformParent(go.transform, legacy.transform, "Build Floor");
            Debug.Log("[Build Floor] '" + go.name + "' moved under " + LEGACY_ROOT + " (disabled).");
        }
        Undo.RecordObject(legacy, "Build Floor");
        legacy.SetActive(false);
    }

    // ---------------------------------------------------------------------
    //  Texture and materials
    // ---------------------------------------------------------------------

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    static void CreateTileTexture()
    {
        const int SIZE = 256;
        const int GROUT = 2;   // on every edge; 4 px in total at a tile border

        EnsureFolder(Path.GetDirectoryName(TEXTURE_PATH).Replace('\\', '/'));

        var texture = new Texture2D(SIZE, SIZE, TextureFormat.RGB24, false);
        var pixels = new Color[SIZE * SIZE];
        var grey = new Color(GROUT_GREY, GROUT_GREY, GROUT_GREY);
        for (int y = 0; y < SIZE; y++)
            for (int x = 0; x < SIZE; x++)
            {
                bool grout = x < GROUT || y < GROUT || x >= SIZE - GROUT || y >= SIZE - GROUT;
                pixels[y * SIZE + x] = grout ? grey : Color.white;
            }
        texture.SetPixels(pixels);
        File.WriteAllBytes(TEXTURE_PATH, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(TEXTURE_PATH);

        var importer = (TextureImporter)AssetImporter.GetAtPath(TEXTURE_PATH);
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.filterMode = FilterMode.Trilinear;
        importer.anisoLevel = 8;
        importer.mipmapEnabled = true;
        importer.sRGBTexture = true;
        importer.SaveAndReimport();

        tileTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(TEXTURE_PATH);
    }

    // An existing asset is updated in place (keeps its GUID), otherwise it is created.
    static Material MaterialAsset(string path, Material template)
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = template != null ? new Material(template) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        else if (template != null)
        {
            mat.shader = template.shader;
            mat.CopyPropertiesFromMaterial(template);
        }
        mat.name = Path.GetFileNameWithoutExtension(path);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material PlainMaterial(string name, Color color, float smoothness = 0.2f)
    {
        Material mat = MaterialAsset(MATERIAL_FOLDER + "/" + name + ".mat", null);
        mat.SetColor("_BaseColor", color);
        mat.SetColor("_Color", color);
        mat.SetFloat("_Smoothness", smoothness);
        return mat;
    }

    static Color ParseColor(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color color);
        return color;
    }

    static void CreateMaterials()
    {
        EnsureFolder(SURFACE_FOLDER);

        materials["Wall"] = AssetDatabase.LoadAssetAtPath<Material>(MATERIAL_FOLDER + "/M_Wall.mat");
        materials["Floor"] = AssetDatabase.LoadAssetAtPath<Material>(MATERIAL_FOLDER + "/M_Floor.mat");
        // If the existing materials are missing, new ones are created with the same colours.
        if (materials["Wall"] == null) materials["Wall"] = PlainMaterial("M_Wall", new Color(0.886f, 0.886f, 0.886f));
        if (materials["Floor"] == null) materials["Floor"] = PlainMaterial("M_Floor", new Color(0.823f, 1f, 0.778f));

        materials["Ceiling"] = PlainMaterial("M_Ceiling", ParseColor(COLOR_CEILING));
        materials["Ceiling"].SetTexture("_BaseMap", tileTexture);
        materials["DoorPanel"] = PlainMaterial("M_Door_Panel", ParseColor(COLOR_DOOR_PANEL));
        materials["DoorFrame"] = PlainMaterial("M_Door_Frame", ParseColor(COLOR_DOOR_FRAME));
        materials["Sign"] = PlainMaterial("M_Sign", ParseColor(COLOR_SIGN), 0.4f);
        materials["Table"] = PlainMaterial("M_Table", ParseColor(COLOR_TABLE));
        materials["Chair"] = PlainMaterial("M_Chair", ParseColor(COLOR_CHAIR));
        materials["Railing"] = PlainMaterial("M_Railing", ParseColor(COLOR_RAILING));

        Material light = PlainMaterial("M_LightPanel", COLOR_LIGHT);
        Color emission = COLOR_LIGHT * LIGHT_INTENSITY;
        emission.a = 1f;
        light.EnableKeyword("_EMISSION");
        light.SetColor("_EmissionColor", emission);
        light.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        materials["Light"] = light;
    }

    // On the top/bottom face of the built-in cube, does the UV u axis run along x?
    static bool UAxisAlongX(float normalY)
    {
        Mesh cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        Vector3[] vertices = cube.vertices;
        Vector3[] normals = cube.normals;
        Vector2[] uv = cube.uv;
        for (int i = 0; i < vertices.Length; i++)
            for (int j = 0; j < vertices.Length; j++)
            {
                if (Vector3.Dot(normals[i], Vector3.up) * normalY < 0.9f) continue;
                if (Vector3.Dot(normals[j], Vector3.up) * normalY < 0.9f) continue;
                if (Mathf.Abs(uv[i].y - uv[j].y) < 0.01f && Mathf.Abs(uv[i].x - uv[j].x) > 0.5f)
                    return Mathf.Abs(vertices[i].x - vertices[j].x) > 0.5f;
            }
        return true;
    }

    // Each tiled surface has its own material: tiling = surface size / tile size.
    static Material TiledMaterial(string family, string surface, float sizeX, float sizeZ)
    {
        string name = "M_" + family + "_" + surface;
        if (materials.TryGetValue(name, out Material existing)) return existing;

        bool floor = family == "Floor";
        Material mat = MaterialAsset(SURFACE_FOLDER + "/" + name + ".mat", materials[floor ? "Floor" : "Ceiling"]);
        float tile = floor ? FLOOR_TILE : CEILING_TILE;
        var tiling = new Vector2(sizeX / tile, sizeZ / tile);
        if (!UAxisAlongX(floor ? 1f : -1f))
            tiling = new Vector2(tiling.y, tiling.x);

        mat.SetTexture("_BaseMap", tileTexture);
        mat.SetTextureScale("_BaseMap", tiling);
        // The floor grout does not divide the corridor evenly; centring the pattern in x mirrors both ends.
        Vector2 offset = Vector2.zero;
        if (floor)
        {
            if (UAxisAlongX(1f)) offset.x = Mathf.Repeat(-tiling.x / 2, 1f);
            else offset.y = Mathf.Repeat(-tiling.y / 2, 1f);
        }
        mat.SetTextureOffset("_BaseMap", offset);
        materials[name] = mat;
        return mat;
    }

    static Material MaterialFor(Box b)
    {
        string[] parts = b.mat.Split(':');
        return parts.Length == 1
            ? materials[parts[0]]
            : TiledMaterial(parts[0], parts[1], b.x1 - b.x0, b.z1 - b.z0);
    }

    // ---------------------------------------------------------------------
    //  Cube helpers
    // ---------------------------------------------------------------------

    static GameObject CreateCube(string name, Transform parent, Vector3 position, Vector3 scale, Material mat,
        bool hasCollider, bool isStatic)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        if (!hasCollider) Object.DestroyImmediate(go.GetComponent<BoxCollider>());
        go.isStatic = isStatic;
        return go;
    }

    static void CreateBox(Box b, Transform parent)
    {
        var center = new Vector3((b.x0 + b.x1) / 2, (b.y0 + b.y1) / 2, (b.z0 + b.z1) / 2);
        var scale = new Vector3(b.x1 - b.x0, b.y1 - b.y0, b.z1 - b.z0);
        CreateCube(b.name, parent, center, scale, MaterialFor(b), true, true);
    }

    // ---------------------------------------------------------------------
    //  Prefabs
    // ---------------------------------------------------------------------

    static GameObject SavePrefab(GameObject temp)
    {
        EnsureFolder(PREFAB_FOLDER);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temp, PREFAB_FOLDER + "/" + temp.name + ".prefab");
        Object.DestroyImmediate(temp);
        return prefab;
    }

    static GameObject LightPanelPrefab()
    {
        GameObject go = CreateCube("LightPanel", null, Vector3.zero, new Vector3(PANEL, PANEL_THICKNESS, PANEL),
            materials["Light"], false, false);
        return SavePrefab(go);
    }

    static GameObject TablePrefab()
    {
        var root = new GameObject("Table");
        Material mat = materials["Table"];
        float legHeight = TABLE_HEIGHT - TABLE_TOP;
        float legZ = (TABLE_DEPTH - TABLE_LEG) / 2;

        CreateCube("Top", root.transform, new Vector3(0, TABLE_HEIGHT - TABLE_TOP / 2, 0),
            new Vector3(TABLE_WIDTH, TABLE_TOP, TABLE_DEPTH), mat, false, false);
        CreateCube("Leg_N", root.transform, new Vector3(0, legHeight / 2, legZ),
            new Vector3(TABLE_WIDTH, legHeight, TABLE_LEG), mat, false, false);
        CreateCube("Leg_S", root.transform, new Vector3(0, legHeight / 2, -legZ),
            new Vector3(TABLE_WIDTH, legHeight, TABLE_LEG), mat, false, false);
        return SavePrefab(root);
    }

    static GameObject ChairPrefab()
    {
        var root = new GameObject("Chair");
        Material mat = materials["Chair"];
        float legHeight = SEAT_HEIGHT - SEAT_THICKNESS;
        float a = SEAT / 2 - CHAIR_LEG_INSET;

        CreateCube("Seat", root.transform, new Vector3(0, SEAT_HEIGHT - SEAT_THICKNESS / 2, 0),
            new Vector3(SEAT, SEAT_THICKNESS, SEAT), mat, false, false);

        Vector2[] legs = { new Vector2(-a, a), new Vector2(a, a), new Vector2(-a, -a), new Vector2(a, -a) };
        for (int i = 0; i < legs.Length; i++)
            CreateCube("Leg_" + (i + 1), root.transform, new Vector3(legs[i].x, legHeight / 2, legs[i].y),
                new Vector3(CHAIR_LEG, legHeight, CHAIR_LEG), mat, false, false);

        // Backrest at the back (-z); the front (+z) turns towards the table.
        CreateCube("Backrest", root.transform,
            new Vector3(0, SEAT_HEIGHT + BACKREST_HEIGHT / 2, -(SEAT - BACKREST_THICKNESS) / 2),
            new Vector3(SEAT, BACKREST_HEIGHT, BACKREST_THICKNESS), mat, false, false);
        return SavePrefab(root);
    }

    static GameObject DoorPrefab()
    {
        var root = new GameObject("Door");
        float outerWidth = DOOR_WIDTH + 2 * DOOR_FRAME;
        float outerHeight = DOOR_HEIGHT + DOOR_FRAME;
        float sideX = (DOOR_WIDTH + DOOR_FRAME) / 2;
        float frameZ = DOOR_FRAME_DEPTH / 2;
        Material frame = materials["DoorFrame"];

        var collider = root.AddComponent<BoxCollider>();
        collider.center = new Vector3(0, outerHeight / 2, frameZ);
        collider.size = new Vector3(outerWidth, outerHeight, DOOR_FRAME_DEPTH);

        CreateCube("Panel", root.transform, new Vector3(0, DOOR_HEIGHT / 2, DOOR_PANEL / 2),
            new Vector3(DOOR_WIDTH, DOOR_HEIGHT, DOOR_PANEL), materials["DoorPanel"], false, false);
        CreateCube("Frame_Left", root.transform, new Vector3(-sideX, outerHeight / 2, frameZ),
            new Vector3(DOOR_FRAME, outerHeight, DOOR_FRAME_DEPTH), frame, false, false);
        CreateCube("Frame_Right", root.transform, new Vector3(sideX, outerHeight / 2, frameZ),
            new Vector3(DOOR_FRAME, outerHeight, DOOR_FRAME_DEPTH), frame, false, false);
        CreateCube("Frame_Top", root.transform, new Vector3(0, DOOR_HEIGHT + DOOR_FRAME / 2, frameZ),
            new Vector3(outerWidth, DOOR_FRAME, DOOR_FRAME_DEPTH), frame, false, false);
        return SavePrefab(root);
    }

    static GameObject SignPrefab()
    {
        var root = new GameObject("Sign");
        CreateCube("Board", root.transform, new Vector3(0, 0, SIGN_THICKNESS / 2),
            new Vector3(SIGN_WIDTH, SIGN_HEIGHT, SIGN_THICKNESS), materials["Sign"], false, false);

        var textObject = new GameObject("Text");
        var label = textObject.AddComponent<TextMeshPro>();
        RectTransform rt = label.rectTransform;
        rt.SetParent(root.transform, false);
        rt.sizeDelta = new Vector2(SIGN_WIDTH - 0.04f, SIGN_HEIGHT - 0.04f);
        rt.localPosition = new Vector3(0, 0, SIGN_THICKNESS + 0.001f);
        rt.localRotation = Quaternion.Euler(0, 180, 0);   // text is read from the +z side
        label.font = font;
        label.text = "SIGN";
        label.color = Color.black;
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 0.3f;
        label.fontSizeMax = 2.0f;
        label.textWrappingMode = TextWrappingModes.Normal;
        return SavePrefab(root);
    }

    static GameObject RailingPrefab()
    {
        GameObject go = CreateCube("Railing", null, Vector3.zero, Vector3.one, materials["Railing"], true, true);
        return SavePrefab(go);
    }

    static GameObject PassagePrefab(GameObject lightPrefab)
    {
        var root = new GameObject("Passage");
        root.isStatic = true;
        foreach (Box b in PASSAGE_BOXES)
            CreateBox(b, root.transform);

        var light = (GameObject)PrefabUtility.InstantiatePrefab(lightPrefab, root.transform);
        light.transform.localPosition = new Vector3(0, PANEL_Y, JUNCTION_CENTER_Z);
        return SavePrefab(root);
    }

    // ---------------------------------------------------------------------
    //  Scene layout
    // ---------------------------------------------------------------------

    static GameObject Place(GameObject prefab, Transform parent, string name, Vector3 position, float rotY)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        go.name = name;
        go.transform.localPosition = position;
        go.transform.localRotation = Quaternion.Euler(0, rotY, 0);
        PrefabUtility.RecordPrefabInstancePropertyModifications(go);
        PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
        return go;
    }

    // mirrored = true: local x becomes NICHE_LENGTH - x (a negative scale would break BoxColliders).
    static GameObject StairNichePrefab(string name, GameObject railingPrefab, bool mirrored)
    {
        var root = new GameObject(name);
        root.isStatic = true;

        void Add(Box b)
        {
            if (mirrored)
            {
                float x0 = NICHE_LENGTH - b.x1;
                b.x1 = NICHE_LENGTH - b.x0;
                b.x0 = x0;
            }
            CreateBox(b, root.transform);
        }

        foreach (Box b in NICHE_BOXES)
            Add(b);

        // From the open area in the stair direction: the south strip goes down, the north strip goes up.
        for (int k = 1; k <= STEP_COUNT; k++)
        {
            float x0 = TREAD * (k - 1);
            float x1 = TREAD * k;
            Add(new Box("", "Down_Step_" + k, x0, x1, PIT_BOTTOM, -RISER * k, 0, STAIR_WIDTH));
            Add(new Box("", "Up_Step_" + k, x0, x1, -SLAB, RISER * k, UP_Z0, NICHE_DEPTH));
        }

        foreach (var r in NICHE_RAILINGS)
            PlaceRailing(railingPrefab, root.transform, r.name, r.z, r.landingY, mirrored);
        return SavePrefab(root);
    }

    static int NicheRailingCount()
    {
        int count = 0;
        foreach (var r in NICHE_RAILINGS)
            count += r.landingY == 0 ? 1 : 2;
        return count;
    }

    static void RailingPiece(GameObject prefab, Transform parent, string name, Vector3 position, float angleZ, Vector3 scale, bool mirrored)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        go.name = name;
        if (mirrored)
        {
            position.x = NICHE_LENGTH - position.x;
            angleZ = -angleZ;
        }
        go.transform.localPosition = position;
        go.transform.localRotation = Quaternion.Euler(0, 0, angleZ);
        go.transform.localScale = scale;
        PrefabUtility.RecordPrefabInstancePropertyModifications(go);
        PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
    }

    // Sloped panel (along the stairs) + flat panel (along the landing); a single flat panel if there is no slope.
    static void PlaceRailing(GameObject prefab, Transform parent, string name, float z, float landingY, bool mirrored)
    {
        float half = RAILING_HEIGHT / 2;
        if (landingY == 0)
        {
            RailingPiece(prefab, parent, name, new Vector3(NICHE_LENGTH / 2, half, z), 0,
                new Vector3(NICHE_LENGTH, RAILING_HEIGHT, RAILING_THICKNESS), mirrored);
            return;
        }

        float slope = Mathf.Atan2(landingY, FLIGHT_LENGTH);
        float length = Mathf.Sqrt(FLIGHT_LENGTH * FLIGHT_LENGTH + landingY * landingY);
        float perpHeight = RAILING_HEIGHT * Mathf.Cos(slope);             // equals RAILING_HEIGHT vertically
        // The rotated cube's corners stick out past its ends; shift it forward so it stays out of the open area.
        float shift = perpHeight * Mathf.Abs(Mathf.Sin(slope)) / 2;
        float x = FLIGHT_LENGTH / 2 + shift;

        RailingPiece(prefab, parent, name + "_Slope", new Vector3(x, landingY * x / FLIGHT_LENGTH + half, z),
            slope * Mathf.Rad2Deg, new Vector3(length, perpHeight, RAILING_THICKNESS), mirrored);
        RailingPiece(prefab, parent, name + "_Landing",
            new Vector3(FLIGHT_LENGTH + LANDING_LENGTH / 2, landingY + half, z), 0,
            new Vector3(LANDING_LENGTH, RAILING_HEIGHT, RAILING_THICKNESS), mirrored);
    }

    static void PlaceTablesAndChairs(GameObject tablePrefab, GameObject chairPrefab,
        Transform tables, Transform chairs)
    {
        float dx = TABLE_WIDTH / 2 - SEAT_INSET + SEAT / 2;
        float dz = TABLE_DEPTH / 4;

        foreach (var t in AllTables())
        {
            float z = W - t.d;
            Place(tablePrefab, tables, t.name, new Vector3(t.x, 0, z), 0);

            // NW/SW = west side (faces east), NE/SE = east side (faces west)
            string prefix = "Chair_" + t.name + "_";
            Place(chairPrefab, chairs, prefix + "NW", new Vector3(t.x - dx, 0, z + dz), 90);
            Place(chairPrefab, chairs, prefix + "SW", new Vector3(t.x - dx, 0, z - dz), 90);
            Place(chairPrefab, chairs, prefix + "NE", new Vector3(t.x + dx, 0, z + dz), 270);
            Place(chairPrefab, chairs, prefix + "SE", new Vector3(t.x + dx, 0, z - dz), 270);
        }
    }

    static void PlaceLights(GameObject lightPrefab, Transform parent)
    {
        for (int i = 0; i < LIGHT_COUNT; i++)
        {
            float x = LIGHT_FIRST_X + LIGHT_SPACING * i;
            Place(lightPrefab, parent, "Light_N" + i.ToString("00"), new Vector3(x, PANEL_Y, W - LIGHT_D_NORTH), 0);
            Place(lightPrefab, parent, "Light_S" + i.ToString("00"), new Vector3(x, PANEL_Y, W - LIGHT_D_SOUTH), 0);
        }
    }

    static void CreateMarkers(Transform parent)
    {
        var start = new GameObject("PlayerStart");
        start.transform.SetParent(parent, false);
        start.transform.localPosition = PLAYER_START;
        start.transform.localRotation = Quaternion.Euler(0, PLAYER_START_ROT_Y, 0);

        var end = new GameObject("LoopEndTrigger");
        end.transform.SetParent(parent, false);
        end.transform.localPosition = LOOP_END;
        var trigger = end.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.center = new Vector3(0, LOOP_END_SIZE.y / 2, 0);
        trigger.size = LOOP_END_SIZE;
    }

    static void LogCounts(GameObject root, params (string name, GameObject prefab, int expected)[] kinds)
    {
        Transform[] all = root.GetComponentsInChildren<Transform>(true);
        var lines = new List<string>();
        foreach (var kind in kinds)
        {
            int count = 0;
            foreach (Transform t in all)
                if (PrefabUtility.GetCorrespondingObjectFromOriginalSource(t.gameObject) == kind.prefab)
                    count++;
            lines.Add(kind.name + " " + count);
            if (count != kind.expected)
                Debug.LogWarning("[Build Floor] " + kind.name + ": " + count + " (expected " + kind.expected + ")");
        }
        Debug.Log("[Build Floor] Done. " + string.Join(", ", lines));
    }

    // ---------------------------------------------------------------------
    //  Visibility test (does not change the scene)
    // ---------------------------------------------------------------------

    [MenuItem("Tools/Library/Visibility Test")]
    public static void VisibilityTest()
    {
        GameObject root = null;
        foreach (GameObject go in SceneManager.GetActiveScene().GetRootGameObjects())
            if (go.name == ROOT_NAME) root = go;
        if (root == null)
        {
            Debug.LogWarning("[Visibility] No '" + ROOT_NAME + "' root. Run Tools > Library > Build Floor first.");
            return;
        }

        // Furniture has no colliders but must still block, so the ray is intersected with the cube meshes.
        var cubes = new List<Transform>();
        foreach (MeshFilter mf in root.GetComponentsInChildren<MeshFilter>())
            if (mf.sharedMesh != null && mf.sharedMesh.name == "Cube")
                cubes.Add(mf.transform);

        var eyes = new List<(string name, Vector3 position)>();
        foreach (string name in EYE_CHAIRS)
            foreach (Transform t in root.GetComponentsInChildren<Transform>())
                if (t.name == name)
                    eyes.Add((name, new Vector3(t.position.x, EYE_HEIGHT, t.position.z)));
        if (eyes.Count != EYE_CHAIRS.Length)
        {
            Debug.LogWarning("[Visibility] The eye chairs were not found in the scene.");
            return;
        }

        var report = new System.Text.StringBuilder("[Visibility] visible percentage (most frequent blocker)\n");
        foreach (var target in VisibilityTargets())
        {
            report.Append(target.name);
            foreach (var eye in eyes)
            {
                int visible = 0;
                var blockers = new Dictionary<string, int>();
                foreach (Vector3 point in target.points)
                {
                    string blocker = FirstBlocker(cubes, eye.position, point);
                    if (blocker == null) visible++;
                    else blockers[blocker] = blockers.TryGetValue(blocker, out int n) ? n + 1 : 1;
                }
                string mostFrequent = "-";
                int highest = 0;
                foreach (var b in blockers)
                    if (b.Value > highest) { highest = b.Value; mostFrequent = b.Key; }
                report.Append(" | ").Append(eye.name.Substring(eye.name.Length - 2)).Append(": ")
                      .Append(Mathf.RoundToInt(100f * visible / target.points.Count))
                      .Append("% (").Append(mostFrequent).Append(')');
            }
            report.Append('\n');
        }
        Debug.Log(report.ToString());
    }

    static float Slice(float a, float b, int i, int n) => a + (b - a) * (i + 0.5f) / n;

    // Targets on the west stairs (world space).
    static List<(string name, List<Vector3> points)> VisibilityTargets()
    {
        const float E = 0.001f;
        const float down0 = W, down1 = W + STAIR_WIDTH;
        const float up0 = W + UP_Z0, up1 = W + NICHE_DEPTH;
        var targets = new List<(string name, List<Vector3> points)>();

        // West face (riser) and top face of an ascending step
        void UpStep(List<Vector3> points, int k)
        {
            float x0 = NICHE_X0 + TREAD * (k - 1);
            for (int i = 0; i < 10; i++)
            {
                float z = Slice(up0, up1, i, 10);
                for (int j = 0; j < 2; j++)
                {
                    points.Add(new Vector3(x0 - E, Slice(RISER * (k - 1), RISER * k, j, 2), z));
                    points.Add(new Vector3(Slice(x0, x0 + TREAD, j, 2), RISER * k + E, z));
                }
            }
        }

        var first = new List<Vector3>();
        UpStep(first, 1);
        targets.Add(("First ascending step", first));

        var middle = new List<Vector3>();
        for (int k = 4; k <= 6; k++) UpStep(middle, k);
        targets.Add(("Middle ascending steps (4-6)", middle));

        var last = new List<Vector3>();
        UpStep(last, STEP_COUNT);
        targets.Add(("Last ascending step", last));

        var down = new List<Vector3>();
        for (int k = 1; k <= 3; k++)
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 10; j++)
                    down.Add(new Vector3(Slice(NICHE_X0 + TREAD * (k - 1), NICHE_X0 + TREAD * k, i, 3), -RISER * k + E,
                        Slice(down0, down1, j, 10)));
        targets.Add(("Descending steps (1-3)", down));

        var edge = new List<Vector3>();
        for (int i = 0; i < 12; i++)
            edge.Add(new Vector3(NICHE_X0 - E, -E, Slice(down0, down1, i, 12)));
        targets.Add(("Top edge of the descending stairs", edge));
        return targets;
    }

    // The nearest cube cutting the segment from the eye to the target; null if none.
    static string FirstBlocker(List<Transform> cubes, Vector3 eye, Vector3 target)
    {
        float nearest = 0.999f;   // the target's own surface must not count as a blocker
        Transform blocker = null;
        foreach (Transform cube in cubes)
        {
            Vector3 a = cube.InverseTransformPoint(eye);
            Vector3 d = cube.InverseTransformPoint(target) - a;
            float t0 = 0f, t1 = nearest;
            bool hits = true;
            for (int axis = 0; axis < 3 && hits; axis++)
            {
                if (Mathf.Abs(d[axis]) < 1e-9f)
                {
                    hits = Mathf.Abs(a[axis]) < 0.5f;
                    continue;
                }
                float u = (-0.5f - a[axis]) / d[axis];
                float v = (0.5f - a[axis]) / d[axis];
                t0 = Mathf.Max(t0, Mathf.Min(u, v));
                t1 = Mathf.Min(t1, Mathf.Max(u, v));
                hits = t0 < t1;
            }
            if (hits) { nearest = t0; blocker = cube; }
        }
        return blocker == null ? null : blocker.parent.name + "/" + blocker.name;
    }
}
