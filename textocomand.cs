using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using UnityEngine.InputSystem;
using TMPro;

// curl -X POST http://gpu2.esit.ull.es:8000/v1/audio/transcriptions
// -H "accept: application/json"
// -F "file=@quijote.mp3"
// -F "model=medium"

[System.Serializable]
public class OllamaResponse {
    // Solo necesitamos mapear lo que vamos a usar, JsonUtility ignora el resto.
    public Choice[] choices;
}

[System.Serializable]
public class Choice {
    public Message message;
}

[System.Serializable]
public class Message {
    public string role;
    public string content;
}

public class textocomand : MonoBehaviour {
    [SerializeField] private string texto = "Bienvenido a Interfaces Inteligentes";
    [SerializeField] private TextMeshProUGUI displayText;
    private Keyboard keyboard;
    private string littleLlmUrl = "http://gpu1.esit.ull.es:4000/v1/chat/completions";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

        keyboard = Keyboard.current;

    }

    // Update is called once per frame
    void Update() {
        if (keyboard == null) {
            Debug.Log("No hay teclado");
            return;
        }

        if (keyboard.xKey.wasPressedThisFrame) {
            StartCoroutine(SendMessageToChatbot(texto));
        }
    }

    //Corrutina que recibe el texto y lo envía al servidor de llm

    public IEnumerator SendMessageToChatbot(string message) {
        Debug.Log("Entra en la función");
        // 1. Crear el objeto con la estructura de la API de OpenAI
        string jsonPayload = "{"
            + "\"model\": \"ollama/llama3.1:8b\"," // Debe coincidir con el modelo cargado en Ollama
            + "\"messages\": [{\"role\": \"user\", \"content\": \"" + message + "\"}]"
            + "}";

        Debug.Log(jsonPayload);
        // 2. Configurar la petición
        UnityWebRequest request = new UnityWebRequest(littleLlmUrl, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonPayload);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer sk-1234");

        // 3. Enviar la petición y esperar la respuesta
        yield return request.SendWebRequest();
        Debug.Log("Petición enviada");

        if (request.result != UnityWebRequest.Result.Success) {
            Debug.LogError("Error al conectar con el chatbot: " + request.error);
        }
        else {
            // 4. Procesar la respuesta            
            string jsonResponse = request.downloadHandler.text;
            Debug.Log("Respuesta de la IA: " + jsonResponse);
            OllamaResponse response = JsonUtility.FromJson<OllamaResponse>(jsonResponse);
            displayText.text = response.choices[0].message.content;
        }
    }


}
