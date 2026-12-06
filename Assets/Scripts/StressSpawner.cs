using UnityEngine;

// 7주차 성능 실험용 스포너: 아이템을 대량 생성하고 머티리얼 여러 종을 돌려 가며 입힌다.
public class StressSpawner : MonoBehaviour
{
    public GameObject itemPrefab;
    public Material[] materials;
    public int count = 1000;
    public float range = 9f;

    void Start()
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 pos = new Vector3(Random.Range(-range, range), 0.5f, Random.Range(-range, range));
            GameObject item = Instantiate(itemPrefab, pos, Quaternion.identity, transform);

            if (materials != null && materials.Length > 0)
            {
                Renderer r = item.GetComponentInChildren<Renderer>();
                if (r != null) r.sharedMaterial = materials[i % materials.Length];   // .material 금지 (복제본 생성)
            }
        }
    }
}