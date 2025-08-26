using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class gamestart : MonoBehaviour
{
    static bool firstplay = true;
    public Animator animator;
    public GameObject obj;

    private void Start()
    {
        if (!firstplay)
        {
            animator.SetBool("start", false);
            obj.SetActive(false);
        }
        else {
            obj.SetActive(true);
            Time.timeScale = 0f;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (firstplay &&(  Input.GetMouseButtonDown(0)|| Input.GetKeyDown(KeyCode.Space)))
        {
            Time.timeScale = 1f;
            animator.SetBool("start",true);
            setobj();        
        }
    }
    public async void setobj()
    {
        await Task.Delay(2000);
        obj.SetActive(false);
    }
}
