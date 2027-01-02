using Game.Flow;
using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Places home-base growth modules. Each room stays hidden until its girl is defeated.
    /// </summary>
    public static class HomeBaseGrowth
    {
        const string Root = "Assets/_Game/Environment/HomeBase/Meshes/";

        public static void Build(RunState run)
        {
            bool e1 = run != null && (run.Sector1BossDefeated || run.SectorDefeated("sector1"));
            bool e2 = run != null && (run.Sector2BossDefeated || run.SectorDefeated("sector2"));
            bool e3 = run != null && run.SectorDefeated("sector3");
            bool e4 = true;

            PlaceModule("E1", "hb_e1_trophy_gallery_6x8", new Vector3(10f, 0f, 12f), 0f, e1);
            PlaceModule("E2", "hb_e2_caster_bay_6x8", new Vector3(-10f, 0f, 12f), 0f, e2);
            PlaceModule("E3", "hb_e3_portrait_lounge_14x8", new Vector3(0f, 0f, 26f), 0f, e3);
            if (e3)
            {
                StructureKit.Place(Root + "hb_portrait_wall_9slots.fbx", new Vector3(6.52f, 0f, 26f));
                StructureKit.Place(Root + "hb_trophy_plinth_1x1.fbx", new Vector3(0f, 0f, 26.5f));
                GreyboxPlay.Box("E3_Hall", new Vector3(0f, -0.25f, 19f), new Vector3(6f, 0.5f, 6f), new Color(0.12f, 0.14f, 0.18f));
            }
            PlaceModule("E4", "hb_e4_lantern_annex_6x8", new Vector3(-10f, 0f, 26f), 0f, e4);
            GreyboxPlay.Box("E4_Hall", new Vector3(-10f, -0.25f, 19f), new Vector3(6f, 0.5f, 14f), new Color(0.12f, 0.14f, 0.18f));
            GreyboxPlay.Box("E4_Door", new Vector3(-8.4f, -0.25f, 12f), new Vector3(3.2f, 0.5f, 4f), new Color(0.12f, 0.14f, 0.18f));
            MiyakoHealer.Place(new Vector3(-10f, 0f, 26f), "infirmary");
            GreyboxPlay.Box("InfirmaryCot", new Vector3(-11.2f, 0.35f, 27.4f), new Vector3(1.8f, 0.4f, 0.8f), new Color(0.847f, 0.839f, 0.800f));
            GreyboxPlay.Box("InfirmaryLamp", new Vector3(-8.6f, 1.4f, 27.6f), new Vector3(0.25f, 0.25f, 0.25f), new Color(0.498f, 0.878f, 0.690f));
            var infirmary = GameObject.Find("MiyakoHealer_infirmary");
            if (infirmary != null)
            {
                var trigger = infirmary.AddComponent<BoxCollider>();
                trigger.isTrigger = true;
                trigger.size = new Vector3(4f, 3f, 4f);
                trigger.center = new Vector3(0f, 1.2f, 0f);
            }

            if (e1)
                StructureKit.Place(Root + "hb_trophy_plinth_1x1.fbx", new Vector3(11.55f, 0.16f, 12f), -90f);
            if (e2)
                StructureKit.Place(Root + "hb_trophy_plinth_1x1.fbx", new Vector3(-11.55f, 0f, 10.5f), 90f);
            if (e4)
                StructureKit.Place(Root + "hb_trophy_plinth_1x1.fbx", new Vector3(-11.55f, 0.16f, 26f), 90f);

            PlacePanel("E1_Panel", new Vector3(7f, 0f, 12f), e1);
            PlacePanel("E2_Panel", new Vector3(-7f, 0f, 12f), e2);
            PlacePanel("E4_Panel", new Vector3(-7f, 0f, 26f), e4);

            int printerTier = run != null ? run.PrinterTier : 0;
            int casterTier = run != null ? run.CasterTier : 0;
            PlaceTier("Printer", "hb_printer_tier", new Vector3(-4f, 0f, 8f), 0f, printerTier);
            PlaceTier("Caster", "hb_caster_tier", new Vector3(4f, 0f, 8f), 0f, casterTier);

            var pad = StructureKit.Place(Root + "hb_return_pad_2x2.fbx", new Vector3(4f, 0f, 13f));
            pad.name = "ReturnPad";

            PlaceDiamond("PrinterDiamond", new Vector3(-1.8f, 2.3f, 8f));
            PlaceDiamond("CasterDiamond", new Vector3(2.8f, 2.4f, 8f));
            PlaceDiamond("ReturnDiamond", new Vector3(4f, 1.5f, 13f));
        }

        static void PlaceModule(string name, string piece, Vector3 position, float yaw, bool unlocked)
        {
            var go = StructureKit.Place(Root + piece + ".fbx", position, yaw);
            go.name = name;
            go.SetActive(unlocked);
        }

        static void PlacePanel(string name, Vector3 position, bool unlocked)
        {
            var panel = StructureKit.Place(Root + "hb_sliding_wall_panel_4x4.fbx", position);
            panel.name = name;
            if (unlocked)
                panel.transform.position = position + Vector3.up * 4f;
            foreach (var col in panel.GetComponentsInChildren<Collider>())
                col.enabled = !unlocked;
        }

        static void PlaceTier(string prefix, string stem, Vector3 position, float yaw, int tier)
        {
            StructureKit.Place(Root + stem + "0_base.fbx", position, yaw).name = prefix + "_T0";
            for (int i = 1; i <= 3; i++)
            {
                var addon = StructureKit.Place(Root + stem + i + "_addon.fbx", position, yaw);
                addon.name = prefix + "_T" + i;
                addon.SetActive(tier >= i);
            }
        }

        static void PlaceDiamond(string name, Vector3 position)
        {
            var diamond = StructureKit.Place(Root + "hb_interact_marker_diamond.fbx", position, 0f, false);
            diamond.name = name;
            foreach (var renderer in diamond.GetComponentsInChildren<Renderer>())
            {
                if (renderer == null)
                    continue;
                renderer.material.color = new Color(0.557f, 0.357f, 0.847f);
            }
        }
    }
}
