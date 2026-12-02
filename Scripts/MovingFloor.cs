using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingFloor : MonoBehaviour
{
  public float speed = 1.0f;
  public Transform[] moveTransform;
  private Vector3[] movePos;
  private int n = 0;
  
  private void Start()
  {
    movePos = new Vector3[moveTransform.Length];
    for(int i = 0; i < moveTransform.Length; i++)
    {
      movePos[i] = moveTransform[i].position;
    }
  }

  private void Update()
  {
    transform.position = Vector3.MoveTowards(transform.position, movePos[n], speed * Time.deltaTime);
    float distance = Vector3.SqrMagnitude(transform.position - movePos[n]);
    if (distance < 0.001f)
    {
      n++;
      if(n > moveTransform.Length - 1)
      {
        n = 0;
      }
    }
  }
}
