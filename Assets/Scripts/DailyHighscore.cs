using System;
using System.Net;
using System.Threading;
using System.Collections.Generic;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;
using AOT;
using System.Collections;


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
    
	public static long UserId {
        get
        {
            return GameSystem.instance.assets.facebookId;
        }
        private set
        {
            GameSystem.instance.assets.facebookId = value;
        }
    }
	public static string AnonId {get; private set;}
	public static string Name { get; private set; }
    public static int Placement { get; private set; }
    public static bool HasDailyReward
    {
        get
        {
            return Placement > 0;
        }
    }
	public Text[] nameTexts;
	public Text[] scoresText;
    public Text lastPlaceText;
	public GameObject mainMenuUI;
	public GameObject leaderboardNotifcationIcon;

	private List<HighscoreUser> scores = null;

	void Start() {
		if (!FB.IsLoggedIn) {
			FacebookLogin ();
		} else {
			GetScores (ScoresLoaded, UserId);
			GetUser (UserLoaded);
		}
		scores = new List<HighscoreUser> ();

		if (HasDailyReward) {
			//TODO Give reward
			leaderboardNotifcationIcon.SetActive (true);
			ClaimReward ();
		} else {
			if(!leaderboardNotifcationIcon.activeSelf)
				leaderboardNotifcationIcon.SetActive (true);
		}
	}

	void ScoresLoaded (List<HighscoreUser> obj)
	{
		scores = obj;
	}

	void UserLoaded(HighscoreUser user)
	{

	}

	void Update() 
	{
		for (int i = 0; i < 10; i++) {
			HighscoreUser user;
			if (i >= scores.Count)
				user = null;
			else
				user = scores [i];

			var name = nameTexts [i];
			var score = scoresText [i];

			var playerName = (user == null || string.IsNullOrEmpty (user.name) ? 
				(user == null ? "" : "Loading..")
				: (user.id == UserId ? "You" : user.name));
			
			var scoreText = (user == null ? "" : string.Format("{0:n0}", user.score));

			name.text = playerName;
			score.text = scoreText;
		}

		if (scores.Count > 10) {
			nameTexts [10].text = (scores [10].id == UserId ? "You" : scores [10].name);
			scoresText [10].text = string.Format ("{0:n0}", scores [10].score);

			lastPlaceText.text = string.Format ("#{0:n0}", scores [10].placement + 1);
		} else {
			//No placement to show, just show empty
			nameTexts [10].text = "";
			scoresText [10].text = "";
			lastPlaceText.text = "#11";
		}
	}

	public void Home(){
		mainMenuUI.SetActive (true);
		this.gameObject.SetActive (false);
	
	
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
        
		//MNP.ShowPreloader("Loading", "Logging into leaderboards..");

        FB.LogInWithReadPermissions (
            new List<string>(){"public_profile", "email", "user_friends"},
            AuthCallback
        );
    }

    public static void GenericFacebookLogin()
    {
        if (!FB.IsInitialized)
        {
            FB.Init(GenericFacebookLogin);
            return;
        }

        FB.LogInWithReadPermissions(
            new List<string>() { "public_profile", "email", "user_friends" },
            GenericAuthCallback
        );
    }

    private static void GenericAuthCallback(ILoginResult result)
    {
        if (FB.IsLoggedIn)
        {
            FB.API("/me?fields=id,name", HttpMethod.GET, graphResult => {
                UserId = long.Parse(graphResult.ResultDictionary["id"].ToString());
                Name = graphResult.ResultDictionary["name"].ToString();
            });
        }
    }

    private void AuthCallback(ILoginResult result)
    {
		if (FB.IsLoggedIn) {
			FB.API ("/me?fields=id,name", HttpMethod.GET, graphResult => {
				UserId = long.Parse (graphResult.ResultDictionary ["id"].ToString ());
				Name = graphResult.ResultDictionary ["name"].ToString ();
				//MNP.HidePreloader ();
				GetScores (ScoresLoaded, UserId);
				GetUser(UserLoaded);
			});
		} else {
			GetScores (ScoresLoaded);
		}
    }

	public static void SubmitAnnoymousScore(int score, Action<bool> callback = null) 
	{
		if (AnonId == null)
			AnonId = "-1";

		PostBackgroundJob(delegate
			{
				using (var client = new WebClient())
				{
					string toSend = score + "&" + AnonId;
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
    public static void SubmitScore(int score, Action<bool> callback = null)
    {
		if (!FB.IsLoggedIn)
			SubmitAnnoymousScore (score, callback);
		else {
			PostBackgroundJob (delegate {
				using (var client = new WebClient ()) {
					string toSend = score + "&" + UserId;
					string result = client.UploadString (ServerUrl + "/api/scoreSubmit", toSend);

					if (callback != null) {
						if (result != "fail") {
							bool didGetHs = bool.Parse (result);

							callback (didGetHs);
						} else {
							callback (false);
						}
					}
				}
			});
		}
    }

    /// <summary>
    /// Get all the daily highscores. You must provide a function to invoke when
    /// the highscores have been loaded from the server. This function should have one List<HighscoreUser> parameter
    /// that is the list of top highscores
    /// </summary>
    /// <param name="callback">The function to call</param>
    /// <exception cref="ArgumentException">If null is passed as the callback</exception>
    public void GetScores(Action<List<HighscoreUser>> callback, long id = -1)
    {
        if (callback == null)
            throw new ArgumentException("Callback cannot be null!");
        

		//MNP.ShowPreloader("Loading", "Grabbing the pros..");

        PostBackgroundJob(delegate
        {
            using (var client = new WebClient())
            {
                string json;
                if (id == -1)
                    json = client.DownloadString(ServerUrl + "/api/scores");
                else
                    json = client.UploadString(ServerUrl + "/api/scores", id.ToString());

                Wrapper data = JsonUtility.FromJson<Wrapper>(json);

                HighscoreUser[] users = data.data;
                
                List<HighscoreUser> toReturn = new List<HighscoreUser>();

                foreach (var u in users)
                {
                    var u1 = u;
                    GetNameFor(u.id, s =>  u1.name = s);
                    
                    toReturn.Add(u1);
                }

                callback(toReturn);
				
				//MNP.HidePreloader();
            }
        });
    }

    private void GetNameFor(long id, Action<string> callback)
    {
        if (callback == null)
            throw new ArgumentException("Callback cannot be null!");

		if (id < 0)
			callback ("Anon");

		if (FB.IsLoggedIn) {
		UnityMainThreadDispatcher.Instance ().Enqueue (delegate {
			FB.API ("/" + id + "?fields=id,name", HttpMethod.GET, graphResult => {
				callback (graphResult.ResultDictionary ["name"].ToString ());
			});
		});

		} else {
			callback ("Anon");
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
    public static void CheckReward(Action<int> callback)
    {
        if (callback == null)
            throw new ArgumentException("Callback cannot be null!");
        
        PostBackgroundJob(delegate
        {
            using (var client = new WebClient())
            {
                string result = client.UploadString(ServerUrl + "/api/rewards", UserId.ToString());

                if (result != "fail")
                {
                    int r = int.Parse(result);
                    Placement = r;
                    callback(r);
                }
                else
                {
                    callback(-1);
                }
            }
        });
    }

	public static void GetUser(Action<HighscoreUser> callback) 
	{
		if (callback == null)
			throw new ArgumentException("Callback cannot be null!");

		PostBackgroundJob(delegate
			{
				using (var client = new WebClient())
				{
					string result = client.UploadString(ServerUrl + "/api/user", UserId.ToString());

					if (result != "fail")
					{
						var user = JsonUtility.FromJson<HighscoreUser>(result);
						callback(user);
					}
					else
					{
						callback(null);
					}
				}
			});
	}
    
    /// <summary>
    /// Tell the server that the user has claimed today's reward. If the user has no reward then
    /// nothing happens
    /// </summary>
    public static void ClaimReward()
    {


        if (!HasDailyReward)
            return;



        PostBackgroundJob(delegate
        {
            using (var client = new WebClient())
            {
                client.UploadString(ServerUrl + "/api/rewardClaim", UserId.ToString());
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
	[Serializable]
    public class HighscoreUser
    {
        public long id;
        public int score;
        public string name;
        public int placement;
		public int allTimeFirst;
		public int allTimeSecond;
		public int allTimeThird;
		public int allTimeForth;
    }

	[Serializable]
    private class Wrapper
    {
        public HighscoreUser[] data;
    }
}