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

    private bool isDed;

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

            if (!GameSystem.instance.isMenu)
            {
                GameManager.instance.score += GameManager.instance.scoreInc;
                GameManager.instance.OnScoreChange();
            }

            Vector2 dir = ball.rigidbody.velocity;
            isDed = true;

            //destroy line
            Destroy(this.gameObject, 0.1f);

            if (GameManager.instance != null)
            {
                if (ball.colorIndex <= 1)
                {
                    //Force management
                    if (GameManager.instance.score % 5 == 0)
                    {
                        var newForce = new Vector2(ball.bounceForce * dir.x, ball.bounceForce * dir.y);
                        ball.rigidbody.AddForce(newForce);
                    }
                }

                //ball and trail color
                //need to fix this logic to add additional ball/ball trail prefabs!!
                //need to fix this logic to add additional ball/ball trail prefabs!!
                //need to fix this logic to add additional ball/ball trail prefabs!!

                //				if (GameManager.instance.score % 5 == 0) {
                //					if (ball.colorIndex == 0) {
                //
                //						ball.colorIndex++;
                ////						ball.ballTrail.endColor = Color.white;
                ////						ball.ballTrail.startColor = ball.colors [ball.colorIndex];
                //						ball.ballRenderer.material = ball.rendColors [ball.colorIndex];
                //					} else if (ball.colorIndex == 1) {
                //
                //						ball.colorIndex++;
                //						ball.ballTrail.endColor = Color.white;
                //						ball.ballTrail.startColor = ball.colors [ball.colorIndex];
                //						ball.ballRenderer.material = ball.rendColors [ball.colorIndex];
                //
                //					} 
                //				}
            }

            //Particle effects
            ball.flatfx.settings[1].start.innerColor = ball.colors[ball.colorIndex];
            ball.flatfx.settings[1].start.outerColor = ball.colors[ball.colorIndex];

            ball.flatfx.settings[1].end.innerColor = ball.endColors[ball.colorIndex];
            ball.flatfx.settings[1].end.outerColor = ball.endColors[ball.colorIndex];

            ball.flatfx.AddEffect(ball.transform.position, 1);


        }
    }
}
