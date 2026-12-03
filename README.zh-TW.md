# Translator for Command Palette

語言：[English](README.md) | 繁體中文

<a href="https://apps.microsoft.com/store/detail/9NSHZ9B3KJFW" target="_blank" rel="noopener noreferrer"><img src="https://get.microsoft.com/images/en-us%20light.svg" width="200"/></a>

`Translator for Command Palette` 是 Windows Command Palette 的翻譯擴充功能。它把翻譯、語言選擇、結果複製與開啟原始翻譯網站整合在同一個 Command Palette 工作流程裡。

專案已升級至 `.NET 11`，主程式以 MSIX 封裝為 Command Palette extension，支援 `win-x64` 與 `win-arm64` 發佈。

## 畫面預覽

![Main translator view](src/CmdPalTranslator/Assets/screenshots/01-main-view.png)

![Translation results](src/CmdPalTranslator/Assets/screenshots/02-results.png)

![Choose target language](src/CmdPalTranslator/Assets/screenshots/03-choose-target-language.png)

![Extension settings](src/CmdPalTranslator/Assets/screenshots/04-extension-setting.png)

## 主要功能

- 整合 Windows Command Palette，提供 `Translator` 頂層命令。
- 內建 `Bing`、`Google` 與 `Aliyun` 三個翻譯 provider，預設使用 `Bing`。
- 可在 extension settings 的 `Preferred provider` 選擇預設翻譯來源。
- 支援自動偵測來源語言，預設目標語言為繁體中文 `zht`。
- 可在 `Target language` 頁面搜尋、選取並儲存預設目標語言。
- 支援 `text >> languageCode` 查詢語法，直接覆寫單次翻譯的目標語言。
- 可在 extension settings 的 `Translate operator` 自訂查詢運算子，例如改成 `=>`。
- 翻譯結果可直接複製，也可從更多操作複製原文或開啟 Bing / Google / Aliyun 翻譯網頁。
- Google provider 會在回應包含字典資料時一併顯示 Dictionary 項目。當結果包含至少兩種已知詞性時，可從結果的更多操作查看各詞性字典項目數量圖表。數量僅計算本次回應，不是使用紀錄；未標示詞性的項目不列入計算。較舊的 Command Palette 版本若不支援圖表，仍會顯示文字摘要。
- 內建 `Supported Languages` 頁面，可瀏覽語言代碼並複製範例查詢。
- 翻譯輸入採用短延遲更新，避免每次按鍵都立即送出請求。

## 使用方式

安裝後開啟 Windows Command Palette，搜尋並執行 `Translator`。

> [!IMPORTANT]
> 請只使用單一來源安裝擴充套件（WinGet EXE 安裝程式 **或** MSIX bundle）。如果兩種都安裝，可能會在 Command Palette 擴充套件設定中出現重複的 `Translator` 項目。
> 若更新後出現重複項目，請先移除兩份安裝，再重新安裝其中一種來源即可。

直接輸入文字即可翻譯：

```text
hello world
```

未指定目標語言時，會使用設定中的 `Target language`。初始預設值為繁體中文 `zht`。

若要單次指定目標語言，使用預設運算子 `>>`：

```text
hello world >> ja
open source software >> fr
今天天氣很好 >> en
```

如果你在 settings 中把 `Translate operator` 改成 `=>`，查詢也會跟著改成：

```text
hello world => ja
```

空白或無效的自訂運算子會退回預設值 `>>`。

## 設定

Command Palette extension settings 目前提供三個設定：

- `Preferred provider`：選擇預設翻譯 provider，可選 `Bing`、`Google` 或 `Aliyun`。
- `Translate operator`：設定查詢中用來覆寫目標語言的運算子，預設為 `>>`。
- `Display language`：選擇擴充套件介面所使用的語言。

翻譯頁面中的 `Target language` 會開啟語言設定頁，選取後立即儲存。設定會寫入本機：

```text
%LOCALAPPDATA%\CmdPalTranslator\settings.json
```

設定檔會保存：

- `targetLanguageId`
- `preferredProviderId`
- `translateOperator`
- `displayLanguageId`

如果設定檔不存在、內容無效、目標語言未知，或把目標語言設為 `auto`，專案會回到內建預設值。

## 支援語言

目前內建語言代碼如下：

| Code | Language |
| --- | --- |
| `en` | English |
| `zht` | Chinese (Traditional) |
| `zhs` | Chinese (Simplified) |
| `ja` | Japanese |
| `ko` | Korean |
| `fr` | French |
| `de` | German |
| `nl` | Dutch |
| `es` | Spanish |
| `it` | Italian |
| `ru` | Russian |
| `ar` | Arabic |
| `he` | Hebrew |
| `pt` | Portuguese |
| `th` | Thai |

`LanguageCatalog` 會把內部語言代碼對應到 Bing、Google 與 Aliyun 各自需要的 provider code。例如繁體中文在 Google 使用 `zh-TW`，在 Bing 使用 `zh-Hant`，在 Aliyun 使用 `zh-tw`。

## 專案結構

```text
.
├─ README.md
├─ privacy.md
└─ src
   ├─ CmdPalTranslator.slnx
   ├─ CmdPalTranslator
   │  ├─ Pages
   │  ├─ Commands
   │  ├─ Assets
   │  └─ Package.appxmanifest
   ├─ CmdPalTranslator.Core
   │  ├─ Models
   │  ├─ Providers
   │  └─ Services
   └─ CmdPalTranslator.Tests
```

- `src/CmdPalTranslator/`：Command Palette extension 主程式、命令、頁面、MSIX manifest 與素材。
- `src/CmdPalTranslator.Core/`：翻譯 provider、查詢解析、語言目錄、設定讀寫等核心邏輯。
- `src/CmdPalTranslator.Tests/`：MSTest 測試專案，包含 unit 與 live integration 測試。

## 開發

### 環境需求

- Windows 11
- Visual Studio 2026，含 .NET / Windows app 開發相關工作負載
- .NET 11 SDK
- Windows SDK / MSIX 建置工具
- 可連網環境，因為 provider 會呼叫公開 Web endpoint

套件版本集中管理於 `src/Directory.Packages.props`。測試 runner 使用 Microsoft Testing Platform。

### 還原與建置

在 repo 根目錄執行：

```bash
dotnet restore src/CmdPalTranslator.slnx
dotnet build src/CmdPalTranslator.slnx -p:Platform=x64
```

若只想建置主程式：

```bash
dotnet build src/CmdPalTranslator/CmdPalTranslator.csproj -p:Platform=x64
```

`ARM64` 也受支援：

```bash
dotnet build src/CmdPalTranslator.slnx -p:Platform=ARM64
```

### 執行測試

執行 unit tests：

```bash
dotnet test src/CmdPalTranslator.Tests/CmdPalTranslator.Tests.csproj --filter TestCategory=Unit
```

執行 live integration tests：

```bash
dotnet test src/CmdPalTranslator.Tests/CmdPalTranslator.Tests.csproj --filter TestCategory=Integration
```

Integration tests 會實際呼叫 Bing、Google 與 Aliyun 的線上翻譯 endpoint，適合在確認網路與 provider 行為時執行。

### 建置 MSIX

建立 x64 Release MSIX：

```bash
dotnet build src/CmdPalTranslator/CmdPalTranslator.csproj -c Release -p:Platform=x64 -p:GenerateAppxPackageOnBuild=true -p:AppxPackageDir=AppPackages\x64\
```

建立 ARM64 Release MSIX：

```bash
dotnet build src/CmdPalTranslator/CmdPalTranslator.csproj -c Release -p:Platform=ARM64 -p:GenerateAppxPackageOnBuild=true -p:AppxPackageDir=AppPackages\ARM64\
```

建置前會自動把 scale-specific 圖示複製成 Store / MSIX 驗證需要的基礎檔名。

### 增加顯示語言

擴充套件的所有 UI 字串存放在 JSON 檔案裡，路徑為 `src/CmdPalTranslator/Localization/`。啟動時，`LocalizationService` 會自動掃描該目錄並發現所有 `*.json` 檔案。因此，增加一個新的顯示語言只需一個步驟。

**新建 JSON 字串檔**

在 `src/CmdPalTranslator/Localization/` 下新建 `<語言標籤>.json`（例如 `ja-JP.json`）。檔案內需包含 `_meta.displayName` 鍵（存該語言的原生名稱），以及將 `en-US.json` 中所有 UI 鍵翻譯後的內容。

```json
// src/CmdPalTranslator/Localization/ja-JP.json
{
  "_meta.displayName": "日本語",

  "Settings.PreferredProvider.Label": "優先翻訳プロバイダー",
  ...
}
```

內容中的 `{0}`、`{1}` 佔位符必須與 `en-US.json` 完全一致，因為它們會在執行期被上下文資訊取代。

下次啟動時，`LocalizationService` 會自目錄中每個 JSON 檔讀取 `_meta.displayName`，自動建立 `SupportedLanguages`。設定面板中的「顯示語言」下拉選單也會自動從該清單建立，不需修改任何程式碼。

### 發佈

可透過 [Microsoft Partner Center](https://partner.microsoft.com/dashboard/home) 發佈至 Microsoft Store，或提交到 WinGet。Command Palette extension 的封裝與發佈流程可參考官方文件：

[Publish a Command Palette extension](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/publish-extension)

## 備註

- Bing、Google 與 Aliyun provider 目前透過公開 Web endpoint 取得翻譯結果，endpoint 行為未來可能變動。
- Bing provider 會先取得並快取翻譯頁面的驗證資訊，驗證失效時會重試一次。
- Aliyun provider 送出翻譯請求前會先取得並快取 CSRF 驗證資訊。
- HTTP client 內建 gzip/deflate 解壓縮、30 秒 timeout 與暫時性錯誤重試。
- Release build 啟用 trimming，並針對 JSON serialization 使用 source generation 以支援 NativeAOT/trim 友善建置。
- 若要增加新的翻譯來源，可實作 `ITranslatorProvider`，再在 `TranslatorService` 註冊 provider。
