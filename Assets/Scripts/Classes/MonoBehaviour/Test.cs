using Dreamteck.Splines;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    public Character character;
    public bool def;


    public void Update()
    {
        character.Movement.RotateTo(transform.position);
        character.Movement.MoveTo(transform.position);
        if (def)
            character.Movement.Orientation.RotateToDefault();
        else
            character.Movement.Orientation.RotateTo(transform.position);


        
    }
}
