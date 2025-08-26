using UnityEngine;

public class dichuyen : MonoBehaviour
{
    public GameObject[] backgrounds; // Gán 2 object nền trong Inspector
    public float moveSpeed = 5f;
    public float backgroundWidth = 16f; // Chiều rộng của 1 nền

    void Update()
    {
        foreach (GameObject bg in backgrounds)
        {
            // Di chuyển nền sang trái
            bg.transform.position += Vector3.left * moveSpeed * Time.deltaTime;

            // Nếu nền đi hết màn hình bên trái, đưa nó ra sau nền còn lại
            if (bg.transform.position.x <= -backgroundWidth)
            {
                float rightMostX = GetRightmostBackgroundX();
                bg.transform.position = new Vector3(rightMostX + backgroundWidth, bg.transform.position.y, bg.transform.position.z);
            }
        }
    }

    float GetRightmostBackgroundX()
    {
        float maxX = backgrounds[0].transform.position.x;
        for (int i = 1; i < backgrounds.Length; i++)
        {
            if (backgrounds[i].transform.position.x > maxX)
                maxX = backgrounds[i].transform.position.x;
        }
        return maxX;
    }
}
