using UnityEngine;
using UnityEngine.UI;

public class ChangeScene : MonoBehaviour
{
    public Button Button1;
    public Button Button2;
    public Canvas Canvas1;
    public Canvas Canvas2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        Canvas1.gameObject.SetActive(true);
        Canvas2.gameObject.SetActive(false);
    }
    public void OnButton1Click()
    {
        Debug.Log("ボタン1が押されました！");
        // ここに実行したい処理（画面遷移やアイテム取得など）を書く
        Canvas1.gameObject.SetActive(false);
        Canvas2.gameObject.SetActive(true);
    }
    public void OnButton2Click()
    {
        Debug.Log("ボタン1が押されました！");
        // ここに実行したい処理（画面遷移やアイテム取得など）を書く
        Canvas2.gameObject.SetActive(false);
        Canvas1.gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
