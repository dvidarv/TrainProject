using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    [SerializeField] private Animator transitionAnimator;
    [SerializeField] private float transitionTime = 1f;

    public void LoadLevelWithTransition(string levelName)
    {
        StartCoroutine(LoadLevel(levelName));
    }
    private IEnumerator LoadLevel(string levelName)
    {
        transitionAnimator.SetTrigger("EndScene");
        yield return new WaitForSeconds(transitionTime);
        SceneManager.LoadSceneAsync(levelName);
    }
}
