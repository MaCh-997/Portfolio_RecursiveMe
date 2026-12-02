using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GoalProject : MonoBehaviour
{
  public GameObject MainText;
  
  // Start is called before the first frame update
  void Start()  
  {
    MainText.SetActive (false);
  }

  void OnTriggerEnter(Collider collider)
  {
    collider.gameObject.CompareTag("Player");
    Debug.Log ("OnTrriger1");
    if (collider.gameObject.tag == "Player") //ぶつかったオブジェクトのタグがプレイヤーなら
    {
      Debug.Log ("OnTrriger");
      MainText.SetActive (true); //テキストの表示をする
    }
  }
}
