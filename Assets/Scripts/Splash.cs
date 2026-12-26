// /*
// Created by Darsan
// */

using System.Collections;
using MyGame;
using UnityEngine;

public class Splash : MonoBehaviour
{
    private IEnumerator Start()
    {
        //if (!AdsManager.HaveSetupConsent)
        //{
        //    SharedUIManager.ConsentPanel.Show();
        //    yield return new WaitUntil(() => !SharedUIManager.ConsentPanel.Showing);
        //}

        SharedUIManager.ConsentPanel.Show();
        yield return new WaitUntil(() => !SharedUIManager.ConsentPanel.Showing);

        GameManager.LoadScene("LoadingScreen");
    }

    //private void Start()
    //{
    //    GameManager.LoadScene("MainMenu");
    //}


}