using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Achievement", menuName = "Achievement", order = 1)]
[Serializable]
public class Achievement : ScriptableObject {

	public enum RewardType { Money, LineColor }

	public RewardType rewardType = RewardType.Money;
	public string achievementName;
	public string description;
	public int requirement;
	public int reward;

	public int Id{get;set;}
	public string Name{ get; set; }
	public string Description{ get; set; }
	public int Reward{get;set;}
}
