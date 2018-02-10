using System;
using System.Net;
using System.Threading;
using System.Collections.Generic;
using Facebook.Unity;
using UnityEngine;


public class DailyHighscore : MonoBehaviour
{
    /// <summary>
    /// The highscore server URL
    /// </summary>
	public static string ServerUrl {
		get {
			return SyncSettings.ServerUrl;
		}
	}
    
    private long userId;
    public bool CanSubmit { get; private set; }

	void Start() {
		if (!FB.IsLoggedIn) {
			FacebookLogin ();
		} else {
			GetScores (ScoresLoaded);
		}
	}

	void ScoresLoaded (List<HighscoreUser> obj)
	{
		
	}
    
    /// <summary>
    /// Login with facebook using the facebook SDK
    /// </summary>
    public void FacebookLogin()
	{
        if (!FB.IsInitialized)
        {
            FB.Init(FacebookLogin);
            return;
        }
        
		MNP.ShowPreloader("Loading", "Logging into leaderboards..");

        FB.LogInWithReadPermissions (
            new List<string>(){"public_profile", "email", "user_friends"},
            AuthCallback
        );
    }

    private void AuthCallback(ILoginResult result)
    {
        if (FB.IsLoggedIn)
        {
            FB.API("/me?fields=id,name", HttpMethod.GET, graphResult =>
                {
                    userId = long.Parse(graphResult.ResultDictionary["id"].ToString());
                    CanSubmit = true;
					MNP.HidePreloader();
					GetScores(ScoresLoaded);
                });
        }
    }

	public static void SubmitAnnoymousScore(int score, Action<bool> callback = null) 
	{
		PostBackgroundJob(delegate
			{
				using (var client = new WebClient())
				{
					string toSend = score + "&0";
					string result = client.UploadString(ServerUrl + "/api/scoreSubmit", toSend);

					if (callback != null)
					{
						if (result != "fail")
						{
							bool didGetHs = bool.Parse(result);
							callback(didGetHs);
						}
						else
						{
							callback(false);
						}
					}
				}
			});
	}

    /// <summary>
    /// Submit a new score. You should provide a function to invoke when the score
    /// was successfully submitted. The function should have one bool parameter named
    /// isHighscore, which specifies whether the user got a daily highscore
    /// </summary>
    /// <param name="score">The score to submit</param>
    /// <param name="callback">The function to call</param>
    public void SubmitScore(int score, Action<bool> callback = null)
    {
        PostBackgroundJob(delegate
        {
            using (var client = new WebClient())
            {
                string toSend = score + "&" + userId;
                string result = client.UploadString(ServerUrl + "/api/scoreSubmit", toSend);

                if (callback != null)
                {
                    if (result != "fail")
                    {
                        bool didGetHs = bool.Parse(result);
                        callback(didGetHs);
                    }
                    else
                    {
                        callback(false);
                    }
                }
            }
        });
    }

    /// <summary>
    /// Get all the daily highscores. You must provide a function to invoke when
    /// the highscores have been loaded from the server. This function should have one List<HighscoreUser> parameter
    /// that is the list of top highscores
    /// </summary>
    /// <param name="callback">The function to call</param>
    /// <exception cref="ArgumentException">If null is passed as the callback</exception>
    public void GetScores(Action<List<HighscoreUser>> callback)
    {
        if (callback == null)
            throw new ArgumentException("Callback cannot be null!");
        

		MNP.ShowPreloader("Loading", "Grabbing the pros..");

        PostBackgroundJob(delegate
        {
            using (var client = new WebClient())
            {
                string json = client.DownloadString(ServerUrl + "/api/scores");

                Wrapper data = JsonUtility.FromJson<Wrapper>(json);

                HighscoreUser[] users = data.data;
                
                List<HighscoreUser> toReturn = new List<HighscoreUser>();

                foreach (var u in users)
                {
                    var u1 = u;
                    GetNameFor(u.id, s => u1.name = s);
                    
                    toReturn.Add(u1);
                }

                callback(toReturn);
				
				MNP.HidePreloader();
            }
        });
    }

    private void GetNameFor(long id, Action<string> callback)
    {
        if (callback == null)
            throw new ArgumentException("Callback cannot be null!");
        
        if (FB.IsLoggedIn)
        {
            FB.API("/" + id + "?fields=id,name", HttpMethod.GET, graphResult =>
                {
                    callback(graphResult.ResultDictionary["name"].ToString());
                });
        }
    }

    /// <summary>
    /// Check whether the current user got a daily highscore reward. You must provide
    /// a function to invoke when the server check has completed. The function should one int parameter
    /// that specified which place the user got from the previous day. Where 1 is first place, 2 is second place, 3
    /// is third place, and any other value (i.e -1) is no placement
    /// </summary>
    /// <param name="callback">The callback function to invoke</param>
    /// <exception cref="ArgumentException">If a null callback was specified</exception>
    public void CheckReward(Action<int> callback)
    {
        if (callback == null)
            throw new ArgumentException("Callback cannot be null!");
        
        PostBackgroundJob(delegate
        {
            using (var client = new WebClient())
            {
                string result = client.UploadString(ServerUrl + "/api/rewards", userId.ToString());

                if (result != "fail")
                {
                    int r = int.Parse(result);
                    callback(r);
                }
                else
                {
                    callback(-1);
                }
            }
        });
    }
    
    /// <summary>
    /// Tell the server that the user has claimed today's reward. If the user has no reward then
    /// nothing happens
    /// </summary>
    public void ClaimReward()
    {
        PostBackgroundJob(delegate
        {
            using (var client = new WebClient())
            {
                client.UploadString(ServerUrl + "/api/rewardClaim", userId.ToString());
            }
        });
    }


    private static void PostBackgroundJob(Action action)
    {
        new Thread(new ThreadStart(delegate { action(); })).Start();
    }

    /// <summary>
    /// Represents one user with a highscore
    /// </summary>
    public class HighscoreUser
    {
        public long id;
        public int score;
        public string name;
    }

    private class Wrapper
    {
        public HighscoreUser[] data;
    }
}