using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem; 
using System.Collections;

public class DrawerTopLocker : MonoBehaviour
{
    public string correctCode = "9722";
    public TMP_InputField inputField;
    public Transform door;
    public Vector3 openOffset = new Vector3(0, 0, 0.5f);
    public float openSpeed = 2f;

    public GameObject pinPanel;          // Панель для ввода кода
    public float activateDistance = 2f;  // Макс. расстояние для активации

    private bool isOpen = false;

    void Update()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        float dist = Vector3.Distance(player.transform.position, transform.position);

           if (dist < activateDistance && Keyboard.current.eKey.wasPressedThisFrame)
        {
                    Debug.Log("Попытка активации панели! pinPanel = " + (pinPanel == null ? "NULL" : pinPanel.name));
            pinPanel.SetActive(true);
        }
    }

    public void CheckCode()
    {
        if (isOpen) return;

        if (inputField.text == correctCode)
        {
            StartCoroutine(OpenDoor());
            isOpen = true;
            Debug.Log("Дверца выдвинута!");
            pinPanel.SetActive(false); // При успехе скрываем панель
        }
        else
        {
            Debug.Log("Неправильный код!");
        }
    }

    IEnumerator OpenDoor()
    {
        Vector3 startPos = door.localPosition;
        Vector3 endPos = startPos + openOffset;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * openSpeed;
            door.localPosition = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
        door.localPosition = endPos;
    }
}
