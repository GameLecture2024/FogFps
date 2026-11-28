using UnityEngine;

namespace FogDefense
{
    internal sealed class OutpostTrack
    {
        private const float ChunkLength = 48;
        private readonly Transform[] chunks;
        private int oldest;
        public int RecycledChunks { get; private set; }
        public int ChunkCount => chunks.Length;

        public OutpostTrack(
            Transform scenery,
            float cameraZ,
            float farClip,
            GameObject buildingPrefab = null,
            Vector3? buildingOffset = null,
            Vector3? buildingEulerAngles = null)
        {
            int count = Mathf.CeilToInt(farClip * 2 / ChunkLength) + 3;
            chunks = new Transform[count];
            float firstZ = cameraZ - Mathf.CeilToInt(farClip / ChunkLength) * ChunkLength;

            Vector3 localOffset = buildingOffset ?? new Vector3(-18f, 0f, ChunkLength * 0.5f);
            Quaternion localRotation = Quaternion.Euler(buildingEulerAngles ?? new Vector3(0f, 90f, 0f));

            for (int i = 0; i < count; i++)
            {
                Transform chunk = Object.Instantiate(scenery, scenery.parent);
                chunk.name = $"Outpost Chunk {i + 1}";
                chunk.position = new Vector3(0, 0, firstZ + i * ChunkLength);

                Transform ground = chunk.Find("Basin");
                if (ground)
                {
                    ground.localPosition = new Vector3(0, -0.55f, ChunkLength * 0.5f);
                    ground.localScale = new Vector3(156, 1, ChunkLength);
                    ground.gameObject.layer = 29;
                }

                Transform platform = chunk.Find("Defense Platform");
                if (platform) platform.gameObject.SetActive(false);

                // 지정된 건물 프리팹이 있으면 청크 내부에 생성
                if (buildingPrefab != null)
                {
                    GameObject building = Object.Instantiate(buildingPrefab, chunk);
                    building.name = buildingPrefab.name;
                    building.transform.localPosition = localOffset;
                    building.transform.localRotation = localRotation;
                }

                chunks[i] = chunk;
            }
            scenery.gameObject.SetActive(false);
        }

        public void Advance(float cameraZ, float farClip)
        {
            while (chunks[oldest].position.z + ChunkLength < cameraZ - farClip)
            {
                chunks[oldest].position += Vector3.forward * (ChunkLength * chunks.Length);
                oldest = (oldest + 1) % chunks.Length;
                RecycledChunks++;
            }
        }
    }
}
