using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class CutSceneEnd : MonoBehaviour
{
    public PlayableDirector cutsceneDirector; // Drag your timeline here
    public string nextSceneName = "Scene2";
    void Start()
    {
        if (cutsceneDirector != null)
        {
            cutsceneDirector.stopped += OnCutsceneEnded;
        }
        else
        {
            Debug.LogWarning("Cutscene Director not assigned!");
        }


    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) // or any key
        {
            cutsceneDirector.Stop();
            SceneManager.LoadScene("scene2");
        }
    }
    void OnCutsceneEnded(PlayableDirector director)
    {
        SceneManager.LoadScene("scene2");
    }
}
