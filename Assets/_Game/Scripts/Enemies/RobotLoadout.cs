using System.Collections.Generic;
using Game.Combat;
using Game.Data;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Weapon and telegraph display for a textured Striker, Lancer or Gunner.
    /// The body keeps its own colours; the weapon and an overhead marker carry the telegraph.
    /// </summary>
    public class RobotLoadout : MonoBehaviour
    {
        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        SquadRobot _robot;
        RobotRigDriver _driver;
        RobotKind _kind;
        Transform _weapon;
        Transform _marker;
        MeshFilter _markerMesh;
        Material _glow, _markerGlow, _cloak;
        readonly List<Material> _owned = new List<Material>();
        readonly List<Renderer> _weaponParts = new List<Renderer>();
        Renderer[] _body;
        Material[] _bodyMaterials;
        Color _idle, _visor;
        MaterialPropertyBlock _block;
        bool _cloaked;
        int _shown = -1;

        public Transform Weapon => _weapon;

        public static RobotLoadout Attach(SquadRobot robot, GameObject model, RobotRigDriver driver, RobotKind kind)
        {
            if (robot == null || model == null || driver == null)
                return null;
            var loadout = robot.gameObject.AddComponent<RobotLoadout>();
            loadout._robot = robot;
            loadout._driver = driver;
            loadout._kind = kind;
            loadout._idle = RobotWeaponLayout.IdleColor(kind);
            loadout.Build(model);
            robot.BindLoadout(loadout);
            EnemyFloorTelegraph.Attach(robot, null);
            loadout.Refresh();
            return loadout;
        }

        Material Own(Material material)
        {
            if (material != null)
                _owned.Add(material);
            return material;
        }

        void Build(GameObject model)
        {
            _block = new MaterialPropertyBlock();
            _body = model.GetComponentsInChildren<Renderer>();
            _bodyMaterials = new Material[_body.Length];
            for (int i = 0; i < _body.Length; i++)
            {
                _bodyMaterials[i] = _body[i].sharedMaterial;
                if (_bodyMaterials[i] != null && _bodyMaterials[i].HasProperty(EmissionId))
                    _visor = _bodyMaterials[i].GetColor(EmissionId);
            }

            _glow = Own(EnemyProps.Glow(_idle));
            if (_kind == RobotKind.Striker)
            {
                _weapon = transform.Find("ShardlineEdge");
                var blade = _weapon != null ? _weapon.GetComponent<Renderer>() : null;
                if (blade != null)
                {
                    if (_glow != null)
                        blade.sharedMaterial = _glow;
                    _weaponParts.Add(blade);
                }
                if (_weapon != null && _driver.Poser.TwoHanded)
                    _driver.HoldWeapon(BuildParts("ShardlineGrip"));
            }
            else
            {
                _weapon = BuildParts(_kind == RobotKind.Gunner ? "LongspurProjector" : "Returnwheel");
                _driver.HoldWeapon(_weapon);
            }

            _markerGlow = Own(EnemyProps.Glow(Color.white));
            var marker = EnemyProps.Shape("TelegraphMarker", transform, EnemyProps.Diamond, _markerGlow);
            _marker = marker.transform;
            _marker.localPosition = new Vector3(0f, 1.45f, 0f);
            _marker.localScale = Vector3.one * 0.42f;
            _markerMesh = marker.GetComponent<MeshFilter>();
            marker.SetActive(false);
        }

        Transform BuildParts(string weaponName)
        {
            var weapon = new GameObject(weaponName).transform;
            weapon.SetParent(transform, false);
            weapon.gameObject.layer = gameObject.layer;
            var body = Own(EnemyProps.Body(RobotWeaponLayout.BodyColor));
            var trim = Own(EnemyProps.Body(RobotWeaponLayout.TrimColor(_kind)));
            foreach (var part in RobotWeaponLayout.Build(_kind))
            {
                bool glow = part.Finish == WeaponFinish.Glow;
                var material = glow ? _glow : part.Finish == WeaponFinish.Trim ? trim : body;
                var shape = EnemyProps.Shape(glow ? "WeaponTelegraph" : "WeaponPart", weapon, EnemyProps.Cube, material);
                shape.transform.localPosition = part.Center;
                shape.transform.localRotation = part.Rotation;
                shape.transform.localScale = part.Size;
                _weaponParts.Add(shape.GetComponent<Renderer>());
            }
            return weapon;
        }

        public bool TryGetMuzzle(out Vector3 muzzle)
        {
            muzzle = default;
            if (_kind != RobotKind.Gunner || _weapon == null)
                return false;
            muzzle = _weapon.TransformPoint(RobotWeaponLayout.RifleMuzzle);
            return true;
        }

        public void PaintShot(GameObject shot)
        {
            var renderer = shot.GetComponent<Renderer>();
            if (renderer == null)
                return;
            var shotMaterial = EnemyProps.WhiteGlow();
            if (shotMaterial != null)
                renderer.sharedMaterial = shotMaterial;
        }

        void LateUpdate()
        {
            Refresh();
        }

        public void Refresh()
        {
            if (_robot == null)
                return;
            var state = _robot.State;
            var telegraph = _robot.CurrentTelegraph;
            bool warning = telegraph != TelegraphKind.None && _robot.IsAlive && state != RobotState.Broken;

            _marker.gameObject.SetActive(warning);
            if (warning)
                _marker.localRotation = Quaternion.Euler(0f, Time.time * 180f, 0f);

            SetCloaked(state == RobotState.Cloaked);

            int key = warning ? (int)telegraph : 10 + (int)state;
            if (state == RobotState.Broken)
            {
                // Broken visor: flicker in the base colour.
                float flicker = Mathf.PerlinNoise(Time.time * 9f, 0.3f) > 0.45f ? 1.2f : 0.15f;
                SetVisor(flicker);
                if (_shown != key)
                    EnemyProps.SetGlow(_glow, _idle, 0.2f);
                _shown = key;
                return;
            }
            if (key == _shown)
                return;
            _shown = key;

            if (warning)
            {
                Color color = EnemyProps.TelegraphColor(telegraph);
                _markerMesh.sharedMesh = telegraph == TelegraphKind.RedUnparryable ? EnemyProps.Triangle : EnemyProps.Diamond;
                EnemyProps.SetGlow(_markerGlow, color, 1f);
                EnemyProps.SetGlow(_glow, color, 1f);
                // The visor map is tinted, so it cannot show an exact white or red.
                SetVisor(0f);
                return;
            }
            bool dead = state == RobotState.Shutdown;
            EnemyProps.SetGlow(_glow, _idle, dead ? 0f : 0.45f);
            SetVisor(dead ? 0f : state == RobotState.Reveal ? 2f : 1f);
        }

        void SetVisor(float strength)
        {
            if (_cloaked)
                return;
            Color c = _visor * strength;
            c.a = 1f;
            foreach (var renderer in _body)
            {
                if (renderer == null)
                    continue;
                renderer.GetPropertyBlock(_block);
                _block.SetColor(EmissionId, c);
                renderer.SetPropertyBlock(_block);
            }
        }

        void SetCloaked(bool cloaked)
        {
            if (cloaked == _cloaked)
                return;
            _cloaked = cloaked;
            _shown = -1;
            if (cloaked && _cloak == null)
                _cloak = Own(EnemyProps.Cloak());
            for (int i = 0; i < _body.Length; i++)
            {
                if (_body[i] == null)
                    continue;
                if (_cloak != null)
                {
                    _body[i].SetPropertyBlock(null);
                    _body[i].sharedMaterial = cloaked ? _cloak : _bodyMaterials[i];
                }
                else
                {
                    _block.Clear();
                    if (cloaked)
                        _block.SetColor("_BaseColor", new Color(0.2f, 0.8f, 0.9f));
                    _body[i].SetPropertyBlock(_block);
                }
            }
            foreach (var part in _weaponParts)
            {
                if (part != null)
                    part.enabled = !cloaked;
            }
        }

        void OnDestroy()
        {
            foreach (var material in _owned)
            {
                if (material != null)
                    Destroy(material);
            }
        }
    }
}
