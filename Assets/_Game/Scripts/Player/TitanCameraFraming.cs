using Game.Bosses;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Pulls the Titan lock-on camera back in phases 2 and 3.
    /// </summary>
    public class TitanCameraFraming : MonoBehaviour
    {
        ThirdPersonCameraRig _rig;

        void LateUpdate()
        {
            var boss = FindAnyObjectByType<ConductorBossController>();
            if (boss == null || !boss.IsAlive)
                return;
            if (_rig == null)
                _rig = FindAnyObjectByType<ThirdPersonCameraRig>();
            if (_rig == null || _rig.Pivot == null)
                return;

            float distance = 4.5f;
            float targetHeight = 1.4f;
            float aimHeight = 1.4f;
            if (boss.Phase == 2)
            {
                distance = 6f;
                targetHeight = 5f;
                aimHeight = 3f;
            }
            else if (boss.Phase >= 3)
            {
                distance = 8f;
                targetHeight = 10f;
                aimHeight = 4.5f;
            }

            var follow = FindAnyObjectByType<ThirdPersonPlayerController>();
            if (follow == null)
                return;
            Vector3 aim = Vector3.Lerp(follow.transform.position + Vector3.up * aimHeight, boss.transform.position + Vector3.up * targetHeight, 0.45f);
            _rig.Pivot.position = Vector3.Lerp(_rig.Pivot.position, aim, 1f - Mathf.Exp(-Time.unscaledDeltaTime / 0.25f));
            var cam = Camera.main;
            if (cam != null && boss.Phase > 1)
            {
                Vector3 back = -_rig.Pivot.forward * distance;
                cam.transform.position = Vector3.Lerp(cam.transform.position, _rig.Pivot.position + back + Vector3.up * 0.4f, 0.15f);
            }
        }
    }
}
