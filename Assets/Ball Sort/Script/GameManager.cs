using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{

    [HideInInspector] public List<GameObject> TubeList;                              //List of genereated tubes
    [HideInInspector] public List<BalloColor> AllBalls = new List<BalloColor>();     //list of All generated ball color of all tubes
                      public List<LevelData> LevelData;                              //list of the levels

    [Header("Refrences")]
    public static GameManager Instance;                            //static instance used to acces script any where without refrence
    public GameObject TubePrefab;                                  //Tube Refrence

    //[Header("Tube Values")]
    private int NoOfTubes;         //Total no tubes
    private int TubeCapacity;      //capacity of each Tube
    private int NoOfEmptyTubes;    //No empty tubes with no balls

    [HideInInspector] public int LevelIndex = 0;

    public LevelData level;

    [HideInInspector]public bool isLevelFinished;



    [Header("UI")]
    public GameObject LevelCompleted;
    public TextMeshProUGUI CurrentLevel;
    public TextMeshProUGUI NextLevel;
    public GameObject allLevelClearedPanel;

    public UIManager uiManager;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
        LevelIndex =PlayerPrefs.GetInt("CurrentLevel",0);
        if (LevelIndex >= LevelData.Count)
        {
            allLevelClearedPanel.SetActive(true);
            LevelIndex = PlayerPrefs.GetInt("CurrentLevel", 0);
            return;
        }

    }
    public void Start()
    {
        level = LevelData[LevelIndex];
        NoOfTubes = level.NumberOfTubes;
        TubeCapacity = level.TubeCapacity;
        NoOfEmptyTubes = level.NumberOfEmptyTubes;


        SpawnTubes();
    }

    #region Spawn Tubes And Balls With Color

    public void SpawnTubes()
    {
        List<Vector3> pos = RowsAndColumn(NoOfTubes);
        for (int i = 0; i < NoOfTubes; i++)
        {
            GameObject tube = Instantiate(TubePrefab, pos[i], Quaternion.identity);
            TubeList.Add(tube);
        }

        int filledTubes = NoOfTubes - NoOfEmptyTubes;

        for (int i = 0; i < filledTubes; i++)
        {
            Tube t = TubeList[i].GetComponent<Tube>();
            for (int j = 0; j < TubeCapacity; j++)
            {

                AllBalls.Add((BalloColor)i);
            }
        }

        AllBalls = AllBalls.OrderBy(x => Random.value).ToList();

        int colorIndex = 0;

        for (int i = 0; i < filledTubes; i++)
        {
            Tube t = TubeList[i].GetComponent<Tube>();
            t.SpawnBalls(TubeCapacity);

            for (int j = 0; j < t.Balls.Count; j++)
            {
                BalloColor color = AllBalls[colorIndex++];
                Ball b = t.Balls[j];
                b.SetBallColor((int)color);
            }
        }

    }
    #endregion

    #region TubeSelection

    Tube initialTube = null;
    Tube finalTube = null;
    public void SelectedTube(Tube tube)
    {
        if (isMoving||isLevelFinished)
        {
            return;
        }
        if (initialTube == null)
        {
            initialTube = tube;
            initialTube.OnTubeSelected();
            return;
        }
        if (initialTube == tube)
        {
            initialTube.OnTubeUnselected();
            initialTube = null;
            return;
        }
        if (initialTube != tube)
        {
            finalTube = tube;
            initialTube.OnTubeUnselected();
            MoveBalls();
        }
    }

    #endregion

    #region Move Balls From initial to final Tube
    public void MoveBalls()
    {
        if (initialTube == null || finalTube == null)
        {
            ResetTubes();
            return;
        }
        if (initialTube.Balls.Count == 0)
        {
            //Debug.Log("Initia tube is null");
            ResetTubes();
            return;
        }
        if (finalTube.Balls.Count >= TubeCapacity)
        {
            //Debug.Log("Final tube is full");
            ResetTubes();
            return;
        }
        if (finalTube.Balls.Count == 0)
        {

        }
        else if (initialTube.Balls.Last().GetComponent<Ball>().currentBallColour != finalTube.Balls.Last().GetComponent<Ball>().currentBallColour)
        {
            //Debug.Log("Color Mismatched");
            ResetTubes();
            return;
        }
        //Debug.Log("Move Posible");

        BalloColor color = initialTube.Balls.Last().GetComponent<Ball>().currentBallColour;
        int sameColor = 1;

        for (int i = initialTube.Balls.Count - 2; i >= 0; i--)
        {
            BalloColor ballColor = initialTube.Balls[i].GetComponent<Ball>().currentBallColour;
            if (ballColor == color)
            {
                sameColor++;
            }
            else
            {
                break;
            }
        }

        int spaceInfinalTube = TubeCapacity - finalTube.Balls.Count;
        int ballsToMove = Mathf.Min(sameColor, spaceInfinalTube);
        List<Ball> sameBalls = initialTube.Balls.GetRange(initialTube.Balls.Count - ballsToMove, ballsToMove);

        sameBalls.Reverse();

        StartCoroutine(Moving(sameBalls));

    }
    bool isMoving;
    IEnumerator Moving(List<Ball> sameballs)
    {
        isMoving = true;
        for (int i = 0; i < sameballs.Count; i++)
        {
            {
                Rigidbody2D rb = sameballs[i].GetComponent<Ball>().GetComponent<Rigidbody2D>();
                SpriteRenderer sr = sameballs[i].GetComponent<Ball>().GetComponent<SpriteRenderer>();
                CapsuleCollider2D cr = sameballs[i].GetComponent<Ball>().GetComponent<CapsuleCollider2D>();


                sr.sortingOrder = 99;
                rb.bodyType = RigidbodyType2D.Kinematic;
                cr.isTrigger = true;

                yield return WaitToMoveBalls(sameballs[i].transform, initialTube.transform.position + new Vector3(0, 2, 0));
                yield return WaitToMoveBalls(sameballs[i].transform, finalTube.transform.position + new Vector3(0, 2, 0));

                sr.sortingOrder = 1;
                rb.bodyType = RigidbodyType2D.Dynamic;
                cr.isTrigger = false;

                initialTube.Balls.Remove(sameballs[i]);
                finalTube.Balls.Add(sameballs[i]);

            }
        }
        isMoving = false;
        ResetTubes();

        if (CheckWin(TubeList))
        {
            yield return new WaitForSeconds(2f);
            LevelCompleted.SetActive(true);
            uiManager.Menu.SetActive(false);
            CurrentLevel.text=level.CurentLevel.ToString();
            NextLevel.text = (level.CurentLevel + 1).ToString();
            LeaderBoard.Instance.PostHighScore(level.CurentLevel);
            isLevelFinished = true;
        }
    }

    public float ballMoveSpeed;
    IEnumerator WaitToMoveBalls(Transform ballTransform, Vector3 TargetPos)
    {
        while (Vector3.Distance(ballTransform.position, TargetPos) > 0.1f)
        {
            ballTransform.position = Vector3.MoveTowards(ballTransform.position, TargetPos, ballMoveSpeed * Time.deltaTime);
            yield return null;
        }
    }

    #endregion

    public bool CheckWin(List<GameObject> Tubes)
    {
        foreach (GameObject T in Tubes)
        {
            Tube tube = T.GetComponent<Tube>();
            var ball = tube.Balls;
            if (ball.Count == 0)
                continue;

            if (ball.Count != TubeCapacity)
            {
                return false;
            }

            BalloColor topColor = ball[0].currentBallColour;
            for (int i = 1; i < ball.Count; i++)
            {
                BalloColor curentColor = ball[i].currentBallColour;
                if(curentColor!=topColor)
                {
                    return false;
                }

            }

        }
        LevelIndex++;
        PlayerPrefs.SetInt("CurrentLevel", LevelIndex);
        PlayerPrefs.Save();
        return true;
    }

    public void LoadNextLevel()
    {
        if (isLevelFinished)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    #region Rows And Columns Calculation
    public List<Vector3> RowsAndColumn(int noTubes)
    {
        List<Vector3> Positions = new List<Vector3>();
        int rowCount = Mathf.CeilToInt((float)noTubes / 5);
        for (int rows = 0; rows < rowCount; rows++)
        {
            int tubesInRow = Mathf.Min(5, noTubes - (rows * 5));

            float PositionY;

            if (rows == 0 && noTubes <= 5)
            {
                PositionY = 0;
            }
            else if (rows == 0)
            {
                PositionY = 2f;
            }
            else
            {
                PositionY = -2f;
            }

            float PositionX;
            bool isEven = tubesInRow % 2 == 0;

            if (isEven)
            {
                PositionX = -(tubesInRow / 2) + 0.5f;
            }
            else
            {
                PositionX = -(tubesInRow / 2);
            }
            for (int i = 0; i < tubesInRow; i++)
            {

                Positions.Add(new Vector3(PositionX + i, PositionY, 0));

            }

        }
        return Positions;
    }
    #endregion

    public void ResetTubes()
    {
        initialTube = null;
        finalTube = null;
    }

    public void ResetLevel()
    {
       
    }
}
