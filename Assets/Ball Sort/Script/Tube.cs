using System.Collections.Generic;
using UnityEngine;

public class Tube : MonoBehaviour
{
    [HideInInspector]public List<Ball> Balls = new List<Ball>();   //List Of balls in single Tube

    [Header("Refrences")]
                     public List<Transform> ballSpawnTransform;    //List of ball Transform points 
                     public GameObject BallPrefab;                 //Refrence of the Ball

    #region SpawnBall


    // Generate the Ball without Colors and Add to ball list using TubeCapacity as a Refrence
    public void SpawnBalls(int tubeCapacity)  
    {
        Balls.Clear();
        for (int i = 0; i < tubeCapacity; i++)
        {
            GameObject ball = Instantiate(BallPrefab, ballSpawnTransform[i].position, Quaternion.identity);
            Ball b = ball.GetComponent<Ball>();
            Balls.Add(b);
        }
    }
    #endregion


    #region On Tube Selection Animation


    //On tube select increase the scale of tube and all balls in the tube
    public void OnTubeSelected()
    {
        transform.localScale = new Vector3(1.1f, 1.43f, 1.1f);
        for (int i = 0; i < Balls.Count; i++)
        {
            Balls[i].transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
        }
    }

    //On tube select decrease the scale of tube and all balls in the tube
    public void OnTubeUnselected()
    {
        transform.localScale = new Vector3(1, 1.3f, 1);
        for (int i = 0; i < Balls.Count; i++)
        {
            Balls[i].transform.localScale = new Vector3(1.045f, 1.045f, 1.045f);
        }
    }
    #endregion
}
