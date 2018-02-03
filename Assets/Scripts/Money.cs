using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Money : MonoBehaviour {

	public Text moneyText;
	public static Money instance;
	public float updateDuration = 1.3f;
	public int money {
		get {
			return GameSystem.instance.assets.money;
		}
	}
	private int lastMoney;

	private bool isUpdating;
	private int startMoney, endMoney;
	private float startTime;


	void Awake(){
		instance = this;
	}

	void Start() {
		lastMoney = money;
		moneyText.text = string.Format("{0:n0}", GameSystem.instance.assets.money);

	}

	void Update() {
		if (lastMoney != this.money) {
			StartUpdate (lastMoney);
			lastMoney = this.money;
		}

		int money;
		if (isUpdating) {
			money = (int)Ease (startMoney, endMoney, updateDuration, Time.realtimeSinceStartup - startTime);

			if (money == endMoney) {
				isUpdating = false;
			}
		} else {
			money = this.money;
		}

		moneyText.text = string.Format("{0:n0}", money);

	}

	private void StartUpdate(int lastMoney) {
		isUpdating = true;
		startMoney = lastMoney;
		endMoney = money;
		startTime = Time.realtimeSinceStartup;
	}
		
	public static float Ease(float start, float target, float duration, float timeSinceStart) {
		float value = start;
		if (timeSinceStart > 0.0f && timeSinceStart < duration) {
			float range = target - start;
			float percent = timeSinceStart / (duration / 2.0f);
			if (percent < 1.0f) {
				value = start + ((range / 2.0f) * percent * percent * percent);
			} else {
				float shiftedPercent = percent - 2.0f;
				value = start + ((range / 2.0f) *
					((shiftedPercent * shiftedPercent * shiftedPercent) + 2.0f));
			}
		} else if (timeSinceStart >= duration) {
			value = target;
		}
		return value;
	}
}
