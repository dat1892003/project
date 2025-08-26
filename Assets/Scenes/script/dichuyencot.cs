using UnityEngine;

public class dichuyencot : MonoBehaviour
{
    public float speed = 2f;

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        // Huỷ nếu cột ra khỏi màn hình
        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}
