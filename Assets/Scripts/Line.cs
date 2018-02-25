using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public class Line : MonoBehaviour
{

    public LineRenderer lineRenderer;
    public EdgeCollider2D edgeCollider;
    public EdgeCollider2D triggerEdgeCollider;

    List<Vector2> points;

    [HideInInspector]
    public Vector2 startPos;
    [HideInInspector]
    public Vector2 endPos;

    [HideInInspector]
    public bool isDed;

    public void UpdateLine(Vector2 mousePos)
    {

        if (points == null)
        {

            points = new List<Vector2>();
            SetPoint(mousePos);
            return;
        }

        //CHeck if the mouse has moved enough for us to insert new point
        //if it has: insert point at mouse position
        if (Vector2.Distance(points.Last(), mousePos) > .1f)
        {
            SetPoint(mousePos);
        }

    }

    void SetPoint(Vector2 point)
    {

        points.Add(point);

        if (lineRenderer == null)
            return;

        lineRenderer.positionCount = points.Count;
        lineRenderer.SetPosition(points.Count - 1, point);

        if (points.Count > 1)
        {
            edgeCollider.points = points.ToArray();
            triggerEdgeCollider.points = points.ToArray();
        }


    }


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            if (isDed)
                return;

            var ball = other.gameObject.GetComponent<BouncingBall>();
            GameManager.instance.HitLine(ball, this);
        }
    }
}
