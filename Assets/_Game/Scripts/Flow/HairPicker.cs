using UnityEngine;

namespace Game.Flow
{
    /// <summary>
    /// One row of six hair swatches. Left/right preview, Confirm applies.
    /// </summary>
    public static class HairPicker
    {
        public static int Draw(int index, Rect area)
        {
            index = Mathf.Clamp(index, 0, HairPalette.Colors.Length - 1);
            GUI.Box(area, "Hair colour");
            float size = 48f;
            float gap = 12f;
            float row = HairPalette.Colors.Length * size + (HairPalette.Colors.Length - 1) * gap;
            float x = area.x + (area.width - row) * 0.5f;
            float y = area.y + 48f;
            for (int i = 0; i < HairPalette.Colors.Length; i++)
            {
                var rect = new Rect(x + i * (size + gap), y, size, size);
                var old = GUI.color;
                GUI.color = HairPalette.Colors[i];
                if (GUI.Button(rect, ""))
                    index = i;
                GUI.color = old;
                if (i == index)
                    GUI.Box(new Rect(rect.x - 3f, rect.y - 3f, rect.width + 6f, rect.height + 6f), "");
            }

            GUI.Label(new Rect(area.x, y + 60f, area.width, 24f), HairPalette.Names[index]);
            return index;
        }
    }
}
