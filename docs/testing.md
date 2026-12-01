# Az alkalmazás tesztelése

## 1. A tesztelés célja

A tesztelés célja annak ellenőrzése volt, hogy a C# konzolalkalmazás megfelelően kommunikál-e az Azure felhőszolgáltatásaival, és a lefordított szövegek sikeresen elmenthetők-e a felhőben.

## 2. Tesztelési szempontok

- Kapcsolat az Azure AI Translator szolgáltatással
- REST API-kérések küldése
- Szövegek fordítása különböző nyelvekre
- JSON-válasz feldolgozása
- Kapcsolat az Azure Blob Storage szolgáltatással
- Lefordított szövegek feltöltése
- Fájlnevek megfelelő létrehozása

## 3. Fordítás és adattárolás

Az Azure Blob Storage output-documents konténerében három különböző nyelvhez tartozó fordítási fájl található.

| Célnyelv | Fájlnév | Eredmény |
|---|---|---|
| Német | forditas_de_20261103.txt | Sikeres feltöltés |
| Magyar | forditas_hu_20261103.txt | Sikeres feltöltés |
| Angol | forditas_en_20261110.txt | Sikeres feltöltés |

## 4. Eredmények ellenőrzése

A feltöltött fájlok az Azure Portal felületén, az output-documents konténerben ellenőrizhetők.

![Feltöltött fordítások](../azure-screenshots/output-documents.png)

## 5. Összegzés

A tárolt fájlok igazolják, hogy az alkalmazás képes a fordítási eredmények felhőben történő tárolására.
