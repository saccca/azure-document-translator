# Azure Document Translator

Felhőalapú szövegfordító alkalmazás C# nyelven, Azure AI Translator és Azure Blob Storage használatával.

## A projekt bemutatása

A projekt célja egy olyan alkalmazás létrehozása volt, amely a felhasználó által megadott szöveget egy kiválasztott nyelvre fordítja, majd a fordítás eredményét szöveges fájlként elmenti a felhőben.

A megvalósítás során a Microsoft Azure felhőszolgáltatásait használtam, amelyeket egy C# konzolalkalmazással kapcsoltam össze.

A projekt megvalósításához az egyetemi hallgatói jogviszonyomhoz kapcsolódó Azure for Students előfizetést használtam, amely felhőszolgáltatások igénybevételére felhasználható kreditet biztosít.

## Saját feladataim

- Azure-erőforráscsoport létrehozása
- Azure Storage account létrehozása és konfigurálása
- Blob Storage konténer létrehozása
- Azure AI Translator szolgáltatás konfigurálása
- C# konzolalkalmazás elkészítése
- Kommunikáció a fordítási szolgáltatással REST API segítségével
- JSON-válasz feldolgozása
- Lefordított szövegek feltöltése a felhőbe
- Hibakezelés és tesztelés

## Felhasznált technológiák

| Technológia | Feladata |
|---|---|
| Microsoft Azure | Felhőkörnyezet |
| Azure AI Translator | Szövegfordítás |
| Azure Blob Storage | Lefordított szövegek tárolása |
| C# | Programozási nyelv |
| REST API | Kommunikáció a fordítási szolgáltatással |
| HttpClient | HTTP-kérések küldése |
| Newtonsoft.Json | JSON-adatok feldolgozása |
| Azure.Storage.Blobs | Fájlok feltöltése a felhőbe |

## Azure-erőforrások

| Erőforrás | Név | Régió |
|---|---|---|
| Resource Group | translator-app-rg | West Europe |
| Storage Account | translatorappblobstorage | Sweden Central |
| Azure AI Translator | translator-app-service | Sweden Central |

## Az alkalmazás működése

1. A felhasználó megadja a lefordítandó szöveget.
2. A felhasználó kiválasztja a célnyelvet.
3. Az alkalmazás HTTP POST kérést küld az Azure Translator API-nak.
4. A szolgáltatás JSON-formátumban visszaküldi a fordítás eredményét.
5. Az alkalmazás feldolgozza a választ és megjeleníti a lefordított szöveget.
6. Az alkalmazás létrehozza a fájl nevét a célnyelv és az aktuális dátum alapján.
7. A lefordított szöveget TXT-fájlként feltölti az Azure Blob Storage-ba.

## Adattárolás

A lefordított szövegek az output-documents nevű privát Blob Storage konténerben kerülnek tárolásra.

A fájlok elnevezése a célnyelv és a fordítás dátuma alapján történik.

Például:

- forditas_de_20261103.txt
- forditas_en_20261110.txt
- forditas_hu_20261103.txt

## Biztonság

- Privát Blob Storage konténer
- Névtelen blobhozzáférés tiltása
- HTTPS használata
- Minimum TLS 1.2
- API-kulcs alapú hitelesítés

## Környezetei változók

Az alkalmazás a következő környezeti változókat használja:

| Környezeti változó | Leírás |
|---|---|
| AZURE_TRANSLATOR_KEY | Azure Translator API-kulcs |
| AZURE_STORAGE_CONNECTION_STRING | Storage Account kapcsolati karakterlánca |

## Hibakezelés

Az alkalmazás ellenőrzi a fordítási szolgáltatástól érkező HTTP-válasz állapotkódját.

Hiba esetén az alkalmazás megjeleníti a hibaüzenetet a konzolon.

## Dokumentáció

- [Azure erőforrások létrehozása](docs/azure-setup.md)
- [Azure Blob Storage konfigurálása](docs/storage-setup.md)
- [Azure AI Translator konfigurálása](docs/translator-setup.md)
- [Az alkalmazás tesztelése](docs/testing.md)

