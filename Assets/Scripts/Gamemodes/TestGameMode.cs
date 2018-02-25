using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestGameMode : GameManager
{

	public float spawnTimeout = 3f;
	
	private float nextSpawnTime;

	public override void Start()
	{
		base.Start();

		nextSpawnTime = Time.time + spawnTimeout;
	}

	public override void ClashBall(BouncingBall ball1, BouncingBall ball2)
	{
		base.HitWall(ball1);
	}

	public override void HitWall(BouncingBall ball) { } //Do nothing when the ball hits a wall

	public override void Update()
	{
		base.Update();

		if (Time.time >= nextSpawnTime)
		{
			base.SpawnBall();
			nextSpawnTime = Time.time + nextSpawnTime;
		}
	}
}
