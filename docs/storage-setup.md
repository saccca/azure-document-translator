# Azure Blob Storage konfigurálása

## 1. Storage Account létrehozása

A lefordított szövegek felhőben történő tárolásához létrehoztam egy Azure Storage Accountot a translator-app-rg erőforráscsoporton belül.

### A tárfiók beállításai

| Beállítás | Érték |
|---|---|
| Storage Account neve | translatorappblobstorage |
| Erőforráscsoport | translator-app-rg |
| Régió | Sweden Central |
| Teljesítmény | Standard |
| Redundancia | Locally Redundant Storage (LRS) |
| Fióktípus | StorageV2 |

A helyileg redundáns tárolás (LRS) az adatokat több példányban tárolja ugyanazon adatközponton belül.

![Storage Account áttekintése](../azure-screenshots/storage-overview.png)

## 2. Blob Storage konténer

A lefordított szövegek tárolásához létrehoztam egy output-documents nevű konténert.

| Beállítás | Érték |
|---|---|
| Konténer neve | output-documents |
| Hozzáférési szint | Private |

A konténer privát, így a benne tárolt fájlok névtelenül nem érhetők el.

![Blob Storage konténerek](../azure-screenshots/storage-containers.png)

## 3. Biztonsági és hálózati beállítások

| Beállítás | Érték |
|---|---|
| Névtelen blobhozzáférés | Letiltva |
| Biztonságos adatátvitel megkövetelése | Engedélyezve |
| Minimális TLS-verzió | 1.2 |
| Tárfiókkulcs elérése | Engedélyezve |

A tárfiók nyilvános hálózaton keresztül érhető el, azonban az adatok eléréséhez megfelelő hitelesítés szükséges.

## 4. Fájlok tárolása

A C# konzolalkalmazás az Azure.Storage.Blobs csomag segítségével tölti fel a lefordított szövegeket az output-documents konténerbe.

A fordítások TXT-formátumban kerülnek tárolásra. A fájlnevek tartalmazzák a célnyelvet és a fordítás dátumát.

![Felhőben tárolt fordítások](../azure-screenshots/output-documents.png)
