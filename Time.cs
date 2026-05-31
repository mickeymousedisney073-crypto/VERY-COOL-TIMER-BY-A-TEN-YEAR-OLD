using UnityEngine;
public class Time: MonoBehaviour
{
public int minutes;
public float seconds;  
void Update ()
(

if(seconds <= 0)
{
 if(minutes > 0)
 {
  seconds += 59;
  minutes -= 1
 }
}
else
            {
                // If the timer has stopped, reload the current scene
                int sceneIndex = SceneManager.GetActiveScene().buildIndex;
                SceneManager.LoadScene(sceneIndex);
            }
)
}
