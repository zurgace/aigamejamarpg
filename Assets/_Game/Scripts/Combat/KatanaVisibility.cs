// Runtime visibility switch for the hero's katana.
// Put this on the hero root (the object with the Animator).
// Needs the hero model protagonist_rigged_hairslot.fbx (meshes Katana_Saya, Katana_Hilt, Katana_Drawn).
//
// Animation events call these methods by function name:
//   KatanaDraw     -> show the drawn blade in the right hand, hide the sheathed hilt
//   KatanaSheathe  -> hide the drawn blade, show the sheathed hilt
// The scabbard (Katana_Saya) always stays visible on the left hip.

using UnityEngine;

public class KatanaVisibility : MonoBehaviour
{
    [Tooltip("Drawn sword: hilt plus blade, skinned to Katana_Hand (child of Right_Hand).")]
    public Renderer drawnBlade;

    [Tooltip("Sheathed hilt, skinned to Katana_Hip (child of Hips).")]
    public Renderer sheathedHilt;

    [Tooltip("Scabbard, skinned to Hips. Always visible.")]
    public Renderer scabbard;

    [Tooltip("Start sheathed (combat idle). Untick if the hero starts with the blade drawn.")]
    public bool startSheathed = true;

    public bool IsDrawn { get; private set; }

    void Awake()
    {
        if (drawnBlade == null) drawnBlade = FindRenderer("Katana_Drawn");
        if (sheathedHilt == null) sheathedHilt = FindRenderer("Katana_Hilt");
        if (scabbard == null) scabbard = FindRenderer("Katana_Saya");
        if (startSheathed) KatanaSheathe(); else KatanaDraw();
    }

    /// <summary>Animation event: katana_draw.</summary>
    public void KatanaDraw()
    {
        IsDrawn = true;
        if (drawnBlade != null) drawnBlade.enabled = true;
        if (sheathedHilt != null) sheathedHilt.enabled = false;
        if (scabbard != null) scabbard.enabled = true;
    }

    /// <summary>Animation event: katana_sheathe.</summary>
    public void KatanaSheathe()
    {
        IsDrawn = false;
        if (drawnBlade != null) drawnBlade.enabled = false;
        if (sheathedHilt != null) sheathedHilt.enabled = true;
        if (scabbard != null) scabbard.enabled = true;
    }

    public void ResetToSheathed()
    {
        KatanaSheathe();
    }

    // Legacy sidecar markers. They stay on the clips, so the Animator object needs receivers.
    public void draw() {}
    public void sheathe() {}
    public void hit() {}
    public void footstep() {}
    public void footstep(string side) {}
    public void astral_glow() {}
    public void astral_glow(string state) {}

    /// <summary>Deathblow clip event. The combat controller lives on the parent player.</summary>
    public void OnDeathblowImpact()
    {
        var combat = GetComponentInParent<Game.Player.KatanaCombatController>();
        if (combat != null)
            combat.OnDeathblowImpact();
    }

    Renderer FindRenderer(string objectName)
    {
        foreach (var r in GetComponentsInChildren<Renderer>(true))
        {
            if (r.gameObject.name == objectName) return r;
        }
        Debug.LogWarning("KatanaVisibility: could not find " + objectName + " under " + name, this);
        return null;
    }
}
