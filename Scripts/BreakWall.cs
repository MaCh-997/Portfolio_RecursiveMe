using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakWall : MonoBehaviour
{
  /// <summary>
  /// 衝突した時
  /// </summary>
  /// <param name="collision"></param>
  void OnCollisionEnter(Collision collision)
  {
    // 衝突した相手にPlayerタグが付いているとき
    if (collision.gameObject.tag == "Player")
    {
      // 即座に消える
      Destroy(gameObject);
    }
  }
}
