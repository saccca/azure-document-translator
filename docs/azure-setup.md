# Azure-erőforrások kialakítása

## Felhasznált technológiák

- Microsoft Azure
- Azure Portal
- Azure Resource Group
- Azure AI Translator
- Azure Blob Storage

## 1. Erőforráscsoport létrehozása

A projekt megvalósításához az egyetemi hallgatói jogviszonyomhoz kapcsolódó Azure for Students előfizetést használtam.

A projekthez létrehoztam egy külön erőforráscsoportot, amelyben az alkalmazáshoz szükséges Azure-erőforrásokat helyeztem el.

| Beállítás | Érték |
|---|---|
| Erőforráscsoport neve | translator-app-rg |
| Előfizetés | Azure for Students |
| Régió | West Europe |

Az erőforráscsoport segítségével a projekthez tartozó szolgáltatások egy helyen kezelhetők.

## 2. Létrehozott erőforrások

Az erőforráscsoporton belül két Azure-erőforrást hoztam létre.

| Erőforrás neve | Típus | Régió |
|---|---|---|
| translatorappblobstorage | Storage Account | Sweden Central |
| translator-app-service | Azure AI Translator | Sweden Central |

![Azure-erőforráscsoport](../azure-screenshots/resource-group.png)

## 3. Az erőforrások szerepe

Az Azure AI Translator szolgáltatás végzi a felhasználó által megadott szöveg fordítását.

Az Azure Blob Storage a lefordított szövegek fájlként történő tárolását biztosítja.

A két szolgáltatást a saját C# konzolalkalmazásom kapcsolja össze.
