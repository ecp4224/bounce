using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestGameMode : GameManager {
	public override void ClashBall(BouncingBall ball1, BouncingBall ball2)
	{
		base.HitWall(ball1);
	}

	public override void HitWall(BouncingBall ball) { } //Do nothing when the ball hits a wall
}
