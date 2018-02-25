using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BouncingBall : MonoBehaviour
{

    float maxSpeed = 150f;

    public Rigidbody2D rigidbody;
    public float bounceForce;
    public float initialForce;


    public List<Color> colors;
    public List<Color> endColors; //for flatfx only

    public int colorIndex;

    //	public Material[] rendColors;//for spriterenderer
    //
    public TrailRenderer ballTrail;
    public SpriteRenderer ballRenderer;

    bool shouldUpdate;
    
    [HideInInspector]
    public bool isDed = false;

    public FlatFX flatfx;
    public bool isMenu
    {
        get
        {
            return GameSystem.instance.isMenu;
        }
    }

    void Start()
    {
        flatfx = GameObject.Find("FlatFX").GetComponent<FlatFX>();

        if (!isMenu)
        {
            this.rigidbody.AddForce(new Vector2(0, -initialForce));

            //asethetics (GAME ONLY)

            colorIndex = 0;

            //ballTrail.endColor = Color.white;
            //ballTrail.startColor = colors [colorIndex];
            //			ballRenderer.material = rendColors [colorIndex];
        }
        else
        {
            this.rigidbody.AddForce(new Vector2(initialForce, initialForce));
        }

    }

    void Update()
    {
        if (rigidbody != null)
        {
            if (rigidbody.velocity.magnitude > maxSpeed)
            {
                var normal = rigidbody.velocity.normalized;
                rigidbody.velocity = new Vector2(normal.x * maxSpeed, normal.y * maxSpeed);
                //rigidbody.velocity.magnitude = maxSpeed;
            }
        }

    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if (!isMenu)
        {
            if (!isDed)
            {
                if (other.CompareTag("Wall"))
                {
                    //			var screenPos = Camera.main.WorldToScreenPoint (this.transform.position);
                    //
                    //			GlobalThings.Particles.AddEffect (screenPos, 1);
                    //GameManager.instance.LoseHealth();
                    //Debug.Log (GameManager.health);
                    //isDed = true;
                    
                    GameManager.instance.HitWall(this);
                    return;
                }
            }
        }


        if (!other.CompareTag("Ball"))
        {
            GameSystem.instance.assets.totalBounce++;
            AudioManager.instance.PlaySound(AudioManager.instance.ballBounce, Camera.main.transform.position, 0.4f);
        }
        else
        {
            GameSystem.instance.assets.totalBounce++;
            AudioManager.instance.PlaySound(AudioManager.instance.ballBounce, Camera.main.transform.position, 0.15f);
        }

        //check if the ball is in the menu or game screen
        //WHEN WORLDS COLLIDE
        if (other.CompareTag("Ball"))
        {
            if (other != null)
            {
                var ball = other.GetComponent<BouncingBall>();

                flatfx.settings[1].start.innerColor = Color.yellow;
                flatfx.settings[1].start.outerColor = Color.yellow;

                flatfx.settings[1].end.innerColor = Color.yellow;
                flatfx.settings[1].end.outerColor = Color.yellow;

                flatfx.AddEffect(this.transform.position, 1);
                //flatfx.AddEffect (this.transform.position, 3);
                Destroy(this.gameObject);

                if (!isDed && !isMenu)
                {
                    GameManager.instance.ClashBall(this, ball);
                }
                else if (isMenu && !isDed)
                {
                    GameSystem.instance.assets.money += 50;
                }

                isDed = true;
                ball.isDed = true;
            }
        }
    }
}
