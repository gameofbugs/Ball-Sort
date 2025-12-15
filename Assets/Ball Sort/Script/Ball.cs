using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [HideInInspector]public BalloColor currentBallColour;  //Store Ball Color
                     public SpriteRenderer sr;             //Refrence of the SpriteRender
                     public List<Sprite> colors;           //List Of Sprite Color
    
    //Generate Color of the Ball Acc to Index
    public void SetBallColor(int index)
    {
        currentBallColour = (BalloColor)index;
        sr.sprite = colors[index];
    }
}
public enum BalloColor
{
    Blue,Green,Yellow,Orange,Pink,Purple
}

