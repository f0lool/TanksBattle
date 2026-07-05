using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Windows;

public class UIDrag : MonoBehaviour, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerUpHandler
{

    private bool has,inDrag;
    private Vector2 delta, startPosition, position;
    public bool Has { get => has; set => has = value; }
    public bool InDrag => inDrag;
    public Vector2 Delta { get => delta; }
    public Vector2 Position { get => position; }
    public Vector2 StartPosition { get => startPosition;  }

    public Action<Vector3> PointerDown;
    public Action<Vector3> PointerUp;
    private void OnDisable()
    {
        has = false;
        startPosition = delta = position = Vector2.zero;
    }
    public void OnDrag(PointerEventData eventData)
    {
        position = eventData.position;
		delta = position - startPosition;
		inDrag = true;		
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        startPosition = delta = position = Vector2.zero;
        inDrag = false;
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        has = true;
        startPosition = position = eventData.position;
        PointerDown?.Invoke(eventData.position);
        
    }
    public void OnPointerDown(Vector3 position)
    {
        has = true;
        startPosition = this.position = position;
        PointerDown?.Invoke(position);
        
    }
    public void OnPointerUp(PointerEventData eventData)
    {
       
        PointerUp?.Invoke(eventData.position);
        position = Vector2.zero;
        inDrag = false;
        has = false;
    }

    public Vector2 UnscaledUIPosition(Vector2 position)
    {
        position.x = position.x / Screen.width;
        position.y = position.y / Screen.height;
        return position;

    }

}
