# Procesamiento de texto

- Asignatura: Interfaces Inteligentes
- Autores:
  - Himar Edhey Hernández Alonso
  - Eric Bermúdez Hernández

## Descripción

Esta práctica tiene como objetivo desarrollar un programa que procese texto mediante la llamada a una API de inteligencia artificial que se ejecuta en un ordenador de la ESIT. El programa debe enviar una solicitud HTTP POST a la API con un mensaje de texto y recibir una respuesta que contenga el texto procesado por la IA.

## Workflow

Hemos añadido un `Text` a la escena para mostrar el texto procesado por la IA. El script `textocomand.cs` se encarga de enviar la solicitud HTTP POST a la API y actualizar el `Text` con la respuesta recibida. Para poder coger solo la parte del texto que nos interesa, hemos creado una clase `OllamaResponse` que representa la estructura de la respuesta JSON recibida de la API. Esta clase contiene una lista de objetos `Choice`, cada uno de los cuales contiene un objeto `Message` con el contenido del mensaje procesado por la IA.

```csharp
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
```

De esta forma al procesar el texto recibido de la API, podemos deserializar el JSON en un objeto `OllamaResponse` y acceder directamente al contenido del mensaje procesado por la IA para mostrarlo en el `Text` de la escena.

```csharp
       else {
            // 4. Procesar la respuesta            
            string jsonResponse = request.downloadHandler.text;
            Debug.Log("Respuesta de la IA: " + jsonResponse);
            OllamaResponse response = JsonUtility.FromJson<OllamaResponse>(jsonResponse);
            displayText.text = response.choices[0].message.content;
        }
```

Este es el resultado:

![Funcionamiento](Resources/ia.gif)
