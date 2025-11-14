using UnityEngine;

public class PunchHitbox : MonoBehaviour
{
    private PlayerController player;

    private void Awake()
    {
        player = GetComponentInParent<PlayerController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!player.IsPunching) return;

        Wall wall = other.GetComponent<Wall>();
        if (wall == null) return;

        switch (wall.wallType)
        {
            case Wall.WallType.Red:
                wall.Explode();
                player.DestroyedGoodWall();
                Debug.Log("Red Wall Punched");

                break;

            case Wall.WallType.Blue:
                player.DestroyedBadWall();
                Debug.Log("Blue Wall Punched");
                break;
        }
    }
}
