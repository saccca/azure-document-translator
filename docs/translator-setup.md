# Azure AI Translator konfigurálása

## 1. Fordítási szolgáltatás létrehozása

A szövegek fordításához létrehoztam egy Azure AI Translator szolgáltatást a translator-app-rg erőforráscsoporton belül.

### A szolgáltatás beállításai

| Beállítás | Érték |
|---|---|
| Erőforrás neve | translator-app-service |
| Erőforráscsoport | translator-app-rg |
| Régió | Sweden Central |
| API-altípus | TextTranslation |

A szolgáltatás ingyenes tarifacsomagját használtam, amely a projekt megvalósításához elegendő volt.

![Azure AI Translator áttekintése](../azure-screenshots/translator-overview.png)

## 2. REST API konfigurálása

A C# konzolalkalmazás a Translator REST API segítségével kommunikál a fordítási szolgáltatással.

| Beállítás | Érték |
|---|---|
| API-végpont | https://api.cognitive.microsofttranslator.com/ |
| HTTP-metódus | POST |
| Adatformátum | JSON |
| Régió | swedencentral |

A fordítási kérés tartalmazza a lefordítandó szöveget és a kiválasztott célnyelvet.

## 3. Hitelesítés

Az alkalmazás API-kulcs alapú hitelesítést használ.

A HTTP-kérés fejlécében két adat kerül megadásra:

- Ocp-Apim-Subscription-Key: a szolgáltatás hozzáférési kulcsa.
- Ocp-Apim-Subscription-Region: a szolgáltatás régiója.

## 4. A fordítási folyamat

1. A felhasználó megadja a lefordítandó szöveget.
2. A felhasználó megadja a célnyelv kódját.
3. Az alkalmazás JSON-formátumba alakítja a lefordítandó szöveget.
4. A HttpClient segítségével HTTP POST kérést küld a Translator API-nak.
5. Az alkalmazás ellenőrzi a válasz állapotkódját.
6. Sikeres kérés esetén feldolgozza a JSON-választ.
7. A lefordított szöveget megjeleníti a konzolon, majd feltölti az Azure Blob Storage-ba.

## 5. Hibakezelés

Sikertelen HTTP-kérés esetén az alkalmazás kivételt dob, amely tartalmazza a válasz állapotkódját és a szolgáltatás hibaüzenetét.

A kivételt az alkalmazás kezeli, és a hibaüzenetet megjeleníti a konzolon.
