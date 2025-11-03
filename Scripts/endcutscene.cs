using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class endcutscene : MonoBehaviour
{
    public PlayableDirector cutsceneDirector;
    public string nextSceneName = "Scene2";

    void Start()
    {
        if (cutsceneDirector != null)
        {
            cutsceneDirector.stopped += OnCutsceneEnded; // When timeline stops, load next scene
            cutsceneDirector.Play(); // Ensure the cutscene starts playing
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) // Optional skip
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
    void OnCutsceneEnded(PlayableDirector director)
    {
        SceneManager.LoadScene(nextSceneName);
    }

}
