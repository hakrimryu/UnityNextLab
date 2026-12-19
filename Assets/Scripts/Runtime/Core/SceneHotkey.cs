using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace UnityNextLab.Core
{
    public class SceneHotkey : MonoBehaviour
    {
        [SerializeField] private string _sceneName;
        [SerializeField] private Key _key = Key.N;

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb[_key].wasPressedThisFrame)
                SceneManager.LoadScene(_sceneName);
        }
    }
}
