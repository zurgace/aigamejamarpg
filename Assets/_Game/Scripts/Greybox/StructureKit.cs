using Game.Data;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Loads kit pieces from a Resources catalog so player builds do not need the Editor.
    /// </summary>
    public static class StructureKit
    {
        static StructureKitCatalog _catalog;

        public static readonly string[] PieceNames =
        {
            "s1_arrival_deck_12x12", "s1_tunnel_lift_24m", "s1_landing_deck_stamina_6x8", "s1_stepping_pad_4x4",
            "s1_b4_barrier_low_4x1", "s1_railing_4m",
            "s2_trial_pylon_2x4", "s2_w1_wall_14x10", "s2_w1_landing_deck_6x8", "s2_trial_exit_gate_6x6",
            "s3_hall_widen_4to18", "s3_hall_turn90_6x6", "s3_jq_entry_arch_6x6", "s3_landing_deck_stamina_6x8",
            "shared_rest_room_12x12", "shared_rest_pad_2x2", "shared_rest_baselink_console_2x2",
            "hb_caster_tier0_base", "hb_caster_tier1_addon", "hb_caster_tier2_addon", "hb_caster_tier3_addon",
            "hb_e1_trophy_gallery_6x8", "hb_e2_caster_bay_6x8", "hb_e3_portrait_lounge_14x8", "hb_e4_lantern_annex_6x8",
            "hb_interact_marker_diamond", "hb_portrait_wall_9slots",
            "hb_printer_tier0_base", "hb_printer_tier1_addon", "hb_printer_tier2_addon", "hb_printer_tier3_addon",
            "hb_return_pad_2x2", "hb_sliding_wall_panel_4x4", "hb_trophy_plinth_1x1"
        };

        public static GameObject Load(string pieceName)
        {
            if (_catalog == null)
                _catalog = Resources.Load<StructureKitCatalog>("StructureKit");
            return _catalog != null ? _catalog.Find(pieceName) : null;
        }

        public static GameObject Place(string assetPath, Vector3 position, float yaw = 0f, bool collide = true, bool wallRun = false)
        {
            string pieceName = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            GameObject prefab = Load(pieceName);
            GameObject go;
            if (prefab != null)
            {
                go = Object.Instantiate(prefab, position, Quaternion.Euler(0f, yaw, 0f));
                go.name = pieceName;
                PrepareColliders(go, collide);
            }
            else
            {
                Debug.LogWarning("Structure kit piece missing: " + pieceName);
                go = GreyboxPlay.Box(pieceName, position + Vector3.down * 0.25f, new Vector3(6f, 0.5f, 6f), new Color(0.4f, 0.42f, 0.46f));
                go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                var fallback = go.GetComponent<Collider>();
                if (fallback != null)
                    fallback.enabled = collide;
            }

            if (wallRun)
                MarkWallRunnable(go);
            return go;
        }

        public static void MarkWallRunnable(GameObject root)
        {
            if (root == null)
                return;
            root.layer = 8;
            root.tag = "WallRunnable";
            foreach (var col in root.GetComponentsInChildren<Collider>(true))
            {
                col.gameObject.layer = 8;
                col.gameObject.tag = "WallRunnable";
            }
        }

        public static void PrepareColliders(GameObject root, bool collide)
        {
            bool foundCol = false;
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                bool col = filter.name.IndexOf("COL", System.StringComparison.OrdinalIgnoreCase) >= 0;
                if (!col)
                    continue;
                foundCol = true;
                var renderer = filter.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.enabled = false;
                if (!collide)
                    continue;
                var meshCollider = filter.GetComponent<MeshCollider>();
                if (meshCollider == null)
                    meshCollider = filter.gameObject.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = filter.sharedMesh;
            }
            if (!foundCol && collide && root.GetComponentInChildren<Collider>() == null)
            {
                foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
                {
                    var meshCollider = filter.gameObject.AddComponent<MeshCollider>();
                    meshCollider.sharedMesh = filter.sharedMesh;
                }
            }
        }
    }
}
