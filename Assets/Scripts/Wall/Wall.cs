using UnityEngine;

public class Wall : MonoBehaviour
{
    public enum WallType
    { 
        Blue,
        Red,
        Green,
    }


    public WallType wallType;

    [Header("Fragments Settings")]
    public GameObject piecePrefab;
    public int piecesCount = 20;
    public float explosionForce = 5f;
    public float explosionRadius = 2f;
    public float pieceLifetime = 3f;

    private bool exploded = false;

    public void Explode()
    {
        //Create wall pieces and apply explosion force
        if (exploded) return;
        exploded = true;

        for (int i = 0; i < piecesCount; i++)
        {
            Vector3 randomOffset = new(
                Random.Range(-0.5f, 0.5f),
                Random.Range(-0.5f, 0.5f),
                Random.Range(-0.2f, 0.2f)
            );

            Vector3 spawnPos = transform.position + randomOffset;
            Quaternion rot = Random.rotation;

            GameObject piece = Instantiate(piecePrefab, spawnPos, rot);

            //set the material based on the wall material
            piece.GetComponent<Renderer>().material = GetComponent<Renderer>().material;
            if (piece.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                Vector3 dir = (transform.forward + Random.insideUnitSphere * 0.5f).normalized;
                rb.AddForce(explosionForce * Random.Range(0.8f, 1.2f) * dir, ForceMode.VelocityChange);
                rb.AddTorque(Random.insideUnitSphere * explosionForce, ForceMode.VelocityChange);
            }

            Destroy(piece, pieceLifetime);
        }
        GameManager.Instance.GetPlayer().maxSpeed += 0.15f; // Increase player speed on wall explosion
        WallSpawner spawner = FindObjectOfType<WallSpawner>();
        if (spawner != null)
            spawner.SpawnNextWall();
        Destroy(gameObject);
    }
}
