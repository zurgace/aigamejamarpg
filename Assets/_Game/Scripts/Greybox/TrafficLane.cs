using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Simple hovering cars. Roofs are walkable; the body is a hazard volume.
    /// </summary>
    public class TrafficLane : MonoBehaviour
    {
        public float speed = 6f;
        public float startZ;
        public float endZ;
        public float laneX;
        public float floorY = -10f;
        public float headway = 2.5f;

        readonly System.Collections.Generic.List<Transform> _cars = new System.Collections.Generic.List<Transform>();
        float _spawnTimer;

        void Start()
        {
            float z = startZ;
            float dir = Mathf.Sign(endZ - startZ);
            while ((dir > 0f && z < endZ) || (dir < 0f && z > endZ))
            {
                Spawn(z);
                z += dir * speed * headway;
            }
        }

        void Update()
        {
            _spawnTimer += Time.deltaTime;
            if (_spawnTimer >= headway)
            {
                _spawnTimer = 0f;
                Spawn(startZ);
            }

            float dir = Mathf.Sign(endZ - startZ);
            for (int i = _cars.Count - 1; i >= 0; i--)
            {
                var car = _cars[i];
                if (car == null)
                {
                    _cars.RemoveAt(i);
                    continue;
                }
                car.position += new Vector3(0f, 0f, dir * speed * Time.deltaTime);
                Carry(car, dir * speed);
                if ((dir > 0f && car.position.z > endZ + 4f) || (dir < 0f && car.position.z < endZ - 4f))
                {
                    Destroy(car.gameObject);
                    _cars.RemoveAt(i);
                }
            }
        }

        void Spawn(float z)
        {
            var car = GameObject.CreatePrimitive(PrimitiveType.Cube);
            car.name = "Car";
            car.transform.SetParent(transform, true);
            car.transform.position = new Vector3(laneX, floorY + 0.5f, z);
            car.transform.localScale = new Vector3(2f, 1f, 4f);
            var renderer = car.GetComponent<Renderer>();
            if (renderer != null)
                renderer.material.color = new Color(0.95f, 0.55f, 0.16f);
            _cars.Add(car.transform);
        }

        void Carry(Transform car, float signedSpeed)
        {
            var player = FindAnyObjectByType<Game.Player.ThirdPersonPlayerController>();
            if (player == null)
                return;
            Vector3 p = player.transform.position;
            if (Mathf.Abs(p.x - car.position.x) > 1.2f || Mathf.Abs(p.z - car.position.z) > 2.2f)
                return;
            float roof = car.position.y + 0.5f;
            if (p.y < roof - 0.2f || p.y > roof + 1.6f)
                return;
            player.GetComponent<CharacterController>().Move(new Vector3(0f, 0f, signedSpeed * Time.deltaTime));
        }
    }
}
